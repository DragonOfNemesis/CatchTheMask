using System;
using UnityEngine;
using UnityEngine.Events;

/*
 * ЗАМЕЧАНИЕ 1
 * классы:  IUnitActionState, IMovableState, UnitPresenter
 * Решения для состояний:
 * - Объеденить в один интерфейс IUnitActionState и реализовывать юнитов через него. Из-за этого классы будут розрастаться,
 *   но вроде это не считаеться ошибкой.
 *   
 * - Разделить класс Unit на статичных и подвижных. В каждом использовать свой тип состояний. Также написать 2 перзентера, которые
 *   будут обрабатывать свой класс.
*/

public abstract class UnitModel: Model, IObjectOnGrid
{
    public event UnityAction<Vector2Int> OnUnitSpawn;
    public event UnityAction<Vector2Int> OnUnitCoordinateChange;
    public event UnityAction OnUnitDie;

    public bool IsOnGrid { get; protected set; }
    public Vector2Int Coordinates { get; protected set;}

    protected IUnitActionState _state; // ЗАМЕЧАНИЕ 1

    public UnitModel()
    { 
        IsOnGrid = false;
    }

    public void PlaceOnGrid(Vector2Int coordinates)
    {
        if (coordinates.x < 0 || coordinates.y < 0) throw new Exception($"Tried to place a unit on negative coordinates {coordinates}");
        IsOnGrid = true;
        SetCoordinate(coordinates);
        OnUnitSpawn?.Invoke(Coordinates);
    }

    public void RemoveFromGrid()
    {
        SetCoordinate(new Vector2Int(-1, -1));
        IsOnGrid = false;
        OnUnitDie?.Invoke();
    }

    public void SetCoordinate(Vector2Int newCoordinates)
    { 
        Coordinates = newCoordinates;
    }

    public void TriggerOnUnitCoordinateChange()
    {
        OnUnitCoordinateChange?.Invoke(Coordinates);
    }

    public void TriggerOnUnitDied()
    {
        OnUnitDie?.Invoke();
    }

    public virtual void SetState(IUnitActionState state)
    {
        _state = state;
    }

    public void Die()
    {
        _state.Die();
    }
}


