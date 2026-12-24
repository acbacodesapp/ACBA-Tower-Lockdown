
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAInventoryItem
    {
        public string itemId;
        public string itemName;
        public int quantity = 1;
        public int maxStack = 1;
        public int slotSize = 1;
        public bool consumeOnUse;
    }

    [Serializable]
    public class ACBAInventorySlot
    {
        public ACBAInventoryItem item;
    }

    public class ACBAInventory : MonoBehaviour
    {
        public int maxSlots = 5;

        public List<ACBAInventoryItem> items =
            new List<ACBAInventoryItem>();

        public bool AddItem(ACBAInventoryItem newItem)
        {
            if (newItem == null || newItem.quantity <= 0)
                return false;

            int remaining = newItem.quantity;

            foreach (ACBAInventoryItem item in items)
            {
                if (item == null || item.itemId != newItem.itemId)
                    continue;

                int space = item.maxStack - item.quantity;

                if (space <= 0)
                    continue;

                int amount = Mathf.Min(space, remaining);

                item.quantity += amount;
                remaining -= amount;

                if (remaining <= 0)
                    return true;
            }

            while (remaining > 0)
            {
                if (items.Count >= maxSlots)
                    return false;

                ACBAInventoryItem stack = new ACBAInventoryItem
                {
                    itemId = newItem.itemId,
                    itemName = newItem.itemName,
                    quantity = Mathf.Min(
                        remaining,
                        Mathf.Max(1, newItem.maxStack)
                    ),
                    maxStack = Mathf.Max(1, newItem.maxStack),
                    slotSize = newItem.slotSize,
                    consumeOnUse = newItem.consumeOnUse
                };

                items.Add(stack);
                remaining -= stack.quantity;
            }

            return true;
        }

        public ACBAInventoryItem GetItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= items.Count)
                return null;

            return items[slotIndex];
        }

        public bool DropItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= items.Count)
                return false;

            if (items[slotIndex] == null)
                return false;

            items.RemoveAt(slotIndex);
            return true;
        }

        public bool RemoveItem(string itemId, int amount = 1)
        {
            if (amount <= 0)
                return false;

            for (int i = 0; i < items.Count; i++)
            {
                ACBAInventoryItem item = items[i];

                if (item != null &&
                    item.itemId == itemId &&
                    item.quantity >= amount)
                {
                    item.quantity -= amount;

                    if (item.quantity <= 0)
                        items.RemoveAt(i);

                    return true;
                }
            }

            return false;
        }

        public bool HasItem(string itemId, int amount = 1)
        {
            int total = 0;

            foreach (ACBAInventoryItem item in items)
            {
                if (item != null && item.itemId == itemId)
                    total += item.quantity;
            }

            return total >= amount;
        }

        public void ClearInventory()
        {
            items.Clear();
        }

        public int FindFreeSpace(int size)
        {
            return Mathf.Max(0, maxSlots - items.Count);
        }
    }
}
