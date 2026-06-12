using System.Collections.Generic;
using Gazeus.DesafioMatch3.ScriptableObjects;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Views;
using DG.Tweening;
using UnityEngine;
using Gazeus.DesafioMatch3.Systems;
using System;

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
            if (tileSpots == null || addedTiles == null || tiles == null || tilePrefabRepository == null || addedTiles.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < addedTiles.Count; i++)
            {
                AddedTileInfo addedTileInfo = addedTiles[i];
                Vector2Int position = addedTileInfo.Position;

                if (!HasTileSpot(tileSpots, position) || !IsInsideTiles(tiles, position))
                    continue;

                TileSpotView tileSpot = tileSpots[position.y][position.x];
                ClearSlotForNewTile(tiles, tileSpots, position);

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
            if (!HasTileSpot(tileSpots, position) || !IsInsideTiles(tiles, position))
                return DOVirtual.DelayedCall(0f, () => { });

            ClearSlotForNewTile(tiles, tileSpots, position);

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

        public static Tween DestroyTilesAnimation(GameObject[][] tiles, List<Vector2Int> matchedPosition,
            List<AddedTileInfo> specialTiles = null, bool mergeTiles = true, bool playMatchEffects = true)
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
            if (playMatchEffects)
            {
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
            }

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
                        UnityEngine.Object.Destroy(tilesToDestroy[i]);
                    }
                }
            });

            return sequence;
        }

        public static Tween MoveTilesAnimation(GameObject[][] tiles, TileSpotView[][] tileSpots, List<MovedTileInfo> movedTiles)
        {
            if (tiles == null || tileSpots == null || movedTiles == null || movedTiles.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            GameObject[][] tilesCopy = new GameObject[tiles.Length][];
            for (int y = 0; y < tiles.Length; y++)
            {
                tilesCopy[y] = new GameObject[tiles[y].Length];
                for (int x = 0; x < tiles[y].Length; x++)
                {
                    tilesCopy[y][x] = tiles[y][x];
                }
            }

            List<MovedTileInfo> validMoves = new();
            List<GameObject> movingTiles = new();
            for (int i = 0; i < movedTiles.Count; i++)
            {
                MovedTileInfo movedTileInfo = movedTiles[i];
                if (movedTileInfo == null)
                    continue;

                Vector2Int from = movedTileInfo.From;
                Vector2Int to = movedTileInfo.To;
                if (!HasTile(tilesCopy, from) || !HasTileSpot(tileSpots, to) || !IsInsideTiles(tiles, to))
                    continue;

                validMoves.Add(movedTileInfo);
                movingTiles.Add(tilesCopy[from.y][from.x]);
            }

            if (validMoves.Count == 0)
                return DOVirtual.DelayedCall(0f, () => { });

            HashSet<GameObject> movingTileSet = new(movingTiles);
            for (int i = 0; i < validMoves.Count; i++)
            {
                Vector2Int from = validMoves[i].From;
                if (IsInsideTiles(tiles, from) && tiles[from.y][from.x] == movingTiles[i])
                    tiles[from.y][from.x] = null;
            }

            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < validMoves.Count; i++)
            {
                MovedTileInfo movedTileInfo = validMoves[i];
                GameObject tile = movingTiles[i];

                Vector2Int to = movedTileInfo.To;

                ClearSlotForNewTile(tiles, tileSpots, to, movingTileSet);

                sequence.Join(SetTileAnimation(tile, tileSpots[to.y][to.x].transform));
                tiles[to.y][to.x] = tile;
            }

            return sequence;
        }

        public static Tween RocketBombAnimation(ParticlesSO particleSO, Vector3 startPosition, Vector3 direction)
        {
            if (particleSO == null || Configs == null)
                return null;

            if (!Particles.TryGetParticle(particleSO, out PooledParticle rocket, position: startPosition))
                return null;

            Transform rocketTransform = rocket.transform;

            if (direction.magnitude < 0)
                rocketTransform.Rotate(new(0, 0, 180));

            Vector3 endPosition = GetOutsideScreenPosition(startPosition, direction);

            rocketTransform.DOKill();
            rocketTransform.position = startPosition;
            ClearTrails(rocket);

            return rocketTransform
                .DOMove(endPosition, Configs.RocketBombMoveDuration)
                .SetEase(Configs.RocketBombMoveEase)
                .OnComplete(() =>
                {
                    ClearTrails(rocket);
                    Particles.Release(particleSO, rocket);
                });
        }

        public static Tween ScoreMatchParticleAnimation(Vector3 startPosition, BoardSequence boardSequence, RectTransform scoreFrame, Action onComplete = null)
        {
            if (scoreFrame == null)
                return null;

            Color matchColor = Color.white;
            
            if (boardSequence != null)
                matchColor = boardSequence.MatchColor;

            if (!Particles.TryGetParticle(Configs.SpecialMatchProjectileSO, out PooledParticle projectile, position: startPosition, color: matchColor))
                return null;

            Transform particleTransform = projectile.transform;
            particleTransform.DOKill();
            scoreFrame.DOKill();

            Vector3 endPosition = scoreFrame.position
                + Vector3.up * Configs.ScoreMatchParticlePathYOffset;
            Vector3 middlePosition = Vector3.Lerp(startPosition, endPosition, 0.5f)
                + Vector3.right * Configs.ScoreMatchParticlePathXOffset;

            Vector3[] path =
            {
                startPosition,
                middlePosition,
                endPosition
            };

            Sequence sequence = DOTween.Sequence();

            sequence.Append(particleTransform.DOPath(path, Configs.ScoreMatchParticlePathDuration, PathType.CatmullRom)
                .SetEase(Configs.ScoreMatchParticlePathEase));
            sequence.Insert(Configs.ScoreMatchParticlePathDuration * 0.9f, scoreFrame.DOShakeRotation(Configs.ScoreFrameShakeDuration, Configs.ScoreFrameShakeStrength));
            sequence.AppendCallback(() =>
            {
               Particles.PlayParticle(Configs.SpecialMatchHitSO, position: particleTransform.position, color: matchColor);
               CameraAnimations.ShakeStrong();
            });
                
            sequence.OnComplete(() =>
            {
                Particles.Release(Configs.SpecialMatchProjectileSO, projectile);

                if (onComplete != null)
                    onComplete.Invoke();
            });

            return sequence;
        }
        #endregion

        #region Helpers
        public static void SynchronizeTiles(GameObject[][] tiles, TileSpotView[][] tileSpots, Transform boardRoot = null)
        {
            if (tiles == null || tileSpots == null)
                return;

            ResolveDuplicateTileReferences(tiles, tileSpots);

            HashSet<GameObject> referencedTiles = new();
            for (int y = 0; y < tiles.Length; y++)
            {
                if (tiles[y] == null)
                    continue;

                for (int x = 0; x < tiles[y].Length; x++)
                {
                    Vector2Int position = new(x, y);
                    GameObject tile = tiles[y][x];
                    if (tile == null)
                    {
                        tiles[y][x] = null;
                        continue;
                    }

                    if (!HasTileSpot(tileSpots, position))
                    {
                        tiles[y][x] = null;
                        continue;
                    }

                    referencedTiles.Add(tile);

                    Transform targetParent = tileSpots[y][x].transform;
                    tile.transform.SetParent(targetParent, true);
                    tile.transform.position = targetParent.position;
                }
            }

            DestroyUnreferencedTileObjects(boardRoot, referencedTiles);
        }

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

        private static bool IsInsideTiles(GameObject[][] tiles, Vector2Int position)
        {
            return tiles != null
                && position.y >= 0
                && position.y < tiles.Length
                && tiles[position.y] != null
                && position.x >= 0
                && position.x < tiles[position.y].Length;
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

        private static void ClearSlotForNewTile(GameObject[][] tiles, TileSpotView[][] tileSpots, Vector2Int position,
            HashSet<GameObject> protectedTiles = null)
        {
            if (!IsInsideTiles(tiles, position))
                return;

            GameObject currentTile = tiles[position.y][position.x];
            if (currentTile == null)
            {
                tiles[position.y][position.x] = null;
                return;
            }

            if (protectedTiles != null && protectedTiles.Contains(currentTile))
            {
                tiles[position.y][position.x] = null;
                return;
            }

            Transform expectedParent = HasTileSpot(tileSpots, position) ? tileSpots[position.y][position.x].transform : null;
            bool isReferencedElsewhere = IsReferencedOutsidePosition(tiles, currentTile, position);
            if (!isReferencedElsewhere || currentTile.transform.parent == expectedParent)
            {
                ClearReferencesToTile(tiles, currentTile);
                DestroyTileObject(currentTile);
                return;
            }

            tiles[position.y][position.x] = null;
        }

        private static bool IsReferencedOutsidePosition(GameObject[][] tiles, GameObject tile, Vector2Int ignoredPosition)
        {
            if (tiles == null || tile == null)
                return false;

            for (int y = 0; y < tiles.Length; y++)
            {
                if (tiles[y] == null)
                    continue;

                for (int x = 0; x < tiles[y].Length; x++)
                {
                    if (x == ignoredPosition.x && y == ignoredPosition.y)
                        continue;

                    if (tiles[y][x] == tile)
                        return true;
                }
            }

            return false;
        }

        private static void ClearReferencesToTile(GameObject[][] tiles, GameObject tile)
        {
            if (tiles == null || tile == null)
                return;

            for (int y = 0; y < tiles.Length; y++)
            {
                if (tiles[y] == null)
                    continue;

                for (int x = 0; x < tiles[y].Length; x++)
                {
                    if (tiles[y][x] == tile)
                        tiles[y][x] = null;
                }
            }
        }

        private static void DestroyTileObject(GameObject tile)
        {
            if (tile == null)
                return;

            tile.transform.DOKill();
            tile.SetActive(false);
            UnityEngine.Object.Destroy(tile);
        }

        private static void ResolveDuplicateTileReferences(GameObject[][] tiles, TileSpotView[][] tileSpots)
        {
            Dictionary<GameObject, List<Vector2Int>> references = new();

            for (int y = 0; y < tiles.Length; y++)
            {
                if (tiles[y] == null)
                    continue;

                for (int x = 0; x < tiles[y].Length; x++)
                {
                    GameObject tile = tiles[y][x];
                    if (tile == null)
                    {
                        tiles[y][x] = null;
                        continue;
                    }

                    Vector2Int position = new(x, y);
                    if (!HasTileSpot(tileSpots, position))
                    {
                        tiles[y][x] = null;
                        continue;
                    }

                    if (!references.TryGetValue(tile, out List<Vector2Int> positions))
                    {
                        positions = new List<Vector2Int>();
                        references.Add(tile, positions);
                    }

                    positions.Add(position);
                }
            }

            foreach (KeyValuePair<GameObject, List<Vector2Int>> reference in references)
            {
                GameObject tile = reference.Key;
                List<Vector2Int> positions = reference.Value;
                if (tile == null || positions.Count <= 1)
                    continue;

                Vector2Int ownerPosition = ChooseTileOwner(tile, positions, tileSpots);
                for (int i = 0; i < positions.Count; i++)
                {
                    Vector2Int position = positions[i];
                    if (position == ownerPosition)
                        continue;

                    if (IsInsideTiles(tiles, position) && tiles[position.y][position.x] == tile)
                        tiles[position.y][position.x] = null;
                }
            }
        }

        private static Vector2Int ChooseTileOwner(GameObject tile, List<Vector2Int> positions, TileSpotView[][] tileSpots)
        {
            for (int i = 0; i < positions.Count; i++)
            {
                Vector2Int position = positions[i];
                if (HasTileSpot(tileSpots, position) && tile.transform.parent == tileSpots[position.y][position.x].transform)
                    return position;
            }

            Vector2Int closestPosition = positions[0];
            float closestDistance = float.MaxValue;
            for (int i = 0; i < positions.Count; i++)
            {
                Vector2Int position = positions[i];
                if (!HasTileSpot(tileSpots, position))
                    continue;

                float distance = Vector3.SqrMagnitude(tile.transform.position - tileSpots[position.y][position.x].transform.position);
                if (distance >= closestDistance)
                    continue;

                closestDistance = distance;
                closestPosition = position;
            }

            return closestPosition;
        }

        private static void DestroyUnreferencedTileObjects(Transform boardRoot, HashSet<GameObject> referencedTiles)
        {
            if (boardRoot == null)
                return;

            Item[] items = boardRoot.GetComponentsInChildren<Item>(true);
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == null)
                    continue;

                GameObject tile = items[i].gameObject;
                if (tile == null || referencedTiles.Contains(tile))
                    continue;

                DestroyTileObject(tile);
            }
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

        private static Vector3 GetOutsideScreenPosition(Vector3 startPosition, Vector3 direction)
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                Vector3 viewportPosition = camera.WorldToViewportPoint(startPosition);
                if (viewportPosition.z > 0f
                    && viewportPosition.x >= -0.25f
                    && viewportPosition.x <= 1.25f
                    && viewportPosition.y >= -0.25f
                    && viewportPosition.y <= 1.25f)
                {
                    float margin = GetViewportOvershoot(camera);
                    if (Mathf.Abs(direction.x) > 0f)
                        viewportPosition.x = direction.x > 0f ? 1f + margin : -margin;
                    else
                        viewportPosition.y = direction.y > 0f ? 1f + margin : -margin;

                    return camera.ViewportToWorldPoint(viewportPosition);
                }
            }

            float screenDistance = Mathf.Abs(direction.x) > 0f ? Screen.width : Screen.height;
            return startPosition + direction * (screenDistance + Configs.RocketBombScreenOvershoot);
        }

        private static float GetViewportOvershoot(Camera camera)
        {
            if (camera == null || Configs.RocketBombScreenOvershoot <= 0f)
                return 0f;

            float screenSize = Mathf.Max(Screen.width, Screen.height, 1f);
            return Configs.RocketBombScreenOvershoot / screenSize;
        }

        private static void ClearTrails(PooledParticle particle)
        {
            TrailRenderer[] trails = particle.GetComponentsInChildren<TrailRenderer>();
            for (int i = 0; i < trails.Length; i++)
                trails[i].Clear();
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
