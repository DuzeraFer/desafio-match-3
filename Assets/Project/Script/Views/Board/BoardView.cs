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

        private GameObject[][] _tiles;
        private TileSpotView[][] _tileSpots;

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
                    SetTileSpotVisual(tileSpot);
                    tileSpot.Clicked += TileSpot_Clicked;

                    _tileSpots[y][x] = tileSpot;

                    int tileTypeIndex = board[y][x].Type;
                    if (tileTypeIndex > -1)
                    {
                        GameObject tilePrefab = _tilePrefabRepository.TileTypePrefabList[tileTypeIndex];
                        GameObject tile = Instantiate(tilePrefab);
                        tileSpot.SetTile(tile);

                        _tiles[y][x] = tile;
                    }
                }
            }
        }

        public void ClearBoard()
        {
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
                    Destroy(_boardContainer.transform.GetChild(i).gameObject);
                }
            }

            _tiles = null;
            _tileSpots = null;
        }

        public Tween CreateTile(List<AddedTileInfo> addedTiles)
        {
            return TileAnimations.CreateTileAnimation(_tileSpots, addedTiles, _tiles, _tilePrefabRepository);
        }

        public Tween DestroyTiles(List<Vector2Int> matchedPosition)
        {
            return TileAnimations.DestroyTilesAnimation(_tiles, matchedPosition);
        }

        public Tween MoveTiles(List<MovedTileInfo> movedTiles)
        {
            return TileAnimations.MoveTilesAnimation(_tiles, _tileSpots, movedTiles);
        }

        public Tween SwapTiles(int fromX, int fromY, int toX, int toY)
        {
            return TileAnimations.SwapTilesAnimation(_tiles, _tileSpots, fromX, fromY, toX, toY);
        }

        private void SetTileSpotVisual(TileSpotView tileSpot)
        {
            if (_tilePrefabRepository.SlotVisuals == null || _tilePrefabRepository.SlotVisuals.Length == 0)
                return;

            int index = UnityEngine.Random.Range(0, _tilePrefabRepository.SlotVisuals.Length);
            tileSpot.SetVisual(_tilePrefabRepository.SlotVisuals[index]);
        }

        #region Events
        private void TileSpot_Clicked(int x, int y)
        {
            TileClicked(x, y);
        }
        #endregion
    }
}
