using UnityEngine;
using UnityEngine.Events;

public interface IPlayerMask: IMaskChanger
{
    event UnityAction<int> OnChargesChanged; 

    IMask Mask { get; }
    int MaskCharges { get; }

    void ReduceCharge();
    void SetCharge(int value);
    bool IsChargeEmpty();
}
