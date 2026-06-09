using Gazeus.DesafioMatch3.Systems;
using Gazeus.DesafioMatch3.Views;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class UIBackgroundView : MonoBehaviour
    {
        [SerializeField] private Transform _root;

        private void Start()
        {
            if (_root == null)
                return;

            if (UISystem.CurrentScreen is UIGameplayView)
                UIAnimations.BackgroundTransition(_root, false, true);
        }

        private void OnEnable()
        {
            UISystem.OnScreenChanged += OnScreenChanged;
        }

        private void OnDisable()
        {
            UISystem.OnScreenChanged -= OnScreenChanged;
        }

        private void OnScreenChanged(UIScreenView screen)
        {
            if (screen == null)
                return;

            if (screen is UIGameplayView)
                UIAnimations.BackgroundTransition(_root, false);
            else
                UIAnimations.BackgroundTransition(_root, true);
        }
    }
}
