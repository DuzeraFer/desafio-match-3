using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    [CreateAssetMenu(fileName = "Empty Particle SO", menuName = "Visual/Particles/Empty Particle SO")]
    public class ParticlesSO : ScriptableObject
    {
        #region Main
        [Header("Main Settings")]
        [SerializeField] private ParticleType _type = ParticleType.Particle;

        [SerializeField] private PooledParticle _pooledParticle;
        [SerializeField] private float _duration;
        [SerializeField] private bool _applyColorToChildrens = false;
        #endregion
    
        #region Transform
        [Space(5)]
        [Header("Transform Settings")]
        [SerializeField] private Vector3 _position = Vector3.zero;
        [SerializeField] private Vector3 _rotation = Vector3.zero;
        [SerializeField] private Vector3 _scale = Vector3.zero;
        #endregion

        #region Settings
        [Space(5)]
        [Header("Settings")]
        [SerializeField] private int _poolStartSize = 25;
        [SerializeField] private int _poolMaxSize = 100;

        [SerializeField] private string _id;

        #region Floating Text
        [Space(5)]
        [Header("Floating Text Settings")]
        [SerializeField] private Vector2 _rangeX = new(-1f, 1f);
        [SerializeField] private Vector2 _rangeY = new(1f, 2f);
        [SerializeField, Range(0f, 90f)] private float _maxDirectionRotationZ = 25f;
        [SerializeField, Range(0.1f, 1f)] private float _durationMoveUp = 0.5f;
        [SerializeField, Range(0.1f, 1f)] private float _durationDisappear = 0.5f;
        #endregion
        #endregion

        #region Properties
        public ParticleType Type => _type;

        public PooledParticle PooledParticle => _pooledParticle;
        public float Duration => _duration;
        public bool ApplyColorToChildrens => _applyColorToChildrens;

        public Vector2 RangeX => _rangeX;
        public Vector2 RangeY => _rangeY;
        public float MaxDirectionRotationZ => _maxDirectionRotationZ;
        public float DurationMoveUp => _durationMoveUp;
        public float DurationDisappear => _durationDisappear;

        public Vector3 Position => _position;
        public Vector3 Rotation => _rotation;
        public Vector3 Scale => _scale;

        public ObjectPool<PooledParticle> Pool { get; set; }
        public int PoolStartSize => _poolStartSize;
        public int PoolMaxSize => _poolMaxSize;

        public string Id => _id;
        #endregion
    }
}
