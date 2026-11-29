using System;
using System.Collections.Generic;
using UnityEngine;

public class SnakeMask : IMask
{
    private HashSet<Type> _catchableAnimal;

    public SnakeMask() 
    {
        _catchableAnimal = new HashSet<Type>() { typeof(OwlMask) };
    }

    public IMask Clone()
    {
        return new SnakeMask();
    }

    public bool TryCatch(IMaskState animal)
    {
        return _catchableAnimal.Contains(animal.GetType());
    }
}
