using System;
using System.Collections.Generic;
using UnityEngine;

public class HedgehogMask : IMask
{
    private HashSet<Type> _catchableAnimal;

    public HedgehogMask()
    {
        _catchableAnimal = new HashSet<Type>() { typeof(SnakeMask) };
    }

    public IMask Clone()
    {
        return new HedgehogMask();
    }

    public bool TryCatch(IMaskState animal)
    {
        return _catchableAnimal.Contains(animal.GetType());
    }
}
