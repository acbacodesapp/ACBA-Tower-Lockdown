
using UnityEngine;
using System;

namespace ACBA
{
    public class ACBAAutoSave : MonoBehaviour
    {
        public ACBASaveSystem saveSystem;
        public Transform player;

        public int activeSlot;
        public int currentChapter = 1;
        public int playerHealth = 100;

        public void SaveProgress()
        {
            if (saveSystem == null || player == null)
                return;

            ACBASaveData data = new ACBASaveData
            {
                saveName = "Autosave",
                chapter = currentChapter,
                playerHealth = playerHealth,
                playerX = player.position.x,
                playerY = player.position.y,
                playerZ = player.position.z,
                currentScene =
                    UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().name,
                hasSave = true
            };

            saveSystem.SaveGame(activeSlot, data);
        }

        public void SaveAtCheckpoint()
        {
            SaveProgress();
        }

        public void SaveAfterObjective()
        {
            SaveProgress();
        }

        public void SaveBeforeEnding()
        {
            SaveProgress();
        }
    }
}
