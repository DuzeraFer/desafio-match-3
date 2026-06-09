using Gazeus.DesafioMatch3.Systems;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class UISettingsView : UIScreenView
    {
        [Header("Unique Settings")]
        [SerializeField] private UIButtonView _closeButton;
        [SerializeField] private UIButtonView _restartButton;
        [SerializeField] private UIButtonView _menuButton;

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
            if (_closeButton != null)
                _closeButton.OnClick += OnCloseClicked;

            if (_restartButton != null)
                _restartButton.OnClick += OnRestartClicked;

            if (_menuButton != null)
                _menuButton.OnClick += OnMenuClicked;
        }

        private void UnbindEvents()
        {
            if (_closeButton != null)
                _closeButton.OnClick -= OnCloseClicked;

            if (_restartButton != null)
                _restartButton.OnClick -= OnRestartClicked;

            if (_menuButton != null)
                _menuButton.OnClick -= OnMenuClicked;
        }

        private void OnCloseClicked()
        {
            UISystem.HidePopup(this);
        }

        private void OnRestartClicked()
        {
            UISystem.GameController.OnGameRestartRequested?.Invoke();
            UISystem.HidePopup(this);
        }

        private void OnMenuClicked()
        {
            UISystem.GameController.OnGameFinishRequested?.Invoke();
            UISystem.HidePopup(this);
        }
    }
}
