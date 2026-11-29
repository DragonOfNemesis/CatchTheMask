using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using System;
using TMPro;

[RequireComponent(typeof(PlayerAction))]
public class PlayerView : UnitView, IPlayerActionsView, IPlayerText
{
    public event UnityAction<Vector2Int> OnPlayerMove;
    public event UnityAction OnTakeMask;

    [SerializeField] private TMP_Text _maskChargeText;

    private PlayerAction _playerActions;

    public override void Init(float animationStartTime)
    { 
        _playerActions = GetComponent<PlayerAction>();
        _playerActions.OnPlayerMove += PlayerMovement_OnPlayerMove;
        _playerActions.OnPlayerTakeMaskFromStorage += PlayerActions_OnPlayerTakeMaskFromStorage;
    }

    private void PlayerActions_OnPlayerTakeMaskFromStorage()
    {
        OnTakeMask?.Invoke();
    }

    public void DoMoveAnimation(Vector3 coordinates, Action callback)
    {
        transform.DOMove(coordinates, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            callback();
        });
    }

    public void Show()
    {
        throw new System.NotImplementedException();
    }

    public void Hide()
    {
        throw new System.NotImplementedException();
    }

    private void PlayerMovement_OnPlayerMove(Vector2 direction)
    {
        OnPlayerMove?.Invoke(new Vector2Int((int)direction.x, (int)direction.y));
    }

    public void DisplayText(string text)
    {
        _maskChargeText.text = text;
    }
}
