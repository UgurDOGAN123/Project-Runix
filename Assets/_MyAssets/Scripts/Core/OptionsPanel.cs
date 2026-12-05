using System.Collections.Generic;
using Runix.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Runix.UI
{
    /// <summary>
    /// Ekran ayarlarını (tam ekran, çözünürlük) PlayerPrefs'ten okuyup oyun açılırken uygular.
    /// Ses ayarları AudioManager'da saklanır.
    /// </summary>
    public static class GameSettings
    {
        public const string FullscreenKey = "Fullscreen";
        public const string ResWidthKey = "ResWidth";
        public const string ResHeightKey = "ResHeight";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ApplyOnStart()
        {
            bool full = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            int w = PlayerPrefs.GetInt(ResWidthKey, Screen.width);
            int h = PlayerPrefs.GetInt(ResHeightKey, Screen.height);
            Screen.SetResolution(w, h, full);
        }
    }

    /// <summary>Options paneli: müzik, efekt sesi, tam ekran, çözünürlük.</summary>
    public class OptionsPanel : MonoBehaviour
    {
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider sfxSlider;
        [SerializeField] Toggle fullscreenToggle;
        [SerializeField] TMP_Dropdown resolutionDropdown;

        readonly List<Vector2Int> resolutions = new();

        void Awake()
        {
            BuildResolutionList();
        }

        void OnEnable()
        {
            // Mevcut değerleri göster (olay tetiklemeden)
            var audio = AudioManager.Instance;
            musicSlider.SetValueWithoutNotify(audio != null ? audio.MusicVolume : PlayerPrefs.GetFloat("MusicVolume", 0.5f));
            sfxSlider.SetValueWithoutNotify(audio != null ? audio.SfxVolume : PlayerPrefs.GetFloat("SfxVolume", 0.8f));
            fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
            SelectCurrentResolution();

            musicSlider.onValueChanged.AddListener(OnMusicChanged);
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        }

        void OnDisable()
        {
            musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
            sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
            fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
            resolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
            PlayerPrefs.Save();
        }

        // ---------- Ses ----------

        void OnMusicChanged(float value) => AudioManager.Instance?.SetMusicVolume(value);

        void OnSfxChanged(float value) => AudioManager.Instance?.SetSfxVolume(value);

        // ---------- Ekran ----------

        void OnFullscreenChanged(bool isOn)
        {
            Screen.fullScreen = isOn;
            PlayerPrefs.SetInt(GameSettings.FullscreenKey, isOn ? 1 : 0);
        }

        void BuildResolutionList()
        {
            resolutions.Clear();
            var options = new List<string>();

            // Aynı boyuttaki (farklı yenileme hızlı) çözünürlükleri tek say
            foreach (var r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (resolutions.Contains(size)) continue;
                resolutions.Add(size);
                options.Add($"{r.width} x {r.height}");
            }

            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(options);
        }

        void SelectCurrentResolution()
        {
            int index = resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
            if (index < 0) index = resolutions.Count - 1;   // bulunamazsa en büyüğü
            resolutionDropdown.SetValueWithoutNotify(index);
            resolutionDropdown.RefreshShownValue();
        }

        void OnResolutionChanged(int index)
        {
            var size = resolutions[index];
            Screen.SetResolution(size.x, size.y, Screen.fullScreen);
            PlayerPrefs.SetInt(GameSettings.ResWidthKey, size.x);
            PlayerPrefs.SetInt(GameSettings.ResHeightKey, size.y);
        }
    }
}
