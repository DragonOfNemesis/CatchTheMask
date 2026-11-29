using UnityEngine;
using UnityEngine.UI;

public class SnakeToggle : ToggleSwitcher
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
