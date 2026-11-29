using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class LayerController: MonoBehaviour
{
    public abstract void OpenScreen(string ID, Func<Transform, UIContext> creator);
    public abstract void HideScreen(string ID, Func<Transform, UIContext> creator);
    public abstract void ClosePanel(string ID);
    public abstract void CloseDialog(string ID);
}
