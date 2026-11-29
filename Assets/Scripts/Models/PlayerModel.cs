using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerModel : UnitModel, IDisposable
{
    public event UnityAction<IMaskState> OnMaskChanged;
    public event UnityAction<int> OnMaskChargeChanged;
    public event UnityAction<int> OnStorageNumberChanged;
    public event UnityAction<IMaskStorage> OnStorageTypeChanged;
    public IMaskStorage MaskStorage => _maskStorage;

    private IPlayerMask _playerMask;
    private IMaskStorage _maskStorage;

    public PlayerModel(Vector2Int coordinate)
    {
        SetState(new IdlePlayerState(this));
        _playerMask = new PlayerMaskSystem(new SnakeMask(), 1);
        _playerMask.OnMaskChanged += PlayerMask_OnMaskChanged;
        _playerMask.OnChargesChanged += PlayerMask_OnChargesChanged;
        _maskStorage = new OwlMaskStorage();
        SetCoordinate(coordinate);
    }

    public void Init()
    {
        OnMaskChanged?.Invoke(_playerMask.Mask);
        OnMaskChargeChanged?.Invoke(_playerMask.MaskCharges);
        OnStorageNumberChanged?.Invoke(_maskStorage.MaskNumber);
        OnStorageTypeChanged?.Invoke(_maskStorage);
    }

    private void PlayerMask_OnChargesChanged(int value)
    {
        OnMaskChargeChanged?.Invoke(value);
    }

    private void PlayerMask_OnMaskChanged(IMask mask)
    {
        OnMaskChanged?.Invoke(mask);
    }

    public void StartMove()
    {
        if (_state is IMovableState movableState) movableState.StartMove();
    }

    public void CompleteMove(Vector2Int newCoordinate)
    {
        if (_state is IMovableState movableState) movableState.CompleteMove(newCoordinate);
    }

    public bool IsCanMove()
    { 
        if(_state is IMovableState movableState) return movableState.IsCanStartMoving();
        return false;
    }

    public bool TryCatch(IMask animal)
    {
        bool isCought = _playerMask.Mask.TryCatch(animal);

        if (isCought)
        {
            _maskStorage.CollectMask(animal);
            _playerMask.ReduceCharge();

            if (_playerMask.IsChargeEmpty())
            {
                _playerMask.ChangeMask(animal);
                _playerMask.SetCharge(1);
            }

            OnStorageNumberChanged?.Invoke(_maskStorage.MaskNumber);
        }

        return isCought;
    }

    public void TakeMaskFromStorage()
    {
        if (_maskStorage.IsStorageEmpty()) return;

        _playerMask.ChangeMask(_maskStorage.GetMask());
        _playerMask.SetCharge(_maskStorage.TakeMaskFromStorage());


        OnStorageNumberChanged?.Invoke(_maskStorage.MaskNumber);
    }

    public void ChangeStorage(IMaskStorage maskStorage)
    { 
        _maskStorage = maskStorage;
        OnStorageNumberChanged?.Invoke(_maskStorage.MaskNumber);
        OnStorageTypeChanged?.Invoke(_maskStorage);
    }

    public void Dispose()
    {
        _playerMask.OnMaskChanged -= PlayerMask_OnMaskChanged;
        _playerMask.OnChargesChanged -= PlayerMask_OnChargesChanged;
    }
}
