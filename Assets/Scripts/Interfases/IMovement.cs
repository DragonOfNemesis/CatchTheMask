using UnityEngine;
using UnityEngine.Events;

public interface IMovement
{
    event UnityAction<Vector2> OnMove;
}
