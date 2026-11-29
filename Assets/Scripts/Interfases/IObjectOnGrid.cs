using System;
using UnityEngine;
using UnityEngine.Events;

public interface IObjectOnGrid
{
    public event UnityAction<Vector2Int> OnUnitCoordinateChange;

    public bool IsOnGrid { get;}
    public Vector2Int Coordinates { get;}

    public void PlaceOnGrid(Vector2Int coordinates);
    public void RemoveFromGrid();
    public void SetCoordinate(Vector2Int newCoordinates);
    public void TriggerOnUnitCoordinateChange();
}
