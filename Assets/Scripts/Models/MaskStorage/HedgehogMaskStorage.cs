using UnityEngine;

public class HedgehogMaskStorage : MaskStorage
{
    public override void CollectMask(IMask mask)
    {
        if (mask is HedgehogMask) MaskNumber++;
    }

    public override IMask GetMask()
    {
        return new HedgehogMask();
    }
}
