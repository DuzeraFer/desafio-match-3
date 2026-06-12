using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Core
{
    public class GameService
    {
        private List<List<Tile>> _boardTiles;
        private readonly BoardTileRules _tileRules = new();
        private int _tileCount;

        public bool IsValidMovement(int fromX, int fromY, int toX, int toY)
        {
            List<List<Tile>> newBoard = BoardUtilities.CopyBoard(_boardTiles);

            (newBoard[toY][toX], newBoard[fromY][fromX]) = (newBoard[fromY][fromX], newBoard[toY][toX]);

            return IsSpecialTile(fromX, fromY)
                || IsSpecialTile(toX, toY)
                || BoardMatcher.HasMatch(BoardMatcher.FindMatches(newBoard, _tileRules));
        }

        public bool IsSpecialTile(int x, int y)
        {
            return _boardTiles != null
                && y >= 0
                && y < _boardTiles.Count
                && _boardTiles[y] != null
                && x >= 0
                && x < _boardTiles[y].Count
                && _tileRules.IsSpecialTileType(_boardTiles[y][x].Type);
        }

        public List<Vector2Int> GetActivatedSpecialPositionsAfterSwap(int fromX, int fromY, int toX, int toY)
        {
            List<Vector2Int> positions = new();

            if (IsSpecialTile(fromX, fromY))
                positions.Add(new Vector2Int(toX, toY));

            if (IsSpecialTile(toX, toY))
                positions.Add(new Vector2Int(fromX, fromY));

            return positions;
        }

        public List<List<Tile>> StartGame(int boardWidth, int boardHeight, ItemSO[] itemsList = null)
        {
            _tileRules.Configure(itemsList);
            _boardTiles = BoardGenerator.CreateBoard(boardWidth, boardHeight, _tileRules, ref _tileCount);

            return _boardTiles;
        }

        public List<BoardSequence> SwapTile(int fromX, int fromY, int toX, int toY)
        {
            List<BoardSequence> boardSequences = BoardSequenceResolver.ResolveSwap(
                _boardTiles,
                fromX,
                fromY,
                toX,
                toY,
                _tileRules,
                ref _tileCount,
                out _boardTiles);

            return boardSequences;
        }

        public List<BoardSequence> SwapAndActivateSpecialTiles(int fromX, int fromY, int toX, int toY,
            List<Vector2Int> activatedSpecialPositions)
        {
            List<BoardSequence> boardSequences = BoardSequenceResolver.ResolveSpecialSwap(
                _boardTiles,
                fromX,
                fromY,
                toX,
                toY,
                activatedSpecialPositions,
                _tileRules,
                ref _tileCount,
                out _boardTiles);

            return boardSequences;
        }
    }
}
