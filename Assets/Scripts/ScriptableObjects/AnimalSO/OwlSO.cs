using UnityEngine;

[CreateAssetMenu(fileName = "OwlSO", menuName = "Scriptable Objects/OwlSO")]
public class OwlSO : AnimalSO
{
    public override IMask GetMaskState()
    {
        return new OwlMask();
    }
}
