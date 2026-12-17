
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

namespace ACBA
{
    public class ACBAMainMenu : MonoBehaviour
    {
        [Header("Scene Names")]
        public string mainMenuScene = "MainMenu";
        public string chapter1Scene = "ACBA_Chapter1_Blockout";
        public string chapter2Scene = "ACBA_Chapter2_OfficeComplex_Blockout";

        [Header("Systems")]
        public ACBAChapterProgression progression;
        public ACBASaveSystem saveSystem;

        [Header("Menu Events")]
        public UnityEvent onSettingsOpened;
        public UnityEvent onContinueUnavailable;

        public void NewGame()
        {
            if (progression != null)
                progression.ResetProgress();

            SceneManager.LoadScene(chapter1Scene);
        }

        public void ContinueGame()
        {
            if (saveSystem == null)
            {
                onContinueUnavailable?.Invoke();
                return;
            }

            ACBASaveData save = saveSystem.LoadGame(0);

            if (save == null || !save.hasSave)
            {
                onContinueUnavailable?.Invoke();
                return;
            }

            if (!string.IsNullOrEmpty(save.currentScene))
                SceneManager.LoadScene(save.currentScene);
            else if (save.chapter == 2)
                SceneManager.LoadScene(chapter2Scene);
            else
                SceneManager.LoadScene(chapter1Scene);
        }

        public void SelectChapter1()
        {
            SceneManager.LoadScene(chapter1Scene);
        }

        public void SelectChapter2()
        {
            if (progression == null || !progression.chapter2Unlocked)
                return;

            SceneManager.LoadScene(chapter2Scene);
        }

        public void OpenSettings()
        {
            onSettingsOpened?.Invoke();
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public bool IsChapter2Unlocked()
        {
            return progression != null &&
                   progression.chapter2Unlocked;
        }
    }
}
