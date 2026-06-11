using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;

namespace Gazeus.DesafioMatch3.Core
{
    public static class BoardGenerator
    {
        public static List<List<Tile>> CreateBoard(int width, int height, BoardTileRules tileRules, ref int tileCount)
        {
            List<List<Tile>> board = new(height);
            tileCount = 0;

            for (int y = 0; y < height; y++)
            {
                board.Add(new List<Tile>(width));
                for (int x = 0; x < width; x++)
                    board[y].Add(new Tile { Id = -1, Type = -1 });
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    List<int> noMatchTypes = new(tileRules.NormalTileTypes);

                    if (x > 1 && board[y][x - 1].Type == board[y][x - 2].Type)
                        noMatchTypes.Remove(board[y][x - 1].Type);

                    if (y > 1 && board[y - 1][x].Type == board[y - 2][x].Type)
                        noMatchTypes.Remove(board[y - 1][x].Type);

                    board[y][x].Id = tileCount++;
                    board[y][x].Type = noMatchTypes[UnityEngine.Random.Range(0, noMatchTypes.Count)];
                }
            }

            return board;
        }
    }
}
