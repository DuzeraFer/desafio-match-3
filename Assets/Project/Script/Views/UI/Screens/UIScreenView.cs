using Cysharp.Threading.Tasks;
using Gazeus.DesafioMatch3.Systems;
using System;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIScreenView : MonoBehaviour
    {
        [Header("Screen Settings")]
        [SerializeField] private string _screenId;
        [SerializeField] private bool _startVisible = false;
        [SerializeField] private bool _isPopup = false;
        [Header("References")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [Header("Unique Settings")]

        private bool _isInitialized;

        public bool IsVisible { get; private set; }

        public string ScreenId => _screenId;
        public bool StartVisible => _startVisible;
        public bool IsPopup => _isPopup;

        public event Func<UniTask> OnShow;
        public event Func<UniTask> OnHide;

        protected virtual void Start()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (_isInitialized)
                return;

            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            UISystem.RegisterScreen(this);

            OnInitialize();
            _isInitialized = true;
        }

        protected virtual void OnDestroy()
        {
            UISystem.UnregisterScreen(this);
        }

        public virtual void Show()
        {
            ShowAsync().Forget();
        }

        public virtual void Hide()
        {
            HideAsync().Forget();
        }

        public virtual async UniTask ShowAsync()
        {
            SetVisible(true);
            await PlayAnimationEvent(OnShow);
        }

        public virtual async UniTask HideAsync()
        {
            await PlayAnimationEvent(OnHide);
            SetVisible(false);
        }

        protected virtual void OnInitialize()
        {
        }

        protected void SetVisible(bool isVisible)
        {
            IsVisible = isVisible;

            if (_canvasGroup == null)
                return;

            _canvasGroup.alpha = isVisible ? 1.0f : 0.0f;
            _canvasGroup.interactable = isVisible;
            _canvasGroup.blocksRaycasts = isVisible;
        }

        private async UniTask PlayAnimationEvent(Func<UniTask> animationEvent)
        {
            if (animationEvent == null)
                return;

            Delegate[] handlers = animationEvent.GetInvocationList();
            UniTask[] tasks = new UniTask[handlers.Length];

            for (int i = 0; i < handlers.Length; i++)
                tasks[i] = PlayAnimationHandler((Func<UniTask>)handlers[i]);

            await UniTask.WhenAll(tasks);
        }

        private async UniTask PlayAnimationHandler(Func<UniTask> handler)
        {
            try
            {
                await handler.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }
    }
}
