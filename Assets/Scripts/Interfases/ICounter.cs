using UnityEngine.Events;

public interface ICounter
{
    public event UnityAction<int> OnValueChanhed;
    public int Value { get; }

    public void Step();
    public void Init();
}
