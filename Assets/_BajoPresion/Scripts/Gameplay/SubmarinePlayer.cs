using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SubmarinePlayer : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;

    private Rigidbody2D _rb;
    private SubmarineControls _controls;
    private Vector2 _moveInput;
    private Vector2 _savedVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _controls = new SubmarineControls();
    }

    private void OnEnable()
    {
        _controls.Gameplay.Move.performed += HandleMovePerformed;
        _controls.Gameplay.Move.canceled += HandleMoveCanceled;
        _controls.Gameplay.Move.Enable();

        _controls.Gameplay.Interact.performed += HandleInteractPerformed;
        _controls.Gameplay.Interact.canceled += HandleInteractCanceled;
        _controls.Gameplay.Interact.Enable();
    }

    private void Start()
    {
        GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        _controls.Gameplay.Move.performed -= HandleMovePerformed;
        _controls.Gameplay.Move.canceled -= HandleMoveCanceled;
        _controls.Gameplay.Move.Disable();

        _controls.Gameplay.Interact.performed -= HandleInteractPerformed;
        _controls.Gameplay.Interact.canceled -= HandleInteractCanceled;
        _controls.Gameplay.Interact.Disable();
    }

    private void OnDestroy()
    {
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        _controls?.Dispose();
    }

    private void FixedUpdate()
    {
        if (!GameStateManager.Instance.IsPlaying) return;
        _rb.linearVelocity = _moveInput * _moveSpeed;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        if (newState == GameState.Playing)
        {
            _rb.simulated = true;
            _rb.linearVelocity = _savedVelocity;
            _controls.Gameplay.Move.Enable();
            _controls.Gameplay.Interact.Enable();
        }
        else
        {
            _savedVelocity = _rb.linearVelocity;
            _rb.linearVelocity = Vector2.zero;
            _moveInput = Vector2.zero;
            _rb.simulated = false;
            _controls.Gameplay.Move.Disable();
            _controls.Gameplay.Interact.Disable();
        }
    }

    private void HandleMovePerformed(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void HandleMoveCanceled(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    private void HandleInteractPerformed(InputAction.CallbackContext ctx) => Debug.Log("Interact presionado");
    private void HandleInteractCanceled(InputAction.CallbackContext ctx) => Debug.Log("Interact soltado");
}