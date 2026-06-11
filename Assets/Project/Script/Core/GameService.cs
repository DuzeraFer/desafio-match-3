using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.ScriptableObjects;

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

            return BoardMatcher.HasMatch(BoardMatcher.FindMatches(newBoard, _tileRules));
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
    }
}
