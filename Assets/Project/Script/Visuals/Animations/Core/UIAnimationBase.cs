using Cysharp.Threading.Tasks;
using Gazeus.DesafioMatch3.Views;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public abstract class UIAnimationBase : MonoBehaviour
    {
        [SerializeField] private string _name;
        [SerializeField] private UIScreenView _parentUI;
        [Min(0f)]
        [SerializeField] private float _showAnimationDelay = 0f;
        [SerializeField] private float _hideAnimationDelay = 0f;

        private bool _isBound;

        protected float ShowAnimationDelay => _showAnimationDelay;
        protected float HideAnimationDelay => _hideAnimationDelay;

        protected UIScreenView ParentUI
        {
            get
            {
                if (_parentUI == null)
                {
                    _parentUI = GetComponentInParent<UIScreenView>();
                    if (_parentUI == null)
                    {
                        Debug.LogError($"[{GetType().Name}] Could not find a UI Screen View", this);
                        return null;
                    }
                }

                return _parentUI;
            }
        }

        protected virtual void Awake()
        {
            BindEvents();
        }

        protected virtual void OnDestroy()
        {
            UnbindEvents();
        }

        protected abstract UniTask ShowAnimation();

        protected abstract UniTask HideAnimation();

        private void BindEvents()
        {
            if (_isBound)
                return;

            UIScreenView parent = ParentUI;
            if (parent == null)
                return;

            parent.OnShow += PlayShowAnimation;
            parent.OnHide += PlayHideAnimation;
            _isBound = true;
        }

        private void UnbindEvents()
        {
            if (!_isBound || _parentUI == null)
                return;

            _parentUI.OnShow -= PlayShowAnimation;
            _parentUI.OnHide -= PlayHideAnimation;
            _isBound = false;
        }

        private UniTask PlayShowAnimation()
        {
            return isActiveAndEnabled ? ShowAnimation() : UniTask.CompletedTask;
        }

        private UniTask PlayHideAnimation()
        {
            return isActiveAndEnabled ? HideAnimation() : UniTask.CompletedTask;
        }

        #if UNITY_EDITOR
        private void Reset()
        {
            _parentUI = GetComponentInParent<UIScreenView>();
        }
        #endif
    }
}
