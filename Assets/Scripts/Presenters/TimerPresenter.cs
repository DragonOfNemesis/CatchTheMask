
using UnityEngine;

public class TimerPresenter:Presenter
{
    private ICounter _timer;
    private ICounterView _timerView;

    public TimerPresenter(ICounter timer, ICounterView timerView)
    { 
        _timer = timer;
        _timerView = timerView;
        _timer.OnValueChanhed += Timer_OnValueChanhed;
        _timerView.DisplayValue(timer.Value);

        _timer.Init();
    }

    private void Timer_OnValueChanhed(int arg0)
    {
        _timerView.DisplayValue(arg0);
    }

    public override void Dispose()
    {
        base.Dispose();
        _timer.OnValueChanhed -= Timer_OnValueChanhed;
    }
}
