using UnityEngine;

public class IdlePlayerState : IMovableState
{
    private PlayerModel _playerModel;

    public IdlePlayerState(PlayerModel playerModel)
    {
        _playerModel = playerModel;
    }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public bool IsCanStartMoving()
    {
        return true;
    }

    public void CompleteMove(Vector2Int newCoordinates)
    {

    }

    public void StartMove()
    {
        _playerModel.SetState(new PlayerMovingState(_playerModel));
    }

    public void Die()
    {
        _playerModel.TriggerOnUnitDied();
        _playerModel.SetState(new DyingPlayerState());
    }
}
