using UnityEngine;
using System;
using UnityEngine.Events;

public class Presenter : IDisposableAction
{
    public event UnityAction<IDisposableAction> OnDispose;

    protected void TriggerOnDispose(IDisposableAction disposable)
    {
        OnDispose?.Invoke(disposable);
    }

    public virtual void Dispose()
    {
        Debug.Log("Disposed presenter");
    }
}
