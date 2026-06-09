using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public static class FeedbackFactory
    {
        const string FLOATING_TEXT_DEFAULT = "FLOATING_TEXT_FALLBACK";

        public static void SpawnFloatingText(ParticlesSO particlesSO, Vector3 position, string text)
        {
            if (particlesSO != null)
            {
                if (Particles.TryGetParticle(particlesSO, out FloatingText floatingText, position: position))
                    floatingText.Setup(text, particlesSO);
                else
                    Debug.LogWarning($"[FeedbackFactory] FloatingText '{particlesSO}' not found! // Or no available instances in the pool.");
            }
            else
            {
                SpawnFloatingText(FLOATING_TEXT_DEFAULT, position, text);
            }
        }

        public static void SpawnFloatingText(string particleID, Vector3 position, string text)
        {
            if (Particles.TryGetParticle(particleID, ParticleType.FloatingText, out FloatingText floatingText, position: position))
                floatingText.Setup(text, Particles.GetParticleById(particleID, ParticleType.FloatingText));
            else
                Debug.LogWarning($"[FeedbackFactory] FloatingText with ID '{particleID}' not found! // Or no available instances in the pool.");
        }
    }
}