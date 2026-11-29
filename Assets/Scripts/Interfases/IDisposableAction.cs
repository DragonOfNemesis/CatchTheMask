using System;
using UnityEngine;
using UnityEngine.Events;

public interface IDisposableAction: IDisposable
{
    event UnityAction<IDisposableAction> OnDispose;
}
