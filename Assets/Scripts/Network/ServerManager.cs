using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Network
{
    public class ServerManager : MonoBehaviour
    {
        public static ServerManager Instance { get; private set; }

        [Header("Room Settings")]
        [SerializeField] private string roomName = "Chaos Room";
        [SerializeField] private bool hasPassword = false;
        [SerializeField] private string password = "";
        [SerializeField] private int maxPlayers = 5;

        [Header("Match Settings")]
        [SerializeField] private string mapName = "Jungle";
        [SerializeField] private int matchDuration = 180;
        [SerializeField] private bool allowBots = true;
        [SerializeField] private int botCount = 0;

        private List<PlayerData> connectedPlayers = new List<PlayerData>();
        private bool matchStarted = false;
        private bool isReady = false;

        public string RoomName => roomName;
        public bool IsMatchStarted => matchStarted;
        public bool IsHost => NetworkManager.Instance?.IsHost == true;

        public event Action<PlayerData> OnPlayerJoined;
        public event Action<PlayerData> OnPlayerLeft;
        public event Action OnAllPlayersReady;
        public event Action OnMatchStart;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void CreateRoom(string name, bool usePassword, string pwd)
        {
            roomName = string.IsNullOrEmpty(name) ? "Chaos Room" : name;
            hasPassword = usePassword;
            password = usePassword ? pwd : "";

            PlayerData hostData = new PlayerData
            {
                PlayerId = 0,
                PlayerName = PlayerPrefs.GetString("PlayerName", "Player1"),
                IsHost = true,
                IsReady = false,
                CharacterId = PlayerPrefs.GetInt("SelectedCharacter", 0),
                SkinId = PlayerPrefs.GetInt("SelectedSkin", 0)
            };

            connectedPlayers.Add(hostData);
            OnPlayerJoined?.Invoke(hostData);

            LANServerDiscovery.Instance.StartHosting(roomName, hasPassword);
        }

        public void JoinRoom(string hostIP, int port, string pwd = "")
        {
            if (hasPassword && password != pwd)
            {
                Debug.LogError("[Server] Wrong password");
                return;
            }

            int newId = connectedPlayers.Count;
            PlayerData playerData = new PlayerData
            {
                PlayerId = newId,
                PlayerName = PlayerPrefs.GetString("PlayerName", $"Player{newId + 1}"),
                IsHost = false,
                IsReady = false,
                CharacterId = PlayerPrefs.GetInt("SelectedCharacter", 0),
                SkinId = PlayerPrefs.GetInt("SelectedSkin", 0)
            };

            connectedPlayers.Add(playerData);
            OnPlayerJoined?.Invoke(playerData);
        }

        public void LeaveRoom()
        {
            if (IsHost && connectedPlayers.Count > 1)
            {
                PromoteNewHost();
            }

            connectedPlayers.Clear();
            matchStarted = false;
            LANServerDiscovery.Instance.StopHosting();
        }

        public void SetPlayerReady(int playerId, bool ready)
        {
            for (int i = 0; i < connectedPlayers.Count; i++)
            {
                if (connectedPlayers[i].PlayerId == playerId)
                {
                    var data = connectedPlayers[i];
                    data.IsReady = ready;
                    connectedPlayers[i] = data;
                    break;
                }
            }

            bool allReady = true;
            foreach (var p in connectedPlayers)
            {
                if (!p.IsReady)
                {
                    allReady = false;
                    break;
                }
            }

            if (allReady && connectedPlayers.Count >= 1)
            {
                OnAllPlayersReady?.Invoke();
            }
        }

        public void StartMatch()
        {
            matchStarted = true;
            OnMatchStart?.Invoke();
        }

        public int GetPlayerCount()
        {
            return connectedPlayers.Count;
        }

        public bool HasPassword()
        {
            return hasPassword;
        }

        public List<PlayerData> GetPlayers()
        {
            return new List<PlayerData>(connectedPlayers);
        }

        public PlayerData GetPlayer(int playerId)
        {
            foreach (var p in connectedPlayers)
            {
                if (p.PlayerId == playerId) return p;
            }
            return default;
        }

        private void PromoteNewHost()
        {
            for (int i = 0; i < connectedPlayers.Count; i++)
            {
                if (!connectedPlayers[i].IsHost)
                {
                    var data = connectedPlayers[i];
                    data.IsHost = true;
                    connectedPlayers[i] = data;
                    break;
                }
            }
        }

        public void RemovePlayer(int playerId)
        {
            PlayerData removed = default;
            foreach (var p in connectedPlayers)
            {
                if (p.PlayerId == playerId)
                {
                    removed = p;
                    break;
                }
            }

            if (!removed.Equals(default(PlayerData)))
            {
                connectedPlayers.Remove(removed);
                OnPlayerLeft?.Invoke(removed);
            }
        }
    }

    [Serializable]
    public struct PlayerData
    {
        public int PlayerId;
        public string PlayerName;
        public bool IsHost;
        public bool IsReady;
        public int CharacterId;
        public int SkinId;
        public int Score;
        public int Coins;
    }
}
