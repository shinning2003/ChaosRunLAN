using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace ChaosRun.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button createMatchButton;
        [SerializeField] private Button joinMatchButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button shopButton;

        [Header("Name Input")]
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private GameObject nameInputPanel;

        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject nameInputOverlay;

        private void Start()
        {
            SetupButtons();
            CheckPlayerName();
        }

        private void SetupButtons()
        {
            if (createMatchButton != null)
            {
                createMatchButton.onClick.AddListener(OnCreateMatchClicked);
            }
            if (joinMatchButton != null)
            {
                joinMatchButton.onClick.AddListener(OnJoinMatchClicked);
            }
            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OnSettingsClicked);
            }
            if (shopButton != null)
            {
                shopButton.onClick.AddListener(OnShopClicked);
            }
        }

        private void CheckPlayerName()
        {
            string savedName = PlayerPrefs.GetString("PlayerName", "");
            if (string.IsNullOrEmpty(savedName))
            {
                ShowNameInput();
            }
            else
            {
                HideNameInput();
            }
        }

        private void ShowNameInput()
        {
            if (nameInputPanel != null) nameInputPanel.SetActive(true);
            if (nameInputOverlay != null) nameInputOverlay.SetActive(true);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        }

        private void HideNameInput()
        {
            if (nameInputPanel != null) nameInputPanel.SetActive(false);
            if (nameInputOverlay != null) nameInputOverlay.SetActive(false);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        }

        public void OnNameSubmitted()
        {
            if (nameInputField != null && !string.IsNullOrWhiteSpace(nameInputField.text))
            {
                string name = nameInputField.text.Trim();
                SaveSystem.SaveManager.Instance?.SetPlayerName(name);
                PlayerPrefs.SetString("PlayerName", name);
                HideNameInput();
            }
        }

        private void OnCreateMatchClicked()
        {
            Audio.AudioManager.Instance?.PlaySoundAtPosition(null, Vector3.zero);

            Network.ServerManager.Instance?.CreateRoom(
                PlayerPrefs.GetString("RoomName", "Chaos Room"),
                false,
                ""
            );

            Network.NetworkManager.Instance?.StartHost();

            Core.SceneLoader.Instance?.LoadLobby();
        }

        private void OnJoinMatchClicked()
        {
            Network.LANServerDiscovery.Instance?.StartDiscovery();
            Core.SceneLoader.Instance?.LoadLobby();
        }

        private void OnSettingsClicked()
        {
            UIManager.Instance?.ShowScreen("Settings");
        }

        private void OnShopClicked()
        {
            Core.SceneLoader.Instance?.LoadScene("Shop");
        }

        private void OnQuitClicked()
        {
            SaveSystem.SaveManager.Instance?.SaveGame();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
