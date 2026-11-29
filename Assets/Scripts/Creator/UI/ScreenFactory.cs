using UnityEngine;

public class ScreenFactory : IUIFactory
{
    private PlayerModel _playerModel;
    private ScoreSystem _scoreSystem;
    private Timer _timer;
    private GameManager _gameManager;
    private SceneLoader _sceneLoader;

    public ScreenFactory(PlayerModel playerModel, ScoreSystem scoreSystem, Timer timer, GameManager gameManager, SceneLoader sceneLoader)
    { 
        _sceneLoader = sceneLoader;
        _playerModel = playerModel;
        _scoreSystem = scoreSystem; 
        _timer = timer;
        _gameManager = gameManager;
    }

    public UIContext CreateEndGamePanel(Transform container)
    {
        EndGameView endGameViewPrefab = Resources.Load<EndGameView>("UI\\Panels\\EndGame");
        EndGameView endGameVeiw = GameObject.Instantiate(endGameViewPrefab, container.transform);
        EndGamePresenter mainMenuPresenter = new EndGamePresenter(endGameVeiw, _scoreSystem, _timer, _sceneLoader);
        return new UIContext(endGameVeiw, mainMenuPresenter);
    }

    public UIContext CreateMainMenuPanel(Transform container)
    {
        MainMenuView mainMenuViewPrefab = Resources.Load<MainMenuView>("UI\\Panels\\MainMenu");
        MainMenuView mainMenuView = GameObject.Instantiate(mainMenuViewPrefab, container.transform);
        MainMenuPresenter mainMenuPresenter = new MainMenuPresenter(_gameManager, mainMenuView);
        return new UIContext(mainMenuView, mainMenuPresenter);
    }

    public UIContext CreateScorePanel(Transform container)
    {
        ScoreView scoreViewPrefab = Resources.Load<ScoreView>("UI\\Panels\\Score");
        ScoreView scoreView = GameObject.Instantiate(scoreViewPrefab, container.transform);
        ScorePresenter scorePresenter = new ScorePresenter(_scoreSystem, scoreView);
        return new UIContext(scoreView, scorePresenter);
    }

    public UIContext CreateStoragePanel(Transform container)
    {
        PlayerStorageView playerStorageViewPrefab = Resources.Load<PlayerStorageView>("UI\\Panels\\Storage");
        PlayerStorageView playerStorageView = GameObject.Instantiate(playerStorageViewPrefab, container);
        PlayerStoragePresenter playerStoragePresenter = new PlayerStoragePresenter(_playerModel, playerStorageView);
        return new UIContext(playerStorageView, playerStoragePresenter);

    }

    public UIContext CreateTimerPanel(Transform container)
    {
        TimerView timerViewPrefab = Resources.Load<TimerView>("UI\\Panels\\Timer");
        TimerView timerView = GameObject.Instantiate(timerViewPrefab, container.transform);
        TimerPresenter timerPresenter = new TimerPresenter(_timer, timerView);
        return new UIContext(timerView, timerPresenter);
    }
}
