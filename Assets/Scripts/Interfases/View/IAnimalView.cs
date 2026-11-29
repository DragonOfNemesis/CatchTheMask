using UnityEngine;
using UnityEngine.Events;

public interface IAnimalView : IView
{
    event UnityAction<Vector2Int> OnViewReplaced;
    void Replace(Vector2Int gridPosition);
}
