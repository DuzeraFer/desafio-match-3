using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class ItemSimple : Item
    {
        [Space]
        [SerializeField] private TrailObject _trail;
        [SerializeField] private ParticleSystem _glowVfx;

        private int _id;
        private Color _color = Color.white;
        private ItemSO _data;

        public override ItemSO Data => _data;
        public override int ID => _id;
        public override Color Color => _color;

        private void Awake()
        {
            SetTrailEnabled(false);
        }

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

        public override void OnSpawn()
        {
            SetTrailEnabled(false);
        }

        public override void OnMoving()
        {
            SetTrailEnabled(true, _color);
        }

        public override void OnMatch()
        {
            if (_data != null && _data.MatchParticle != null)
                Particles.PlayParticle(_data.MatchParticle, position: transform.position, color: _color);

            if (_glowVfx != null)
            {
                var main = _glowVfx.main;
                main.startColor = _color;

                _glowVfx.Play();
            }

            CameraAnimations.ShakeWeak();
        }

        private void SetTrailEnabled(bool enabled, Color color = default)
        {
            if (_trail == null)
                return;

            _trail.SetEnabled(enabled);

            if (color != default)
                _trail.SetColors(color);
        }
    }
}
