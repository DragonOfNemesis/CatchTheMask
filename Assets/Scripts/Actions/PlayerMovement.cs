using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMovement : IMovement
{
    public event UnityAction<Vector2> OnMove;

    private InputAction _action;

    private Vector2 _previusDirection;

    public PlayerMovement(InputAction action)
    {
        _action = action;

        _action.performed += Move_performed;
        _action.canceled += Move_canceled;
    }

    private void Move_canceled(InputAction.CallbackContext obj)
    {
        _previusDirection = Vector2.zero;
        OnMove?.Invoke(_previusDirection);
    }

    private void Move_performed(InputAction.CallbackContext obj)
    {
        Vector2 newDirection = obj.ReadValue<Vector2>();

        if (newDirection.magnitude > 1) _previusDirection = newDirection - _previusDirection;
        else _previusDirection = newDirection;

        OnMove?.Invoke(_previusDirection);
    }
}
