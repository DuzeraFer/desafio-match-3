using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class TrailObject : MonoBehaviour
    {
        [SerializeField] private TrailRenderer[] _trails;
        [SerializeField] private ParticleSystem[] _particles;

        public void SetEnabled(bool value)
        {
            SetTrails(value);
            SetParticles(value);
        }

        public void SetSize(float size)
        {
            if (_trails.Length > 0 && _trails != null)
            {
                foreach (var trail in _trails)
                {
                    if (trail == null)
                        continue;

                    trail.widthMultiplier = size;
                }
            }

            if (_particles.Length > 0 && _particles != null)
            {
                foreach (var ps in _particles)
                {
                    if (ps == null)
                        continue;

                    var shape = ps.shape;
                    shape.radius = size * 0.5f;
                }
            }
        }

        public void SetColors(Color color)
        {
            if (_trails.Length > 0 && _trails != null)
            {
                foreach (var trail in _trails)
                {
                    if (trail == null)
                        continue;

                    trail.startColor *= color;
                    trail.endColor *= color;
                }
            }

            if (_particles.Length > 0 && _particles != null)
            {
                foreach (var ps in _particles)
                {
                    if (ps == null)
                        continue;

                    var main = ps.main;

                    ParticleSystem.MinMaxGradient baseColor = main.startColor;
                    baseColor.colorMin *= color;
                    baseColor.colorMax *= color;

                    main.startColor = baseColor;
                }
            }
        }

        private void SetTrails(bool value)
        {
            if (_trails.Length == 0 || _trails == null)
                return;

            foreach (var trail in _trails)
            {
                if (trail == null)
                    continue;

                trail.emitting = value;
            }
        }

        private void SetParticles(bool value)
        {
            if (_particles.Length == 0 || _particles == null)
                return;

            foreach (var ps in _particles)
            {
                if (ps == null)
                    continue;

                if (value)
                    ps.Play();
                else
                    ps.Stop();
            }
        }

        [ContextMenu("Get References")]
        private void GetReferences()
        {
            _trails = GetComponentsInChildren<TrailRenderer>(true);
            _particles = GetComponentsInChildren<ParticleSystem>(true);
        }
    }
}
