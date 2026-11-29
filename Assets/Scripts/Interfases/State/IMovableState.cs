using UnityEngine;

/*
 * ЗАМЕЧАНИЕ 1
 * классы:  IUnitActionState, IMovableState, UnitPresenter
 * Решения для состояний:
 * - Объеденить в один интерфейс IUnitActionState и реализовывать юнитов через него. Из-за этого классы будут розрастаться,
 *   но вроде это не считаеться ошибкой.
 *   
 * - Разделить класс Unit на статичных и подвижных. В каждом использовать свой тип состояний. Также, возможно придется написать 2 перзентера, которые
 *   будут обрабатывать свой класс.
*/


public interface IMovableState: IUnitActionState
{
    public bool IsCanStartMoving();
    public void StartMove();
    public void CompleteMove(Vector2Int newCoordinates);
}
