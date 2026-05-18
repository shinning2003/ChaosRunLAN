using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.UI
{
    public class LobbyUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI roomNameText;
        [SerializeField] private TextMeshProUGUI playerCountText;
        [SerializeField] private Transform playerListContainer;
        [SerializeField] private GameObject playerSlotPrefab;
        [SerializeField] private Button readyButton;
        [SerializeField] private Button startButton;
        [SerializeField] private Button leaveButton;
        [SerializeField] private Button backButton;
        [SerializeField] private TextMeshProUGUI readyButtonText;
        [SerializeField] private TextMeshProUGUI startButtonText;
        [SerializeField] private Dropdown mapDropdown;
        [SerializeField] private Dropdown gameModeDropdown;
        [SerializeField] private Toggle passwordToggle;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_InputField roomNameInput;

        [Header("Map Options")]
        [SerializeField] private string[] mapNames;

        [Header("Game Modes")]
        [SerializeField] private string[] gameModes;

        private List<GameObject> playerSlots = new List<GameObject>();
        private bool isHost;
        private bool isReady;

        private void Start()
        {
            SetupUI();
            SubscribeToEvents();
        }

        private void SetupUI()
        {
            if (mapDropdown != null && mapNames != null)
            {
                mapDropdown.ClearOptions();
                mapDropdown.AddOptions(new List<string>(mapNames));
            }

            if (gameModeDropdown != null && gameModes != null)
            {
                gameModeDropdown.ClearOptions();
                gameModeDropdown.AddOptions(new List<string>(gameModes));
            }

            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartClicked);
            }

            if (readyButton != null)
            {
                readyButton.onClick.AddListener(OnReadyClicked);
            }

            if (leaveButton != null)
            {
                leaveButton.onClick.AddListener(OnLeaveClicked);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClicked);
            }
        }

        private void SubscribeToEvents()
        {
            Network.ServerManager sm = Network.ServerManager.Instance;
            if (sm != null)
            {
                sm.OnPlayerJoined += OnPlayerJoined;
                sm.OnPlayerLeft += OnPlayerLeft;
                sm.OnAllPlayersReady += OnAllPlayersReady;
                sm.OnMatchStart += OnMatchStart;
            }
        }

        public void Initialize(bool host, string roomName)
        {
            isHost = host;

            if (roomNameText != null) roomNameText.text = roomName;

            if (startButton != null) startButton.gameObject.SetActive(isHost);
            if (mapDropdown != null) mapDropdown.interactable = isHost;
            if (gameModeDropdown != null) gameModeDropdown.interactable = isHost;
            if (passwordToggle != null) passwordToggle.interactable = isHost;
            if (passwordInput != null) passwordInput.gameObject.SetActive(isHost);
            if (roomNameInput != null) roomNameInput.gameObject.SetActive(isHost);

            UpdatePlayerList();
        }

        private void UpdatePlayerList()
        {
            ClearPlayerSlots();

            var players = Network.ServerManager.Instance?.GetPlayers();
            if (players == null) return;

            int maxPlayers = 5;

            for (int i = 0; i < maxPlayers; i++)
            {
                GameObject slot = Instantiate(playerSlotPrefab, playerListContainer);
                playerSlots.Add(slot);

                var slotUI = slot.GetComponent<PlayerSlotUI>();
                if (slotUI != null)
                {
                    if (i < players.Count)
                    {
                        slotUI.SetPlayer(players[i].PlayerName, players[i].IsReady, players[i].IsHost);
                    }
                    else
                    {
                        slotUI.SetEmpty();
                    }
                }
            }

            if (playerCountText != null)
            {
                playerCountText.text = $"{players.Count}/5 Players";
            }
        }

        private void ClearPlayerSlots()
        {
            foreach (var slot in playerSlots)
            {
                Destroy(slot);
            }
            playerSlots.Clear();
        }

        private void OnPlayerJoined(Network.PlayerData player)
        {
            UpdatePlayerList();
        }

        private void OnPlayerLeft(Network.PlayerData player)
        {
            UpdatePlayerList();
        }

        private void OnAllPlayersReady()
        {
            if (isHost && startButton != null)
            {
                startButton.interactable = true;
                if (startButtonText != null) startButtonText.text = "START";
            }
        }

        private void OnMatchStart()
        {
            Core.SceneLoader.Instance?.LoadGameScene(
                Network.ServerManager.Instance != null ? "Jungle" : "Jungle"
            );
        }

        private void OnReadyClicked()
        {
            isReady = !isReady;

            int playerId = Network.NetworkManager.Instance?.LocalPlayerId ?? 0;
            Network.ServerManager.Instance?.SetPlayerReady(playerId, isReady);

            if (readyButtonText != null)
            {
                readyButtonText.text = isReady ? "UNREADY" : "READY";
            }
        }

        private void OnStartClicked()
        {
            if (!isHost) return;

            string selectedMap = mapNames != null && mapDropdown != null
                ? mapNames[mapDropdown.value]
                : "Jungle";

            string selectedMode = gameModes != null && gameModeDropdown != null
                ? gameModes[gameModeDropdown.value]
                : "Free For All";

            Network.ServerManager.Instance?.StartMatch();
        }

        private void OnLeaveClicked()
        {
            Network.ServerManager.Instance?.LeaveRoom();
            Network.NetworkManager.Instance?.Disconnect();
            UIManager.Instance?.ShowMainMenu();
        }

        private void OnBackClicked()
        {
            OnLeaveClicked();
        }

        private void OnDestroy()
        {
            Network.ServerManager sm = Network.ServerManager.Instance;
            if (sm != null)
            {
                sm.OnPlayerJoined -= OnPlayerJoined;
                sm.OnPlayerLeft -= OnPlayerLeft;
                sm.OnAllPlayersReady -= OnAllPlayersReady;
                sm.OnMatchStart -= OnMatchStart;
            }
        }
    }

    public class PlayerSlotUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private Image background;
        [SerializeField] private Color hostColor = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color readyColor = new Color(0.2f, 1f, 0.2f);
        [SerializeField] private Color notReadyColor = new Color(1f, 0.4f, 0.4f);
        [SerializeField] private Color emptyColor = new Color(0.3f, 0.3f, 0.3f);

        public void SetPlayer(string name, bool ready, bool isHost)
        {
            if (playerNameText != null)
            {
                playerNameText.text = isHost ? $"{name} (Host)" : name;
                playerNameText.color = isHost ? hostColor : Color.white;
            }

            if (statusText != null)
            {
                statusText.text = ready ? "Ready" : "Not Ready";
                statusText.color = ready ? readyColor : notReadyColor;
            }

            if (background != null)
            {
                background.color = ready ? readyColor : (isHost ? hostColor : Color.white);
            }
        }

        public void SetEmpty()
        {
            if (playerNameText != null) playerNameText.text = "Empty Slot";
            if (statusText != null) statusText.text = "Waiting...";
            if (background != null) background.color = emptyColor;
        }
    }
}
