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
    }
}