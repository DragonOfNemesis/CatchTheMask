using UnityEngine;

public abstract class AnimalSO : ScriptableObject
{
    public AnimalView Prefab;

    public abstract IMask GetMaskState();
}
