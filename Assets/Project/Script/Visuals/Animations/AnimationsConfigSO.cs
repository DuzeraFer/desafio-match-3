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
        #endregion

        #region Tile Animations Settings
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
    }
}
