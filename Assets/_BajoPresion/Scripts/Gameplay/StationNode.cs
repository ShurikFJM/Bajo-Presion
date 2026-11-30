using System;
using System.Collections;
using UnityEngine;

public class StationNode : MonoBehaviour
{
    [SerializeField] private float _repairDuration = 2.5f;
    [SerializeField] private SpriteRenderer _visual;
    [SerializeField] private bool _startBrokenForTest;

    [SerializeField] private Color _normalColor = Color.green;
    [SerializeField] private Color _brokenColor = Color.red;
    [SerializeField] private Color _repairingColor = Color.yellow;

    public bool IsBroken { get; private set; }
    public float RepairProgress { get; private set; }

    public event Action<StationNode> OnStationBroken;
    public event Action<StationNode> OnStationRepaired;

    private bool _isRepairing;

    private void Start()
    {
        _visual.color = _normalColor;

        if (_startBrokenForTest)
        {
            TriggerFault();
        }
    }

    public void TriggerFault()
    {
        if (IsBroken) return;

        IsBroken = true;
        RepairProgress = 0f;
        _visual.color = _brokenColor;
        OnStationBroken?.Invoke(this);
    }

    public void SetRepairing(bool active)
    {
        if (!IsBroken) return;

        if (active && !_isRepairing)
        {
            _isRepairing = true;
            _visual.color = _repairingColor;
            StartCoroutine(RepairRoutine());
        }
        else if (!active && _isRepairing)
        {
            _isRepairing = false;
            StopAllCoroutines();
            _visual.color = _brokenColor;
        }
    }

    private IEnumerator RepairRoutine()
    {
        while (IsBroken)
        {
            if (GameStateManager.Instance.CurrentGameState == GameState.Paused)
            {
                yield return new WaitWhile(() => GameStateManager.Instance.CurrentGameState == GameState.Paused);
            }

            if (!GameStateManager.Instance.IsPlaying)
            {
                _isRepairing = false;
                yield break;
            }

            RepairProgress = Mathf.Clamp01(RepairProgress + (Time.deltaTime / _repairDuration));

            if (RepairProgress >= 1f)
            {
                CompleteRepair();
                yield break;
            }

            yield return null;
        }
    }

    private void CompleteRepair()
    {
        IsBroken = false;
        _isRepairing = false;
        RepairProgress = 0f;
        _visual.color = _normalColor;
        OnStationRepaired?.Invoke(this);
    }
}