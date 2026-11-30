using UnityEngine;

public class PressureAtmosphereFeedback : MonoBehaviour
{
    [SerializeField] private PressureHull _pressureHull;
    [SerializeField] private CanvasGroup _dangerOverlay;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private AudioSource _creakLoopSource;

    [SerializeField] private float _dangerStartThreshold = 0.55f;
    [SerializeField] private float _maxOverlayAlpha = 0.65f;
    [SerializeField] private float _pulseSpeed = 5f;
    [SerializeField] private float _maxShakeIntensity = 0.08f;
    [SerializeField] private float _maxCreakVolume = 0.8f;

    private Vector3 _initialCameraPosition;
    private float _currentPressure;
    private bool _isPaused;

    private void Start()
    {
        _initialCameraPosition = _cameraTransform.localPosition;
        _dangerOverlay.alpha = 0f;
        _creakLoopSource.volume = 0f;
        _creakLoopSource.Play();

        _pressureHull.OnPressureChanged += HandlePressureChanged;
        GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDestroy()
    {
        _pressureHull.OnPressureChanged -= HandlePressureChanged;
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void Update()
    {
        if (_isPaused) return;

        float danger = Mathf.InverseLerp(_dangerStartThreshold, 1f, _currentPressure);

        if (danger <= 0f)
        {
            _dangerOverlay.alpha = 0f;
            _creakLoopSource.volume = 0f;
            _cameraTransform.localPosition = _initialCameraPosition;
            return;
        }

        float pulse = 0.7f + 0.3f * Mathf.Sin(Time.time * _pulseSpeed);
        _dangerOverlay.alpha = danger * _maxOverlayAlpha * pulse;
        _creakLoopSource.volume = danger * _maxCreakVolume;

        Vector2 offset = Random.insideUnitCircle * (danger * _maxShakeIntensity);
        _cameraTransform.localPosition = _initialCameraPosition + new Vector3(offset.x, offset.y, 0f);
    }

    private void HandlePressureChanged(float normalizedPressure)
    {
        _currentPressure = normalizedPressure;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        _isPaused = newState != GameState.Playing;

        if (_isPaused)
        {
            _creakLoopSource.Pause();
            _cameraTransform.localPosition = _initialCameraPosition;
        }
        else
        {
            _creakLoopSource.UnPause();
        }
    }
}