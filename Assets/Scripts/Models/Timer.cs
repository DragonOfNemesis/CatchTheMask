using UnityEngine;
using UnityEngine.Events;

public class Timer : ICounter
{
    public event UnityAction<int> OnValueChanhed;
    public int Value { get; private set; }

    public void Step()
    {
        Value = (Value + 1) % 1000000;
        OnValueChanhed?.Invoke(Value);
    }

    public void Init()
    {
        OnValueChanhed?.Invoke(Value);
    }
}
