using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressureHull : MonoBehaviour
{
    [SerializeField] private StationNode[] _stations;
    [SerializeField] private float _matchDuration = 300f;
    [SerializeField] private float _maxPressure = 100f;
    [SerializeField] private float _pressurePerBrokenStation = 4f;
    [SerializeField] private float _pressureRecoveryRate = 1.5f;
    [SerializeField] private float _initialFaultInterval = 12f;
    [SerializeField] private float _minFaultInterval = 5f;
    [SerializeField] private float _firstFaultDelay = 3f;

    public float RemainingTime { get; private set; }
    public float CurrentPressure { get; private set; }
    public float PressureNormalized => CurrentPressure / _maxPressure;

    public event Action<float> OnTimeChanged;
    public event Action<float> OnPressureChanged;

    private readonly List<StationNode> _healthyStations = new List<StationNode>();

    private void Start()
    {
        RemainingTime = _matchDuration;
        CurrentPressure = 0f;

        OnTimeChanged?.Invoke(RemainingTime);
        OnPressureChanged?.Invoke(PressureNormalized);

        StartCoroutine(MatchLoopRoutine());
    }

    private IEnumerator MatchLoopRoutine()
    {
        yield return null;
        float faultTimer = _firstFaultDelay;

        while (RemainingTime > 0f && CurrentPressure < _maxPressure)
        {
            if (GameStateManager.Instance.CurrentGameState == GameState.Paused)
            {
                yield return new WaitWhile(() => GameStateManager.Instance.CurrentGameState == GameState.Paused);
            }

            if (!GameStateManager.Instance.IsPlaying) yield break;

            float dt = Time.deltaTime;
            RemainingTime = Mathf.Max(0f, RemainingTime - dt);
            UpdatePressure(dt);

            faultTimer -= dt;
            if (faultTimer <= 0f)
            {
                BreakRandomStation();
                float progress = 1f - (RemainingTime / _matchDuration);
                faultTimer = Mathf.Lerp(_initialFaultInterval, _minFaultInterval, progress);
            }

            OnTimeChanged?.Invoke(RemainingTime);
            OnPressureChanged?.Invoke(PressureNormalized);

            if (CurrentPressure >= _maxPressure)
            {
                Debug.Log("Colapso Inminente");
                GameStateManager.Instance.SetState(GameState.GameOver);
                yield break;
            }

            if (RemainingTime <= 0f)
            {
                Debug.Log("Descenso completado");
                GameStateManager.Instance.SetState(GameState.Victory);
                yield break;
            }

            yield return null;
        }
    }

    private void UpdatePressure(float deltaTime)
    {
        int brokenCount = 0;
        for (int i = 0; i < _stations.Length; i++)
        {
            if (_stations[i].IsBroken) brokenCount++;
        }

        float delta = brokenCount > 0
            ? brokenCount * _pressurePerBrokenStation * deltaTime
            : -_pressureRecoveryRate * deltaTime;

        CurrentPressure = Mathf.Clamp(CurrentPressure + delta, 0f, _maxPressure);
    }

    private void BreakRandomStation()
    {
        _healthyStations.Clear();
        for (int i = 0; i < _stations.Length; i++)
        {
            if (!_stations[i].IsBroken) _healthyStations.Add(_stations[i]);
        }

        if (_healthyStations.Count == 0) return;

        int index = UnityEngine.Random.Range(0, _healthyStations.Count);
        _healthyStations[index].TriggerFault();
    }
}