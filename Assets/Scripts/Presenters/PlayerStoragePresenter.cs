using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStoragePresenter: Presenter
{
    private PlayerModel _playerModel;
    private PlayerStorageView _playerStorageView;
    private Dictionary<Type, IMaskStorageCreator> _storageCreators;
    private Dictionary<Type, string> _storageNames;
    private Dictionary<Type, Type> _switchers;


    public PlayerStoragePresenter(PlayerModel playerModel, PlayerStorageView playerStorageView)
    { 
        _playerModel = playerModel;
        _playerStorageView = playerStorageView;

        _storageCreators = new Dictionary<Type, IMaskStorageCreator>()
        {
            { typeof(OwlToggle), new OwlStorageCreator()},
            { typeof(HedgehogToggle), new HedgehogStorageCreator()},
            { typeof(SnakeToggle), new SnakeStorageCreator()}
        };

        _storageNames = new Dictionary<Type, string>()
        {
            { typeof(OwlMaskStorage), "Owl"},
            { typeof(HedgehogMaskStorage), "Hedgehod"},
            { typeof(SnakeMaskStorage), "Snake"}
        };

        _switchers = new Dictionary<Type, Type>()
        {
            { typeof(OwlMaskStorage), typeof(OwlToggle)},
            { typeof(HedgehogMaskStorage), typeof(HedgehogToggle)},
            { typeof(SnakeMaskStorage), typeof(SnakeToggle)}
        };

        _playerModel.OnStorageTypeChanged += PlayerModel_OnStorageTypeChanged;
        _playerModel.OnStorageNumberChanged += PlayerModel_OnStorageChange;
        _playerStorageView.OnStorageTypeChanged += PlayerStorageView_OnStorageTypeChanged;

        _playerStorageView.Init(
            playerModel.MaskStorage.MaskNumber.ToString(), 
            _storageNames[playerModel.MaskStorage.GetType()],
            _switchers[playerModel.MaskStorage.GetType()]
            );
    }

    private void PlayerModel_OnStorageTypeChanged(IMaskStorage maskStorage)
    {
        Debug.Log("Done" + maskStorage.ToString());
        _playerStorageView.DisplayStorageName(_storageNames[maskStorage.GetType()]);
        _playerStorageView.ActivateToggle(_switchers[maskStorage.GetType()]);
    }

    private void PlayerStorageView_OnStorageTypeChanged(ToggleSwitcher toggleSwitcher)
    {
        _playerModel.ChangeStorage(_storageCreators[toggleSwitcher.GetType()].Create());
    }

    private void PlayerModel_OnStorageChange(int value)
    {
        _playerStorageView.DisplayValue(value);
    }

    public override void Dispose()
    {
        base.Dispose();
        _playerModel.OnStorageNumberChanged -= PlayerModel_OnStorageChange;
        _playerStorageView.OnStorageTypeChanged -= PlayerStorageView_OnStorageTypeChanged;
    }
}
