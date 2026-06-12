using Unity.Cinemachine;
using UnityEngine;
namespace Gazeus.DesafioMatch3
{
    [RequireComponent(typeof(CinemachineCamera))]
    public class CameraRegister : MonoBehaviour
    {
        [SerializeField] private string _cameraId;
        public string CameraId => _cameraId;

        private CinemachineCamera _cinemachineCamera;
        private CinemachineCamera CinemachineCamera
        {
            get
            {
                if (_cinemachineCamera == null)
                {
                    _cinemachineCamera = GetComponent<CinemachineCamera>();
                    if (_cinemachineCamera == null)
                    {
                        Debug.LogWarning($"No CinemachineCamera component found on {gameObject.name}.");
                    }
                }
                return _cinemachineCamera;
            }
        }

        private void OnEnable() => CameraSystem.RegisterCamera(_cameraId, CinemachineCamera);
        private void OnDisable() => CameraSystem.UnregisterCamera(_cameraId, CinemachineCamera);
    }
}