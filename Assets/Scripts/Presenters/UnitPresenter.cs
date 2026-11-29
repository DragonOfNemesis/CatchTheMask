using UnityEditor;
using UnityEngine;

/*
 * ЗАМЕЧАНИЕ 1
 * классы:  IUnitActionState, IMovableState, UnitPresenter
 * Решения для состояний:
 * - Объеденить в один интерфейс IUnitActionState и реализовывать юнитов через него. Из-за этого классы будут розрастаться,
 *   но вроде это не считаеться ошибкой.
 *   
 * - Разделить класс UnitModel на статичных(Static) и подвижных(Movable). В каждом использовать свой тип состояний. Также, возможно придется написать 2 перзентера, которые
 *   будут обрабатывать свой класс.
*/

public abstract class UnitPresenter: Presenter
{
    protected UnitModel _unitModel;
    protected GridModel _gridModel;
    protected GridView _gridView;

    public UnitPresenter(UnitModel unitModel, GridModel gridModel, GridView gridView) // ЗАМЕЧАНИЕ 1
    {
        _unitModel = unitModel;
        _gridModel = gridModel;
        _gridView = gridView;
    }

}
