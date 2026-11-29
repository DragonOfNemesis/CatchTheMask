using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerStorageView : PanelView, ICounterView
{
    public event UnityAction<ToggleSwitcher> OnStorageTypeChanged;

    [SerializeField] private TMP_Text _maskNumber;
    [SerializeField] private TMP_Text _storageName;
    [SerializeField] private StorageSwitcherView _storageSwitcher;

    public void Init(string maskNumber, string storageName, Type toggleType)
    {
        _maskNumber.text = maskNumber;
        _storageName.text = storageName;
        ActivateToggle(toggleType);
    }

    private void OnEnable()
    {
        _storageSwitcher.OnStorageTypeChanged += StorageSwitcher_OnStorageTypeChanged;
    }

    private void OnDisable()
    {
        _storageSwitcher.OnStorageTypeChanged -= StorageSwitcher_OnStorageTypeChanged;
    }

    private void StorageSwitcher_OnStorageTypeChanged(ToggleSwitcher toggleSwitcher)
    {
        OnStorageTypeChanged?.Invoke(toggleSwitcher);
    }

    public void DisplayValue(int value)
    {
        _maskNumber.text = value.ToString();
    }

    public void DisplayStorageName(string name)
    {
        _storageName.text = name;
    }

    public void ActivateToggle(Type toggleType)
    { 
        _storageSwitcher.ActivateToggle(toggleType);
    }
}
