using UnityEngine;
using UnityEngine.Events;

public class PlayerAction: MonoBehaviour
{
    public event UnityAction<Vector2> OnPlayerMove;
    public event UnityAction OnPlayerTakeMaskFromStorage;

    private InputSystemActions _actions;
    private IMovement _playerMovement;
    private PlayerMaskAction _playerMaskAction;

    private Vector2 _previusDirection;

    private void Awake()
    {
        _actions = new InputSystemActions();
        _actions.Enable();

        _playerMovement = new PlayerMovement(_actions.Player.Move);
        _playerMaskAction = new PlayerMaskAction(_actions.Player.TakeMask);

        _playerMovement.OnMove += PlayerMovement_OnMovement;
        _playerMaskAction.OnTakeMaskFromStorage += PlayerMaskAction_OnTakeMaskFromStorage;
    }

    private void PlayerMaskAction_OnTakeMaskFromStorage()
    {
        OnPlayerTakeMaskFromStorage?.Invoke();
    }

    private void PlayerMovement_OnMovement(Vector2 direction)
    {
        _previusDirection = direction;
    }

    private void Update()
    {
        if (_previusDirection != Vector2.zero)
            OnPlayerMove?.Invoke(_previusDirection);
    }
}
