using Gazeus.DesafioMatch3.Systems;
using Gazeus.DesafioMatch3.Models;
using TMPro;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class UIGameplayView : UIScreenView
    {
        [Header("Unique Settings")]
        [SerializeField] private UIButtonView _settingsButton;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private RectTransform _scoreFrame;
        [SerializeField, Min(1)] private int _largeMatchMinCount = 5;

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

            if (UISystem.GameController == null)
                return;

            if (UISystem.GameController.Score != null)
                UISystem.GameController.Score.OnScoreChanged += SetScore;

            UISystem.GameController.OnMatch += OnMatch;
        }

        private void UnbindEvents()
        {
            if (_settingsButton != null)
                _settingsButton.OnClick -= OnSettingsClicked;

            if (UISystem.GameController == null)
                return;

            if (UISystem.GameController.Score != null)
                UISystem.GameController.Score.OnScoreChanged -= SetScore;

            UISystem.GameController.OnMatch -= OnMatch;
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

        private void OnMatch(BoardSequence boardSequence)
        {
            if (_scoreFrame == null)
                return;
                
            if (!ShouldPlayLargeMatchParticle(boardSequence))
                return;

            Vector3 matchPosition = GetMatchWorldPosition(boardSequence);
            TileAnimations.ScoreMatchParticleAnimation(matchPosition, boardSequence, _scoreFrame);
        }

        private void ResetTextTransforms()
        {
            if (_scoreText == null)
                return;

            _scoreText.transform.localScale = _textInitialScale;
            _scoreText.transform.localRotation = _textInitialRotation;
        }

        private bool ShouldPlayLargeMatchParticle(BoardSequence boardSequence)
        {
            return boardSequence != null
                && ((boardSequence.SpecialTiles != null && boardSequence.SpecialTiles.Count > 0)
                    || (boardSequence.MatchedPosition != null && boardSequence.MatchedPosition.Count >= _largeMatchMinCount));
        }

        private Vector3 GetMatchWorldPosition(BoardSequence boardSequence)
        {
            Vector2 matchPosition = boardSequence.MatchCenterPosition;
            if (boardSequence.SpecialTiles != null && boardSequence.SpecialTiles.Count > 0)
                matchPosition = boardSequence.SpecialTiles[0].Position;

            BoardView boardView = UISystem.GameController.BoardView;
            return boardView != null ? boardView.GetTileWorldPosition(matchPosition) : transform.position;
        }
    }
}
