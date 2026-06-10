using Gazeus.DesafioMatch3.Systems;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class UIMenuView : UIScreenView
    {
        [SerializeField] private UIButtonView _playButton;

        protected override void OnInitialize()
        {
            BindEvents();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnbindEvents();
        }

        private void BindEvents()
        {
            if (_playButton != null)
                _playButton.OnClick += OnPlayClicked;
        }

        private void UnbindEvents()
        {
            if (_playButton != null)
                _playButton.OnClick -= OnPlayClicked;
        }

        private void OnPlayClicked()
        {
            UISystem.GameController.OnGameStartRequested?.Invoke();
        }
    }
}
