using UnityEngine;

public class AnimalModel : UnitModel
{
    public IMask Mask { get; private set; }

    public AnimalModel(IMask mask)
    {
        _state = new IdleAnimalState(this);
        Mask = mask;
    }
}
