using System;
using UnityEngine;
using UnityEngine.Events;

public interface IPlayerMovementView: IView
{
    public event UnityAction<Vector2Int> OnPlayerMove;
    public void DoMoveAnimation(Vector3 coordinates, Action callback);
}
