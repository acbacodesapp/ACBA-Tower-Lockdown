using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAPlayerCaught : MonoBehaviour
    {
        [Header("Escape attempt")]
        public float escapeStunSeconds = 5f;
        public int tapsRequired = 12;
        [Range(0f, 1f)] public float escapeChance = 0.2f;
public bool allowOnlyOneEscapeAttempt = true;
        public event Action OnCaught;
        public event Action OnEscaped;
        public event Action OnEscapeFailed;

        public bool IsCaught { get; private set; }
        public bool HasUsedEscapeAttempt { get; private set; }
        int taps;
        ACBARot3rcAI hunter;

        public void CaughtBy(ACBARot3rcAI ai)
        {
            if (IsCaught) return;
            hunter = ai;
            IsCaught = true;
            ACBAHealthSystem health = GetComponent<ACBAHealthSystem>();
if (health) health.TakeDamage(25f);
            taps = 0;
            ACBAPlayerController controller = GetComponent<ACBAPlayerController>();
            if (controller) controller.enabled = false;
            OnCaught?.Invoke();
        }

        public void EscapeTap()
        {
            if (!IsCaught) return;
            taps++;
            if (taps < Mathf.Max(1, tapsRequired)) return;

            if (allowOnlyOneEscapeAttempt && HasUsedEscapeAttempt)
            {
                OnEscapeFailed?.Invoke();
                return;
            }

            HasUsedEscapeAttempt = true;
            if (UnityEngine.Random.value <= escapeChance)
            {
                IsCaught = false;
                ACBAPlayerController controller = GetComponent<ACBAPlayerController>();
                if (controller) controller.enabled = true;
                if (hunter) hunter.StunFor(escapeStunSeconds);
                OnEscaped?.Invoke();
            }
            else
            {
                OnEscapeFailed?.Invoke();
            }
        }

        public int TapsRemaining { get { return Mathf.Max(0, tapsRequired - taps); } }
    }
}
