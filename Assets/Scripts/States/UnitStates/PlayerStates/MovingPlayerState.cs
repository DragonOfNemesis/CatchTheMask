using UnityEngine;

public class PlayerMovingState : IMovableState
{
    private PlayerModel _playerModel;

    public PlayerMovingState(PlayerModel player)
    {
        _playerModel = player;
    }

    public void Enter() {  }
    public void Exit() { }

    public bool IsCanStartMoving() => false;

    public void CompleteMove(Vector2Int newCoordinates)
    {
        _playerModel.SetCoordinate(newCoordinates);
        _playerModel.TriggerOnUnitCoordinateChange();
    }

    public void StartMove()
    {

    }

    public void Die()
    {
        _playerModel.TriggerOnUnitDied();
        _playerModel.SetState(new DyingPlayerState());
    }
}