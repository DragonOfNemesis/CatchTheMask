using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public abstract class ToggleSwitcher : MonoBehaviour, IToggleSwitcher
{
    public event UnityAction<ToggleSwitcher> OnButtonPressed;

    [SerializeField] protected Image _toggleIndicator;
    [SerializeField] protected Sprite _activeImage;
    [SerializeField] protected Sprite _inactiveImage;
    [SerializeField] protected Color _activeColor;
    [SerializeField] protected Color _inactiveColor;

    public bool IsActive { get; private set; }

    public void Activate(bool isActive)
    {
        IsActive = isActive;

        if (IsActive) _toggleIndicator.sprite = _activeImage;
        else _toggleIndicator.sprite = _inactiveImage;
    }

    public void TriggerOnButtonPressed(ToggleSwitcher toggleSwitcher)
    {
        OnButtonPressed?.Invoke(toggleSwitcher);
    }
}
