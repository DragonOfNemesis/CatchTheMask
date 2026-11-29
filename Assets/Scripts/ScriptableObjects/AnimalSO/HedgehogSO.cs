using UnityEngine;

[CreateAssetMenu(fileName = "HedgehogSO", menuName = "Scriptable Objects/HedgehogSO")]
public class HedgehogSO : AnimalSO
{
    public override IMask GetMaskState()
    {
        return new HedgehogMask();
    }
}
