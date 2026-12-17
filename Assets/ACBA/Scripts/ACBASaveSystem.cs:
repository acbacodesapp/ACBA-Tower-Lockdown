
using System;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBASaveData
    {
        public string saveName;
        public int chapter = 1;
        public int playerHealth = 100;
        public float playerX;
        public float playerY;
        public float playerZ;
        public string currentScene;
        public bool hasSave;
    }

    public class ACBASaveSystem : MonoBehaviour
    {
        public const int SaveSlotCount = 3;

        public ACBASaveData[] slots =
            new ACBASaveData[SaveSlotCount];

        private void Awake()
        {
            LoadAllSlots();
        }

        public bool SaveGame(int slot, ACBASaveData data)
        {
            if (!ValidSlot(slot) || data == null)
                return false;

            data.hasSave = true;

            string json = JsonUtility.ToJson(data);

            PlayerPrefs.SetString(
                "ACBA_Save_" + slot, json);

            PlayerPrefs.Save();

            slots[slot] = data;
            return true;
        }

        public ACBASaveData LoadGame(int slot)
        {
            if (!ValidSlot(slot))
                return null;

            string key = "ACBA_Save_" + slot;

            if (!PlayerPrefs.HasKey(key))
                return null;

            string json = PlayerPrefs.GetString(key);

            ACBASaveData data =
                JsonUtility.FromJson<ACBASaveData>(json);

            slots[slot] = data;
            return data;
        }

        public void DeleteSave(int slot)
        {
            if (!ValidSlot(slot))
                return;

            PlayerPrefs.DeleteKey("ACBA_Save_" + slot);
            PlayerPrefs.Save();

            slots[slot] = new ACBASaveData();
        }

        public void LoadAllSlots()
        {
            for (int i = 0; i < SaveSlotCount; i++)
            {
                slots[i] = LoadGame(i);
                
                if (slots[i] == null)
                    slots[i] = new ACBASaveData();
            }
        }

        public bool HasSave(int slot)
        {
            return ValidSlot(slot) &&
                PlayerPrefs.HasKey("ACBA_Save_" + slot);
        }

        private bool ValidSlot(int slot)
        {
            return slot >= 0 && slot < SaveSlotCount;
        }
    }
}
