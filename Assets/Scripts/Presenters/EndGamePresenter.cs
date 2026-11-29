public class EndGamePresenter:Presenter
{
    private EndGameView _view;
    private ScoreSystem _scoreSystem;
    private Timer _timer;
    private SceneLoader _sceneLoader;

    public EndGamePresenter(EndGameView endGameView, ScoreSystem scoreSystem, Timer timer, SceneLoader sceneLoader)
    { 
        _sceneLoader = sceneLoader;
        _scoreSystem = scoreSystem;
        _timer = timer;
        _view = endGameView;
        _view.OnResetButtonClicked += EndGameView_OnResetButtonClicked;

        DisplayView();
    }

    private void EndGameView_OnResetButtonClicked()
    {
        _sceneLoader.RestartScene();
    }

    private void DisplayView()
    {
        int effectivity = (int)(((float)_scoreSystem.Value / _timer.Value) * 100);
        _view.DisplayResult(_scoreSystem.Value, effectivity);
    }

    public override void Dispose()
    {
        base.Dispose();
        _view.OnResetButtonClicked -= EndGameView_OnResetButtonClicked;
    }
}
