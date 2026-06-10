using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class AnimationsInitializer : MonoBehaviour
    {
        [SerializeField] private AnimationsConfigsSO _animationsConfigsSO;

        private void Awake()
        {
            if (_animationsConfigsSO == null)
            {
                Debug.LogError("Animations Configs SO is not assigned in the inspector.");
                return;
            }

            GameplayAnimations.Initialize(_animationsConfigsSO);
        }
    }
}
