using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gazeus.DesafioMatch3.Core;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Systems;
using Gazeus.DesafioMatch3.Views;
using UnityEngine;
using System;

namespace Gazeus.DesafioMatch3.Controllers
{
    public class GameController : MonoBehaviour
    {
        private const string GameplayScreenId = "Gameplay";
        private const string MenuScreenId = "Menu";

        [SerializeField] private BoardView _boardView;
        [SerializeField] private int _boardHeight = 10;
        [SerializeField] private int _boardWidth = 10;
        [Space]
        [SerializeField] private int _scorePerMatch = 10;

        private GameService _gameService;
        private bool _isAnimating;
        private bool _isSessionTransitioning;
        private int _selectedX = -1;
        private int _selectedY = -1;

        private Score _score;
        public Score Score => _score;
        public int ScorePerMatch => _scorePerMatch;
        public BoardView BoardView => _boardView;

        public event Action<BoardSequence> OnMatch;

        public Action OnGameStartRequested;
        public Action OnGameFinishRequested;
        public Action OnGameRestartRequested;

        public Action OnGameStarted;
        public Action OnGameFinished;
        public Action OnGameRestarted;

        #region Unity
        private void Awake()
        {
            UISystem.Initialize(this);

            _gameService = new();
            _score = new();

            if (_boardView != null)
                _boardView.TileClicked += OnTileClick;

            BindEvents();
        }

        private void OnDestroy()
        {
            if (_boardView != null)
                _boardView.TileClicked -= OnTileClick;

            UnbindEvents();
        }
        #endregion

        private void BindEvents()
        {
            OnGameStartRequested += StartGameSession;
            OnGameFinishRequested += FinishGameSession;
            OnGameRestartRequested += RestartGameSession;
        }

        private void UnbindEvents()
        {
            OnGameStartRequested -= StartGameSession;
            OnGameFinishRequested -= FinishGameSession;
            OnGameRestartRequested -= RestartGameSession;
        }

        public void StartGameSession()
        {
            StartGameSessionAsync().Forget();
        }

        private async UniTask StartGameSessionAsync()
        {
            if (_boardView == null)
            {
                Debug.LogError($"{nameof(GameController)} needs a {nameof(BoardView)} reference.");
                return;
            }

            if (_isSessionTransitioning)
                return;

            _isSessionTransitioning = true;

            try
            {
                await UISystem.HideCurrentScreen();

                CreateGameSessionBoard();

                OnGameStarted?.Invoke();
                await UISystem.ShowScreen(GameplayScreenId);
            }
            finally
            {
                _isSessionTransitioning = false;
            }
        }

        private void CreateGameSessionBoard()
        {
            _score.ResetScore();
            _score.NotifyCurrentState();

            ResetSelection();
            _isAnimating = false;

            List<List<Tile>> board = _gameService.StartGame(_boardWidth, _boardHeight, _boardView.TilePrefabRepository?.ItemsList);
            _boardView.CreateBoard(board);
        }

        private void OnTileClick(int x, int y)
        {
            if (_isAnimating) return;

            if (_selectedX > -1 && _selectedY > -1)
            {
                int fromX = _selectedX;
                int fromY = _selectedY;

                ResetSelection();

                if (fromX == x && fromY == y)
                    return;

                if (Mathf.Abs(fromX - x) + Mathf.Abs(fromY - y) > 1)
                {
                    return;
                }

                _isAnimating = true;
                List<Vector2Int> activatedSpecialPositions = _gameService.GetActivatedSpecialPositionsAfterSwap(fromX, fromY, x, y);
                _boardView.SwapTiles(fromX, fromY, x, y).onComplete += () =>
                {
                    bool isValid = _gameService.IsValidMovement(fromX, fromY, x, y);
                    if (isValid)
                    {
                        List<BoardSequence> swapResult;
                        if (activatedSpecialPositions.Count > 0)
                        {
                            TriggerMovedBombs(fromX, fromY, x, y);
                            swapResult = _gameService.SwapAndActivateSpecialTiles(fromX, fromY, x, y, activatedSpecialPositions);
                        }
                        else
                        {
                            swapResult = _gameService.SwapTile(fromX, fromY, x, y);
                        }

                        if (swapResult.Count > 0)
                            GameplayAnimations.UpdateBoardAnimation(swapResult, _boardView, 0, OnMatchHappen, () => _isAnimating = false);
                        else
                            _isAnimating = false;
                    }
                    else
                    {
                        _boardView.SwapTiles(x, y, fromX, fromY).onComplete += () => _isAnimating = false;
                    }
                };
            }
            else
            {
                _selectedX = x;
                _selectedY = y;
                _boardView.SelectTileSpot(x, y);
            }
        }

        private void ResetSelection()
        {
            _selectedX = -1;
            _selectedY = -1;
            _boardView?.ClearTileSpotSelection();
        }

        private void TriggerMovedBombs(int fromX, int fromY, int toX, int toY)
        {
            _boardView.TriggerBombMatchAt(fromX, fromY);
            _boardView.TriggerBombMatchAt(toX, toY);
        }

        private void OnMatchHappen(BoardSequence boardSequence)
        {
            if (boardSequence.PlayMatchEffects
                && boardSequence.MatchedPosition != null
                && boardSequence.MatchedPosition.Count > 0)
            {
                _score.AddScore(boardSequence.MatchedPosition.Count * _scorePerMatch);
                OnMatch?.Invoke(boardSequence);
            }
        }

        public void FinishGameSession()
        {
            FinishGameSessionAsync().Forget();
        }

        private async UniTask FinishGameSessionAsync()
        {
            if (_isSessionTransitioning)
                return;

            _isSessionTransitioning = true;

            try
            {
                ResetSelection();
                _isAnimating = false;

                await UISystem.HideCurrentPopup();
                await UISystem.HideCurrentScreen();

                _boardView.ClearBoard();
                OnGameFinished?.Invoke();

                await UISystem.ShowScreen(MenuScreenId);
            }
            finally
            {
                _isSessionTransitioning = false;
            }
        }

        public void RestartGameSession()
        {
            RestartGameSessionAsync().Forget();
        }

        private async UniTask RestartGameSessionAsync()
        {
            if (_boardView == null)
            {
                Debug.LogError($"{nameof(GameController)} needs a {nameof(BoardView)} reference.");
                return;
            }

            if (_isSessionTransitioning)
                return;

            _isSessionTransitioning = true;

            try
            {
                ResetSelection();
                _isAnimating = false;

                await UISystem.HideCurrentPopup();
                await UISystem.HideCurrentScreen();

                _boardView.ClearBoard();
                await UniTask.Yield();

                CreateGameSessionBoard();

                OnGameStarted?.Invoke();
                OnGameRestarted?.Invoke();

                await UISystem.ShowScreen(GameplayScreenId);
            }
            finally
            {
                _isSessionTransitioning = false;
            }
        }

    }
}
