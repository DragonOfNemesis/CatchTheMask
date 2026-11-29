using UnityEngine;

public class DyingPlayerState : IMovableState
{
    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public bool IsCanStartMoving()
    {
        return false;
    }

    public void CompleteMove(Vector2Int newCoordinates)
    {
    }

    public void StartMove()
    {
    }

    public void Die()
    {

    }
}
