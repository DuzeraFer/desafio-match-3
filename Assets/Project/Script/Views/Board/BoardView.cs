using System;
using System.Collections.Generic;
using DG.Tweening;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;
using UnityEngine.UI;

namespace Gazeus.DesafioMatch3.Views
{
    public class BoardView : MonoBehaviour
    {
        public event Action<int, int> TileClicked;

        [SerializeField] private GridLayoutGroup _boardContainer;
        [SerializeField] private TilePrefabRepository _tilePrefabRepository;
        [Space]
        [SerializeField] private RectTransform _background;
        [SerializeField] private Vector2 _backgroundExtraSize;

        private GameObject[][] _tiles;
        private TileSpotView[][] _tileSpots;
        private TileSpotView _selectedTileSpot;

        public TilePrefabRepository TilePrefabRepository => _tilePrefabRepository;

        public void CreateBoard(List<List<Tile>> board)
        {
            if (board == null || board.Count == 0 || board[0].Count == 0)
                return;

            if (_boardContainer == null || _tilePrefabRepository == null)
                return;

            ClearBoard();

            _boardContainer.constraintCount = board[0].Count;
            _tiles = new GameObject[board.Count][];
            _tileSpots = new TileSpotView[board.Count][];

            SetBackgroundSize();
            
            for (int y = 0; y < board.Count; y++)
            {
                int columns = board[0].Count;

                _tiles[y] = new GameObject[columns];
                _tileSpots[y] = new TileSpotView[columns];

                for (int x = 0; x < columns; x++)
                {
                    TileSpotView tileSpot = Instantiate(_tilePrefabRepository.TileSpotPrefab);
                    tileSpot.transform.SetParent(_boardContainer.transform, false);
                    tileSpot.SetPosition(x, y);
                    tileSpot.Clicked += TileSpot_Clicked;

                    _tileSpots[y][x] = tileSpot;

                    int tileTypeIndex = board[y][x].Type;
                    if (tileTypeIndex > -1)
                    {
                        GameObject tile = _tilePrefabRepository.CreateItem(tileTypeIndex);
                        if (tile == null)
                            continue;

                        tileSpot.SetTile(tile);

                        _tiles[y][x] = tile;
                    }
                }
            }
        }

        public void ClearBoard()
        {
            DOTween.Kill(this);
            ClearTileSpotSelection(true);

            if (_tileSpots != null)
            {
                for (int y = 0; y < _tileSpots.Length; y++)
                {
                    for (int x = 0; x < _tileSpots[y].Length; x++)
                    {
                        if (_tileSpots[y][x] != null)
                            _tileSpots[y][x].Clicked -= TileSpot_Clicked;
                    }
                }
            }

            if (_boardContainer != null)
            {
                for (int i = _boardContainer.transform.childCount - 1; i >= 0; i--)
                {
                    Transform child = _boardContainer.transform.GetChild(i);
                    
                    if (child == _background)
                        continue;

                    Destroy(child.gameObject);
                }
            }

            _tiles = null;
            _tileSpots = null;
        }

        public void SelectTileSpot(int x, int y)
        {
            if (!HasTileSpot(x, y))
                return;

            TileSpotView tileSpot = _tileSpots[y][x];
            if (_selectedTileSpot == tileSpot)
                return;

            ClearTileSpotSelection();

            _selectedTileSpot = tileSpot;
            _selectedTileSpot.SetSelected(true);
        }

        public void TriggerBombMatchAt(int x, int y)
        {
            if (!HasTile(x, y))
                return;

            if (_tiles[y][x].TryGetComponent(out ItemBomb bomb))
                bomb.OnMatch();
        }

        private void SetBackgroundSize()
        {
            if (_background == null)
                return;

            Vector2 size = new(_boardContainer.cellSize.x * _boardContainer.constraintCount,
                _boardContainer.cellSize.y * _boardContainer.constraintCount);
            size += _backgroundExtraSize;

            _background.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
            _background.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        }

