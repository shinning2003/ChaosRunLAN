using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.UI
{
    public class SettingsUIController : MonoBehaviour
    {
        [Header("Volume Sliders")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;

        [Header("Toggles")]
        [SerializeField] private Toggle vibrationToggle;
        [SerializeField] private Toggle fpsToggle;

        [Header("Dropdowns")]
        [SerializeField] private TMP_Dropdown graphicsDropdown;
        [SerializeField] private TMP_Dropdown controlDropdown;

        [Header("UI Elements")]
        [SerializeField] private Slider joystickSizeSlider;
        [SerializeField] private TMP_InputField playerNameInput;

        [Header("Buttons")]
        [SerializeField] private Button applyButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button resetButton;

        private SaveSystem.GameSettings currentSettings;

        private void Start()
        {
            LoadSettings();
            SetupListeners();
        }

        private void LoadSettings()
        {
            currentSettings = SaveSystem.SaveManager.Instance?.GetSettings() ?? new SaveSystem.GameSettings();

            if (masterVolumeSlider != null) masterVolumeSlider.value = currentSettings.MasterVolume;
            if (musicVolumeSlider != null) musicVolumeSlider.value = currentSettings.MusicVolume;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = currentSettings.SFXVolume;
            if (vibrationToggle != null) vibrationToggle.isOn = currentSettings.VibrationEnabled;
            if (fpsToggle != null) fpsToggle.isOn = currentSettings.ShowFPS;
            if (graphicsDropdown != null) graphicsDropdown.value = currentSettings.GraphicsQuality;
            if (controlDropdown != null) controlDropdown.value = currentSettings.ControlScheme;
            if (joystickSizeSlider != null) joystickSizeSlider.value = currentSettings.JoystickSize;
            if (playerNameInput != null) playerNameInput.text = SaveSystem.SaveManager.Instance?.GetPlayerName() ?? "Player";
        }

        private void SetupListeners()
        {
            if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            if (vibrationToggle != null) vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
            if (fpsToggle != null) fpsToggle.onValueChanged.AddListener(OnFPSToggleChanged);
            if (graphicsDropdown != null) graphicsDropdown.onValueChanged.AddListener(OnGraphicsChanged);
            if (controlDropdown != null) controlDropdown.onValueChanged.AddListener(OnControlChanged);
            if (joystickSizeSlider != null) joystickSizeSlider.onValueChanged.AddListener(OnJoystickSizeChanged);
            if (playerNameInput != null) playerNameInput.onEndEdit.AddListener(OnNameChanged);

            if (applyButton != null) applyButton.onClick.AddListener(ApplySettings);
            if (backButton != null) backButton.onClick.AddListener(OnBack);
            if (resetButton != null) resetButton.onClick.AddListener(ResetSettings);
        }

        private void OnMasterVolumeChanged(float value)
        {
            currentSettings.MasterVolume = value;
            Audio.AudioManager.Instance?.SetMasterVolume(value);
        }

        private void OnMusicVolumeChanged(float value)
        {
            currentSettings.MusicVolume = value;
            Audio.AudioManager.Instance?.SetMusicVolume(value);
        }

        private void OnSFXVolumeChanged(float value)
        {
            currentSettings.SFXVolume = value;
            Audio.AudioManager.Instance?.SetSFXVolume(value);
        }

        private void OnVibrationChanged(bool value)
        {
            currentSettings.VibrationEnabled = value;
        }

        private void OnFPSToggleChanged(bool value)
        {
            currentSettings.ShowFPS = value;
        }

        private void OnGraphicsChanged(int value)
        {
            currentSettings.GraphicsQuality = value;
            QualitySettings.SetQualityLevel(value, true);
        }

        private void OnControlChanged(int value)
        {
            currentSettings.ControlScheme = value;
        }

        private void OnJoystickSizeChanged(float value)
        {
            currentSettings.JoystickSize = value;
        }

        private void OnNameChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                SaveSystem.SaveManager.Instance?.SetPlayerName(value.Trim());
                PlayerPrefs.SetString("PlayerName", value.Trim());
            }
        }

        private void ApplySettings()
        {
            SaveSystem.SaveManager.Instance?.SaveSettings(currentSettings);
            SaveSystem.SaveManager.Instance?.SaveGame();
            Debug.Log("[Settings] Settings saved");
        }

        private void ResetSettings()
        {
            currentSettings = new SaveSystem.GameSettings();
            LoadSettings();
            ApplySettings();
        }

        private void OnBack()
        {
            ApplySettings();
            UIManager.Instance?.ShowMainMenu();
        }

        private void OnDestroy()
        {
            ApplySettings();
        }
    }
}
