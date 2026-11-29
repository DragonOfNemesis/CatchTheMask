using UnityEngine;
using UnityEngine.Events;

public interface IMaskStorage
{
    int MaskNumber { get; }
    void CollectMask(IMask mask);
    IMask GetMask();
    int TakeMaskFromStorage();
    bool IsStorageEmpty();
}
