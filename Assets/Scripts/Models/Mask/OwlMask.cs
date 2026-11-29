using System;
using System.Collections.Generic;
using UnityEngine;

public class OwlMask : IMask
{
    private HashSet<Type> _catchableAnimal;

    public OwlMask() 
    {
        _catchableAnimal = new HashSet<Type>() { typeof(HedgehogMask) };
    }

    public IMask Clone()
    {
        return new OwlMask();
    }

    public bool TryCatch(IMaskState animal)
    {
        return _catchableAnimal.Contains(animal.GetType());
    }
}
