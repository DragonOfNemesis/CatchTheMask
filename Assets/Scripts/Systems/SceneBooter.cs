using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SceneBooter : MonoBehaviour
{
    [SerializeField] private int _gridWidth;
    [SerializeField] private int _gridHeight;
    [SerializeField] private GridView _gridView;
    [SerializeField] private PlayerView _playerPrefab;
    [SerializeField] private Vector2Int _playerStartPosition;
    [SerializeField] private AnimalSpawner _animalSpawner;
    [SerializeField] private GridCamera _gridCamera;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private GameManager _gameManager;

    private GridModel _gridModel;
    private List<IDisposable> _disposables;
    private Timer _timer;
    private ScoreSystem _scoreSystem;

    private void Awake()
    {
        _disposables = new List<IDisposable>();
        UnitCreator unitCreator = new UnitCreator();

        _gridView.Init(_gridWidth, _gridHeight);
        _gridModel = new GridModel(_gridWidth, _gridHeight);
        _scoreSystem = new ScoreSystem();
        _timer = new Timer();
        PlayerModel playerModel = new PlayerModel(_playerStartPosition);

        SceneLoader sceneLoader = new SceneLoader();
        IUIFactory uiFactory = new ScreenFactory(playerModel, _scoreSystem, _timer, _gameManager, sceneLoader);

        PlayerCreator playerCreator = new PlayerCreator(_playerPrefab, playerModel, _gridModel, _gridView, _timer, _scoreSystem, _gameManager);

        _animalSpawner.Init(_timer, _gridModel, _gridView, _gameManager);
        _gridCamera.Init(_gridView);

        _uiManager.Init(uiFactory);
        _gameManager.Init(_uiManager, playerCreator);
        _gameManager.ChangeState(nameof(MainMenuState));

        playerModel.Init();
    }

    private void OnDestroy()
    {
        for (int i = _disposables.Count - 1; i >= 0; i--)
        { 
            _disposables[i].Dispose();
            _disposables.RemoveAt(i);
        }
    }
}
