using UnityEngine;

public class SnakeStorageCreator : IMaskStorageCreator
{
    public IMaskStorage Create()
    {
        return new SnakeMaskStorage();
    }
}
