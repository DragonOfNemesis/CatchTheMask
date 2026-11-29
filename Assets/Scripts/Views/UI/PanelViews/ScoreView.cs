using TMPro;
using UnityEngine;

public class ScoreView : PanelView, ICounterView
{
    [SerializeField] private TMP_Text _text;

    public void DisplayValue(int value)
    {
        _text.text = "Score: " + value.ToString();
    }
}
