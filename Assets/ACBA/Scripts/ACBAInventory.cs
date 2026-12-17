
using System;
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
        public bool reserved;
    }

    public class ACBAInventory : MonoBehaviour
    {
        public const int TotalSlots = 10;

        public ACBAInventorySlot[] slots =
            new ACBAInventorySlot[TotalSlots];

        public event Action OnInventoryChanged;
        public event Action<ACBAInventoryItem> OnItemUsed;
        public event Action<ACBAInventoryItem> OnItemDropped;

        void Awake()
        {
            InitializeInventory();
        }

        void InitializeInventory()
        {
            if (slots == null || slots.Length != TotalSlots)
                slots = new ACBAInventorySlot[TotalSlots];

            for (int i = 0; i < TotalSlots; i++)
            {
                if (slots[i] == null)
                    slots[i] = new ACBAInventorySlot();
            }
        }

        
public bool AddItem(ACBAInventoryItem newItem)
{
    if (newItem == null ||
        string.IsNullOrEmpty(newItem.itemId) ||
        newItem.quantity <= 0)
        return false;

    InitializeInventory();

    int size = Mathf.Clamp(newItem.slotSize, 1, TotalSlots);
    int stackLimit = Mathf.Max(1, newItem.maxStack);

    // Check available capacity before changing anything.
    bool[] occupied = new bool[TotalSlots];

    for (int i = 0; i < TotalSlots; i++)
    {
        occupied[i] = slots[i].item != null || slots[i].reserved;
    }

    int remaining = newItem.quantity;

    // Account for space in existing stacks.
    if (size == 1 && stackLimit > 1)
    {
        for (int i = 0; i < TotalSlots; i++)
        {
            ACBAInventoryItem existing = slots[i].item;

            if (existing == null ||
                slots[i].reserved ||
                existing.itemId != newItem.itemId)
                continue;

            remaining -= Mathf.Max(
                0,
                existing.maxStack - existing.quantity
            );
        }
    }

    // Simulate new slot allocation.
    int slotsNeeded = 0;

    while (remaining > 0)
    {
        int freeStart = -1;

        for (int i = 0; i <= TotalSlots - size; i++)
        {
            bool free = true;

            for (int j = 0; j < size; j++)
            {
                if (occupied[i + j])
                {
                    free = false;
                    break;
                }
            }

            if (free)
            {
                freeStart = i;
                break;
            }
        }

        if (freeStart == -1)
            return false;

        for (int j = 0; j < size; j++)
            occupied[freeStart + j] = true;

        remaining -= stackLimit;
        slotsNeeded++;
    }

    // Now that capacity is confirmed, fill existing stacks.
    remaining = newItem.quantity;

    if (size == 1 && stackLimit > 1)
    {
        for (int i = 0; i < TotalSlots; i++)
        {
            ACBAInventoryItem existing = slots[i].item;

            if (existing == null ||
                slots[i].reserved ||
                existing.itemId != newItem.itemId)
                continue;

            int amount = Mathf.Min(
                remaining,
                Mathf.Max(0, existing.maxStack - existing.quantity)
            );

            existing.quantity += amount;
            remaining -= amount;

            if (remaining <= 0)
                break;
        }
    }

    // Add remaining items to new slots.
    while (remaining > 0)
    {
        int freeSlot = FindFreeSpace(size);

        if (freeSlot == -1)
            return false;

        int amount = Mathf.Min(remaining, stackLimit);

        slots[freeSlot].item = new ACBAInventoryItem
        {
            itemId = newItem.itemId,
            itemName = newItem.itemName,
            quantity = amount,
            maxStack = stackLimit,
            slotSize = size,
            consumeOnUse = newItem.consumeOnUse
        };

        for (int i = 1; i < size; i++)
            slots[freeSlot + i].reserved = true;

        remaining -= amount;
    }

    OnInventoryChanged?.Invoke();
    return true;
}

        {
            if (newItem == null || string.IsNullOrEmpty(newItem.itemId))
                return false;

            InitializeInventory();

            int stackLimit = Mathf.Max(1, newItem.maxStack);

            // Add to existing stacks first.
            if (newItem.slotSize <= 1 && stackLimit > 1)
            {
                for (int i = 0; i < TotalSlots; i++)
                {
                    ACBAInventoryItem existing = slots[i].item;

                    if (existing == null || slots[i].reserved)
                        continue;

                    if (existing.itemId != newItem.itemId)
                        continue;

                    if (existing.quantity >= existing.maxStack)
                        continue;

                    int amount = Mathf.Min(
                        newItem.quantity,
                        existing.maxStack - existing.quantity
                    );

                    existing.quantity += amount;
                    newItem.quantity -= amount;

                    if (newItem.quantity <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }

            // Find space for remaining items.
            int size = Mathf.Clamp(newItem.slotSize, 1, TotalSlots);

            while (newItem.quantity > 0)
            {
                int freeSlot = FindFreeSpace(size);

                if (freeSlot == -1)
                {
                    OnInventoryChanged?.Invoke();
                    return false;
                }

                int amount = Mathf.Min(
                    newItem.quantity,
                    stackLimit
                );

                ACBAInventoryItem storedItem =
                    new ACBAInventoryItem
                    {
                        itemId = newItem.itemId,
                        itemName = newItem.itemName,
                        quantity = amount,
                        maxStack = stackLimit,
                        slotSize = size,
                        consumeOnUse = newItem.consumeOnUse
                    };

                slots[freeSlot].item = storedItem;

                for (int i = 1; i < size; i++)
                    slots[freeSlot + i].reserved = true;

                newItem.quantity -= amount;
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        int FindFreeSpace(int size)
        {
            for (int i = 0; i <= TotalSlots - size; i++)
            {
                bool available = true;

                for (int j = 0; j < size; j++)
                {
                    if (slots[i + j].item != null ||
                        slots[i + j].reserved)
                    {
                        available = false;
                        break;
                    }
                }

                if (available)
                    return i;
            }

            return -1;
        }

        public bool UseItem(int slotIndex)
        {
            if (!IsValidSlot(slotIndex))
                return false;

            ACBAInventoryItem item = slots[slotIndex].item;

            if (item == null)
                return false;

            OnItemUsed?.Invoke(item);

            if (item.consumeOnUse)
                RemoveQuantity(slotIndex, 1);

            return true;
        }

        public bool DropItem(int slotIndex)
        {
            if (!IsValidSlot(slotIndex))
                return false;

            ACBAInventoryItem item = slots[slotIndex].item;

            if (item == null)
                return false;

            OnItemDropped?.Invoke(item);
            ClearSlot(slotIndex);

            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool RemoveQuantity(int slotIndex, int amount)
        {
            if (!IsValidSlot(slotIndex) || amount <= 0)
                return false;

            ACBAInventoryItem item = slots[slotIndex].item;

            if (item == null)
                return false;

            item.quantity -= amount;

            if (item.quantity <= 0)
                ClearSlot(slotIndex);

            OnInventoryChanged?.Invoke();
            return true;
        }

        void ClearSlot(int slotIndex)
        {
            int size = Mathf.Clamp(
                slots[slotIndex].item.slotSize,
                1,
                TotalSlots
            );

            slots[slotIndex].item = null;

            for (int i = 0; i < size &&
                 slotIndex + i < TotalSlots; i++)
            {
                slots[slotIndex + i].reserved = false;
            }
        }

        public bool IsValidSlot(int index)
        {
            return index >= 0 && index < TotalSlots;
        }

        public ACBAInventoryItem GetItem(int slotIndex)
        {
            if (!IsValidSlot(slotIndex))
                return null;

            return slots[slotIndex].item;
        }

        public bool IsFull()
        {
            for (int i = 0; i < TotalSlots; i++)
            {
                if (slots[i].item == null && !slots[i].reserved)
                    return false;
            }

            return true;
        }
    }
}
