using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class UIAnimationWipe : UIAnimationBase
    {
        [SerializeField] private RectTransform _target;
        [Space]
        [SerializeField] private Vector3 _showStartDirection = Vector3.left;
        [SerializeField] private Vector3 _hideEndDirection = Vector3.right;

        private Vector3 _visiblePosition;

        private RectTransform Target
        {
            get
            {
                if (_target == null)
                    _target = transform as RectTransform;

                return _target;
            }
        }

        protected override void Awake()
        {
            if (Target != null)
                _visiblePosition = Target.anchoredPosition3D;

            base.Awake();
        }

        protected override async UniTask ShowAnimation()
        {
            if (Target == null)
                return;

            UniTaskCompletionSource ucs = new();

            Target.DOKill();
            Target.anchoredPosition3D = _visiblePosition;

            Tween tween = UIAnimations.WipeAnimation(Target, _showStartDirection, Vector3.zero, GameplayAnimations.Configs.WipeShowDuration,
                GameplayAnimations.Configs.WipeShowEase, () =>
            {
                ucs.TrySetResult();
            }, ShowAnimationDelay);

            tween?.OnKill(() => ucs.TrySetResult());

            await ucs.Task;
        }

        protected override async UniTask HideAnimation()
        {
            if (Target == null)
                return;

            UniTaskCompletionSource ucs = new();

            Target.DOKill();
            Target.anchoredPosition3D = _visiblePosition;

            Tween tween = UIAnimations.WipeAnimation(Target, Vector3.zero, _hideEndDirection, GameplayAnimations.Configs.WipeHideDuration,
                GameplayAnimations.Configs.WipeHideEase, () =>
            {
                ucs.TrySetResult();
            }, HideAnimationDelay);

            tween?.OnKill(() => ucs.TrySetResult());

            await ucs.Task;
        }
    }
}
