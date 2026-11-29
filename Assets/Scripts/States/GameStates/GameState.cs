using UnityEngine;

public abstract class GameState : IGameState
{
    protected IUIManager _uiManager;

    public GameState(IUIManager uiManager)
    {
        _uiManager = uiManager;
    }

    public abstract void Enter();
    public abstract void Exit();
}
