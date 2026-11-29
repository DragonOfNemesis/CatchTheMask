using System;
using UnityEngine;
using UnityEngine.Events;

public interface IAnimalAnimation
{
    void StartDyingAnimation(Action callbackOnCompleted);
}
