using UnityEngine;

public class PlayerPresenter : UnitPresenter
{
    private PlayerModel _playerModel;
    private GameManager _gameManager;
    private IPlayerActionsView _playerMovementView;
    private IPlayerText _playerText;
    private ICounter _timer;
    private ICounter _scoreSystem;

    public PlayerPresenter(PlayerModel playerModel, GridModel gridModel, GridView gridView, IPlayerActionsView playerActionView, IPlayerText playerText,
        ICounter timer, ICounter scoreSystem, GameManager gameManager) : base(playerModel, gridModel, gridView)
    {
        _playerModel = playerModel;
        _playerMovementView = playerActionView;
        _playerText = playerText;
        _timer = timer;
        _scoreSystem = scoreSystem;
        _gameManager = gameManager;

        _gridModel.TrySetUnit(playerModel, playerModel.Coordinates.x, playerModel.Coordinates.y);

        _playerMovementView.OnPlayerMove += PlayerView_OnPlayerMove;
        _playerMovementView.OnTakeMask += PlayerMovementView_OnTakeMask;
        _playerModel.OnMaskChargeChanged += PlayerModel_OnMaskChargeChanged;
    }

    private void PlayerModel_OnMaskChargeChanged(int value)
    {
        _playerText.DisplayText(value.ToString());
    }

    private void PlayerMovementView_OnTakeMask()
    {
        _playerModel.TakeMaskFromStorage();
    }

    private void PlayerView_OnPlayerMove(Vector2Int direction)
    {
        PlayerMove(direction);
    }

    public void PlayerMove(Vector2Int direction)
    {
        Vector2Int playerNewCoordinates = _unitModel.Coordinates + direction;

        if (_playerModel.IsCanMove())
        {
            bool IsCanMove = _gridModel.IsCellFree(playerNewCoordinates.x, playerNewCoordinates.y);
            bool IsCatBeat = false;

            if (IsCanMove == false)
            {
                IObjectOnGrid unit = _gridModel.GetUnit(playerNewCoordinates.x, playerNewCoordinates.y);
                if (unit is AnimalModel animal)
                {
                    IsCatBeat = _playerModel.TryCatch(animal.Mask);

                    if (IsCatBeat)
                    {
                        _gridModel.RemoveUnit(playerNewCoordinates.x, playerNewCoordinates.y);
                        animal.Die();//

                        _scoreSystem.Step();
                    }
                    else
                    {
                        _gameManager.ChangeState(nameof(EndGameState));
                        return;
                    }
                }
            }

            if (IsCanMove || IsCatBeat)
            {
                _gridModel.MoveUnit(_unitModel.Coordinates, playerNewCoordinates);
                Vector3 position = _gridView.GetPositionByCell(playerNewCoordinates.x, playerNewCoordinates.y);
                _playerMovementView.DoMoveAnimation(position, () =>
                {
                    _playerModel.CompleteMove(playerNewCoordinates);
                    _playerModel.SetState(new IdlePlayerState(_playerModel));
                });
                _playerModel.StartMove();
                _timer.Step();
            }
        }
    }

    public override void Dispose()
    {
        base.Dispose();
        _playerMovementView.OnPlayerMove -= PlayerView_OnPlayerMove;
        _playerMovementView.OnTakeMask -= PlayerMovementView_OnTakeMask;
        _playerModel.OnMaskChargeChanged -= PlayerModel_OnMaskChargeChanged;
    }
}
