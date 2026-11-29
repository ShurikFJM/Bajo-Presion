using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{

    private SubmarineControls _controls;

    private void Awake()
    {

        _controls = new SubmarineControls();
    }

    private void Start()
    {

        GameStateManager.Instance.SetState(GameState.Playing);

    }

    private void OnEnable()
    {
        _controls.Gameplay.Pause.performed += HandlePausePerformed;
        _controls.Gameplay.Pause.Enable();
    }

    private void OnDisable()
    {
        _controls.Gameplay.Pause.performed -= HandlePausePerformed;
        _controls.Gameplay.Pause.Disable();
    }

    private void HandlePausePerformed(InputAction.CallbackContext context)
    {
        GameStateManager.Instance.TogglePause();
    }

    private void OnDestroy()
    {
        _controls?.Dispose();
    }

}
