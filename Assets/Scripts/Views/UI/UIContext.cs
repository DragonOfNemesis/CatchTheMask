using System;
using UnityEngine;

public struct UIContext
{
    public UIView View;
    public IDisposable Presenter;

    public UIContext(UIView view, IDisposable presenter)
    {
        View = view;
        Presenter = presenter;
    }
}
