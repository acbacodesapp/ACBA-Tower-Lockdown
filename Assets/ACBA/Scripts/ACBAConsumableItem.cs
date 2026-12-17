
using UnityEngine;

namespace ACBA
{
    public enum ACBAConsumableType
    {
        Food,
        MedicalSupply
    }

    public class ACBAConsumableItem : MonoBehaviour
    {
        [Header("Consumable")]
        public ACBAConsumableType itemType;
        public string itemName = "Food";
        public float healingAmount = 20f;
        public bool consumeOnUse = true;

        public bool Use(ACBAHealthSystem health)
        {
            if (health == null ||
                !health.IsAlive() ||
                healingAmount <= 0)
                return false;

            float previousHealth = health.currentHealth;

            health.Heal(healingAmount);

            bool healed = health.currentHealth > previousHealth;

            if (healed && consumeOnUse)
                Destroy(gameObject);

            return healed;
        }
    }
}
