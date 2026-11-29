using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GridModel : Model
{
    private int _width;
    private int _height;
    private IObjectOnGrid[,] _unitsGrid;

    public GridModel(int width, int height)
    {
        _width = width;
        _height = height;
        _unitsGrid = new IObjectOnGrid[_width, _height];
    }

    public bool TrySetUnit(IObjectOnGrid unit, int x, int y)
    {
        if (IsOutOfBound(x, y)) return false;
        if (unit == null && _unitsGrid[x, y] != null) return false;

        _unitsGrid[x, y] = unit;
        return true;
    }

    public void RemoveUnit(int x, int y)
    {
        if (IsOutOfBound(x, y)) return;
        if (_unitsGrid[x, y] == null) return;

        _unitsGrid[x, y] = null;
    }

    public void MoveUnit(Vector2Int oldPosition, Vector2Int newPosition)
    {
        IObjectOnGrid unit = GetUnit(oldPosition.x, oldPosition.y);
        RemoveUnit(unit.Coordinates.x, unit.Coordinates.y);
        TrySetUnit(unit, newPosition.x, newPosition.y);
    }

    public IObjectOnGrid GetUnit(int x, int y) 
    {
        if (IsOutOfBound(x, y)) return null;
        return _unitsGrid[x, y]; 
    }

    public bool IsCellFree(int x, int y)
    {
        if (IsOutOfBound(x, y)) return false;
        return _unitsGrid[x, y] == null;
    }

    public List<Vector2Int> GetFreeCells()
    {
        List<Vector2Int> freeCells = new List<Vector2Int>();
        for(int i = 0; i < _width; i++)
        {
            for (int j = 0; j < _height; j++)
            {
                if(IsCellFree(i, j)) freeCells.Add(new Vector2Int(i, j));
            }
        }

        return freeCells;
    }

    private bool IsOutOfBound(int x, int y)
    {
        return x < 0 || x >= _width || y < 0 || y >= _height;
    }
}
