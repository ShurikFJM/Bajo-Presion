using System;
using System.Collections.Generic;
using UnityEngine;

public class PressureHull : MonoBehaviour
{
    [SerializeField] private StationNode[] _stations;
    [SerializeField] private float _matchDuration = 300f;
    [SerializeField] private float _maxPressure = 100f;
    [SerializeField] private float _pressurePerWeight = 2.5f;
    [SerializeField] private float _passiveReliefRate = 1.2f;
    [SerializeField] private float _startBreakInterval = 13f;
    [SerializeField] private float _minBreakInterval = 6f;

    private readonly List<StationNode> _workingStations = new();
    private float _timeRemaining;
    private float _currentPressure;
    private float _breakTimer = 4f;

    public event Action<float> OnPressureChanged;
    public event Action<float> OnTimeChanged;

    private void Start()
    {
        _timeRemaining = _matchDuration;
        for (int i = 0; i < _stations.Length; i++)
        {
            StationNode station = _stations[i];
            station.OnBrokenStateChanged += broken => HandleStationStateChanged(station, broken);
        }

        OnTimeChanged?.Invoke(_timeRemaining);
        OnPressureChanged?.Invoke(0f);

    }

    private void Update()
    {
        if (GameStateManager.Instance.CurrentGameState != GameState.Playing) return;

        UpdateTimer();
        UpdatePressure();
        UpdateFailures();
    }

    private void UpdateTimer()
    {
        _timeRemaining = Mathf.Max(0f, _timeRemaining - Time.deltaTime);
        OnTimeChanged?.Invoke(_timeRemaining);
        if (_timeRemaining <= 0f) GameStateManager.Instance.SetState(GameState.Victory);
    }

    private void UpdatePressure()
    {
        float brokenWeight = 0f;
        for (int i = 0; i < _stations.Length; i++)
        {
            if (_stations[i].IsBroken) brokenWeight += _stations[i].PressureWeight;
        }

        if (brokenWeight > 0f) _currentPressure += brokenWeight * _pressurePerWeight * Time.deltaTime;
        else _currentPressure -= _passiveReliefRate * Time.deltaTime;

        _currentPressure = Mathf.Clamp(_currentPressure, 0f, _maxPressure);
        OnPressureChanged?.Invoke(_currentPressure / _maxPressure);
        if (_currentPressure >= _maxPressure) GameStateManager.Instance.SetState(GameState.GameOver);
    }

    private void UpdateFailures()
    {
        _breakTimer -= Time.deltaTime;
        if (_breakTimer > 0f) return;

        float progress = 1f - (_timeRemaining / _matchDuration);
        int maxSimultaneous = 1;
        if (progress >= 0.7f) maxSimultaneous = 3;
        else if (progress >= 0.3f) maxSimultaneous = 2;

        TryBreakRandomStation(maxSimultaneous);
        _breakTimer = Mathf.Lerp(_startBreakInterval, _minBreakInterval, progress);
    }

    private void TryBreakRandomStation(int maxSimultaneous)
    {
        _workingStations.Clear();
        int brokenCount = 0;

        for (int i = 0; i < _stations.Length; i++)
        {
            if (_stations[i].IsBroken) brokenCount++;
            else _workingStations.Add(_stations[i]);
        }

        if (brokenCount >= maxSimultaneous || _workingStations.Count == 0) return;

        int index = UnityEngine.Random.Range(0, _workingStations.Count);
        _workingStations[index].BreakStation();
    }


    private void HandleStationStateChanged(StationNode station, bool broken)
    {
        if (broken || station.PressureReliefOnRepair <= 0f) return;

        _currentPressure = Mathf.Max(0f, _currentPressure - station.PressureReliefOnRepair);
        OnPressureChanged?.Invoke(_currentPressure / _maxPressure);
    }
}