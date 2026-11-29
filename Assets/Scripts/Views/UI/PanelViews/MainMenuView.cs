using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainMenuView : PanelView
{
    public event UnityAction OnButtonStartClicked;

    [SerializeField] private Button _startButton;

    private void Awake()
    {
        _startButton.onClick.AddListener(()=> {
            OnButtonStartClicked.Invoke();
            });
    }
}
