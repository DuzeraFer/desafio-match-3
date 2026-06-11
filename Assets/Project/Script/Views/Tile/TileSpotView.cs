using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Gazeus.DesafioMatch3.Views
{
    public class TileSpotView : MonoBehaviour
    {
        public event Action<int, int> Clicked;

        [SerializeField] private Button _button;
        [Space]
        [SerializeField] private Transform _selectionOverlay;

        private int _x;
        private int _y;

        #region Unity
        private void Awake()
        {
            _button.onClick.AddListener(OnTileClick);

            if (_selectionOverlay != null)
                SetSelected(false, true);
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(OnTileClick);

            if (_selectionOverlay != null)
                _selectionOverlay.DOKill();
        }
        #endregion

        public void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public void SetTile(GameObject tile)
        {
            if (tile == null)
                return;

            tile.transform.SetParent(transform, false);
            tile.transform.position = transform.position;
        }

        public Tween SetSelected(bool selected, bool immediate = false)
        {
            if (_selectionOverlay == null)
                return null;

            if (immediate)
            {
                AnimationsConfigsSO configs = UIAnimations.Configs;
                float minScale = configs == null ? 1f : configs.SlotSelectionMinScale;

                _selectionOverlay.DOKill();
                _selectionOverlay.gameObject.SetActive(selected);
                _selectionOverlay.localScale = selected ? Vector3.one * minScale : Vector3.zero;
                return null;
            }

            return selected
                ? UIAnimations.SlotSelectionScaleIn(_selectionOverlay, StartSelectionPulse)
                : UIAnimations.SlotSelectionScaleOut(_selectionOverlay);
        }

        private void StartSelectionPulse()
        {
            AnimationsConfigsSO configs = UIAnimations.Configs;
            if (_selectionOverlay == null || configs == null)
                return;

            GenericAnimations.PulseLoopMinMax(
                _selectionOverlay,
                configs.SlotSelectionMinScale,
                configs.SlotSelectionMaxScale,
                configs.SlotSelectionPulseDuration,
                false);
        }

        private void OnTileClick()
        {
            Clicked?.Invoke(_x, _y);
        }
    }
}
