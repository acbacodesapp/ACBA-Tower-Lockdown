using UnityEngine;

namespace ACBA
{
    public static class ACBANoiseSystem
    {
        public static void EmitNoise(Vector3 position, float loudness)
        {
            if (loudness <= 0f) return;
            ACBARot3rcAI[] enemies = Object.FindObjectsOfType<ACBARot3rcAI>();
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i]) enemies[i].HearNoise(position, loudness);
            }
        }
    }
}
