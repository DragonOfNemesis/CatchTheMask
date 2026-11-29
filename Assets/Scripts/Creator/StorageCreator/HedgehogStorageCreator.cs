using UnityEngine;

public class HedgehogStorageCreator : IMaskStorageCreator
{
    public IMaskStorage Create()
    {
        return new HedgehogMaskStorage();
    }
}
