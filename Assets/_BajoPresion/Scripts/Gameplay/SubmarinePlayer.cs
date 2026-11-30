using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SubmarinePlayer : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _sprintSpeed = 8.5f;
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _staminaDrain = 35f;
    [SerializeField] private float _staminaRegen = 20f;

    public event Action<float> OnStaminaChanged;

    private Rigidbody2D _rb;
    private SubmarineControls _controls;
    private InputAction[] _actions;
    private Vector2 _moveInput, _savedVelocity;
    private StationNode _nearbyStation;
    private float _stamina;
    private bool _isSprinting;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _controls = new SubmarineControls();
        _actions = new[] { _controls.Gameplay.Move, _controls.Gameplay.Interact, _controls.Gameplay.Sprint };
        _stamina = _maxStamina;
    }

    private void OnEnable()
    {
        _controls.Gameplay.Move.performed += HandleMovePerformed;
        _controls.Gameplay.Move.canceled += HandleMoveCanceled;
        _controls.Gameplay.Interact.performed += HandleInteractPerformed;
        _controls.Gameplay.Interact.canceled += HandleInteractCanceled;
        _controls.Gameplay.Sprint.performed += HandleSprintPerformed;
        SetInputsActive(true);
    }

    private void Start() => GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;

    private void OnDisable()
    {
        _controls.Gameplay.Move.performed -= HandleMovePerformed;
        _controls.Gameplay.Move.canceled -= HandleMoveCanceled;
        _controls.Gameplay.Interact.performed -= HandleInteractPerformed;
        _controls.Gameplay.Interact.canceled -= HandleInteractCanceled;
        _controls.Gameplay.Sprint.performed -= HandleSprintPerformed;
        SetInputsActive(false);
    }

    private void OnDestroy()
    {
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        _controls.Dispose();
    }

    private void FixedUpdate()
    {
        if (!GameStateManager.Instance.IsPlaying) return;
        bool isMoving = _moveInput != Vector2.zero;
        float speed = _moveSpeed;
        if (_isSprinting && isMoving && _stamina > 0f)
        {
            speed = _sprintSpeed;
            _stamina -= _staminaDrain * Time.fixedDeltaTime;
        }
        else
        {
            _isSprinting = false;
            _stamina += _staminaRegen * Time.fixedDeltaTime;
        }
        _stamina = Mathf.Clamp(_stamina, 0f, _maxStamina);
        _rb.linearVelocity = _moveInput * speed;
        OnStaminaChanged?.Invoke(_stamina / _maxStamina);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out StationNode station)) _nearbyStation = station;
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out StationNode station) || station != _nearbyStation) return;
        _nearbyStation.SetRepairing(false);
        _nearbyStation = null;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        if (newState == GameState.Playing)
        {
            _rb.simulated = true;
            _rb.linearVelocity = _savedVelocity;
            SetInputsActive(true);
            return;
        }
        _savedVelocity = _rb.linearVelocity;
        _rb.linearVelocity = _moveInput = Vector2.zero;
        _isSprinting = false;
        _nearbyStation?.SetRepairing(false);
        _rb.simulated = false;
        SetInputsActive(false);
    }

    private void SetInputsActive(bool active)
    {
        foreach (InputAction action in _actions) if (active) action.Enable(); else action.Disable();
    }

    private void HandleMovePerformed(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void HandleMoveCanceled(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    private void HandleInteractPerformed(InputAction.CallbackContext ctx) => _nearbyStation?.SetRepairing(true);
    private void HandleInteractCanceled(InputAction.CallbackContext ctx) => _nearbyStation?.SetRepairing(false);
    private void HandleSprintPerformed(InputAction.CallbackContext ctx) => _isSprinting = !_isSprinting && _stamina > 0f;
}