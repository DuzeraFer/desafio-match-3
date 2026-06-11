using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class ItemBomb : Item
    {
        private int _id;
        private Color _color = Color.white;
        private ItemSO _data;

        public override ItemSO Data => _data;
        public override int ID => _id;
        public override Color Color => _color;
        public SpawnRule SpawnRule => _data != null ? _data.SpawnRule : SpawnRule.None;

        public override void Initialize(ItemSO data)
        {
            if (data == null)
                return;

            _data = data;
            _id = data.ID;
            _color = data.Color;
        }

        public override void OnMatch()
        {
            if (_data != null && _data.MatchParticle != null)
                Particles.PlayParticle(_data.MatchParticle, position: transform.position, color: _color);
        }
    }
}
