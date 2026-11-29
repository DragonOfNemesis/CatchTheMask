using UnityEngine;
using UnityEngine.Events;

public interface IMaskChanger
{
    public event UnityAction<IMask> OnMaskChanged;
    public void ChangeMask(IMask newMask);
}
