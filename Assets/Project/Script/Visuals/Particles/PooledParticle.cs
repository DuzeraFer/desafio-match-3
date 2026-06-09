using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class PooledParticle : Pooled<PooledParticle>
    {
        private ParticleSystem _particleSystem;

        void Awake()
        {
            if (TryGetComponent<ParticleSystem>(out var ps))
                _particleSystem = ps;
        }
        
        public override void OnSpawn()
        {
            if (_particleSystem != null) _particleSystem.Play();
        }

        public override void OnDespawn()
        {
            if (_particleSystem != null) _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}