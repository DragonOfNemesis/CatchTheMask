using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public IState CurrentState => _gameStateMachine.CurrentGameState;

    private GameStateMachine _gameStateMachine;

    public void Init(IUIManager uIManager, PlayerCreator playerCreator)
    { 
        _gameStateMachine = new GameStateMachine(uIManager, playerCreator);
    }

    public void ChangeState(string state)
    { 
        _gameStateMachine.TransitionTo(state);
    }
}
