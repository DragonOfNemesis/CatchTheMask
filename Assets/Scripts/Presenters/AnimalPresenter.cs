using UnityEngine;

public class AnimalPresenter : UnitPresenter
{
    private IAnimalView _animalView;
    private IAnimalAnimation _animalAnimation;

    public  AnimalPresenter(UnitModel unitModel, GridModel gridModel, GridView gridView, IAnimalView animalView, IAnimalAnimation animalAnimation) : base(unitModel, gridModel, gridView)
    {
        _animalView = animalView;
        _animalAnimation = animalAnimation;
        _unitModel.OnUnitDie += UnitModel_OnUnitDie;
        _animalView.OnViewReplaced += AnimalView_OnViewReplaced;
    }

    private void AnimalView_OnViewReplaced(Vector2Int gridPosition)
    {
        _unitModel.SetCoordinate(gridPosition);
        _gridModel.TrySetUnit(_unitModel, gridPosition.x, gridPosition.y);
    }

    private void UnitModel_OnUnitDie()
    {
        _animalAnimation.StartDyingAnimation(() => {
            _animalView.Hide();
            TriggerOnDispose(this);
        });
    }

    public override void Dispose()
    {
        base.Dispose();
        _unitModel.OnUnitDie -= UnitModel_OnUnitDie;
        _animalView.OnViewReplaced -= AnimalView_OnViewReplaced;
    }
}
