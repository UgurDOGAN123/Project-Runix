using System.Collections;
using Runix.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runix.Sound
{
    public enum Sfx { Start, Card, Win, Lose }

    /// <summary>
    /// Müzik ve ses efektlerini yönetir. Sahneler arasında yaşar (DontDestroyOnLoad).
    /// Müzik sahneye göre kendiliğinden değişir: PlayScene -> savaş, diğerleri -> menü.
    /// Başka scriptlerden: AudioManager.Play(Sfx.Card);
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Müzik")]
        [SerializeField] AudioClip menuMusic;
        [SerializeField] AudioClip battleMusic;
        [SerializeField] AudioClip bossMusic;

        [Header("Ses efektleri")]
        [SerializeField] AudioClip startSfx;
        [SerializeField] AudioClip cardSfx;
        [SerializeField] AudioClip winSfx;
        [SerializeField] AudioClip loseSfx;

        [Header("Ses seviyeleri")]
        [SerializeField, Range(0f, 1f)] float musicVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] float sfxVolume = 0.8f;
        [Tooltip("Zafer/yenilgi sesi çalarken müziğin ne kadarı duyulsun (0-1)")]
        [SerializeField, Range(0f, 1f)] float duckAmount = 0.2f;

        const string MusicKey = "MusicVolume";
        const string SfxKey = "SfxVolume";

        AudioSource music;
        AudioSource sfx;
        Coroutine duckRoutine;

        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        void Awake()
        {
            // Sahnelerin her birine konulabilir, ikincisi kendini siler
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);   // GameObject sahnenin kökünde olmalı

            music = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;

            sfx = gameObject.AddComponent<AudioSource>();
            sfx.loop = false;
            sfx.playOnAwake = false;

            musicVolume = PlayerPrefs.GetFloat(MusicKey, musicVolume);
            sfxVolume = PlayerPrefs.GetFloat(SfxKey, sfxVolume);
            music.volume = musicVolume;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void Start()
        {
            if (Instance == this) PlayMusicForScene(SceneManager.GetActiveScene().name);
        }

        void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) => PlayMusicForScene(scene.name);

        void PlayMusicForScene(string sceneName)
        {
            PlayMusic(sceneName == SceneNameStruct.PlayScene ? battleMusic : menuMusic);
        }

        // ---------- Müzik ----------

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) { music.Stop(); music.clip = null; return; }
            if (music.clip == clip && music.isPlaying) return;   // aynı parça baştan başlamasın

            music.clip = clip;
            music.volume = musicVolume;
            music.Play();
        }

        /// <summary>Savaş müziğini normal ya da boss parçasına geçirir.</summary>
        public void SetBossMusic(bool boss) => PlayMusic(boss ? bossMusic : battleMusic);

        // ---------- Efekt ----------

        public static void Play(Sfx type) => Instance?.PlaySfx(type);

        public void PlaySfx(Sfx type)
        {
            AudioClip clip = type switch
            {
                Sfx.Start => startSfx,
                Sfx.Card => cardSfx,
                Sfx.Win => winSfx,
                Sfx.Lose => loseSfx,
                _ => null
            };
            if (clip == null) return;

            sfx.PlayOneShot(clip, sfxVolume);

            // Zafer/yenilgi sırasında müzik kısılsın
            if (type == Sfx.Win || type == Sfx.Lose) Duck(clip.length);
        }

        void Duck(float seconds)
        {
            if (duckRoutine != null) StopCoroutine(duckRoutine);
            duckRoutine = StartCoroutine(DuckRoutine(seconds));
        }

        IEnumerator DuckRoutine(float seconds)
        {
            music.volume = musicVolume * duckAmount;
            yield return new WaitForSecondsRealtime(seconds);   // oyun duraksa bile çalışır
            music.volume = musicVolume;
            duckRoutine = null;
        }

        // ---------- Ses ayarı (Options paneli için) ----------

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            music.volume = musicVolume;
            PlayerPrefs.SetFloat(MusicKey, musicVolume);
        }

        public void SetSfxVolume(float value)
        {
            sfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxKey, sfxVolume);
        }
    }
}
