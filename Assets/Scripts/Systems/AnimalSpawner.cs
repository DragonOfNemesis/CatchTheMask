using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

public class AnimalSpawner : MonoBehaviour
{
    [SerializeField] private int _tickCooldown;
    [SerializeField] private List<AnimalSO> _animalsSO;
    [SerializeField] private Transform _animalContainer;
    [SerializeField] private AnimationSync _animationSync;

    private Transform _container;
    private GridModel _gridModel;
    private ICounter _timer;
    private GameManager _gameManager;
    private List<AnimalObjectPool<AnimalSO>> _objectPools;

    public void Init(ICounter timer, GridModel gridModel, GridView gridView, GameManager gameManager)
    {
        _gridModel = gridModel;
        _gameManager = gameManager;
        _timer = timer;
        _timer.OnValueChanhed += Timer_OnTick;
        _objectPools = new List<AnimalObjectPool<AnimalSO>>();

        for (int i = 0; i < _animalsSO.Count; i++)
        {
            _objectPools.Add(new AnimalObjectPool<AnimalSO>(_animalsSO[i], _container, gridModel, gridView));
        }
    }

    private void Timer_OnTick(int currentTick)
    {
        if(_gameManager.CurrentState.GetType() == typeof(PlayingState) && currentTick % _tickCooldown == 0)
           SpawnAnimal();
    }

    private void SpawnAnimal()
    {
        List<Vector2Int> freeCells = _gridModel.GetFreeCells();
        Vector2Int spawnCoordinates = freeCells[UnityEngine.Random.Range(0, freeCells.Count)];
        AnimalObjectPool<AnimalSO> objectPool = _objectPools[UnityEngine.Random.Range(0, _objectPools.Count)];
        AnimalView animalView = objectPool.Get();
        animalView.Init(_animationSync.GetAnimationIdleStartPoint());
    }

    private void OnDestroy()
    {
        _timer.OnValueChanhed -= Timer_OnTick;

        foreach (var obj in _objectPools)
        {
            obj.Dispose();
        }

        transform.position = Vector3.Lerp(transform.position, Vector3.zero, 0.1f);
    }
}
