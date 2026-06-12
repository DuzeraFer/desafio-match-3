using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class CameraSystemInitializer : MonoBehaviour
    {
        [SerializeField] private CameraImpulseSourceInfo[] _impulseSources;

        private void OnEnable()
        {
            foreach (var impulseSource in _impulseSources)
            {
                if (impulseSource.Source == null) continue;

                CameraSystem.RegisterImpulseSource(impulseSource.ID, impulseSource.Source);
            }
        }

        private void OnDisable()
        {
            foreach (var impulseSource in _impulseSources)
            {
                if (impulseSource.Source == null) continue;

                CameraSystem.UnregisterImpulseSource(impulseSource.ID);
            }
        }

        [Serializable]
        private struct CameraImpulseSourceInfo
        {
            public string ID;
            public CinemachineImpulseSource Source;
        }
    }
}