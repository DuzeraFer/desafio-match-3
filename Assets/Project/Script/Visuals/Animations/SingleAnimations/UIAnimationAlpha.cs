using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Gazeus.DesafioMatch3
{
    public class UIAnimationAlpha : UIAnimationBase
    {
        [SerializeField] private Image _image;
        [Space]
        [SerializeField] private float _showStartValue = 0f;
        [SerializeField] private float _showEndValue = 1f;
        [Space]
        [SerializeField] private float _hideStartValue = 1f;
        [SerializeField] private float _hideEndValue = 0f;


        protected override void Awake()
        {
            base.Awake();
        }

        protected override async UniTask ShowAnimation()
        {
            if (_image == null)
                return;

            UniTaskCompletionSource ucs = new();

            _image.DOKill();

            Tween tween = UIAnimations.AlphaAnimation(_image, _showStartValue, _showEndValue, GameplayAnimations.Configs.AlphaShowDuration
                , GameplayAnimations.Configs.AlphaShowEase, () =>
            {
                ucs.TrySetResult();
            }, ShowAnimationDelay);

            tween?.OnKill(() => ucs.TrySetResult());

            await ucs.Task;
        }

        protected override async UniTask HideAnimation()
        {
            if (_image == null)
                return;

            UniTaskCompletionSource ucs = new();

            _image.DOKill();

            Tween tween = UIAnimations.AlphaAnimation(_image, _hideStartValue, _hideEndValue, GameplayAnimations.Configs.AlphaHideDuration
                , GameplayAnimations.Configs.AlphaHideEase, () =>
            {
                ucs.TrySetResult();
            }, HideAnimationDelay);

            tween?.OnKill(() => ucs.TrySetResult());

            await ucs.Task;
        }
    }
}
