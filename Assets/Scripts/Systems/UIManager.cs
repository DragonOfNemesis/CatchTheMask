using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour, IUIManager
{
    [SerializeField] private LayerController _panelLayer;
    [SerializeField] private LayerController _dialogLayer;

    private Dictionary<string, Func<Transform, UIContext>> _uiCreators;

    /*
     * Проблема некоторых окон в том, что первоначальная инициализация не отражает действительности.
     * Изначально некоторые(ВСЕ) окна могут быть либо выключены либо не созданы, а когда они появляются - они пустые и ждут 
     * сигнала чтобы изменить визуал. 
     */
    public void Init(IUIFactory uiFactory)
    { 
        _uiCreators = new Dictionary<string, Func<Transform, UIContext>>() {
            { IDPanels.Storage, uiFactory.CreateStoragePanel},
            { IDPanels.Timer, uiFactory.CreateTimerPanel},
            { IDPanels.Score, uiFactory.CreateScorePanel},
            { IDPanels.MainMenu, uiFactory.CreateMainMenuPanel},
            { IDPanels.EndGame, uiFactory.CreateEndGamePanel}
        };
    }

    public void OpenDialog(string ID)
    {

    }

    public void OpenPanel(string ID)
    {
        _panelLayer.OpenScreen(ID, _uiCreators[ID]);
    }

    public void ClosePanel(string ID)
    {
        _panelLayer.ClosePanel(ID);
    }

    public void CloseDialog(string ID)
    { 
        
    }
}
