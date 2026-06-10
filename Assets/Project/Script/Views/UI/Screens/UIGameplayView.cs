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

        private Vector3 _textInitialScale;
        private Quaternion _textInitialRotation;

        protected override void OnInitialize()
        {
            BindEvents();

            if (_scoreText == null)
                return;

            _textInitialScale = _scoreText.transform.localScale;
            _textInitialRotation = _scoreText.transform.localRotation;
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
        }

        private void UnbindEvents()
        {
            if (_settingsButton != null)
                _settingsButton.OnClick -= OnSettingsClicked;

            if (UISystem.GameController.Score != null)
                UISystem.GameController.Score.OnScoreChanged -= SetScore;
        }

        private void SetScore(int score)
        {
            if (_scoreText == null)
                return;

            UIAnimations.TextPunchAnimation(_scoreText.transform, score, () =>
            {
                ResetTextTransforms();
            });

            _scoreText.text = score.ToString();
        }

        private void OnSettingsClicked()
        {
            _ = UISystem.ShowPopup("Settings");
        }

        private void ResetTextTransforms()
        {
            if (_scoreText == null)
                return;

            _scoreText.transform.localScale = _textInitialScale;
            _scoreText.transform.localRotation = _textInitialRotation;
        }
    }
}
