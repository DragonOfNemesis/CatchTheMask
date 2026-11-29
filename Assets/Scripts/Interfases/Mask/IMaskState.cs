using System;
using System.Collections.Generic;
using UnityEngine;

public interface IMaskState
{
    public bool TryCatch(IMaskState animal);
}
