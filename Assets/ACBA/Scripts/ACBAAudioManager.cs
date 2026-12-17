
using UnityEngine;
using UnityEngine.Audio;

namespace ACBA
{
    public class ACBAAudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        public AudioSource musicSource;
        public AudioSource ambienceSource;
        public AudioSource effectsSource;
        public AudioSource enemySource;

        [Header("Volume")]
        [Range(0f, 1f)] public float musicVolume = 1f;
        [Range(0f, 1f)] public float ambienceVolume = 1f;
        [Range(0f, 1f)] public float effectsVolume = 1f;
        [Range(0f, 1f)] public float enemyVolume = 1f;

        [Header("Audio Clips")]
        public AudioClip backgroundMusic;
        public AudioClip rainSound;
        public AudioClip thunderSound;
        public AudioClip towerAmbience;
        public AudioClip rot3rcWhisper;
        public AudioClip rot3rcLaugh;

        private void Start()
        {
            ApplyVolumes();
            PlayMusic(backgroundMusic);
            PlayAmbience(towerAmbience);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (musicSource == null || clip == null)
                return;

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayAmbience(AudioClip clip)
        {
            if (ambienceSource == null || clip == null)
                return;

            ambienceSource.clip = clip;
            ambienceSource.loop = true;
            ambienceSource.Play();
        }

        public void PlayRain()
        {
            PlayAmbience(rainSound);
        }

        public void PlayThunder()
        {
            PlayEffect(thunderSound);
        }

        public void PlayEffect(AudioClip clip)
        {
            if (effectsSource != null && clip != null)
                effectsSource.PlayOneShot(clip);
        }

        public void PlayRot3rcWhisper()
        {
            if (enemySource != null && rot3rcWhisper != null)
                enemySource.PlayOneShot(rot3rcWhisper);
        }

        public void PlayRot3rcLaugh()
        {
            if (enemySource != null && rot3rcLaugh != null)
                enemySource.PlayOneShot(rot3rcLaugh);
        }

        public void StopMusic()
        {
            if (musicSource != null)
                musicSource.Stop();
        }

        public void StopAmbience()
        {
            if (ambienceSource != null)
                ambienceSource.Stop();
        }

        public void ApplyVolumes()
        {
            if (musicSource != null)
                musicSource.volume = musicVolume;

            if (ambienceSource != null)
                ambienceSource.volume = ambienceVolume;

            if (effectsSource != null)
                effectsSource.volume = effectsVolume;

            if (enemySource != null)
                enemySource.volume = enemyVolume;
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            ApplyVolumes();
        }

        public void SetAmbienceVolume(float value)
        {
            ambienceVolume = Mathf.Clamp01(value);
            ApplyVolumes();
        }

        public void SetEffectsVolume(float value)
        {
            effectsVolume = Mathf.Clamp01(value);
            ApplyVolumes();
        }

        public void SetEnemyVolume(float value)
        {
            enemyVolume = Mathf.Clamp01(value);
            ApplyVolumes();
        }
    }
}
