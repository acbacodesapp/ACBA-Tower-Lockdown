using UnityEngine;
namespace ACBA
{
    public static class ACBANoiseSystem
    {
        public static void EmitNoise(Vector3 position, float loudness)
        {
            var enemies=Object.FindObjectsOfType<ACBARot3rcAI>();
            foreach(var enemy in enemies) if(enemy) enemy.HearNoise(position,loudness);
        }
    }
}
