using DG.Tweening;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
[CreateAssetMenu(fileName = "Animations Configs", menuName = "Visual/Animations/AnimationsConfigSO")]
    public class AnimationsConfigsSO : ScriptableObject
    {
        #region UI Animation Settings
        [Header("Button Click Settings")]
        [SerializeField, Range(0, 1)] private float _buttonClickDuration = 0.2f;
        [SerializeField, Range(0, 1)] private float _buttonClickScale = 0.94f;
        [SerializeField] private Ease _buttonClickEase = Ease.InOutQuad;

        public float ButtonClickDuration => _buttonClickDuration;
        public float ButtonClickScale => _buttonClickScale;
        public Ease ButtonClickEase => _buttonClickEase;

        [Header("Button Deny Settings")]
        [SerializeField, Range(0, 1)] private float _buttonDenyDuration = 0.15f;
        [SerializeField, Range(0, 50)] private float _buttonDenyShakeMagnitude = 0.1f;
        [SerializeField] private Ease _buttonDenyEase = Ease.InOutQuad;

        public float ButtonDenyDuration => _buttonDenyDuration;
        public float ButtonDenyShakeMagnitude => _buttonDenyShakeMagnitude;
        public Ease ButtonDenyEase => _buttonDenyEase;

        [Header("Background Transition Settings")]
        [SerializeField, Range(0, 2)] private float _backgroundInScale = 1.0f;
        [SerializeField, Range(0, 1)] private float _backgroundInDuration = 0.3f;
        [SerializeField] private Ease _backgroundInEase = Ease.InOutQuad;
        [Space]
        [SerializeField, Range(0, 2)] private float _backgroundOutScale = 1.2f;
        [SerializeField, Range(0, 1)] private float _backgroundOutDuration = 0.3f;
        [SerializeField] private Ease _backgroundOutEase = Ease.InOutQuad;

        public float BackgroundInScale => _backgroundInScale;
        public float BackgroundInDuration => _backgroundInDuration;
        public Ease BackgroundInEase => _backgroundInEase;
        
        public float BackgroundOutScale => _backgroundOutScale;
        public float BackgroundOutDuration => _backgroundOutDuration;
        public Ease BackgroundOutEase => _backgroundOutEase;

        [Header("Show and Hide Settings")]
        [Header("Alpha")]
        [SerializeField] private float _alphaShowDuration = 0.3f;
        [SerializeField] private Ease _alphaShowEase = Ease.OutBack;
        [Space]
        [SerializeField] private float _alphaHideDuration = 0.2f;
        [SerializeField] private Ease _alphaHideEase = Ease.InBack;

        public float AlphaShowDuration => _alphaShowDuration;
        public Ease AlphaShowEase => _alphaShowEase;
        public float AlphaHideDuration => _alphaHideDuration;
        public Ease AlphaHideEase => _alphaHideEase;

        [Header("Scale")]
        [SerializeField] private float _scaleShowDuration = 0.3f;
        [SerializeField] private Ease _scaleShowEase = Ease.OutBack;
        [Space]
        [SerializeField] private float _scaleHideDuration = 0.2f;
        [SerializeField] private Ease _scaleHideEase = Ease.InBack;

        public float ScaleShowDuration => _scaleShowDuration;
        public Ease ScaleShowEase => _scaleShowEase;
        public float ScaleHideDuration => _scaleHideDuration;
        public Ease ScaleHideEase => _scaleHideEase;

        [Space]
        [Header("Wipe")]
        [SerializeField] private float _wipeShowDuration = 0.3f;
        [SerializeField] private AnimationCurve _wipeShowEase = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [Space]
        [SerializeField] private float _wipeHideDuration = 0.2f;
        [SerializeField] private AnimationCurve _wipeHideEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

        public float WipeShowDuration => _wipeShowDuration;
        public AnimationCurve WipeShowEase => _wipeShowEase;
        public float WipeHideDuration => _wipeHideDuration;
        public AnimationCurve WipeHideEase => _wipeHideEase;
        #endregion

        #region Tile Animations Settings
        [Header("Tile Creation Settings")]
        [SerializeField, Range(0, 1)] private float _tileCreateStartScale = 0f;
        [SerializeField, Range(0, 2)] private float _tileCreateEndScale = 1f;
        [SerializeField, Range(0, 1)] private float _tileCreateScaleDuration = 0.2f;
        [SerializeField] private AnimationCurve _tileCreateScaleEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

        public float TileCreateStartScale => _tileCreateStartScale;
        public float TileCreateEndScale => _tileCreateEndScale;
        public float TileCreateScaleDuration => _tileCreateScaleDuration;
        public AnimationCurve TileCreateScaleEase => _tileCreateScaleEase;

        [Header("Tile Movement Settings")]
        [SerializeField, Range(0, 1)] private float _tileMoveDuration = 0.3f;
        [SerializeField] private Ease _tileMoveEase = Ease.Unset;

        public float TileMoveDuration => _tileMoveDuration;
        public Ease TileMoveEase => _tileMoveEase;

        [Header("Tile Match Settings")]
        [SerializeField, Range(0, 1)] private float _tileMatchMergeDuration = 0.2f;
        [SerializeField] private Ease _tileMatchMergeEase = Ease.InQuad;
        [Space]
        [SerializeField, Range(0, 2)] private float _tileMatchDestroyScale = 0f;
        [SerializeField, Range(0, 1)] private float _tileMatchDestroyScaleDuration = 0.2f;
        [SerializeField] private AnimationCurve _tileMatchDestroyScaleEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

        public float TileMatchMergeDuration => _tileMatchMergeDuration;
        public Ease TileMatchMergeEase => _tileMatchMergeEase;
        public float TileMatchDestroyScale => _tileMatchDestroyScale;
        public float TileMatchDestroyScaleDuration => _tileMatchDestroyScaleDuration;
        public AnimationCurve TileMatchDestroyScaleEase => _tileMatchDestroyScaleEase;

        [Header("Tile Match Special Settings")]
        [SerializeField] private ParticlesSO _specialMatchProjectileSO;
        [SerializeField] private ParticlesSO _specialMatchHitSO;
        [SerializeField, Range(0.1f, 2f)] private float _scoreMatchParticlePathDuration = 0.65f;
        [SerializeField] private AnimationCurve _scoreMatchParticlePathEase = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField, Range(-5f, 5f)] private float _scoreMatchParticlePathXOffset = 0;
        [SerializeField, Range(-100f, 100f)] private float _scoreMatchParticlePathYOffset = 0;
        [SerializeField, Range(0.05f, 1f)] private float _scoreFrameShakeDuration = 0.25f;
        [SerializeField] private Vector3 _scoreFrameShakeStrength = new(0f, 0f, 2f);

        public ParticlesSO SpecialMatchProjectileSO => _specialMatchProjectileSO;
        public ParticlesSO SpecialMatchHitSO => _specialMatchHitSO;

        public float ScoreMatchParticlePathDuration => _scoreMatchParticlePathDuration;
        public AnimationCurve ScoreMatchParticlePathEase => _scoreMatchParticlePathEase;
        public float ScoreMatchParticlePathXOffset => _scoreMatchParticlePathXOffset;
        public float ScoreMatchParticlePathYOffset => _scoreMatchParticlePathYOffset;

        public float ScoreFrameShakeDuration => _scoreFrameShakeDuration;
        public Vector3 ScoreFrameShakeStrength => _scoreFrameShakeStrength;

        [Header("Slot Selection Settings")]
        [SerializeField, Range(0, 1)] private float _slotSelectionScaleInDuration = 0.18f;
        [SerializeField] private Ease _slotSelectionScaleInEase = Ease.OutBack;
        [SerializeField, Range(0, 1)] private float _slotSelectionScaleOutDuration = 0.12f;
        [SerializeField] private Ease _slotSelectionScaleOutEase = Ease.InBack;
        [SerializeField, Range(0, 2)] private float _slotSelectionMinScale = 1.0f;
        [SerializeField, Range(0, 2)] private float _slotSelectionMaxScale = 1.08f;
        [SerializeField, Range(0, 2)] private float _slotSelectionPulseDuration = 0.45f;

        public float SlotSelectionScaleInDuration => _slotSelectionScaleInDuration;
        public Ease SlotSelectionScaleInEase => _slotSelectionScaleInEase;
        public float SlotSelectionScaleOutDuration => _slotSelectionScaleOutDuration;
        public Ease SlotSelectionScaleOutEase => _slotSelectionScaleOutEase;
        public float SlotSelectionMinScale => _slotSelectionMinScale;
        public float SlotSelectionMaxScale => _slotSelectionMaxScale;
        public float SlotSelectionPulseDuration => _slotSelectionPulseDuration;
        #endregion

        #region Score Animations Settings
        [Header("Score Selection Settings")]
        [SerializeField] private ParticlesSO _textFeedbackSO;
        [SerializeField] private Vector2 _scoreStrengthMultiplierRange = new(0.5f, 1f);
        [SerializeField] private Vector2Int _scoreInvLerpRange = new(3, 6);
        [Space]
        [SerializeField] private float _scorePunchDuration;
        [SerializeField] private Vector2 _scorePunchStrengthRange;
        [SerializeField] private float _scoreShakeDuration;
        [SerializeField] private Vector2 _scoreShakeStrengthRange;
        
        public ParticlesSO TextFeedbackSO => _textFeedbackSO;
        public Vector2 ScoreStrengthMultiplierRange => _scoreStrengthMultiplierRange;
        public Vector2Int ScoreInvLerpRange => _scoreInvLerpRange;
        
        public float ScorePunchDuration => _scorePunchDuration;
        public Vector2 ScorePunchStrengthRange => _scorePunchStrengthRange;
        public float ScoreShakeDuration => _scoreShakeDuration;
        public Vector2 ScoreShakeStrengthRange => _scoreShakeStrengthRange;
        #endregion

        #region Bomb Animations Settings
        [Header("Bomb Rocket Settings")]
        [SerializeField, Range(0.1f, 2f)] private float _rocketBombMoveDuration = 0.45f;
        [SerializeField] private Ease _rocketBombMoveEase = Ease.InQuad;
        [SerializeField, Range(0f, 100f)] private float _rocketBombScreenOvershoot = 50f;

        public float RocketBombMoveDuration => _rocketBombMoveDuration;
        public Ease RocketBombMoveEase => _rocketBombMoveEase;
        public float RocketBombScreenOvershoot => _rocketBombScreenOvershoot;
        #endregion
    }
}
