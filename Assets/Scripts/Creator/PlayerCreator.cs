using UnityEngine;

public class PlayerCreator
{
    private PlayerView _playerPrefab;
    private PlayerModel _playerModel;
    private GridModel _gridModel;
    private GridView _gridView;
    private Timer _timer;
    private ScoreSystem _scoreSystem;
    private GameManager _gameManager;

    public PlayerCreator(PlayerView playerPrefab, PlayerModel playerModel, GridModel gridModel, GridView gridView, Timer timer, ScoreSystem scoreSystem, GameManager gameManager)
    { 
        _playerPrefab = playerPrefab;
        _playerModel = playerModel;
        _gridModel = gridModel;
        _gridView = gridView;
        _timer = timer;
        _scoreSystem = scoreSystem;
        _gameManager = gameManager;
    }

    public PlayerPresenter CreatePlayer()
    {
        UnitCreator unitCreator = new UnitCreator();
        PlayerView playerView = unitCreator.CreateUnit(_playerPrefab, _gridView.GetPositionByCell(_playerModel.Coordinates.x, _playerModel.Coordinates.y), _gridView.transform);
        playerView.Init(0);
        PlayerPresenter playerPresenter = new PlayerPresenter(_playerModel, _gridModel, _gridView, playerView, playerView, _timer, _scoreSystem, _gameManager);

        return playerPresenter;
    }
}
