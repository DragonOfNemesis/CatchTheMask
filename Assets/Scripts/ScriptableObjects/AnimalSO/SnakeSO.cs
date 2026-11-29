using UnityEngine;

[CreateAssetMenu(fileName = "SnakeSO", menuName = "Scriptable Objects/SnakeSO")]
public class SnakeSO : AnimalSO
{
    public override IMask GetMaskState()
    {
        return new SnakeMask();
    }
}
