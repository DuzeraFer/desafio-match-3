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
        private readonly HashSet<int> _matchableTileTypes = new();

        public IReadOnlyList<int> NormalTileTypes => _normalTileTypes;

        public void Configure(ItemSO[] itemsList)
        {
            _normalTileTypes.Clear();
            _specialTileTypesByMatchCount.Clear();
            _matchableTileTypes.Clear();

            if (itemsList != null)
            {
                for (int i = 0; i < itemsList.Length; i++)
                {
                    ItemSO item = itemsList[i];
                    if (item == null)
                        continue;

                    if (item.Special)
                    {
                        AddSpecialTileType(item.MatchesToSpawn, i);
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
