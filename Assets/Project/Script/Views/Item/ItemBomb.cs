using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class ItemBomb : Item
    {
        [SerializeField] private bool _isRocket;
        [SerializeField] private Vector3 _direction;

        private int _id;
        private Color _color = Color.white;
        private ItemSO _data;

        public override ItemSO Data => _data;
        public override int ID => _id;
        public override Color Color => _color;
        public int MatchesToSpawn => _data != null ? _data.MatchesToSpawn : 0;

        public override void Initialize(ItemSO data)
        {
            if (data == null)
                return;

            _data = data;
            _id = data.ID;
            _color = data.Color;
            
            if (_data.Sprite != null)
            {
                _sprite = _data.Sprite;
                _image.sprite = _sprite;
            }
        }

        public override void OnMatch()
        {
            if (_data == null || _data.MatchParticle == null)
                return;

            CameraAnimations.ShakeMedium();

            if (_isRocket)
            {
                TileAnimations.RocketBombAnimation(_data.MatchParticle, transform.position, _direction);
                TileAnimations.RocketBombAnimation(_data.MatchParticle, transform.position, -_direction);
                return;
            }

            Particles.PlayParticle(_data.MatchParticle, position: transform.position, color: _color);
        }
    }
}
