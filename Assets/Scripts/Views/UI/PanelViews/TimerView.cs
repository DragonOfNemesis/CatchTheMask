using TMPro;
using UnityEngine;

public class TimerView : PanelView, ICounterView
{
    [SerializeField] private TMP_Text _text;

    public void DisplayValue(int value)
    {
        _text.text = "Time: " +  value.ToString();
    }
}
