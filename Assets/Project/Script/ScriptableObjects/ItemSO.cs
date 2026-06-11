using Gazeus.DesafioMatch3.Views;
using UnityEngine;

namespace Gazeus.DesafioMatch3.ScriptableObjects
{
    [CreateAssetMenu(fileName = "ItemSO", menuName = "Gameplay/Item SO")]
    public class ItemSO : ScriptableObject
    {
        [SerializeField] private Item _item;
        [SerializeField] private int _id;
        [SerializeField] private Color _color;
        [SerializeField] private ParticlesSO _matchParticle;
        [Space]
        [SerializeField] private SpawnRule _spawnRule = SpawnRule.None;

        public Item Item => _item;
        public int ID => _id;
        public Color Color => _color;
        public ParticlesSO MatchParticle => _matchParticle;

        public bool Special => _spawnRule != SpawnRule.None;
        public SpawnRule SpawnRule => _spawnRule;
    }

    public enum SpawnRule
    {
        None,
        MatchSquare,
        Match4X,
        Match4Y
    }
}
