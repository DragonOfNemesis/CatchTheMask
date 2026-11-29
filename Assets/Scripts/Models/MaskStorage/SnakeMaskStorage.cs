using UnityEngine;

public class SnakeMaskStorage : MaskStorage
{
    public override void CollectMask(IMask mask)
    {
        if (mask is SnakeMask) MaskNumber++;
    }

    public override IMask GetMask()
    {
        return new SnakeMask();
    }
}
