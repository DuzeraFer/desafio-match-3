using UnityEngine;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Gazeus.DesafioMatch3
{
    public enum ParticleType
    {
        Particle,
        FloatingText,
        Other
    }

    public static class Particles
    {
        private static readonly Dictionary<string, ParticlesSO> _particlesMap = new();
        private static readonly Dictionary<string, ParticlesSO> _floatingTextsMap = new();
        private static readonly Dictionary<string, ParticlesSO> _othersMap = new();

        private static int _particlesPerBatchCount = 10;
        private static bool _initialized;

        public static async void Initialize(ParticlesCatalogSO catalog, Transform parent)
        {
            if (_initialized) return;

            _particlesPerBatchCount = catalog.ParticlesPerBatchCount;

            foreach (ParticlesSO particle in catalog.Particles) _particlesMap[particle.Id] = particle;
            foreach (ParticlesSO floatingText in catalog.FloatingTexts) _floatingTextsMap[floatingText.Id] = floatingText;
            foreach (ParticlesSO other in catalog.Others) _othersMap[other.Id] = other;

            await InitializePoolsGradually(_particlesMap, parent);
            await InitializePoolsGradually(_floatingTextsMap, parent);
            await InitializePoolsGradually(_othersMap, parent);

            _initialized = true;
        }

        public static async UniTask InitializePoolsGradually(Dictionary<string, ParticlesSO> particlesMap, Transform parent)
        {
            foreach (ParticlesSO particle in particlesMap.Values)
            {
                if (particle.PooledParticle == null) continue;

                int startAmount = particle.PoolStartSize;

                particle.Pool = new ObjectPool<PooledParticle>()
                {
                    prefab = particle.PooledParticle,
                    initialSize = 0,
                    maxSize = particle.PoolMaxSize,
                    parent = parent
                };

                int created = 0;
                while (created < startAmount)
                {
                    int toCreate = Mathf.Min(_particlesPerBatchCount, startAmount - created);

                    for (int i = 0; i < toCreate; i++)
                        particle.Pool.WarmUp(1);

                    created += toCreate;

                    await UniTask.Yield();
                }
            }
        }

        public static void PlayParticle(string id, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
            => PlayParticle(GetParticleById(id), parent, position, scale, rotation, color);

        public static PooledParticle PlayGetParticle(string id, ParticleType type, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
        {
            return PlayGetParticle(GetParticleById(id, type), parent, position, scale, rotation, color);
        }

        public static void PlayParticle(ParticlesSO particle, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
        {
            if (particle == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle is null");
                return;
            }

            if (particle.PooledParticle == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' has no object assigned");
                return;
            }

            var obj = TryGet(particle, position, parent);
            if (obj == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' has no available instances in the pool");
                return;
            }

            if (particle.Type == ParticleType.Particle && color.HasValue)
            {
                if (particle.ApplyColorToChildrens)
                    ApplyColorToChildrens(obj, color.Value);
                else
                    ApplyColor(obj, color.Value);
            }

            SetTransform(particle, obj.transform, scale, rotation);
            ReleaseDelayed(particle, obj, particle.Duration);
        }

        public static PooledParticle PlayGetParticle(ParticlesSO particle, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
        {
            if (particle == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle is null");
                return null;
            }

            if (particle.PooledParticle == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' has no object assigned");
                return null;
            }

            var obj = TryGet(particle, position, parent);
            if (obj == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' has no available instances in the pool");
                return null;
            }

            if (particle.Type == ParticleType.Particle && color.HasValue)
            {
                if (particle.ApplyColorToChildrens)
                    ApplyColorToChildrens(obj, color.Value);
                else
                    ApplyColor(obj, color.Value);
            }

            SetTransform(particle, obj.transform, scale, rotation);
            return obj;
        }

        public static bool TryGetParticle(ParticlesSO particle, out PooledParticle instance, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
        {
            instance = PlayGetParticle(particle, parent, position, scale, rotation, color);
            return instance != null;
        }

        public static bool TryGetParticle(string id, ParticleType type, out PooledParticle instance, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null)
        {
            instance = PlayGetParticle(GetParticleById(id, type), parent, position, scale, rotation, color);
            return instance != null;
        }

        public static bool TryGetParticle<T>(ParticlesSO particle, out T instance, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null) where T : PooledParticle
        {
            instance = PlayGetParticle(particle, parent, position, scale, rotation, color) as T;
            return instance != null;
        }

        public static bool TryGetParticle<T>(string id, ParticleType type, out T instance, Transform parent = null, Vector3 position = default, Vector3 scale = default, Quaternion rotation = default
            , Color? color = null) where T : PooledParticle
        {
            instance = PlayGetParticle(GetParticleById(id, type), parent, position, scale, rotation, color) as T;
            return instance != null;
        }

        public static void Release(ParticlesSO particle, PooledParticle instance)
        {
            if (particle == null || instance == null) return;
            particle.Pool?.Release(instance);
        }

        public static void Release(string id, PooledParticle instance, ParticleType type = ParticleType.Particle)
        {
            if (instance == null) return;
            var so = GetParticleById(id, type);
            so?.Pool?.Release(instance);
        }

        public static async void ReleaseDelayed(ParticlesSO particle, PooledParticle instance, float delay)
        {
            if (particle == null || instance == null) return;
            await UniTask.Delay(TimeSpan.FromSeconds(delay));
            particle.Pool?.Release(instance);
        }

        public static ParticlesSO GetParticleById(string id, ParticleType type = ParticleType.Particle)
        {
            string formattedId = id.FormatId();

            if (!_initialized)
            {
                Debug.LogWarning($"[PARTICLES] Particles system not initialized!");
                return null;
            }

            switch (type)
            {
                case ParticleType.Particle:
                    if (!_particlesMap.TryGetValue(formattedId, out var particle))
                    {
                        Debug.LogWarning($"[PARTICLES] Particle '{id}' not found");
                        return null;
                    }
                    return particle;

                case ParticleType.FloatingText:
                    if (!_floatingTextsMap.TryGetValue(formattedId, out var floatingText))
                    {
                        Debug.LogWarning($"[PARTICLES] Floating Text '{id}' not found");
                        return null;
                    }
                    return floatingText;

                case ParticleType.Other:
                    if (!_othersMap.TryGetValue(formattedId, out var other))
                    {
                        Debug.LogWarning($"[PARTICLES] Other Particle '{id}' not found");
                        return null;
                    }
                    return other;

                default:
                    Debug.LogWarning($"[PARTICLES] Unknown ParticleType for '{id}'");
                    return null;
            }
        }

        public static PooledParticle TryGet(ParticlesSO particle, Vector3 position = default, Transform parent = null)
        {
            if (particle.Pool == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' has no pool initialized");
                return null;
            }

            PooledParticle pool;
            if (parent != null) pool = particle.Pool.Get(parent);
            else pool = particle.Pool.Get();

            if (pool == null)
            {
                Debug.LogWarning($"[PARTICLES] Particle '{particle.name}' pool is exhausted");
                return null;
            }

            if (position != default) pool.transform.position = position;
            else pool.transform.position = Vector3.zero;

            return pool;
        }

        public static void Release(ParticlesSO particle)
        {
            particle.Pool?.ReleaseAll();
        }

        public static async UniTask ReleaseDelayed(ParticlesSO particle, float delay)
        {
            if (particle == null) return;
            await UniTask.Delay(TimeSpan.FromSeconds(delay));
            particle.Pool?.ReleaseAll();
        }

        public static void ReleaseAll()
        {
            foreach (var particle in _particlesMap.Values)
                particle.Pool?.ReleaseAll();

            foreach (var floatingText in _floatingTextsMap.Values)
                floatingText.Pool?.ReleaseAll();

            foreach (var other in _othersMap.Values)
                other.Pool?.ReleaseAll();
        }

        private static void SetTransform(ParticlesSO particlesSO, Transform target, Vector3 scale = default, Quaternion rotation = default)
        {
            scale = scale == default ? Vector3.one : scale;
            target.localScale = scale;
            target.rotation = rotation;

            SetTransformOffsets(target, particlesSO);
        }

        private static void SetTransformOffsets(Transform target, ParticlesSO particlesSO)
        {
            target.localPosition += particlesSO.Position;
            target.localScale += particlesSO.Scale;
            target.localRotation *= Quaternion.Euler(particlesSO.Rotation);
        }

        private static void ApplyColor(PooledParticle obj, Color color)
        {
            if (!obj.TryGetComponent<ParticleSystem>(out var ps))
                return;

            var main = ps.main;
            main.startColor = color;
        }

        private static void ApplyColor(GameObject obj, Color color)
        {
            if (!obj.TryGetComponent<ParticleSystem>(out var ps))
                return;

            var main = ps.main;
            main.startColor = color;
        }


        private static void ApplyColorToChildrens(PooledParticle obj, Color color)
        {
            for (int i = 0; i < obj.transform.childCount; i++)
            {
                if (obj.transform.GetChild(i) == null)
                    continue;

                ApplyColor(obj.transform.GetChild(i).gameObject, color);
            }
        }

        public static string FormatId(this string id) => id.ToUpper().Replace(" ", "_");
    }
}
