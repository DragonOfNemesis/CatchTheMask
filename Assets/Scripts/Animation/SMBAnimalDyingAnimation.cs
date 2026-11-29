using UnityEngine;
using UnityEngine.Events;

public class SMBAnimalDyingAnimation: StateMachineBehaviour
{
    public event UnityAction OnAnimationExit;

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Конец анимации");
        OnAnimationExit?.Invoke();
    }
}
