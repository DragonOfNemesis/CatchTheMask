using UnityEngine;
using UnityEngine.Events;

public class ScoreSystem: ICounter
{
    public event UnityAction<int> OnValueChanhed;

    public int Value { get; private set; }

    public void Step()
    {
        Value++;
        OnValueChanhed?.Invoke(Value);
    }

    public void Init()
    {
        OnValueChanhed?.Invoke(Value);
    }
}
