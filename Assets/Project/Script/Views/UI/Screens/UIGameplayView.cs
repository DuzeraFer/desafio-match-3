using Gazeus.DesafioMatch3.Systems;
using TMPro;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class UIGameplayView : UIScreenView
    {
        [Header("Unique Settings")]
        [SerializeField] private UIButtonView _settingsButton;
        [SerializeField] private TextMeshProUGUI _scoreText;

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
            if (_settingsButton != null)
                _settingsButton.OnClick += OnSettingsClicked;

            if (UISystem.GameController.Score != null)
                UISystem.GameController.Score.OnScoreChanged += SetScore;

            UISystem.GameController.OnGameStarted += () => UISystem.ShowScreen(this);
        }

        private void UnbindEvents()
        {
            if (_settingsButton != null)
                _settingsButton.OnClick -= OnSettingsClicked;

            if (UISystem.GameController.Score != null)
                UISystem.GameController.Score.OnScoreChanged -= SetScore;

            UISystem.GameController.OnGameStarted += () => UISystem.ShowScreen(this);
        }

        private void SetScore(int score)
        {
            if (_scoreText == null)
                return;

            _scoreText.text = score.ToString();
        }

        private void OnSettingsClicked()
        {
            UISystem.ShowPopup("Settings");
        }
    }
}
