using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    public class ACBAInventory : MonoBehaviour
    {
        public int maxSlots = 5;
        public List<ACBAInventoryItem> items = new List<ACBAInventoryItem>();

        public bool AddItem(ACBAInventoryItem newItem)
        {
            if (newItem == null)
                return false;

            int remaining = newItem.quantity;

            // First, add to existing stacks.
            foreach (ACBAInventoryItem item in items)
            {
                if (item == null || item.itemData != newItem.itemData)
                    continue;

                int available = item.maxStack - item.quantity;
                if (available <= 0)
                    continue;

                int amount = Mathf.Min(available, remaining);
                item.quantity += amount;
                remaining -= amount;

                if (remaining <= 0)
                    return true;
            }

            // Add remaining quantity into new slots.
            while (remaining > 0)
            {
                if (items.Count >= maxSlots)
                    return false;

                ACBAInventoryItem newStack = new ACBAInventoryItem(newItem);
                newStack.quantity = Mathf.Min(remaining, newItem.maxStack);

                items.Add(newStack);
                remaining -= newStack.quantity;
            }

            return true;
        }

        public bool RemoveItem(ACBAInventoryItem item, int amount = 1)
        {
            if (item == null || amount <= 0)
                return false;

            if (!items.Contains(item) || item.quantity < amount)
                return false;

            item.quantity -= amount;

            if (item.quantity <= 0)
                items.Remove(item);

            return true;
        }

        public bool HasItem(ACBAInventoryItem item, int amount = 1)
        {
            if (item == null || amount <= 0)
                return false;

            int total = 0;

            foreach (ACBAInventoryItem inventoryItem in items)
            {
                if (inventoryItem != null &&
                    inventoryItem.itemData == item.itemData)
                {
                    total += inventoryItem.quantity;
                }
            }

            return total >= amount;
        }

        public int FindFreeSpace(int size)
        {
            if (size <= 0)
                return 0;

            return Mathf.Max(0, maxSlots - items.Count);
        }

        public void ClearInventory()
        {
            items.Clear();
        }
    }
}
