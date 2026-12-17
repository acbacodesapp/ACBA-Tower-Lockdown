
using UnityEngine;

namespace ACBA
{
    public class ACBASettingsSystem : MonoBehaviour
    {
        [Header("Audio")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 1f;
        [Range(0f, 1f)] public float effectsVolume = 1f;

        [Header("Controls")]
        public float lookSensitivity = 1f;
        public bool invertCameraY;

        [Header("Graphics")]
        [Range(0, 5)] public int graphicsQuality = 3;
        [Range(0.5f, 2f)] public float brightness = 1f;

        private void Awake()
        {
            LoadSettings();
            ApplySettings();
        }

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            ApplySettings();
            SaveSettings();
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            SaveSettings();
        }

        public void SetEffectsVolume(float value)
        {
            effectsVolume = Mathf.Clamp01(value);
            SaveSettings();
        }

        public void SetLookSensitivity(float value)
        {
            lookSensitivity = Mathf.Clamp(value, 0.1f, 5f);
            SaveSettings();
        }

        public void SetInvertCameraY(bool value)
        {
            invertCameraY = value;
            SaveSettings();
        }

        public void SetGraphicsQuality(int value)
        {
            graphicsQuality = Mathf.Clamp(value, 0, 5);
            ApplySettings();
            SaveSettings();
        }

        public void SetBrightness(float value)
        {
            brightness = Mathf.Clamp(value, 0.5f, 2f);
            SaveSettings();
        }

        public void ApplySettings()
        {
            AudioListener.volume = masterVolume;
            QualitySettings.SetQualityLevel(graphicsQuality);
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat("ACBA_MasterVolume", masterVolume);
            PlayerPrefs.SetFloat("ACBA_MusicVolume", musicVolume);
            PlayerPrefs.SetFloat("ACBA_EffectsVolume", effectsVolume);
            PlayerPrefs.SetFloat("ACBA_LookSensitivity", lookSensitivity);
            PlayerPrefs.SetInt("ACBA_InvertCameraY", invertCameraY ? 1 : 0);
            PlayerPrefs.SetInt("ACBA_GraphicsQuality", graphicsQuality);
            PlayerPrefs.SetFloat("ACBA_Brightness", brightness);
            PlayerPrefs.Save();
        }

        public void LoadSettings()
        {
            masterVolume = PlayerPrefs.GetFloat("ACBA_MasterVolume", 1f);
            musicVolume = PlayerPrefs.GetFloat("ACBA_MusicVolume", 1f);
            effectsVolume = PlayerPrefs.GetFloat("ACBA_EffectsVolume", 1f);
            lookSensitivity = PlayerPrefs.GetFloat("ACBA_LookSensitivity", 1f);
            invertCameraY = PlayerPrefs.GetInt("ACBA_InvertCameraY", 0) == 1;
            graphicsQuality = PlayerPrefs.GetInt("ACBA_GraphicsQuality", 3);
            brightness = PlayerPrefs.GetFloat("ACBA_Brightness", 1f);
        }

        public void ResetSettings()
        {
            PlayerPrefs.DeleteKey("ACBA_MasterVolume");
            PlayerPrefs.DeleteKey("ACBA_MusicVolume");
            PlayerPrefs.DeleteKey("ACBA_EffectsVolume");
            PlayerPrefs.DeleteKey("ACBA_LookSensitivity");
            PlayerPrefs.DeleteKey("ACBA_InvertCameraY");
            PlayerPrefs.DeleteKey("ACBA_GraphicsQuality");
            PlayerPrefs.DeleteKey("ACBA_Brightness");

            LoadSettings();
            ApplySettings();
            SaveSettings();
        }
    }
}
