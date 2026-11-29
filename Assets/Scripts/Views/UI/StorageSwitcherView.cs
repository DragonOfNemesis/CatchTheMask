using System;
using UnityEngine;
using UnityEngine.Events;

public class StorageSwitcherView: MonoBehaviour
{
    public event UnityAction<ToggleSwitcher> OnStorageTypeChanged;

    [SerializeField] private ToggleSwitcher[] _toggleSwitchers;

    private void OnEnable()
    {
        for (int i = 0; i < _toggleSwitchers.Length; i++)
        {
            _toggleSwitchers[i].OnButtonPressed += ToggleSwitcher_OnButtonPressed;
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < _toggleSwitchers.Length; i++)
        {
            _toggleSwitchers[i].OnButtonPressed -= ToggleSwitcher_OnButtonPressed;
        }
    }

    public void ActivateToggle(Type toggleType)
    {
        for (int i = 0; i < _toggleSwitchers.Length; i++)
        {
            _toggleSwitchers[i].Activate(false);
        }

        for (int i = 0; i < _toggleSwitchers.Length; i++)
        {
            if (_toggleSwitchers[i].GetType() == toggleType)
                _toggleSwitchers[i].Activate(true);
        }
    }

    private void ToggleSwitcher_OnButtonPressed(ToggleSwitcher toggle)
    {
        OnStorageTypeChanged?.Invoke(toggle);
    }
}
