using UnityEngine;
using UnityEngine.Events;

public class PlayerMaskSystem : IPlayerMask
{
    public IMask Mask => _mask;
    public int MaskCharges => _charges;

    private IMask _mask;
    private int _charges;

    public event UnityAction<IMask> OnMaskChanged;
    public event UnityAction<int> OnChargesChanged;

    public PlayerMaskSystem(IMask startMask, int startCharges)
    {
        _mask = startMask;
        _charges = startCharges;
    }

    public void ChangeMask(IMask newMask)
    {
        _mask = newMask;
        OnMaskChanged?.Invoke(_mask);
    }

    public bool IsChargeEmpty()
    {
        return _charges <= 0;
    }

    public void ReduceCharge()
    {
        SetCharge(_charges - 1);
    }

    public void SetCharge(int value)
    {
        if (value >= 0)
        {
            _charges = value;
            OnChargesChanged?.Invoke(_charges);
        }
    }
}
