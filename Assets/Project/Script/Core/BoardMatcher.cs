using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Core
{
    public static class BoardMatcher
    {
        public static List<List<bool>> FindMatches(List<List<Tile>> board, BoardTileRules tileRules)
        {
            List<List<bool>> matchedTiles = new();
            for (int y = 0; y < board.Count; y++)
            {
                matchedTiles.Add(new List<bool>(board[y].Count));
                for (int x = 0; x < board[y].Count; x++)
                    matchedTiles[y].Add(false);
            }

            for (int y = 0; y < board.Count; y++)
            {
                for (int x = 0; x < board[y].Count; x++)
                {
                    if (!IsMatchableTile(board[y][x], tileRules))
                        continue;

                    if (x > 1
                        && IsMatchableTile(board[y][x - 1], tileRules)
                        && IsMatchableTile(board[y][x - 2], tileRules)
                        && board[y][x].Type == board[y][x - 1].Type
                        && board[y][x - 1].Type == board[y][x - 2].Type)
                    {
                        matchedTiles[y][x] = true;
                        matchedTiles[y][x - 1] = true;
                        matchedTiles[y][x - 2] = true;
                    }

                    if (y > 1
                        && IsMatchableTile(board[y - 1][x], tileRules)
                        && IsMatchableTile(board[y - 2][x], tileRules)
                        && board[y][x].Type == board[y - 1][x].Type
                        && board[y - 1][x].Type == board[y - 2][x].Type)
                    {
                        matchedTiles[y][x] = true;
                        matchedTiles[y - 1][x] = true;
                        matchedTiles[y - 2][x] = true;
                    }
                }
            }

            return matchedTiles;
        }

        public static List<List<Vector2Int>> GetMatchedGroups(List<List<Tile>> board, List<List<bool>> matchedTiles)
        {
            List<List<Vector2Int>> groups = new();
            HashSet<Vector2Int> pendingPositions = new();

            for (int y = 0; y < matchedTiles.Count; y++)
            {
                for (int x = 0; x < matchedTiles[y].Count; x++)
                {
                    if (matchedTiles[y][x])
                        pendingPositions.Add(new Vector2Int(x, y));
                }
            }

            while (pendingPositions.Count > 0)
            {
                Vector2Int startPosition = GetFirstPosition(pendingPositions);
                pendingPositions.Remove(startPosition);

                List<Vector2Int> group = new();
                Queue<Vector2Int> positionsToVisit = new();
                positionsToVisit.Enqueue(startPosition);

                while (positionsToVisit.Count > 0)
                {
                    Vector2Int currentPosition = positionsToVisit.Dequeue();
                    group.Add(currentPosition);

                    AddEqualNeighbor(board, pendingPositions, positionsToVisit, currentPosition, Vector2Int.up);
                    AddEqualNeighbor(board, pendingPositions, positionsToVisit, currentPosition, Vector2Int.down);
                    AddEqualNeighbor(board, pendingPositions, positionsToVisit, currentPosition, Vector2Int.left);
                    AddEqualNeighbor(board, pendingPositions, positionsToVisit, currentPosition, Vector2Int.right);
                }

                groups.Add(group);
            }

            return groups;
        }

        public static Vector2Int GetGroupCenterPosition(List<Vector2Int> group)
        {
            if (group == null || group.Count == 0)
                return Vector2Int.zero;

            Vector2 matchCenter = Vector2.zero;
            for (int i = 0; i < group.Count; i++)
                matchCenter += group[i];

            matchCenter /= group.Count;

            Vector2Int centerPosition = group[0];
            float smallestDistance = float.MaxValue;
            for (int i = 0; i < group.Count; i++)
            {
                float distance = Vector2.SqrMagnitude((Vector2)group[i] - matchCenter);
                if (distance >= smallestDistance)
                    continue;

                smallestDistance = distance;
                centerPosition = group[i];
            }

            return centerPosition;
        }

        public static bool HasMatch(List<List<bool>> list)
        {
            for (int y = 0; y < list.Count; y++)
            {
                for (int x = 0; x < list[y].Count; x++)
                {
                    if (list[y][x])
                        return true;
                }
            }

            return false;
        }

        private static void AddEqualNeighbor(List<List<Tile>> board, HashSet<Vector2Int> pendingPositions,
            Queue<Vector2Int> positionsToVisit, Vector2Int currentPosition, Vector2Int direction)
        {
            Vector2Int neighborPosition = currentPosition + direction;
            if (!pendingPositions.Contains(neighborPosition))
                return;

            if (board[currentPosition.y][currentPosition.x].Type != board[neighborPosition.y][neighborPosition.x].Type)
                return;

            pendingPositions.Remove(neighborPosition);
            positionsToVisit.Enqueue(neighborPosition);
        }

        private static bool IsMatchableTile(Tile tile, BoardTileRules tileRules)
        {
            return tile != null && tileRules.IsMatchableTileType(tile.Type);
        }

        private static Vector2Int GetFirstPosition(HashSet<Vector2Int> positions)
        {
            foreach (Vector2Int position in positions)
                return position;

            return Vector2Int.zero;
        }
    }
}
