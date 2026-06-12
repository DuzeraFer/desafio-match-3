using System.Collections.Generic;
using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Core
{
    public class BoardTileRules
    {
        private const int DefaultNormalTileTypesCount = 4;

        private readonly List<int> _normalTileTypes = new();
        private readonly Dictionary<int, List<int>> _specialTileTypesByMatchCount = new();
        private readonly Dictionary<int, Color> _tileColorsByType = new();
        private readonly HashSet<int> _matchableTileTypes = new();
        private readonly HashSet<int> _specialTileTypes = new();

        public IReadOnlyList<int> NormalTileTypes => _normalTileTypes;

        public void Configure(ItemSO[] itemsList)
        {
            _normalTileTypes.Clear();
            _specialTileTypesByMatchCount.Clear();
            _tileColorsByType.Clear();
            _matchableTileTypes.Clear();
            _specialTileTypes.Clear();

            if (itemsList != null)
            {
                for (int i = 0; i < itemsList.Length; i++)
                {
                    ItemSO item = itemsList[i];
                    if (item == null)
                        continue;

                    _tileColorsByType[i] = item.Color;

                    if (item.Special)
                    {
                        AddSpecialTileType(item.MatchesToSpawn, i);
                        _specialTileTypes.Add(i);
                        continue;
                    }

                    if (_normalTileTypes.Count >= DefaultNormalTileTypesCount)
                        continue;

                    _normalTileTypes.Add(i);
                    _matchableTileTypes.Add(i);
                }
            }

            if (_normalTileTypes.Count > 0)
                return;

            for (int i = 0; i < DefaultNormalTileTypesCount; i++)
            {
                _normalTileTypes.Add(i);
                _matchableTileTypes.Add(i);
            }
        }

        public bool IsMatchableTileType(int tileType)
        {
            return _matchableTileTypes.Contains(tileType);
        }

        public bool IsSpecialTileType(int tileType)
        {
            return _specialTileTypes.Contains(tileType);
        }

        public Color GetTileColor(int tileType)
        {
            return _tileColorsByType.TryGetValue(tileType, out Color color) ? color : Color.white;
        }

        public int GetRandomNormalTileType()
        {
            return _normalTileTypes[Random.Range(0, _normalTileTypes.Count)];
        }

        public bool TryGetRandomSpecialTileType(int matchCount, out int tileType)
        {
            tileType = -1;

            if (!_specialTileTypesByMatchCount.TryGetValue(matchCount, out List<int> tileTypes)
                || tileTypes.Count == 0)
                return false;

            tileType = tileTypes[Random.Range(0, tileTypes.Count)];
            return true;
        }

        private void AddSpecialTileType(int matchCount, int tileType)
        {
            if (!_specialTileTypesByMatchCount.TryGetValue(matchCount, out List<int> tileTypes))
            {
                tileTypes = new List<int>();
                _specialTileTypesByMatchCount.Add(matchCount, tileTypes);
            }

            tileTypes.Add(tileType);
        }
    }
}
