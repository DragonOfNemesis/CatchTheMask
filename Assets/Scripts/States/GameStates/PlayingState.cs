using System;
using System.Collections.Generic;

public class PlayingState : GameState
{
    private List<IDisposable> _disposables;
    private PlayerCreator _playerCreator;

    public PlayingState(IUIManager uiManager, PlayerCreator playerCreator) : base(uiManager) 
    {
        _disposables = new List<IDisposable>();
        _playerCreator = playerCreator;
    }

    public override void Enter()
    {
        PlayerPresenter playerPresenter = _playerCreator.CreatePlayer();
        _disposables.Add(playerPresenter);
        _uiManager.OpenPanel(IDPanels.Score);
        _uiManager.OpenPanel(IDPanels.Timer);
        _uiManager.OpenPanel(IDPanels.Storage);
    }

    public override void Exit()
    {
        foreach(IDisposable item in _disposables)
            item.Dispose();

        _disposables = new List<IDisposable>();

        _uiManager.ClosePanel(IDPanels.Score);
        _uiManager.ClosePanel(IDPanels.Timer);
        _uiManager.ClosePanel(IDPanels.Storage);
    }
}
