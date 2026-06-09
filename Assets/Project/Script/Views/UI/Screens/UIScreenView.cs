using Gazeus.DesafioMatch3.Systems;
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
            SetVisible(true);
        }

        public virtual void Hide()
        {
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
    }
}
