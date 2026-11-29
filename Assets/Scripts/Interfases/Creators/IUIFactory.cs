using UnityEngine;

public interface IUIFactory
{
    abstract UIContext CreateTimerPanel(Transform container);
    abstract UIContext CreateScorePanel(Transform container);
    abstract UIContext CreateStoragePanel(Transform container);
    abstract UIContext CreateMainMenuPanel(Transform container);
    UIContext CreateEndGamePanel(Transform container);
}
