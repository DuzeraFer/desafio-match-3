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
        [SerializeField] private Sprite _sprite;
        [SerializeField] private ParticlesSO _matchParticle;
        [Space]
        [SerializeField] private int _matchesToSpawn = 0;

        public Item Item => _item;
        public int ID => _id;
        public Color Color => _color;
        public Sprite Sprite => _sprite;
        public ParticlesSO MatchParticle => _matchParticle;

        public bool Special => _matchesToSpawn >= 3;
        public int MatchesToSpawn => _matchesToSpawn;
    }
}
