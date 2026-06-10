using System.Collections.Generic;
using Gazeus.DesafioMatch3.ScriptableObjects;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Views;
using DG.Tweening;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public static class TileAnimations
    {
        private static AnimationsConfigsSO _configs;
        public static AnimationsConfigsSO Configs
        {
            get
            {
                if (_configs == null)
                {
                    _configs = GameplayAnimations.Configs;
                    if (_configs == null)
                    {
                        Debug.LogError("[Gameplay Animations] Animations Configs is not set.");
                        return null;
                    }
                }
                return _configs;
            }
        }

        public static Tween CreateTileAnimation(TileSpotView[][] tileSpots, List<AddedTileInfo> addedTiles, GameObject[][] tiles, TilePrefabRepository tilePrefabRepository)
        {
            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < addedTiles.Count; i++)
            {
                AddedTileInfo addedTileInfo = addedTiles[i];
                Vector2Int position = addedTileInfo.Position;

                TileSpotView tileSpot = tileSpots[position.y][position.x];

                GameObject tilePrefab = tilePrefabRepository.TileTypePrefabList[addedTileInfo.Type];
                GameObject tile = Object.Instantiate(tilePrefab);
                tileSpot.SetTile(tile);

                tiles[position.y][position.x] = tile;

                tile.transform.localScale = Vector2.zero;
                sequence.Join(tile.transform.DOScale(1.0f, 0.2f));
            }

            return sequence;
        }

        public static Tween SetTileAnimation(GameObject tile, Transform parent)
        {
            if (tile == null || parent == null)
                return DOVirtual.DelayedCall(0f, () => { });
                
            tile.transform.SetParent(parent);
            tile.transform.DOKill();

            return tile.transform.DOMove(parent.position, 0.3f);
        }

        public static Tween SwapTilesAnimation(GameObject[][] tiles, TileSpotView[][] tileSpots, int fromX, int fromY, int toX, int toY)
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(SetTileAnimation(tiles[toY][toX], tileSpots[fromY][fromX].transform));
            sequence.Join(SetTileAnimation(tiles[fromY][fromX], tileSpots[toY][toX].transform));

            (tiles[toY][toX], tiles[fromY][fromX]) = (tiles[fromY][fromX], tiles[toY][toX]);

            return sequence;
        }

        public static Tween DestroyTilesAnimation(GameObject[][] tiles, List<Vector2Int> matchedPosition)
        {
            for (int i = 0; i < matchedPosition.Count; i++)
            {
                Vector2Int position = matchedPosition[i];
                Object.Destroy(tiles[position.y][position.x]);
                tiles[position.y][position.x] = null;
            }

            return DOVirtual.DelayedCall(0.2f, () => { });
        }

        public static Tween MoveTilesAnimation(GameObject[][] tiles, TileSpotView[][] tileSpots, List<MovedTileInfo> movedTiles)
        {
            GameObject[][] tilesCopy = new GameObject[tiles.Length][];
            for (int y = 0; y < tiles.Length; y++)
            {
                tilesCopy[y] = new GameObject[tiles[y].Length];
                for (int x = 0; x < tiles[y].Length; x++)
                {
                    tilesCopy[y][x] = tiles[y][x];
                }
            }

            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < movedTiles.Count; i++)
            {
                MovedTileInfo movedTileInfo = movedTiles[i];

                Vector2Int from = movedTileInfo.From;
                Vector2Int to = movedTileInfo.To;

                sequence.Join(SetTileAnimation(tiles[from.y][from.x], tileSpots[to.y][to.x].transform));

                tiles[to.y][to.x] = tiles[from.y][from.x];
            }

            return sequence;
        }
    }
}
