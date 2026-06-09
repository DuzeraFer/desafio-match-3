using UnityEngine;
using Gazeus.DesafioMatch3.Views;

namespace Gazeus.DesafioMatch3.ScriptableObjects
{
    [CreateAssetMenu(fileName = "TilePrefabRepository", menuName = "Gameplay/TilePrefabRepository")]
    public class TilePrefabRepository : ScriptableObject
    {
        [SerializeField] private TileSpotView _tileSpotPrefab;
        [SerializeField] private GameObject[] _tileTypePrefabList;
        [SerializeField] private Sprite[] _slotVisuals;

        public TileSpotView TileSpotPrefab => _tileSpotPrefab;
        public GameObject[] TileTypePrefabList => _tileTypePrefabList;
        public Sprite[] SlotVisuals => _slotVisuals;
    }
}
