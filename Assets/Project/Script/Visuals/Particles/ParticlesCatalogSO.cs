using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    [CreateAssetMenu(fileName = "Particles Catalog", menuName = "Visual/Particles/Particles Catalog")]
    public class ParticlesCatalogSO : ScriptableObject
    {   
        [Header("Performance Settings")]
        [SerializeField, Range(1, 50)] private int _particlesPerBatchCount = 10;

        [HideInInspector] public string particlesFolder;
        [HideInInspector] public string floatingTextsFolder;
        [HideInInspector] public string othersFolder;
        
        public ParticlesSO[] Particles;
        public ParticlesSO[] FloatingTexts;
        public ParticlesSO[] Others;

        public int ParticlesPerBatchCount => _particlesPerBatchCount;
    }
}
