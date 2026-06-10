using UnityEngine;
using DG.Tweening;
using System;

namespace Gazeus.DesafioMatch3
{
    public static class GenericAnimations
    {
        private static AnimationsConfigsSO _configs;
        public static AnimationsConfigsSO Configs
        {
            get
            {
                if (_configs == null)
                {
                    _configs = GameplayAnimations.Configs;
                    if (_configs == null)
                    {
                        Debug.LogError("[Gameplay Animations] Animations Configs is not set.");
                        return null;
                    }
                }
                return _configs;
            }
        }

        public static Tween PulseLoopMinMax(Transform target, float minScale = 0.8f, float maxScale = 1.2f, float duration = 0.5f, bool returnToOriginal = true, Vector3 returnScale = default)
        {
            Vector3 originalScale = target.localScale;

            Vector3 min = new(minScale, minScale, minScale);
            Vector3 max = new(maxScale, maxScale, maxScale);

            target.localScale = min;

            return target.DOScale(max, duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .OnComplete(() =>
                {
                    if (target == null || !returnToOriginal)
                        return;

                    if (returnScale == default)
                        returnScale = originalScale;

                    target.DOScale(returnScale, duration)
                        .SetEase(Ease.OutSine);
                });
        }
    }
}
