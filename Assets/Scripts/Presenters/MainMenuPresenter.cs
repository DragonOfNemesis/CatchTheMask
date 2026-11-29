using UnityEngine;

public class MainMenuPresenter: Presenter
{
    private GameManager _gameManager;
    private MainMenuView _mainMenuView;

    public MainMenuPresenter(GameManager gameManager, MainMenuView mainMenuView)
    { 
        _gameManager = gameManager;
        _mainMenuView = mainMenuView;

        _mainMenuView.OnButtonStartClicked += MainMenuView_OnButtonStartClicked;
    }

    private void MainMenuView_OnButtonStartClicked()
    {
        _gameManager.ChangeState(nameof(PlayingState));
    }

    public override void Dispose()
    {
        base.Dispose();
        _mainMenuView.OnButtonStartClicked -= MainMenuView_OnButtonStartClicked;
    }
}
