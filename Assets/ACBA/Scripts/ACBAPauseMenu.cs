
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

namespace ACBA
{
    public class ACBAPauseMenu : MonoBehaviour
    {
        [Header("Scene Settings")]
        public string mainMenuScene = "MainMenu";

        [Header("Menu Events")]
        public UnityEvent onSettingsOpened;
        public UnityEvent onPause;
        public UnityEvent onResume;

        public bool isPaused;

        private string currentScene;

        private void Start()
        {
            currentScene = SceneManager.GetActiveScene().name;
            Time.timeScale = 1f;
        }

        public void PauseGame()
        {
            if (isPaused)
                return;

            isPaused = true;
            Time.timeScale = 0f;
            onPause?.Invoke();
        }

        public void ResumeGame()
        {
            if (!isPaused)
                return;

            isPaused = false;
            Time.timeScale = 1f;
            onResume?.Invoke();
        }

        public void OpenSettings()
        {
            onSettingsOpened?.Invoke();
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            isPaused = false;
            SceneManager.LoadScene(currentScene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            isPaused = false;
            SceneManager.LoadScene(mainMenuScene);
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}
