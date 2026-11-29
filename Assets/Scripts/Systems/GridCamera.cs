using UnityEngine;

public class GridCamera : MonoBehaviour
{
    [SerializeField] private float _padding = 1f;

    private GridView _gridView;
    private Camera _camera;

    public void Init(GridView gridView)
    { 
        _camera = GetComponent<Camera>();
        _gridView = gridView;
        FitToGrid();
    }

    public void FitToGrid()
    {
        float realWidth = _gridView.GridWidth * _gridView.CellSize;
        float realHeight = _gridView.GridHeight * _gridView.CellSize;

        // 2. Ищем абсолютный центр сетки в мировых координатах
        float centerX = _gridView.Origin.x + (realWidth / 2f) - (_gridView.CellSize / 2f);
        float centerZ = _gridView.Origin.z + (realHeight / 2f) - (_gridView.CellSize / 2f);
        Vector3 gridCenter = new Vector3(centerX, _gridView.Origin.y, centerZ);

        // 3. Переводим FOV в радианы для математики Unity
        float fovRad = _camera.fieldOfView * Mathf.Deg2Rad;
        float aspect = _camera.aspect; // Соотношение сторон экрана (Ширина / Высота)

        // 4. Считаем дистанцию для того, чтобы влезла ВЫСОТА
        float distanceForHeight = (realHeight / 2f) / Mathf.Tan(fovRad / 2f);

        // 5. Считаем дистанцию для того, чтобы влезла ШИРИНА
        // Горизонтальный FOV рассчитывается с учетом аспекта экрана
        float distanceForWidth = (realWidth / 2f) / Mathf.Tan(fovRad / 2f) / aspect;

        // 6. Выбираем максимальную дистанцию, чтобы точно влезло всё
        float requiredDistance = Mathf.Max(distanceForHeight, distanceForWidth) + _padding;

        // 7. ПОЗИЦИОНИРОВАНИЕ
        // Мы ставим камеру ровно в центр сетки, а затем толкаем её НАЗАД 
        // вдоль её собственного вектора взгляда (-transform.forward).
        // Это автоматически поднимет её на нужную высоту с учетом угла наклона!
        transform.position = gridCenter - (transform.forward * requiredDistance);
    }

}
