using UnityEngine;
using System.Collections.Generic;

namespace ChaosRun.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource sfxSource2;
        [SerializeField] private AudioSource uiSource;

        [Header("Clips")]
        [SerializeField] private AudioClip[] musicClips;
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip dashSound;
        [SerializeField] private AudioClip slideSound;
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip victorySound;
        [SerializeField] private AudioClip countdownSound;
        [SerializeField] private AudioClip abilitySounds;
        [SerializeField] private AudioClip coinPickupSound;
        [SerializeField] private AudioClip emoteSound;
        [SerializeField] private AudioClip crowdCheer;
        [SerializeField] private AudioClip crowdBoo;

        [Header("Settings")]
        [SerializeField] [Range(0, 1)] private float masterVolume = 1f;
        [SerializeField] [Range(0, 1)] private float musicVolume = 0.8f;
        [SerializeField] [Range(0, 1)] private float sfxVolume = 1f;

        private int currentMusicIndex;
        private bool isMusicPlaying;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
        }

        private void Start()
        {
            PlayMusic();
        }

        private void LoadSettings()
        {
            var settings = SaveSystem.SaveManager.Instance?.GetSettings();
            if (settings != null)
            {
                masterVolume = settings.MasterVolume;
                musicVolume = settings.MusicVolume;
                sfxVolume = settings.SFXVolume;
            }

            UpdateVolumes();
        }

        private void UpdateVolumes()
        {
            if (musicSource != null)
            {
                musicSource.volume = masterVolume * musicVolume;
            }
            if (sfxSource != null) sfxSource.volume = masterVolume * sfxVolume;
            if (sfxSource2 != null) sfxSource2.volume = masterVolume * sfxVolume;
            if (uiSource != null) uiSource.volume = masterVolume * sfxVolume;
        }

        public void PlayMusic()
        {
            if (musicClips == null || musicClips.Length == 0) return;
            if (musicSource == null) return;

            musicSource.clip = musicClips[currentMusicIndex];
            musicSource.loop = true;
            musicSource.Play();
            isMusicPlaying = true;
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
                isMusicPlaying = false;
            }
        }

        public void PlayNextMusic()
        {
            currentMusicIndex = (currentMusicIndex + 1) % musicClips.Length;
            if (musicSource != null)
            {
                musicSource.clip = musicClips[currentMusicIndex];
                musicSource.Play();
            }
        }

        public void PlayJump()
        {
            PlayOneShot(jumpSound);
        }

        public void PlayDash()
        {
            PlayOneShot(dashSound);
        }

        public void PlaySlide()
        {
            PlayOneShot(slideSound);
        }

        public void PlayHit()
        {
            PlayOneShot(hitSound);
        }

        public void PlayDeath()
        {
            PlayOneShot(deathSound);
        }

        public void PlayVictory()
        {
            PlayOneShot(victorySound);
            PlayOneShot(crowdCheer);
        }

        public void PlayDefeat()
        {
            PlayOneShot(crowdBoo);
        }

        public void PlayCountdown()
        {
            PlayOneShot(countdownSound);
        }

        public void PlayAbility()
        {
            PlayOneShot(abilitySounds);
        }

        public void PlayCoinPickup()
        {
            PlayOneShot(coinPickupSound);
        }

        public void PlayEmote()
        {
            PlayOneShot(emoteSound);
        }

        public void PlaySoundAtPosition(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, volume * masterVolume * sfxVolume);
        }

        private void PlayOneShot(AudioClip clip)
        {
            if (clip == null) return;

            if (sfxSource != null && !sfxSource.isPlaying)
            {
                sfxSource.PlayOneShot(clip, masterVolume * sfxVolume);
            }
            else if (sfxSource2 != null)
            {
                sfxSource2.PlayOneShot(clip, masterVolume * sfxVolume);
            }
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void ToggleMute()
        {
            masterVolume = masterVolume > 0 ? 0 : 1f;
            UpdateVolumes();
        }
    }
}
