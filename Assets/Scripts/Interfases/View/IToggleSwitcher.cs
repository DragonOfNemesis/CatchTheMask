using UnityEngine;
using UnityEngine.Events;

public interface IToggleSwitcher
{
    bool IsActive { get; }

    void Activate(bool isActive);
}
