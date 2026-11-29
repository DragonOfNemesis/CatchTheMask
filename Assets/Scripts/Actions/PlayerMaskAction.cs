using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMaskAction
{
    public event UnityAction OnTakeMaskFromStorage;

    private InputAction _action;

    public PlayerMaskAction(InputAction action)
    {
        _action = action;

        _action.performed += Action_performed;
    }

    private void Action_performed(InputAction.CallbackContext obj)
    {
        OnTakeMaskFromStorage?.Invoke();
    }
}
