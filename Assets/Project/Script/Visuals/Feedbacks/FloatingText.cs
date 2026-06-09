using TMPro;
using DG.Tweening;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class FloatingText : PooledParticle
    {
        [SerializeField] private TextMeshPro _feedbackText;

        private ParticlesSO _floatingTextSO;

        public void Setup(string text, ParticlesSO floatingTextSO)
        {
            if (_feedbackText == null)
            {
                _feedbackText = GetComponentInChildren<TextMeshPro>();
                if (_feedbackText == null)
                    return;
            }

            _feedbackText.text = text;
            _floatingTextSO = floatingTextSO;

            MoveAndReturnToPool();
        }

        private void MoveAndReturnToPool()
        {
            Vector3 randomOffset = new(Random(_floatingTextSO.RangeX), Random(_floatingTextSO.RangeY), 0);

            Sequence sequence = DOTween.Sequence();

            sequence.Append(transform.DOLocalMove(transform.localPosition + randomOffset, _floatingTextSO.DurationMoveUp).SetEase(Ease.OutCubic));
            sequence.Append(transform.DOScale(Vector3.zero, _floatingTextSO.DurationDisappear).SetEase(Ease.InBack));
            sequence.OnComplete(() => ReturnToPool());
        }

        private void ReturnToPool()
        {
            transform.position = Vector3.zero;
            transform.localScale = Vector3.one;

            Particles.Release(_floatingTextSO, this);
        }

        private float Random(Vector2 range) => UnityEngine.Random.Range(range.x, range.y);
    }
}
