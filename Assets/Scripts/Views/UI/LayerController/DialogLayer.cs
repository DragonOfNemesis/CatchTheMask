using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogLayer : LayerController
{
    private Dictionary<string, Presenter> _screenViews;

    public override void CloseDialog(string ID)
    {
        throw new NotImplementedException();
    }

    public override void ClosePanel(string ID)
    {
        throw new NotImplementedException();
    }

    public override void HideScreen(string ID, Func<Transform, UIContext> creator)
    {
        throw new NotImplementedException();
    }

    public override void OpenScreen(string ID, Func<Transform, UIContext> creator)
    {
        throw new NotImplementedException();
    }
}
