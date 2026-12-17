
using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAHealthSystem : MonoBehaviour
    {
        [Header("Health")]
        public float maxHealth = 100f;
        public float currentHealth = 100f;

        [Header("Regeneration")]
        public bool regenerationEnabled;
        public float regenerationAmount = 1f;
        public float regenerationDelay = 8f;

        private float lastDamageTime;

        public event Action<float, float> OnHealthChanged;
        public event Action OnPlayerDied;

        private void Update()
        {
            if (!regenerationEnabled ||
                currentHealth <= 0 ||
                currentHealth >= maxHealth)
                return;

            if (Time.time - lastDamageTime >= regenerationDelay)
            {
                Heal(regenerationAmount * Time.deltaTime);
            }
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0 || currentHealth <= 0)
                return;

            currentHealth = Mathf.Max(0, currentHealth - amount);
            lastDamageTime = Time.time;

            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
                OnPlayerDied?.Invoke();
        }

        public void Heal(float amount)
        {
            if (amount <= 0 || currentHealth <= 0)
                return;

            currentHealth = Mathf.Min(
                maxHealth,
                currentHealth + amount);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void RestoreFullHealth()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public bool IsAlive()
        {
            return currentHealth > 0;
        }
    }
}