        #region Animations
        public Tween ClearTileSpotSelection(bool immediate = false)
        {
            if (_selectedTileSpot == null)
                return null;

            TileSpotView selectedTileSpot = _selectedTileSpot;
            _selectedTileSpot = null;

            return selectedTileSpot.SetSelected(false, immediate);
        }

        public Tween CreateTile(List<AddedTileInfo> addedTiles)
        {
            return TileAnimations.CreateTileAnimation(_tileSpots, addedTiles, _tiles, _tilePrefabRepository);
        }

        public Tween ReplaceTile(AddedTileInfo tileInfo)
        {
            return TileAnimations.ReplaceTileAnimation(_tileSpots, tileInfo, _tiles, _tilePrefabRepository);
        }

        public Tween DestroyTiles(List<Vector2Int> matchedPosition, List<AddedTileInfo> specialTiles = null,
            bool mergeTiles = true, bool playMatchEffects = true)
        {
            return TileAnimations.DestroyTilesAnimation(_tiles, matchedPosition, specialTiles, mergeTiles, playMatchEffects);
        }

        public Tween MoveTiles(List<MovedTileInfo> movedTiles)
        {
            return TileAnimations.MoveTilesAnimation(_tiles, _tileSpots, movedTiles);
        }

        public Tween SwapTiles(int fromX, int fromY, int toX, int toY)
        {
            return TileAnimations.SwapTilesAnimation(_tiles, _tileSpots, fromX, fromY, toX, toY);
        }

        public Tween ReplaceTiles(List<AddedTileInfo> tileInfos)
        {
            return TileAnimations.ReplaceTilesAnimation(_tileSpots, tileInfos, _tiles, _tilePrefabRepository);
        }

        public void SynchronizeTiles()
        {
            TileAnimations.SynchronizeTiles(_tiles, _tileSpots, _boardContainer != null ? _boardContainer.transform : null);
        }
        #endregion

        #region Helpers
        public Vector3 GetTileWorldPosition(Vector2 boardPosition)
        {
            if (_tileSpots == null || _tileSpots.Length == 0 || _tileSpots[0] == null || _tileSpots[0].Length == 0 || _tileSpots[0][0] == null)
                return transform.position;

            Vector3 origin = _tileSpots[0][0].transform.position;
            Vector3 xStep = GetTileSpotStep(Vector2Int.right, Vector3.right);
            Vector3 yStep = GetTileSpotStep(Vector2Int.up, Vector3.down);

            return origin + xStep * boardPosition.x + yStep * boardPosition.y;
        }

        private bool HasTileSpot(int x, int y)
        {
            return _tileSpots != null
                && y >= 0
                && y < _tileSpots.Length
                && _tileSpots[y] != null
                && x >= 0
                && x < _tileSpots[y].Length
                && _tileSpots[y][x] != null;
        }

        private bool HasTile(int x, int y)
        {
            return _tiles != null
                && y >= 0
                && y < _tiles.Length
                && _tiles[y] != null
                && x >= 0
                && x < _tiles[y].Length
                && _tiles[y][x] != null;
        }

        private Vector3 GetTileSpotStep(Vector2Int offset, Vector3 fallbackDirection)
        {
            if (HasTileSpot(offset.x, offset.y))
                return _tileSpots[offset.y][offset.x].transform.position - _tileSpots[0][0].transform.position;

            Vector2 spacing = _boardContainer != null ? _boardContainer.spacing : Vector2.zero;
            Vector2 cellSize = _boardContainer != null ? _boardContainer.cellSize : Vector2.one;
            Vector3 fallbackStep = new(
                fallbackDirection.x * (cellSize.x + spacing.x),
                fallbackDirection.y * (cellSize.y + spacing.y),
                0);

            return _boardContainer != null ? _boardContainer.transform.TransformVector(fallbackStep) : fallbackStep;
        }
        #endregion

        #region Events
        private void TileSpot_Clicked(int x, int y)
        {
            TileClicked(x, y);
        }
        #endregion
    }
}
