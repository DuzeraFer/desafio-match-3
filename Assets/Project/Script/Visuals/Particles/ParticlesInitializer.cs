using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gazeus.DesafioMatch3
{
    public class ParticlesInitializer : MonoBehaviour
    {
        [SerializeField] private ParticlesCatalogSO _config;

        void Awake() =>  Particles.Initialize(_config, transform);

        private void OnEnable()
        {
            SceneManager.sceneUnloaded += ReleasePools;
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
#endif
        }

        private void OnDisable()
        {
            SceneManager.sceneUnloaded -= ReleasePools;
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= HandlePlayModeStateChanged;
#endif
            ReleasePools();
        }

        private void OnDestroy()
        {
            SceneManager.sceneUnloaded -= ReleasePools;
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= HandlePlayModeStateChanged;
#endif
            ReleasePools();
        }

        private void ReleasePools(Scene scene)
        {
            Particles.ReleaseAll();
        }

        private void ReleasePools()
        {
            Particles.ReleaseAll();
        }

#if UNITY_EDITOR
        private void HandlePlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode) return;

            ReleasePools();
            DestroyAllPoolChildrenImmediate();
        }

        private void DestroyAllPoolChildrenImmediate()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
#endif
    }
}