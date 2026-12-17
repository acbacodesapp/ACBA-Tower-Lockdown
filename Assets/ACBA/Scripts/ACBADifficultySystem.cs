
using UnityEngine;

namespace ACBA
{
    public enum ACBADifficulty
    {
        Easy,
        Normal,
        Hard
    }

    public class ACBADifficultySystem : MonoBehaviour
    {
        public ACBADifficulty currentDifficulty =
            ACBADifficulty.Normal;

        public int activeSaveSlot;
        public bool difficultyLocked;

        public bool SelectDifficulty(ACBADifficulty difficulty)
        {
            if (difficultyLocked)
                return false;

            currentDifficulty = difficulty;
            difficultyLocked = true;

            SaveDifficulty();
            return true;
        }

        public void LoadDifficulty(int saveSlot)
        {
            if (saveSlot < 0 || saveSlot >= 3)
                return;

            activeSaveSlot = saveSlot;

            string key = "ACBA_Difficulty_" + saveSlot;

            if (PlayerPrefs.HasKey(key))
            {
                currentDifficulty =
                    (ACBADifficulty)PlayerPrefs.GetInt(key);

                difficultyLocked = true;
            }
            else
            {
                currentDifficulty = ACBADifficulty.Normal;
                difficultyLocked = false;
            }
        }

        private void SaveDifficulty()
        {
            PlayerPrefs.SetInt(
                "ACBA_Difficulty_" + activeSaveSlot,
                (int)currentDifficulty);

            PlayerPrefs.Save();
        }

        public void ResetDifficultyForNewSave(int saveSlot)
        {
            if (saveSlot < 0 || saveSlot >= 3)
                return;

            activeSaveSlot = saveSlot;
            difficultyLocked = false;
            currentDifficulty = ACBADifficulty.Normal;

            PlayerPrefs.DeleteKey(
                "ACBA_Difficulty_" + saveSlot);
        }
    }
}
