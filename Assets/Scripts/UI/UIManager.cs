using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Screens")]
        [SerializeField] private GameObject mainMenuScreen;
        [SerializeField] private GameObject hostLobbyScreen;
        [SerializeField] private GameObject joinLobbyScreen;
        [SerializeField] private GameObject serverBrowserScreen;
        [SerializeField] private GameObject characterSelectScreen;
        [SerializeField] private GameObject abilitySelectScreen;
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private GameObject hudScreen;
        [SerializeField] private GameObject pauseScreen;
        [SerializeField] private GameObject resultsScreen;

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private Slider healthBar;
        [SerializeField] private GameObject[] abilityCooldownImages;
        [SerializeField] private TextMeshProUGUI[] abilityCooldownTexts;
        [SerializeField] private TextMeshProUGUI positionText;
        [SerializeField] private TextMeshProUGUI playerNameText;

        [Header("Lobby Elements")]
        [SerializeField] private Transform playerListParent;
        [SerializeField] private GameObject playerListItemPrefab;
        [SerializeField] private TextMeshProUGUI roomNameText;
        [SerializeField] private Button readyButton;
        [SerializeField] private Button startButton;

        [Header("Server Browser")]
        [SerializeField] private Transform serverListParent;
        [SerializeField] private GameObject serverListItemPrefab;
        [SerializeField] private TextMeshProUGUI noServersText;

        [Header("Results")]
        [SerializeField] private TextMeshProUGUI winnerNameText;
        [SerializeField] private Transform resultsListParent;
        [SerializeField] private GameObject resultItemPrefab;

        [Header("Loading")]
        [SerializeField] private Slider loadingBar;
        [SerializeField] private TextMeshProUGUI loadingText;

        private Core.GameState currentState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            ShowScreen(mainMenuScreen);
            SetupButtonListeners();
        }

        private void SetupButtonListeners()
        {
            Button[] hostButtons = hostLobbyScreen?.GetComponentsInChildren<Button>();
            Button[] joinButtons = joinLobbyScreen?.GetComponentsInChildren<Button>();
            Button[] mainButtons = mainMenuScreen?.GetComponentsInChildren<Button>();

            foreach (var btn in mainButtons)
            {
                string btnName = btn.name.ToLower();
                if (btnName.Contains("create") || btnName.Contains("host"))
                {
                    btn.onClick.AddListener(OnCreateMatchClicked);
                }
                else if (btnName.Contains("join"))
                {
                    btn.onClick.AddListener(OnJoinMatchClicked);
                }
                else if (btnName.Contains("settings"))
                {
                    btn.onClick.AddListener(OnSettingsClicked);
                }
            }
        }

        private void ShowScreen(GameObject screen)
        {
            if (mainMenuScreen != null) mainMenuScreen.SetActive(false);
            if (hostLobbyScreen != null) hostLobbyScreen.SetActive(false);
            if (joinLobbyScreen != null) joinLobbyScreen.SetActive(false);
            if (serverBrowserScreen != null) serverBrowserScreen.SetActive(false);
            if (characterSelectScreen != null) characterSelectScreen.SetActive(false);
            if (abilitySelectScreen != null) abilitySelectScreen.SetActive(false);
            if (loadingScreen != null) loadingScreen.SetActive(false);
            if (hudScreen != null) hudScreen.SetActive(false);
            if (pauseScreen != null) pauseScreen.SetActive(false);
            if (resultsScreen != null) resultsScreen.SetActive(false);

            if (screen != null) screen.SetActive(true);
        }

        public void ShowMainMenu()
        {
            ShowScreen(mainMenuScreen);
        }

        public void ShowScreen(string screenName)
        {
            switch (screenName.ToLower())
            {
                case "mainmenu": ShowMainMenu(); break;
                case "settings": OnSettingsClicked(); break;
                case "shop": ShowShop(); break;
                case "characterselect": ShowCharacterSelect(); break;
                case "abilityselect": ShowAbilitySelect(); break;
            }
        }

        public void ShowShop()
        {
            Core.SceneLoader.Instance?.LoadScene("Shop");
        }

        public void ShowHostLobby(string roomName)
        {
            ShowScreen(hostLobbyScreen);
            if (roomNameText != null) roomNameText.text = roomName;
            UpdatePlayerList();
        }

        public void ShowJoinLobby()
        {
            ShowScreen(joinLobbyScreen);
            UpdatePlayerList();
        }

        public void ShowServerBrowser()
        {
            ShowScreen(serverBrowserScreen);
            RefreshServerList();
        }

        public void ShowCharacterSelect()
        {
            ShowScreen(characterSelectScreen);
        }

        public void ShowAbilitySelect()
        {
            ShowScreen(abilitySelectScreen);
        }

        public void ShowLoading(string text, float progress)
        {
            ShowScreen(loadingScreen);
            if (loadingText != null) loadingText.text = text;
            if (loadingBar != null) loadingBar.value = progress;
        }

        public void ShowHUD()
        {
            ShowScreen(hudScreen);
            if (playerNameText != null)
            {
                playerNameText.text = PlayerPrefs.GetString("PlayerName", "Player");
            }
        }

        public void ShowPause()
        {
            pauseScreen?.SetActive(true);
        }

        public void HidePause()
        {
            pauseScreen?.SetActive(false);
        }

        public void ShowResults(int winnerId, Network.PlayerData[] results)
        {
            ShowScreen(resultsScreen);

            if (winnerNameText != null)
            {
                string winnerName = "Unknown";
                foreach (var r in results)
                {
                    if (r.PlayerId == winnerId)
                    {
                        winnerName = r.PlayerName;
                        break;
                    }
                }
                winnerNameText.text = $"{winnerName} Wins!";
            }

            UpdateResultsList(results);
        }

        public void UpdateHUD(int timer, float healthPercent, int score, int position)
        {
            if (timerText != null)
            {
                int minutes = timer / 60;
                int seconds = timer % 60;
                timerText.text = $"{minutes:00}:{seconds:00}";
            }

            if (healthBar != null) healthBar.value = healthPercent;
            if (scoreText != null) scoreText.text = score.ToString();
            if (positionText != null) positionText.text = $"#{position}";
        }

        public void UpdateAbilityCooldowns(float[] cooldownPercents)
        {
            for (int i = 0; i < cooldownPercents.Length && i < abilityCooldownImages.Length; i++)
            {
                if (abilityCooldownImages[i] != null)
                {
                    abilityCooldownImages[i].SetActive(cooldownPercents[i] < 1f);
                }
                if (abilityCooldownTexts[i] != null)
                {
                    abilityCooldownTexts[i].text = Mathf.CeilToInt((1f - cooldownPercents[i]) * 10f).ToString();
                }
            }
        }

        public void UpdatePlayerList()
        {
            if (playerListParent == null) return;

            foreach (Transform child in playerListParent)
            {
                Destroy(child.gameObject);
            }

            var players = Network.ServerManager.Instance?.GetPlayers();
            if (players != null)
            {
                foreach (var player in players)
                {
                    if (playerListItemPrefab != null)
                    {
                        GameObject item = Instantiate(playerListItemPrefab, playerListParent);
                        TextMeshProUGUI nameText = item.GetComponentInChildren<TextMeshProUGUI>();
                        if (nameText != null) nameText.text = player.PlayerName;
                    }
                }
            }
        }

        public void RefreshServerList()
        {
            if (serverListParent == null) return;

            foreach (Transform child in serverListParent)
            {
                Destroy(child.gameObject);
            }

            if (noServersText != null) noServersText.text = "Searching for servers...";
        }

        public void AddServerToList(Network.LANServerDiscovery.ServerInfo info)
        {
            if (serverListItemPrefab != null && serverListParent != null)
            {
                if (noServersText != null) noServersText.gameObject.SetActive(false);

                GameObject item = Instantiate(serverListItemPrefab, serverListParent);
                ServerListItem listItem = item.GetComponent<ServerListItem>();
                if (listItem != null)
                {
                    listItem.SetServerInfo(info);
                }
            }
        }

        private void UpdateResultsList(Network.PlayerData[] results)
        {
            if (resultsListParent == null) return;

            foreach (Transform child in resultsListParent)
            {
                Destroy(child.gameObject);
            }

            System.Array.Sort(results, (a, b) => b.Score.CompareTo(a.Score));

            for (int i = 0; i < results.Length; i++)
            {
                if (resultItemPrefab != null)
                {
                    GameObject item = Instantiate(resultItemPrefab, resultsListParent);
                    ResultItem ri = item.GetComponent<ResultItem>();
                    if (ri != null)
                    {
                        ri.SetData(i + 1, results[i]);
                    }
                }
            }
        }

        private void OnCreateMatchClicked()
        {
            string roomName = PlayerPrefs.GetString("RoomName", "Chaos Room");
            Network.ServerManager.Instance?.CreateRoom(roomName, false, "");
            ShowHostLobby(roomName);
        }

        private void OnJoinMatchClicked()
        {
            ShowServerBrowser();
        }

        private void OnSettingsClicked()
        {
            Core.SceneLoader.Instance?.LoadScene("Settings");
        }

        public void OnReadyClicked()
        {
            int playerId = Network.NetworkManager.Instance?.LocalPlayerId ?? 0;
            Network.ServerManager.Instance?.SetPlayerReady(playerId, true);

            if (readyButton != null)
            {
                readyButton.interactable = false;
                TextMeshProUGUI btnText = readyButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null) btnText.text = "Ready!";
            }
        }

        public void OnStartMatchClicked()
        {
            Network.ServerManager.Instance?.StartMatch();
        }

        public void OnBackClicked()
        {
            ShowMainMenu();
        }

        public void OnResumeClicked()
        {
            HidePause();
            Core.GameManager.Instance?.ResumeGame();
        }

        public void OnLeaveMatchClicked()
        {
            Network.ServerManager.Instance?.LeaveRoom();
            Network.NetworkManager.Instance?.Disconnect();
            ShowMainMenu();
        }
    }

    public class ServerListItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI serverNameText;
        [SerializeField] private TextMeshProUGUI playerCountText;
        [SerializeField] private TextMeshProUGUI pingText;
        [SerializeField] private UnityEngine.UI.Button joinButton;

        private Network.LANServerDiscovery.ServerInfo serverInfo;

        public void SetServerInfo(Network.LANServerDiscovery.ServerInfo info)
        {
            serverInfo = info;

            if (serverNameText != null) serverNameText.text = info.ServerName;
            if (playerCountText != null) playerCountText.text = $"{info.CurrentPlayers}/{info.MaxPlayers}";
            if (pingText != null) pingText.text = $"{info.Ping}ms";

            if (joinButton != null)
            {
                joinButton.onClick.RemoveAllListeners();
                joinButton.onClick.AddListener(JoinServer);
                joinButton.interactable = info.CurrentPlayers < info.MaxPlayers;
            }
        }

        private void JoinServer()
        {
            Network.ServerManager.Instance?.JoinRoom(serverInfo.HostIP, serverInfo.Port);
            UIManager.Instance?.ShowJoinLobby();
        }
    }

    public class ResultItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI killsText;

        public void SetData(int rank, Network.PlayerData data)
        {
            if (rankText != null) rankText.text = $"#{rank}";
            if (nameText != null) nameText.text = data.PlayerName;
            if (scoreText != null) scoreText.text = data.Score.ToString();
        }
    }
}
