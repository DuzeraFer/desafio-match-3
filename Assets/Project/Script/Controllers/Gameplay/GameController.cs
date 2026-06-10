using System.Collections.Generic;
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
        [SerializeField] private BoardView _boardView;
        [SerializeField] private int _boardHeight = 10;
        [SerializeField] private int _boardWidth = 10;
        [Space]
        [SerializeField] private int _scorePerMatch = 10;

        private GameService _gameService;
        private bool _isAnimating;
        private int _selectedX = -1;
        private int _selectedY = -1;

        private Score _score;
        public Score Score => _score;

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
            if (_boardView == null)
            {
                Debug.LogError($"{nameof(GameController)} needs a {nameof(BoardView)} reference.");
                return;
            }

            _score.ResetScore();
            _score.NotifyCurrentState();

            ResetSelection();
            _isAnimating = false;

            List<List<Tile>> board = _gameService.StartGame(_boardWidth, _boardHeight);
            _boardView.CreateBoard(board);
            
            OnGameStarted?.Invoke();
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
                _boardView.SwapTiles(fromX, fromY, x, y).onComplete += () =>
                {
                    bool isValid = _gameService.IsValidMovement(fromX, fromY, x, y);
                    if (isValid)
                    {
                        List<BoardSequence> swapResult = _gameService.SwapTile(fromX, fromY, x, y);
                        GameplayAnimations.UpdateBoardAnimation(swapResult, _boardView, 0, OnBoardMoved, () => _isAnimating = false);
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

        private void OnBoardMoved(BoardSequence boardSequence)
        {
            if (boardSequence.MatchedPosition != null)
            {
                _score.AddScore(boardSequence.MatchedPosition.Count * _scorePerMatch);
            }
        }

        public void FinishGameSession()
        {
            ResetSelection();
            _isAnimating = false;
            _boardView.ClearBoard();

            OnGameFinished.Invoke();
        }

        public void RestartGameSession()
        {
            ResetSelection();
            _isAnimating = false;
            _boardView.ClearBoard();
            
            StartGameSession();

            OnGameRestarted?.Invoke();
        }
    }
}
