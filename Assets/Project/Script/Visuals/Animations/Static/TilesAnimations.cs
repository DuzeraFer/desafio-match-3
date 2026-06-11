using System.Collections.Generic;
using Gazeus.DesafioMatch3.ScriptableObjects;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Views;
using DG.Tweening;
using UnityEngine;
using Gazeus.DesafioMatch3.Systems;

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

        #region Animations
        public static Tween CreateTileAnimation(TileSpotView[][] tileSpots, List<AddedTileInfo> addedTiles, GameObject[][] tiles, TilePrefabRepository tilePrefabRepository)
        {
            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < addedTiles.Count; i++)
            {
                AddedTileInfo addedTileInfo = addedTiles[i];
                Vector2Int position = addedTileInfo.Position;

                TileSpotView tileSpot = tileSpots[position.y][position.x];

                GameObject tile = tilePrefabRepository.CreateItem(addedTileInfo.Type);
                if (tile == null)
                    continue;

                tileSpot.SetTile(tile);

                tiles[position.y][position.x] = tile;

                tile.transform.localScale = Vector3.one * Configs.TileCreateStartScale;
                sequence.Join(SafeScaleTween(tile, Vector3.one * Configs.TileCreateEndScale,
                    Configs.TileCreateScaleDuration, Configs.TileCreateScaleEase));
            }

            return sequence;
        }

        public static Tween ReplaceTileAnimation(TileSpotView[][] tileSpots, AddedTileInfo tileInfo, GameObject[][] tiles, TilePrefabRepository tilePrefabRepository)
        {
            if (tileSpots == null || tiles == null || tilePrefabRepository == null)
                return DOVirtual.DelayedCall(0f, () => { });

            Vector2Int position = tileInfo.Position;
            if (!HasTileSpot(tileSpots, position))
                return DOVirtual.DelayedCall(0f, () => { });

            GameObject currentTile = tiles[position.y][position.x];
            if (currentTile != null)
            {
                currentTile.transform.DOKill();
                Object.Destroy(currentTile);
            }

            GameObject tile = tilePrefabRepository.CreateItem(tileInfo.Type);
            if (tile == null)
                return DOVirtual.DelayedCall(0f, () => { });

            tileSpots[position.y][position.x].SetTile(tile);
            tiles[position.y][position.x] = tile;

            tile.transform.localScale = Vector3.one * Configs.TileCreateStartScale;
            return SafeScaleTween(tile, Vector3.one * Configs.TileCreateEndScale,
                Configs.TileCreateScaleDuration, Configs.TileCreateScaleEase);
        }

        public static Tween ReplaceTilesAnimation(TileSpotView[][] tileSpots, List<AddedTileInfo> tileInfos, GameObject[][] tiles, TilePrefabRepository tilePrefabRepository)
        {
            if (tileInfos == null || tileInfos.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < tileInfos.Count; i++)
                sequence.Join(ReplaceTileAnimation(tileSpots, tileInfos[i], tiles, tilePrefabRepository));

            return sequence;
        }

        public static Tween SetTileAnimation(GameObject tile, Transform parent)
        {
            if (tile == null || parent == null)
                return DOVirtual.DelayedCall(0f, () => { });

            tile.transform.SetParent(parent);
            tile.transform.DOKill();

            return SafeMoveTween(tile, parent.position, Configs.TileMoveDuration, Configs.TileMoveEase);
        }

        public static Tween SwapTilesAnimation(GameObject[][] tiles, TileSpotView[][] tileSpots, int fromX, int fromY, int toX, int toY)
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(SetTileAnimation(tiles[toY][toX], tileSpots[fromY][fromX].transform));
            sequence.Join(SetTileAnimation(tiles[fromY][fromX], tileSpots[toY][toX].transform));

            (tiles[toY][toX], tiles[fromY][fromX]) = (tiles[fromY][fromX], tiles[toY][toX]);

            return sequence;
        }

        public static Tween DestroyTilesAnimation(GameObject[][] tiles, List<Vector2Int> matchedPosition, List<AddedTileInfo> specialTiles = null, bool mergeTiles = true)
        {
            if (tiles == null || matchedPosition == null || matchedPosition.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            List<BoardMatchSequence> matchedTileGroups = GetMatchedTileGroups(tiles, matchedPosition);
            if (matchedTileGroups.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            List<GameObject> tilesToDestroy = new();
            for (int groupIndex = 0; groupIndex < matchedTileGroups.Count; groupIndex++)
            {
                BoardMatchSequence group = matchedTileGroups[groupIndex];

                for (int i = 0; i < group.Tiles.Count; i++)
                {
                    GameObject tile = group.Tiles[i];
                    if (tile == null)
                        continue;

                    Vector2Int position = group.Positions[i];
                    if (IsSpecialTilePosition(specialTiles, position))
                        continue;

                    tile.transform.DOKill();
                    tilesToDestroy.Add(tile);
                    tiles[position.y][position.x] = null;
                }
            }

            if (tilesToDestroy.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            Sequence sequence = DOTween.Sequence();
            bool hasMergeTween = false;
            for (int groupIndex = 0; groupIndex < matchedTileGroups.Count; groupIndex++)
            {
                BoardMatchSequence group = matchedTileGroups[groupIndex];
                for (int i = 0; i < group.Tiles.Count; i++)
                {
                    GameObject tile = group.Tiles[i];
                    if (tile == null)
                        continue;

                    Vector2Int position = group.Positions[i];

                    if (!mergeTiles || IsSpecialTilePosition(specialTiles, position))
                        continue;

                    Item item = GetItem(tile);
                    if (item == null)
                        continue;

                    item.OnMoving();

                    Tween mergeTween = SafeMoveTween(tile, group.MergePosition, Configs.TileMatchMergeDuration,
                        Configs.TileMatchMergeEase);

                    if (!hasMergeTween)
                    {
                        sequence.Append(mergeTween);
                        hasMergeTween = true;
                    }
                    else
                    {
                        sequence.Join(mergeTween);
                    }
                }
            }

            bool hasScaleTween = false;
            sequence.AppendCallback(() =>
            {
                for (int groupIndex = 0; groupIndex < matchedTileGroups.Count; groupIndex++)
                {
                    SpawnScoreText(matchedTileGroups[groupIndex]);

                    Item item = GetItem(matchedTileGroups[groupIndex].Tiles[0]);
                    if (item == null)
                        return;

                    item.OnMatch();
                }
            });

            for (int i = 0; i < tilesToDestroy.Count; i++)
            {
                GameObject tile = tilesToDestroy[i];
                if (tile == null)
                    continue;

                Tween scaleTween = SafeScaleTween(tile, Vector3.one * Configs.TileMatchDestroyScale,
                    Configs.TileMatchDestroyScaleDuration, Configs.TileMatchDestroyScaleEase);

                if (!hasScaleTween)
                {
                    sequence.Append(scaleTween);
                    hasScaleTween = true;
                }
                else
                {
                    sequence.Join(scaleTween);
                }
            }

            sequence.OnComplete(() =>
            {
                for (int i = 0; i < tilesToDestroy.Count; i++)
                {
                    if (tilesToDestroy[i] != null)
                    {
                        tilesToDestroy[i].transform.DOKill();
                        Object.Destroy(tilesToDestroy[i]);
                    }
                }
            });

            return sequence;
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
        #endregion

        #region Helpers
        private static List<BoardMatchSequence> GetMatchedTileGroups(GameObject[][] tiles, List<Vector2Int> matchedPosition)
        {
            List<BoardMatchSequence> groups = new();
            HashSet<Vector2Int> pendingPositions = new();

            for (int i = 0; i < matchedPosition.Count; i++)
            {
                Vector2Int position = matchedPosition[i];
                if (HasTile(tiles, position))
                    pendingPositions.Add(position);
            }

            while (pendingPositions.Count > 0)
            {
                Vector2Int startPosition = GetFirstPosition(pendingPositions);
                pendingPositions.Remove(startPosition);

                BoardMatchSequence group = new();
                Queue<Vector2Int> positionsToVisit = new();
                positionsToVisit.Enqueue(startPosition);

                while (positionsToVisit.Count > 0)
                {
                    Vector2Int currentPosition = positionsToVisit.Dequeue();
                    GameObject currentTile = tiles[currentPosition.y][currentPosition.x];

                    group.Positions.Add(currentPosition);
                    group.Tiles.Add(currentTile);

                    AddEqualNeighbor(tiles, pendingPositions, positionsToVisit, currentPosition, Vector2Int.up);
                    AddEqualNeighbor(tiles, pendingPositions, positionsToVisit, currentPosition, Vector2Int.down);
                    AddEqualNeighbor(tiles, pendingPositions, positionsToVisit, currentPosition, Vector2Int.left);
                    AddEqualNeighbor(tiles, pendingPositions, positionsToVisit, currentPosition, Vector2Int.right);
                }

                group.MergePosition = GetMatchedTilesMergePosition(group);
                group.MatchColor = GetMatchColor(group);
                groups.Add(group);
            }

            return groups;
        }

        private static void AddEqualNeighbor(GameObject[][] tiles, HashSet<Vector2Int> pendingPositions,
            Queue<Vector2Int> positionsToVisit, Vector2Int currentPosition, Vector2Int direction)
        {
            Vector2Int neighborPosition = currentPosition + direction;
            if (!pendingPositions.Contains(neighborPosition))
                return;

            GameObject currentTile = tiles[currentPosition.y][currentPosition.x];
            GameObject neighborTile = tiles[neighborPosition.y][neighborPosition.x];
            if (!CompareTiles(currentTile, neighborTile))
                return;

            pendingPositions.Remove(neighborPosition);
            positionsToVisit.Enqueue(neighborPosition);
        }

        private static Vector2Int GetFirstPosition(HashSet<Vector2Int> positions)
        {
            foreach (Vector2Int position in positions)
                return position;

            return Vector2Int.zero;
        }

        private static Vector3 GetMatchedTilesMergePosition(BoardMatchSequence group)
        {
            if (group == null || group.Positions.Count == 0)
                return Vector3.zero;

            Vector2 matchCenter = Vector2.zero;
            for (int i = 0; i < group.Positions.Count; i++)
                matchCenter += group.Positions[i];

            matchCenter /= group.Positions.Count;

            GameObject middleTile = null;
            float smallestDistance = float.MaxValue;
            for (int i = 0; i < group.Positions.Count; i++)
            {
                Vector2Int position = group.Positions[i];

                float distance = Vector2.SqrMagnitude((Vector2)position - matchCenter);
                if (distance >= smallestDistance)
                    continue;

                smallestDistance = distance;
                middleTile = group.Tiles[i];
            }

            return middleTile != null ? middleTile.transform.position : Vector3.zero;
        }

        private static bool CompareTiles(GameObject firstTile, GameObject secondTile)
        {
            Item firstItem = GetItem(firstTile);
            Item secondItem = GetItem(secondTile);

            return firstItem != null
                && secondItem != null
                && firstItem.ID == secondItem.ID;
        }

        private static Item GetItem(GameObject tile)
        {
            if (tile == null)
                return null;

            MonoBehaviour[] behaviours = tile.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is Item item)
                    return item;
            }

            return null;
        }

        private static Color GetMatchColor(BoardMatchSequence group)
        {
            if (group == null)
                return Color.white;

            for (int i = 0; i < group.Tiles.Count; i++)
            {
                Item item = GetItem(group.Tiles[i]);

                if (item != null)
                    return item.Color;
            }

            return Color.white;
        }

        private static bool HasTile(GameObject[][] tiles, Vector2Int position)
        {
            return tiles != null
                && position.y >= 0
                && position.y < tiles.Length
                && tiles[position.y] != null
                && position.x >= 0
                && position.x < tiles[position.y].Length
                && tiles[position.y][position.x] != null;
        }

        private static bool HasTileSpot(TileSpotView[][] tileSpots, Vector2Int position)
        {
            return tileSpots != null
                && position.y >= 0
                && position.y < tileSpots.Length
                && tileSpots[position.y] != null
                && position.x >= 0
                && position.x < tileSpots[position.y].Length
                && tileSpots[position.y][position.x] != null;
        }

        private static bool IsSpecialTilePosition(List<AddedTileInfo> specialTiles, Vector2Int position)
        {
            if (specialTiles == null)
                return false;

            for (int i = 0; i < specialTiles.Count; i++)
            {
                if (specialTiles[i].Position == position)
                    return true;
            }

            return false;
        }

        private static Tween SafeMoveTween(GameObject tile, Vector3 endPosition, float duration, Ease ease = Ease.Unset)
        {
            if (tile == null)
                return DOVirtual.DelayedCall(0f, () => { });

            Transform tileTransform = tile.transform;
            Tween tween = DOTween.To(
                    () => tileTransform != null ? tileTransform.position : endPosition,
                    position =>
                    {
                        if (tileTransform != null)
                            tileTransform.position = position;
                    },
                    endPosition,
                    duration)
                .SetTarget(tileTransform)
                .SetLink(tile);

            if (ease != Ease.Unset)
                tween.SetEase(ease);

            return tween;
        }

        private static Tween SafeScaleTween(GameObject tile, Vector3 endScale, float duration, AnimationCurve ease)
        {
            if (tile == null)
                return DOVirtual.DelayedCall(0f, () => { });

            Transform tileTransform = tile.transform;
            Tween tween = DOTween.To(
                    () => tileTransform != null ? tileTransform.localScale : endScale,
                    scale =>
                    {
                        if (tileTransform != null)
                            tileTransform.localScale = scale;
                    },
                    endScale,
                    duration)
                .SetTarget(tileTransform)
                .SetLink(tile)
                .SetEase(ease);

            return tween;
        }

        private static void SpawnScoreText(BoardMatchSequence boardMatch)
        {
            int scoreValue = boardMatch.Tiles.Count * UISystem.GameController.ScorePerMatch;
            Vector3 matchPosition = boardMatch.MergePosition;

            if (GameplayAnimations.Configs.TextFeedbackSO != null)
                FeedbackFactory.SpawnFloatingText(GameplayAnimations.Configs.TextFeedbackSO, matchPosition, $"+{scoreValue}");
        }
        #endregion
    }
}
