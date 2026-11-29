using UnityEngine;

public class MainMenuState : GameState
{
    public MainMenuState(IUIManager uiManager) : base(uiManager) { }

    public override void Enter()
    {
        _uiManager.OpenPanel(IDPanels.MainMenu);
    }

    public override void Exit()
    {
        _uiManager.ClosePanel(IDPanels.MainMenu);
    }
}
