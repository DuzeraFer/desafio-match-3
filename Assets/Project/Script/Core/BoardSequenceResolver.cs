using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Core
{
    public static class BoardSequenceResolver
    {
        public static List<BoardSequence> ResolveSwap(List<List<Tile>> currentBoard, int fromX, int fromY, int toX, int toY,
            BoardTileRules tileRules, ref int tileCount, out List<List<Tile>> resolvedBoard)
        {
            resolvedBoard = BoardUtilities.CopyBoard(currentBoard);
            (resolvedBoard[toY][toX], resolvedBoard[fromY][fromX]) = (resolvedBoard[fromY][fromX], resolvedBoard[toY][toX]);

            List<BoardSequence> boardSequences = new();
            List<List<bool>> matchedTiles = BoardMatcher.FindMatches(resolvedBoard, tileRules);

            while (BoardMatcher.HasMatch(matchedTiles))
            {
                List<Vector2Int> matchedPosition = new();
                List<Vector2Int> clearedPosition = new();
                List<AddedTileInfo> specialTiles = CreateSpecialTiles(resolvedBoard, matchedTiles, tileRules);

                ClearMatchedTiles(resolvedBoard, matchedTiles, specialTiles, matchedPosition, clearedPosition);

                List<MovedTileInfo> movedTiles = DropTiles(resolvedBoard, clearedPosition);
                List<AddedTileInfo> addedTiles = FillBoard(resolvedBoard, tileRules, ref tileCount);

                boardSequences.Add(new BoardSequence
                {
                    MatchedPosition = matchedPosition,
                    MovedTiles = movedTiles,
                    AddedTiles = addedTiles,
                    SpecialTiles = specialTiles
                });

                matchedTiles = BoardMatcher.FindMatches(resolvedBoard, tileRules);
            }

            return boardSequences;
        }

        private static List<AddedTileInfo> CreateSpecialTiles(List<List<Tile>> board, List<List<bool>> matchedTiles,
            BoardTileRules tileRules)
        {
            List<AddedTileInfo> specialTiles = new();
            List<List<Vector2Int>> matchedGroups = BoardMatcher.GetMatchedGroups(board, matchedTiles);

            for (int i = 0; i < matchedGroups.Count; i++)
            {
                List<Vector2Int> group = matchedGroups[i];
                if (!tileRules.TryGetRandomSpecialTileType(group.Count, out int specialTileType))
                    continue;

                Vector2Int specialTilePosition = BoardMatcher.GetGroupCenterPosition(group);
                Tile specialTile = board[specialTilePosition.y][specialTilePosition.x];
                specialTile.Type = specialTileType;

                specialTiles.Add(new AddedTileInfo
                {
                    Position = specialTilePosition,
                    Type = specialTileType
                });
            }

            return specialTiles;
        }

        private static void ClearMatchedTiles(List<List<Tile>> board, List<List<bool>> matchedTiles,
            List<AddedTileInfo> specialTiles, List<Vector2Int> matchedPosition, List<Vector2Int> clearedPosition)
        {
            for (int y = 0; y < board.Count; y++)
            {
                for (int x = 0; x < board[y].Count; x++)
                {
                    if (!matchedTiles[y][x])
                        continue;

                    Vector2Int position = new(x, y);
                    matchedPosition.Add(position);

                    if (BoardUtilities.IsSpecialTilePosition(specialTiles, position))
                        continue;

                    clearedPosition.Add(position);
                    board[y][x] = new Tile { Id = -1, Type = -1 };
                }
            }
        }

        private static List<MovedTileInfo> DropTiles(List<List<Tile>> board, List<Vector2Int> clearedPosition)
        {
            Dictionary<int, MovedTileInfo> movedTiles = new();
            List<MovedTileInfo> movedTilesList = new();

            for (int i = 0; i < clearedPosition.Count; i++)
            {
                int x = clearedPosition[i].x;
                int y = clearedPosition[i].y;
                if (y <= 0)
                    continue;

                for (int j = y; j > 0; j--)
                {
                    Tile movedTile = board[j - 1][x];
                    board[j][x] = movedTile;
                    if (movedTile.Type <= -1)
                        continue;

                    if (movedTiles.ContainsKey(movedTile.Id))
                    {
                        movedTiles[movedTile.Id].To = new Vector2Int(x, j);
                        continue;
                    }

                    MovedTileInfo movedTileInfo = new()
                    {
                        From = new Vector2Int(x, j - 1),
                        To = new Vector2Int(x, j)
                    };
                    movedTiles.Add(movedTile.Id, movedTileInfo);
                    movedTilesList.Add(movedTileInfo);
                }

                board[0][x] = new Tile
                {
                    Id = -1,
                    Type = -1
                };
            }

            return movedTilesList;
        }

        private static List<AddedTileInfo> FillBoard(List<List<Tile>> board, BoardTileRules tileRules, ref int tileCount)
        {
            List<AddedTileInfo> addedTiles = new();

            for (int y = board.Count - 1; y > -1; y--)
            {
                for (int x = board[y].Count - 1; x > -1; x--)
                {
                    if (board[y][x].Type != -1)
                        continue;

                    Tile tile = board[y][x];
                    tile.Id = tileCount++;
                    tile.Type = tileRules.GetRandomNormalTileType();

                    addedTiles.Add(new AddedTileInfo
                    {
                        Position = new Vector2Int(x, y),
                        Type = tile.Type
                    });
                }
            }

            return addedTiles;
        }
    }
}
