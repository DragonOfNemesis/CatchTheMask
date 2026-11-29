using UnityEngine;

public class GridView : MonoBehaviour, IView
{
    [SerializeField] private Transform _cellPrefab;
    [SerializeField] private float _cellSize;
    [SerializeField] private Vector3 _origin;
    [SerializeField] Transform _vewsContainer;
    [SerializeField] Transform _unitsContainer;

    public Vector3 Origin => _origin;
    public int GridWidth { get; private set; }
    public int GridHeight { get; private set; }
    public float CellSize => _cellSize;

    public void Init(int gridWidth, int gridHeight)
    {
        GridHeight = gridHeight;
        GridWidth = gridWidth;
        SpawnGrid();
    }

    public void SpawnGrid()
    {
        for (int i = 0; i < GridWidth; i++)
        {
            for (int j = 0; j < GridHeight; j++)
            {
                Vector3 position = new Vector3(i + _origin.x, _origin.y, j + _origin.z);
                Instantiate(_cellPrefab, position, Quaternion.identity, _vewsContainer);
            }
        }
    }

    public Vector3 GetPositionByCell(int x, int y)
    {
        return new Vector3(Origin.x + x, Origin.y, Origin.z + y);
    }

    public void Hide()
    {
        throw new System.NotImplementedException();
    }

    public void Show()
    {
        throw new System.NotImplementedException();
    }

    public void DestroyView()
    {
        throw new System.NotImplementedException();
    }
}
