using UnityEngine;

public class OwlMaskStorage : MaskStorage
{
    public override void CollectMask(IMask mask)
    {
        if (mask is OwlMask)
        {
            MaskNumber++;
        }
        Debug.Log(MaskNumber);
    }

    public override IMask GetMask()
    {
        return new OwlMask();
    }
}
