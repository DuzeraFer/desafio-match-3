using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class UIAnimationShake : MonoBehaviour
    {
        [SerializeField] private Transform _transform;
        [SerializeField] private float _strengthMultiplier = 0.5f;

        private Transform Transform
        {
            get
            {
                if (_transform == null)
                    _transform = transform;

                return _transform;
            }
        }

        private void OnEnable() => BindEvents();

        private void OnDisable() => UnbindEvents();

        private void BindEvents()
        {
            CameraSystem.OnImpulseActive += ShakeUIElement;
        }

        private void UnbindEvents()
        {
            CameraSystem.OnImpulseActive -= ShakeUIElement;
        }

        private void ShakeUIElement(CinemachineImpulseSource impulse)
        {
            Transform.DOKill();

            var definition = impulse.ImpulseDefinition;

            float duration = definition.TimeEnvelope.AttackTime +
                definition.TimeEnvelope.SustainTime +
                definition.TimeEnvelope.DecayTime;

            Vector3 strength = Vector3.forward * definition.AmplitudeGain * _strengthMultiplier;

            Transform.DOShakeRotation(duration, strength);
        }
    }
}
