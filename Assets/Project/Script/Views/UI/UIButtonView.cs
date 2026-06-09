using UnityEngine;
using UnityEngine.EventSystems;
using System;

namespace Gazeus.DesafioMatch3
{
    public class UIButtonView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private bool _interactable = true;
        [SerializeField] private Transform _transform;

        private bool _active = true;

        public Transform Transform
        {
            get => _transform != null ? _transform : transform;
            private set { }
        }

        public bool Active
        {
            get => _active;
            set
            {
                _active = value;
                gameObject.SetActive(_active);
            }
        }

        public bool Interactable
        {
            get => _interactable;
            set => _interactable = value;
        }

        private Func<bool> _canClick;

        public Func<bool> CanClick
        {
            get => _canClick;
            set => _canClick = value;
        }
        public event Action OnClick;
        public event Action OnClickDenied;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_interactable)
            {
                if (_canClick == null || _canClick())
                    ExecuteSuccess();
                else
                    ExecuteFailed();
            }
        }

        private void ExecuteSuccess()
        {
            UIAnimations.ButtonClickAnimation(Transform, () => OnClick?.Invoke());
        }

        private void ExecuteFailed()
        {
            UIAnimations.ButtonDenyAnimation(Transform, () => OnClickDenied?.Invoke());
        }
    }
}
