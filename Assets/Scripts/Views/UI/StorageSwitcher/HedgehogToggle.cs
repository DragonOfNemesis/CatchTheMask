using UnityEngine;
using UnityEngine.UI;

public class HedgehogToggle : ToggleSwitcher
{
    private void Awake()
    {
        Button button = GetComponent<Button>();

        Activate(false);

        button.onClick.AddListener(() =>
        {
            TriggerOnButtonPressed(this);
        });
    }
}
