using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimalView : UnitView, IAnimalView, IAnimalAnimation
{
    [SerializeField] private Animator _animator;

    private SMBAnimalDyingAnimation _animalDyingAnimation;
    private readonly int DEATH = Animator.StringToHash("IsDead");
    private Action _callback; // ПРИ УСЛОВИИ ЧТО У МЕНЯ МОЖЕТ ПРОИГРЫВАТЬСЯ ТОЛЬКО ОДНА АНИМАЦИЯ ЗА РАЗ

    public event UnityAction<Vector2Int> OnViewReplaced;

    private void Awake()
    {
        _animalDyingAnimation = _animator.GetBehaviour<SMBAnimalDyingAnimation>();
        _animalDyingAnimation.OnAnimationExit += AnimalDyingAnimation_OnAnimationExit;
    }

    private void AnimalDyingAnimation_OnAnimationExit() // Добавить анимацию где змея лежит на одном месте  и зациклить ее
    {
        Debug.Log(_callback);
        _callback.Invoke();
        _callback = null;
    }

    public override void Init(float animationStartTime)
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        _animator.Play(stateInfo.shortNameHash, 0, animationStartTime);
    }

    public void Hide()
    {
        gameObject.SetActive(false);  
    }

    public void DestroyView()
    {

    }

    public void StartDyingAnimation(Action callbackOnCompleted)
    {
        _callback = callbackOnCompleted;
        _animator.SetTrigger(DEATH);
    }

    public void Replace(Vector2Int gridPosition)
    {
        transform.position = new Vector3(gridPosition.x, 0, gridPosition.y);
        OnViewReplaced?.Invoke(gridPosition);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
