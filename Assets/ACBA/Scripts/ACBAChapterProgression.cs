
using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAChapterProgression : MonoBehaviour
    {
        public enum Chapter
        {
            Chapter1 = 1,
            Chapter2 = 2
        }

        [Header("Progress")]
        public Chapter currentChapter = Chapter.Chapter1;
        public bool chapter1Completed;
        public bool chapter2Unlocked;
        public bool chapter2Completed;

        [Header("Ending Records")]
        public bool airshipEnding;
        public bool frontDoorEnding;
        public bool carEnding;
        public bool policeRescueEnding;

        public event Action OnChapter1Completed;
        public event Action OnChapter2Unlocked;
        public event Action OnChapter2Completed;

        public void CompleteChapter1()
        {
            if (chapter1Completed)
                return;

            chapter1Completed = true;
            chapter2Unlocked = true;

            OnChapter1Completed?.Invoke();
            OnChapter2Unlocked?.Invoke();

            SaveProgress();
        }

        public bool StartChapter2()
        {
            if (!chapter2Unlocked)
                return false;

            currentChapter = Chapter.Chapter2;
            SaveProgress();
            return true;
        }

        public void CompleteChapter2()
        {
            if (chapter2Completed)
                return;

            chapter2Completed = true;
            OnChapter2Completed?.Invoke();
            SaveProgress();
        }

        public void RecordEnding(ACBAEndingSystem.EndingType ending)
        {
            switch (ending)
            {
                case ACBAEndingSystem.EndingType.Airship:
                    airshipEnding = true;
                    break;

                case ACBAEndingSystem.EndingType.FrontDoor:
                    frontDoorEnding = true;
                    break;

                case ACBAEndingSystem.EndingType.Car:
                    carEnding = true;
                    break;

                case ACBAEndingSystem.EndingType.PoliceRescue:
                    policeRescueEnding = true;
                    break;
            }

            SaveProgress();
        }

        public void SaveProgress()
        {
            PlayerPrefs.SetInt("ACBA_Chapter1Completed",
                chapter1Completed ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_Chapter2Unlocked",
                chapter2Unlocked ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_Chapter2Completed",
                chapter2Completed ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_AirshipEnding",
                airshipEnding ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_FrontDoorEnding",
                frontDoorEnding ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_CarEnding",
                carEnding ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_PoliceRescueEnding",
                policeRescueEnding ? 1 : 0);

            PlayerPrefs.SetInt("ACBA_CurrentChapter",
                (int)currentChapter);

            PlayerPrefs.Save();
        }

        public void LoadProgress()
        {
            chapter1Completed =
                PlayerPrefs.GetInt("ACBA_Chapter1Completed", 0) == 1;

            chapter2Unlocked =
                PlayerPrefs.GetInt("ACBA_Chapter2Unlocked", 0) == 1;

            chapter2Completed =
                PlayerPrefs.GetInt("ACBA_Chapter2Completed", 0) == 1;

            airshipEnding =
                PlayerPrefs.GetInt("ACBA_AirshipEnding", 0) == 1;

            frontDoorEnding =
                PlayerPrefs.GetInt("ACBA_FrontDoorEnding", 0) == 1;

            carEnding =
                PlayerPrefs.GetInt("ACBA_CarEnding", 0) == 1;

            policeRescueEnding =
                PlayerPrefs.GetInt("ACBA_PoliceRescueEnding", 0) == 1;

            currentChapter = (Chapter)PlayerPrefs.GetInt(
                "ACBA_CurrentChapter", 1);
        }

        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey("ACBA_Chapter1Completed");
            PlayerPrefs.DeleteKey("ACBA_Chapter2Unlocked");
            PlayerPrefs.DeleteKey("ACBA_Chapter2Completed");
            PlayerPrefs.DeleteKey("ACBA_AirshipEnding");
            PlayerPrefs.DeleteKey("ACBA_FrontDoorEnding");
            PlayerPrefs.DeleteKey("ACBA_CarEnding");
            PlayerPrefs.DeleteKey("ACBA_PoliceRescueEnding");
            PlayerPrefs.DeleteKey("ACBA_CurrentChapter");

            currentChapter = Chapter.Chapter1;
            chapter1Completed = false;
            chapter2Unlocked = false;
            chapter2Completed = false;
            airshipEnding = false;
            frontDoorEnding = false;
            carEnding = false;
            policeRescueEnding = false;
        }

        private void Awake()
        {
            LoadProgress();
        }
    }
}
