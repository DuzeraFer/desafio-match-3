using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public static class CameraAnimations
    {
        private static AnimationsConfigsSO _configs;
        public static AnimationsConfigsSO Configs
        {
            get
            {
                if (_configs == null)
                {
                    _configs = GameplayAnimations.Configs;
                    if (_configs == null)
                    {
                        Debug.LogError("[Gameplay Animations] Animations Configs is not set.");
                        return null;
                    }
                }
                return _configs;
            }
        }

        public static void ShakeWeak() => CameraSystem.TriggerImpulse("Weak");
        public static void ShakeMedium() => CameraSystem.TriggerImpulse("Medium");
        public static void ShakeStrong() => CameraSystem.TriggerImpulse("Strong");
        public static void ShakeExplosion() => CameraSystem.TriggerImpulse("Explosion");
    }
}