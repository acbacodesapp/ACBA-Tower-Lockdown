
using UnityEngine;

namespace ACBA
{
    public class ACBAItemPickup : MonoBehaviour
    {
        [Header("Item Information")]
        public string itemId = "food";
        public string itemName = "Food";
        public int quantity = 1;
        public int maxStack = 5;
        public int slotSize = 1;
        public bool consumeOnUse;

        [Header("Pickup Settings")]
        public bool destroyAfterPickup = true;
        public bool canBePickedUp = true;

        public bool TryPickup(ACBAInventory inventory)
        {
            if (!canBePickedUp || inventory == null)
                return false;

            ACBAInventoryItem item = new ACBAInventoryItem
            {
                itemId = itemId,
                itemName = itemName,
                quantity = quantity,
                maxStack = maxStack,
                slotSize = slotSize,
                consumeOnUse = consumeOnUse
            };

            bool added = inventory.AddItem(item);

            // Only remove the world object if everything fitted.
            if (added && destroyAfterPickup)
                Destroy(gameObject);

            return added;
        }
    }
}
