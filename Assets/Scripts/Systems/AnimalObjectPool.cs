using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


public class AnimalObjectPool<T>: IDisposable where T : AnimalSO
{
    private ObjectPool<AnimalView> _objectPool;
    private T _animalSO;
    private List<IDisposableAction> _disposables;
    private GridModel _gridModel;
    private GridView _gridView;

    public AnimalObjectPool(T animal, Transform container, GridModel gridModel, GridView gridView)
    {
        _gridModel = gridModel;
        _gridView = gridView;
        _animalSO = animal;
        _disposables = new List<IDisposableAction>();
        _objectPool = new ObjectPool<AnimalView>(Create, OnGet, OnRelease);
    }

    public AnimalView Get()
    {
        return _objectPool.Get();
    }

    public void Release(AnimalView animalView)
    { 
        _objectPool.Release(animalView);
    }

    private AnimalView Create()
    {
        UnitCreator unitCreator = new UnitCreator();
        AnimalView animalView = unitCreator.CreateUnit(
            _animalSO.Prefab,
            new Vector3(0, 0, 0),
            null
            );

        AnimalModel animalModel = new AnimalModel(_animalSO.GetMaskState());
        AnimalPresenter animalPresenter = new AnimalPresenter(animalModel, _gridModel, _gridView, animalView, animalView);
        animalPresenter.OnDispose += AnimalPresenter_OnDispose;
        _disposables.Add(animalPresenter);

        return animalView;
    }

    private void OnGet(AnimalView animalView)
    {
        List<Vector2Int> freeCells = _gridModel.GetFreeCells();
        Vector2Int spawnCoordinates = freeCells[UnityEngine.Random.Range(0, freeCells.Count)];
        animalView.Replace(spawnCoordinates);
        animalView.Show();
    }

    private void OnRelease(AnimalView animalView)
    {
        animalView.Hide();
    }

    // перелапатить всю механику призыва:
    // создавать болванки, которые без параметров, настроку параметров через презентер
    // В презентере создать специальные методы
    // Spawn Animal возвращает view
    // анимации настраиваются уже в спавнере
    // Сейчас модель не устанавливает позициб при спавне

    private void AnimalPresenter_OnDispose(IDisposableAction arg0)
    {
        arg0.Dispose();
        _disposables.Remove(arg0);
    }

    public void Dispose()
    {
        foreach (IDisposableAction item in _disposables)
        {
            item.Dispose();
        }
    }
}
