using UnityEngine;

public class IdleAnimalState : IUnitActionState
{
    private UnitModel _unitModel;

    public IdleAnimalState(UnitModel unitModel)
    {
        _unitModel = unitModel;
    }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public void Die()
    {
        _unitModel.SetState(new DyingAnimalState());
        _unitModel.TriggerOnUnitDied();
    }
}