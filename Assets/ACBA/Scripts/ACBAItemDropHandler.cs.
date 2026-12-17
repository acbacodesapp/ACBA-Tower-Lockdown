
using UnityEngine;

namespace ACBA
{
    public class ACBAItemDropHandler : MonoBehaviour
    {
        [Header("References")]
        public ACBAInventory inventory;
        public GameObject droppedItemPrefab;
        public Transform dropPoint;

        [Header("Drop Settings")]
        public float forwardDistance = 1.2f;
        public float upwardOffset = 0.2f;
        public float throwForce = 2f;

        public bool DropFromSlot(int slotIndex)
        {
            if (inventory == null || droppedItemPrefab == null)
                return false;

            ACBAInventoryItem item = inventory.GetItem(slotIndex);

            if (item == null)
                return false;

            Vector3 position = dropPoint != null
                ? dropPoint.position
                : transform.position +
                  transform.forward * forwardDistance +
                  Vector3.up * upwardOffset;

            GameObject dropped = Instantiate(
                droppedItemPrefab,
                position,
                Quaternion.identity
            );

            ACBAItemPickup pickup =
                dropped.GetComponent<ACBAItemPickup>();

            if (pickup == null)
            {
                Destroy(dropped);
                return false;
            }

            pickup.itemId = item.itemId;
            pickup.itemName = item.itemName;
            pickup.quantity = item.quantity;
            pickup.maxStack = item.maxStack;
            pickup.slotSize = item.slotSize;
            pickup.consumeOnUse = item.consumeOnUse;
            pickup.destroyAfterPickup = true;

            Rigidbody body = dropped.GetComponent<Rigidbody>();

            if (body != null)
                body.AddForce(
                    transform.forward * throwForce,
                    ForceMode.Impulse
                );

            if (!inventory.DropItem(slotIndex))
            {
                Destroy(dropped);
                return false;
            }

            return true;
        }
    }
}
