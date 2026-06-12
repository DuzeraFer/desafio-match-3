using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.UI;
using Gazeus.DesafioMatch3.Systems;
using Gazeus.DesafioMatch3.Models;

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

        #region Animations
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

        public static Tween WipeAnimation(RectTransform target, Vector3 startDir, Vector3 endDir, float duration = 0.3f, AnimationCurve ease = null, Action onComplete = null, float delay = 0f)
        {
            if (target == null)
                return null;

            Vector3 originalPosition = target.anchoredPosition3D;
            Vector3 movementSize = GetScreenSize(target);

            if (ease == null)
                ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

            target.anchoredPosition3D = originalPosition + GetScreenOffset(startDir, movementSize);

            return DOTween.To(
                    () => target.anchoredPosition3D,
                    position => target.anchoredPosition3D = position,
                    originalPosition + GetScreenOffset(endDir, movementSize),
                    duration)
                .SetEase(ease)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }

        public static Tween AlphaAnimation(Image target, float startValue, float endValue, float duration = 0.3f, Ease ease = Ease.InOutQuad, Action onComplete = null, float delay = 0f)
        {
            if (target == null)
                return null;

            Color color = target.color;
            color.a = startValue;
            target.color = color;

            Color endColor = color;
            endColor.a = endValue;

            return DOTween.To(
                    () => target.color,
                    value => target.color = value,
                    endColor,
                    duration)
                .SetTarget(target)
                .SetEase(ease)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }

        public static Tween ScaleInAnimation(Transform target, float duration = 0.3f, Ease ease = Ease.OutBack, Action onComplete = null, float delay = 0f)
        {
            if (target == null)
                return null;

            Vector3 targetScale = target.localScale == Vector3.zero ? Vector3.one : target.localScale;
            target.localScale = Vector3.zero;

            return target.DOScale(targetScale, duration)
                .SetEase(ease)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }

        public static Tween ScaleOutAnimation(Transform target, float duration = 0.2f, Ease ease = Ease.InBack, Action onComplete = null, float delay = 0f)
        {
            if (target == null)
                return null;

            return target.DOScale(Vector3.zero, duration)
                .SetEase(ease)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }

        public static Tween SlotSelectionScaleIn(Transform target, Action onComplete = null)
        {
            if (target == null || Configs == null)
                return null;

            target.DOKill();
            target.gameObject.SetActive(true);
            target.localScale = Vector3.zero;

            return target.DOScale(Configs.SlotSelectionMinScale, Configs.SlotSelectionScaleInDuration)
                .SetEase(Configs.SlotSelectionScaleInEase)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }

        public static Tween SlotSelectionScaleOut(Transform target, Action onComplete = null)
        {
            if (target == null || Configs == null)
                return null;

            target.DOKill();

            return target.DOScale(Vector3.zero, Configs.SlotSelectionScaleOutDuration)
                .SetEase(Configs.SlotSelectionScaleOutEase)
                .OnComplete(() =>
                {
                    target.gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
        }

        public static Tween TextPunchAnimation(Transform target, int score = 30, Action onComplete = null)
        {
            if (target == null)
                return null;

            target.DOKill();

            float t = Mathf.InverseLerp(Configs.ScoreInvLerpRange.x, Configs.ScoreInvLerpRange.y,
                score / UISystem.GameController.ScorePerMatch);
            float strength = Mathf.Lerp(Configs.ScoreStrengthMultiplierRange.x, Configs.ScoreStrengthMultiplierRange.y,
                t);

            Vector3 punchStrength = Vector3.one;
            Vector3 shakeStrength = Vector3.forward;

            punchStrength *= Mathf.Lerp(Configs.ScorePunchStrengthRange.x, Configs.ScorePunchStrengthRange.y, strength);
            shakeStrength *= Mathf.Lerp(Configs.ScoreShakeStrengthRange.x, Configs.ScoreShakeStrengthRange.y, strength);

            Sequence sequence = DOTween.Sequence();

            sequence.Append(target.DOPunchScale(punchStrength, Configs.ScorePunchDuration));
            sequence.Join(target.DOShakeRotation(Configs.ScoreShakeDuration, shakeStrength));

            sequence.OnComplete(() =>
            {
                onComplete?.Invoke();
            });
            return sequence;
        }
        #endregion

        #region Helpers
        private static Vector3 GetScreenOffset(Vector3 direction, Vector3 movementSize)
        {
            return new Vector3(
                direction.x * movementSize.x,
                direction.y * movementSize.y,
                direction.z * movementSize.z);
        }

        private static Vector3 GetScreenSize(RectTransform target)
        {
            Vector2 screenSize = new(Screen.width, Screen.height);
            Vector2 targetSize = target.rect.size;

            return new Vector3(screenSize.x + targetSize.x, screenSize.y + targetSize.y, 0f);
        }
    }
    #endregion
}
