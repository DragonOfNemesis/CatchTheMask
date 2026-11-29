using UnityEngine;

public class ScorePresenter:Presenter
{
    private ICounter _scoreSystem;
    private ICounterView _scoreView;

    public ScorePresenter(ICounter scoreSystem, ICounterView scoreView)
    { 
        _scoreSystem = scoreSystem;
        _scoreView = scoreView;
        _scoreSystem.OnValueChanhed += ScoreSystem_OnValueChanhed;
        _scoreView.DisplayValue(scoreSystem.Value);

        _scoreSystem.Init();
    }

    private void ScoreSystem_OnValueChanhed(int arg0)
    {
        _scoreView.DisplayValue(arg0);
    }

    public override void Dispose()
    {
        base.Dispose();
        _scoreSystem.OnValueChanhed -= ScoreSystem_OnValueChanhed;
    }
}
