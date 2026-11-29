using UnityEngine;

public class OwlStorageCreator : IMaskStorageCreator
{
    public IMaskStorage Create()
    {
        return new OwlMaskStorage();
    }
}
