using System;
using UnityEngine;

public class StationNode : MonoBehaviour
{
    [SerializeField] private float _repairDuration = 3f;
    [SerializeField] private float _repairDecaySpeed = 0.35f;
    [SerializeField] private float _pressureWeight = 1f;
    [SerializeField] private float _pressureReliefOnRepair = 0f;
    [SerializeField] private SpriteRenderer _visual;
    [SerializeField] private Color _normalColor = Color.gray;
    [SerializeField] private Color _brokenColor = Color.red;

    private float _repairTimer;
    private bool _isBroken;
    private bool _isRepairing;
    private bool _isPlaying = true;

    public bool IsBroken => _isBroken;
    public float PressureWeight => _pressureWeight;
    public float PressureReliefOnRepair => _pressureReliefOnRepair;

    public event Action<bool> OnBrokenStateChanged;
    public event Action<float> OnRepairProgressChanged;
    public event Action<bool> OnRepairingStateChanged;

    private void Start()
    {
        _visual.color = _normalColor;
        GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDestroy()
    {
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void Update()
    {
        if (!_isPlaying || !_isBroken) return;

        if (_isRepairing)
        {
            _repairTimer += Time.deltaTime;
            OnRepairProgressChanged?.Invoke(Mathf.Clamp01(_repairTimer / _repairDuration));

            if (_repairTimer >= _repairDuration)
            {
                CompleteRepair();
            }
        }
        else if (_repairTimer > 0f)
        {
            _repairTimer = Mathf.Max(0f, _repairTimer - _repairDecaySpeed * Time.deltaTime);
            OnRepairProgressChanged?.Invoke(_repairTimer / _repairDuration);
        }
    }

    public void BreakStation()
    {
        if (_isBroken) return;

        _isBroken = true;
        _repairTimer = 0f;
        _visual.color = _brokenColor;

        OnRepairProgressChanged?.Invoke(0f);
        OnBrokenStateChanged?.Invoke(true);
    }

    public void SetRepairing(bool repairing)
    {
        if (!_isBroken || !_isPlaying) repairing = false;
        if (_isRepairing == repairing) return;

        _isRepairing = repairing;
        OnRepairingStateChanged?.Invoke(_isRepairing);
    }

    private void CompleteRepair()
    {
        _isBroken = false;
        _repairTimer = 0f;
        _visual.color = _normalColor;

        SetRepairing(false);
        OnRepairProgressChanged?.Invoke(0f);
        OnBrokenStateChanged?.Invoke(false);
    }

    private void HandleGameStateChanged(GameState newState)
    {
        _isPlaying = newState == GameState.Playing;
        if (!_isPlaying) SetRepairing(false);
    }
}