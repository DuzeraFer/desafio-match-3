using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public static class CameraSystem
    {
        private static readonly Dictionary<string, CinemachineCamera> _cameras = new();
        private static readonly Dictionary<string, CinemachineImpulseSource> _impulseSources = new();

        private static CinemachineCamera _activeCamera;
        public static CinemachineCamera ActiveCamera
        {
            get
            {
                if (_activeCamera == null)
                {
                    var brain = MainCamera.GetComponent<CinemachineBrain>();
                    return brain.ActiveVirtualCamera as CinemachineCamera;
                }
                return _activeCamera;
            }
        }

        private static Camera _mainCamera;
        public static Camera MainCamera
        {
            get
            {
                if (_mainCamera == null)
                {
                    _mainCamera = Camera.main;
                }
                return _mainCamera;
            }
        }

        public static event Action<CinemachineImpulseSource> OnImpulseActive;

        // =========================================================
        // PUBLIC API (CAMERA CONTROL)
        // =========================================================

        public static void ChangeCamera(string id)
        {
            if (string.IsNullOrEmpty(id)) return;

            foreach (var cam in _cameras.Values)
                cam.Priority = 0;

            if (_cameras.TryGetValue(id, out var camera))
            {
                camera.Priority = 10;
                _activeCamera = camera;
            }
            else
                Debug.LogWarning($"Camera with id {id} not found.");
        }

        public static CinemachineCamera ChangeAndGetCamera(string id)
        {
            ChangeCamera(id);
            return GetCamera(id);
        }

        // =========================================================
        // PUBLIC API (CAMERA IMPULSES)
        // =========================================================

        public static void TriggerImpulse(string id)
        {
            if (_impulseSources.TryGetValue(id, out var impulseSource))
            {
                impulseSource.GenerateImpulse();
                OnImpulseActive?.Invoke(impulseSource);
            }
            else
                Debug.LogWarning($"Impulse Source with id {id} not found.");
        }

        // =========================================================
        // PUBLIC API (REGISTER AND GET METHODS)
        // =========================================================

        public static void RegisterCamera(string id, CinemachineCamera camera)
        {
            if (!_cameras.ContainsKey(id))
                _cameras.Add(id, camera);
            else
            {
                Debug.LogWarning($"Camera with id {id} is already registered. Removing old camera and registering new one.");

                _cameras.Remove(id);
                _cameras.Add(id, camera);
            }
        }

        public static void UnregisterCamera(string id, CinemachineCamera camera)
        {
            if (_cameras.ContainsKey(id))
            {
                if (_cameras[id] != camera)
                    Debug.LogWarning($"Camera with id {id} does not match the registered camera.");
                else
                    _cameras.Remove(id);
            }
            else
                Debug.LogWarning($"Camera with id {id} is not registered.");
        }

        public static CinemachineCamera GetCamera(string id)
        {
            if (_cameras.TryGetValue(id, out var camera))
                return camera;

            Debug.LogWarning($"Camera with id {id} not found.");
            return null;
        }

        public static bool TryGetCamera(string id, out CinemachineCamera camera)
        {
            return _cameras.TryGetValue(id, out camera);
        }

        // =========================================================
        // PUBLIC API (REGISTER IMPULSES)
        // =========================================================

        public static void RegisterImpulseSource(string id, CinemachineImpulseSource impulseSource)
        {
            if (!_impulseSources.ContainsKey(id))
                _impulseSources.Add(id, impulseSource);
            else
                Debug.LogWarning($"Impulse Source with id {id} is already registered.");
        }

        public static void UnregisterImpulseSource(string id)
        {
            if (_impulseSources.ContainsKey(id))
                _impulseSources.Remove(id);
            else
                Debug.LogWarning($"Impulse Source with id {id} is not registered.");
        }
    }
}