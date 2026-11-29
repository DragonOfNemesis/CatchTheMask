using UnityEngine;

public class UnitCreator
{
    public T CreateUnit<T>(T prefab, Vector3 position, Transform container) where T : UnitView
    { 
        T unitView = Object.Instantiate(prefab, position, Quaternion.identity, container);
        return unitView;
    }
}
