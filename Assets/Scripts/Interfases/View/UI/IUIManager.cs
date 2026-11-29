using UnityEngine;

public interface IUIManager
{
    void OpenDialog(string ID);
    void OpenPanel(string ID);
    void CloseDialog(string ID);
    void ClosePanel(string ID);
}
