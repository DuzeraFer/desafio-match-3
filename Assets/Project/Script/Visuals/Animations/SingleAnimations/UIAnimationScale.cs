using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class UIAnimationScale : UIAnimationBase
    {
        [SerializeField] private Transform _target;

        private Transform Target
        {
            get
            {
                if (_target == null)
                    _target = transform;

                return _target;
            }
        }

        protected override void Awake()
        {
            base.Awake();
        }

        protected override async UniTask ShowAnimation()
        {
            if (Target == null)
                return;

            UniTaskCompletionSource ucs = new();

            Target.DOKill();

            Tween tween = UIAnimations.ScaleInAnimation(Target, GameplayAnimations.Configs.ScaleShowDuration,
                GameplayAnimations.Configs.ScaleShowEase, () =>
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

            Tween tween = UIAnimations.ScaleOutAnimation(Target, GameplayAnimations.Configs.ScaleHideDuration,
                GameplayAnimations.Configs.ScaleHideEase, () =>
            {
                ucs.TrySetResult();
            }, HideAnimationDelay);

            tween?.OnKill(() => ucs.TrySetResult());

            await ucs.Task;
        }
    }
}
