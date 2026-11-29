using System.Collections.Generic;

public class GameStateMachine
{
    public IGameState CurrentGameState { get; private set; }

    private Dictionary<string, IGameState> _gameStateCreators;

    public GameStateMachine(IUIManager uiManager, PlayerCreator playerCreator)
    {
        _gameStateCreators = new Dictionary<string, IGameState>() {
            { nameof(MainMenuState), new MainMenuState(uiManager) },
            { nameof(PlayingState), new PlayingState(uiManager, playerCreator) },
            { nameof(EndGameState), new EndGameState(uiManager)},
        };
    }

    public void TransitionTo(string gameState)
    {
        CurrentGameState?.Exit();
        CurrentGameState = _gameStateCreators[gameState];
        CurrentGameState.Enter();
    }
}
