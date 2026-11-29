using System;
using System.Collections.Generic;
using UnityEngine;

public class PanelLayer : LayerController
{
    [SerializeField] private Transform _container;
    private Dictionary<string, UIContext> _screenViews;

    public PanelLayer()
    { 
        _screenViews = new Dictionary<string, UIContext>();
    }

    public override void CloseDialog(string ID)
    {
        throw new NotImplementedException();
    }

    public override void ClosePanel(string ID)
    {
        if (_screenViews.ContainsKey(ID))
        {
            _screenViews[ID].Presenter.Dispose();
            Destroy(_screenViews[ID].View.gameObject);
            _screenViews.Remove(ID);
        }
    }

    public override void HideScreen(string ID, Func<Transform, UIContext> creator)
    {
        throw new NotImplementedException();
    }

    public override void OpenScreen(string ID, Func<Transform, UIContext> creator)
    {
        if(_screenViews.ContainsKey(ID) == false)
            _screenViews.Add(ID, creator(_container));
    }

    private void OnDestroy()
    {
        foreach (UIContext item in _screenViews.Values)
        {
            item.Presenter.Dispose();
        }
    }
}
