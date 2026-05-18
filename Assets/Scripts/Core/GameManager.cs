using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaosRun.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private GameState currentState;
        [SerializeField] private string currentMapName;
        [SerializeField] private int matchTimer;
        [SerializeField] private bool isMatchActive;

        [Header("Spawn Points")]
        [SerializeField] private Transform[] spawnPoints;

        [Header("Prefabs")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject botPrefab;

        private List<GameObject> activePlayers = new List<GameObject>();
        private Dictionary<int, PlayerData> playerScores = new Dictionary<int, PlayerData>();

        public event System.Action<GameState> OnStateChanged;
        public event System.Action<int> OnTimerUpdated;
        public event System.Action<int> OnMatchEnded;

        public enum GameState
        {
            Menu,
            Lobby,
            Countdown,
            Playing,
            Paused,
            MatchEnd
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (isMatchActive && currentState == GameState.Playing)
            {
                matchTimer--;
                OnTimerUpdated?.Invoke(matchTimer);

                if (matchTimer <= 0)
                {
                    EndMatch();
                }
            }
        }

        public void SetState(GameState state)
        {
            currentState = state;
            OnStateChanged?.Invoke(state);
        }

        public void StartMatch(string mapName, int duration)
        {
            currentMapName = mapName;
            matchTimer = duration;
            isMatchActive = true;

            SetState(GameState.Countdown);
            Invoke(nameof(BeginPlaying), 3f);
        }

        private void BeginPlaying()
        {
            SetState(GameState.Playing);
            SpawnPlayers();
        }

        private void SpawnPlayers()
        {
            var players = Network.NetworkManager.Instance?.IsHost == true
                ? ServerManager.Instance?.GetPlayers()
                : new List<Network.PlayerData>();

            if (players != null)
            {
                foreach (var playerData in players)
                {
                    SpawnPlayer(playerData);
                }
            }

            SpawnBotsIfNeeded();
        }

        private void SpawnPlayer(Network.PlayerData data)
        {
            if (playerPrefab == null || spawnPoints.Length == 0) return;

            Vector3 spawnPos = GetRandomSpawnPoint();
            GameObject player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
            player.name = $"Player_{data.PlayerId}";

            Player.PlayerController controller = player.GetComponent<Player.PlayerController>();
            if (controller != null)
            {
                controller.PlayerId = data.PlayerId;
                controller.IsLocalPlayer = data.PlayerId == Network.NetworkManager.Instance?.LocalPlayerId;
            }

            Core.PlayerStats stats = player.GetComponent<Core.PlayerStats>();
            if (stats != null)
            {
                stats.OwnerId = data.PlayerId;
            }

            activePlayers.Add(player);
            playerScores[data.PlayerId] = data;
        }

        private void SpawnBotsIfNeeded()
        {
            int humanPlayers = activePlayers.Count;
            int totalPlayers = 5;

            for (int i = humanPlayers; i < totalPlayers; i++)
            {
                SpawnBot(i);
            }
        }

        private void SpawnBot(int botId)
        {
            if (botPrefab == null || spawnPoints.Length == 0) return;

            Vector3 spawnPos = GetRandomSpawnPoint();
            GameObject bot = Instantiate(botPrefab, spawnPos, Quaternion.identity);
            bot.name = $"Bot_{botId}";

            AI.AIBotController ai = bot.GetComponent<AI.AIBotController>();
            if (ai != null)
            {
                ai.BotId = botId;
                ai.BotName = $"Bot_{botId}";
            }

            activePlayers.Add(bot);
        }

        public Vector3 GetRandomSpawnPoint()
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                return Vector3.zero;
            }
            return spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        }

        private void EndMatch()
        {
            isMatchActive = false;
            SetState(GameState.MatchEnd);

            int winnerId = GetWinnerId();
            OnMatchEnded?.Invoke(winnerId);

            Invoke(nameof(ReturnToLobby), 5f);
        }

        private int GetWinnerId()
        {
            int bestScore = -1;
            int winnerId = 0;

            foreach (var kvp in playerScores)
            {
                if (kvp.Value.Score > bestScore)
                {
                    bestScore = kvp.Value.Score;
                    winnerId = kvp.Value.PlayerId;
                }
            }

            return winnerId;
        }

        private void ReturnToLobby()
        {
            CleanupMatch();
            SetState(GameState.Lobby);
        }

        private void CleanupMatch()
        {
            foreach (var player in activePlayers)
            {
                if (player != null) Destroy(player);
            }
            activePlayers.Clear();
            playerScores.Clear();
        }

        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                SetState(GameState.Paused);
                Time.timeScale = 0;
            }
        }

        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetState(GameState.Playing);
                Time.timeScale = 1;
            }
        }

        public GameState GetCurrentState() => currentState;
        public int GetMatchTimer() => matchTimer;
        public string GetCurrentMap() => currentMapName;
    }
}
