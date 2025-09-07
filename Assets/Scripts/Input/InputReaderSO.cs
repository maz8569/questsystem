using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReaderSO", menuName = "Events/InputReaderSO")]
public class InputReaderSO : ScriptableObject, PlayerInputActions.IPlayerActions
{
    public Vector2EventSO Movement;
    public VoidEventSO toggleJournal;
    public VoidEventSO exitApp;
    public VoidEventSO Interact;

    private PlayerInputActions inputActions;

    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new PlayerInputActions();
            inputActions.Player.SetCallbacks(this);
        }

        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions?.Player.Disable();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        //Debug.Log("AAA");
        Movement.RaiseEvent(context.ReadValue<Vector2>());
    }

    public void OnToggleJournal(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed) toggleJournal.RaiseEvent();
    }

    public void OnExitApp(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed) exitApp.RaiseEvent();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.phase == InputActionPhase.Performed) Interact.RaiseEvent();
    }
}
