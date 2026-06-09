using UnityEngine;
using DG.Tweening;
using System;

namespace Gazeus.DesafioMatch3
{
    public static class UIAnimations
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

        public static void ButtonClickAnimation(Transform target, Action onComplete = null, bool ignoreTimeScale = false)
        {
            if (target == null)
                return;
                
            Vector3 originalScale = target.localScale;
            Vector3 targetScale = originalScale * Configs.ButtonClickScale;

            target.DOScale(targetScale, Configs.ButtonClickDuration / 2)
                .SetEase(Configs.ButtonClickEase)
                .SetUpdate(ignoreTimeScale)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(() =>
            {
                target.localScale = originalScale;
                onComplete?.Invoke();
            });
        }

        public static void ButtonDenyAnimation(Transform target, Action onComplete = null, bool ignoreTimeScale = false)
        {
            if (target == null)
                return;

            target.DOShakeRotation(Configs.ButtonDenyDuration, new Vector3(0, 0, Configs.ButtonDenyShakeMagnitude))
                .SetEase(Configs.ButtonDenyEase)
                .SetUpdate(ignoreTimeScale)
                .OnComplete(() =>
            {
                onComplete?.Invoke();
                target.localRotation = Quaternion.identity;
            });
        }

        public static void BackgroundTransition(Transform target, bool state, bool immediate = false)
        {
            if (target == null)
                return;

            if (immediate)
            {
                target.localScale = state ? Vector3.one * Configs.BackgroundInScale : Vector3.one * Configs.BackgroundOutScale;
                return;
            }

            if (state)
            {
                target.DOScale(Configs.BackgroundInScale, Configs.BackgroundInDuration)
                    .SetEase(Configs.BackgroundInEase);
            }
            else
            {
                target.DOScale(Configs.BackgroundOutScale, Configs.BackgroundOutDuration)
                    .SetEase(Configs.BackgroundOutEase);
            }
        }
    }
}
