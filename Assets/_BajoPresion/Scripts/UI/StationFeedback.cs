using UnityEngine;
using UnityEngine.UI;

public class StationFeedback : MonoBehaviour
{
    [SerializeField] private StationNode _station;

    [SerializeField] private GameObject _normalLightObject;
    [SerializeField] private GameObject _brokenLightObject;
    [SerializeField] private GameObject[] _lightsDisabledOnBreak;

    [SerializeField] private GameObject _progressBarRoot;
    [SerializeField] private Image _progressFill;

    [SerializeField] private AudioSource _oneShotSource;
    [SerializeField] private AudioSource _repairLoopSource;
    [SerializeField] private AudioClip _breakAlarmClip;
    [SerializeField] private AudioClip _repairedClip;

    [SerializeField] private float _blinkInterval = 0.35f;

    private bool _isBroken;
    private bool _isRepairing;
    private bool _isPaused;
    private float _blinkTimer;

    private void Start()
    {
        _station.OnBrokenStateChanged += HandleBrokenStateChanged;
        _station.OnRepairProgressChanged += HandleRepairProgressChanged;
        _station.OnRepairingStateChanged += HandleRepairingStateChanged;
        GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;

        _normalLightObject.SetActive(true);
        _brokenLightObject.SetActive(false);
        _progressBarRoot.SetActive(false);
        _progressFill.fillAmount = 0f;
    }

    private void OnDestroy()
    {
        _station.OnBrokenStateChanged -= HandleBrokenStateChanged;
        _station.OnRepairProgressChanged -= HandleRepairProgressChanged;
        _station.OnRepairingStateChanged -= HandleRepairingStateChanged;
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void Update()
    {
        if (!_isBroken || _isPaused) return;

        _blinkTimer += Time.deltaTime;
        if (_blinkTimer >= _blinkInterval)
        {
            _blinkTimer = 0f;
            _brokenLightObject.SetActive(!_brokenLightObject.activeSelf);
        }
    }

    private void HandleBrokenStateChanged(bool broken)
    {
        _isBroken = broken;
        _blinkTimer = 0f;

        _normalLightObject.SetActive(!broken);
        _brokenLightObject.SetActive(broken);
        _progressBarRoot.SetActive(broken);
        SetExternalLights(!broken);

        if (broken)
        {
            _oneShotSource.PlayOneShot(_breakAlarmClip);
        }
        else
        {
            _repairLoopSource.Stop();
            _progressFill.fillAmount = 0f;
            _oneShotSource.PlayOneShot(_repairedClip);
        }
    }

    private void HandleRepairProgressChanged(float normalizedProgress)
    {
        _progressFill.fillAmount = normalizedProgress;
    }

    private void HandleRepairingStateChanged(bool repairing)
    {
        _isRepairing = repairing;
        UpdateRepairAudio();
    }

    private void HandleGameStateChanged(GameState newState)
    {
        _isPaused = newState != GameState.Playing;
        UpdateRepairAudio();
    }

    private void UpdateRepairAudio()
    {
        bool shouldPlay = _isRepairing && _isBroken && !_isPaused;
        if (shouldPlay && !_repairLoopSource.isPlaying)
        {
            _repairLoopSource.Play();
        }
        else if (!shouldPlay && _repairLoopSource.isPlaying)
        {
            _repairLoopSource.Stop();
        }
    }

    private void SetExternalLights(bool active)
    {
        for (int i = 0; i < _lightsDisabledOnBreak.Length; i++)
        {
            _lightsDisabledOnBreak[i].SetActive(active);
        }
    }
}