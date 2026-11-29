using UnityEngine;

public class EndGameState : GameState
{
    private SceneLoader _sceneLoader;
    public EndGameState(IUIManager uiManager):base(uiManager) 
    { 
    }

    public override void Enter()
    {
        _uiManager.OpenPanel(IDPanels.EndGame);
    }

    public override void Exit()
    {
        _uiManager.ClosePanel(IDPanels.EndGame);
    }
}
