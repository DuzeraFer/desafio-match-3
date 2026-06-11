using System.Collections.Generic;
using Gazeus.DesafioMatch3.Views;
using UnityEngine;

namespace Gazeus.DesafioMatch3.ScriptableObjects
{
    [CreateAssetMenu(fileName = "TilePrefabRepository", menuName = "Gameplay/TilePrefabRepository")]
    public class TilePrefabRepository : ScriptableObject
    {
        [SerializeField] private TileSpotView _tileSpotPrefab;
        [SerializeField] private ItemSO[] _itemsList;

        public TileSpotView TileSpotPrefab => _tileSpotPrefab;
        public ItemSO[] ItemsList => _itemsList;

        public GameObject CreateItem(int itemIndex)
        {
            if (_itemsList == null || itemIndex < 0 || itemIndex >= _itemsList.Length)
            {
                Debug.LogError($"[{nameof(TilePrefabRepository)}] Invalid item index '{itemIndex}'.", this);
                return null;
            }

            ItemSO itemData = _itemsList[itemIndex];
            if (itemData == null || itemData.Item == null)
            {
                Debug.LogError($"[{nameof(TilePrefabRepository)}] Missing item setup for index '{itemIndex}'.", this);
                return null;
            }

            Item item = Instantiate(itemData.Item);
            item.Initialize(itemData);
            item.OnSpawn();

            return item.gameObject;
        }
    }
}
