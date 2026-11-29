using UnityEngine;
using UnityEngine.Events;

public abstract class MaskStorage : IMaskStorage
{ 
    public int MaskNumber { get; protected set; }

    public MaskStorage()
    {
        MaskNumber = 1;
    }

    public abstract void CollectMask(IMask mask);

    public abstract IMask GetMask();

    public int TakeMaskFromStorage()
    {
        int returnedValue = MaskNumber;
        MaskNumber = 0;
        return returnedValue;
    }

    public bool IsStorageEmpty()
    {
        return MaskNumber <= 0;
    }
}
