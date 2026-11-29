using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EndGameView : PanelView
{
    public event UnityAction OnResetButtonClicked;

    [SerializeField] private Button _resetButton;
    [SerializeField] private TMP_Text _score;
    [SerializeField] private TMP_Text _effectivity;

    private void Awake()
    {
        _resetButton.onClick.AddListener(() => { 
            OnResetButtonClicked?.Invoke();
        });
    }

    public void DisplayResult(int score, int effectivity)
    { 
        _score.text = "Score: " + score.ToString();
        _effectivity.text = "Effectivity " + effectivity.ToString();
    }
        
}
