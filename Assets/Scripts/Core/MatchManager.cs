using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Core
{
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [Header("Match Settings")]
        [SerializeField] private MatchType matchType = MatchType.FreeForAll;
        [SerializeField] private int matchDuration = 180;
        [SerializeField] private int scoreToWin = 100;
        [SerializeField] private bool friendlyFire = false;

        [Header("State")]
        private MatchState currentMatchState;
        private float matchTimer;
        private Dictionary<int, PlayerMatchData> playerData = new Dictionary<int, PlayerMatchData>();
        private int currentRound = 1;
        private int maxRounds = 3;

        public event Action<MatchState> OnMatchStateChanged;
        public event Action<int> OnRoundEnded;
        public event Action<int> OnMatchEnded;
        public event Action<PlayerMatchData> OnScoreUpdated;

        public enum MatchType
        {
            FreeForAll,
            Teams,
            KingOfHill,
            CaptureTheFlag,
            LastManStanding
        }

        public enum MatchState
        {
            Waiting,
            Countdown,
            Playing,
            RoundEnd,
            MatchEnd
        }

        public struct PlayerMatchData
        {
            public int PlayerId;
            public string PlayerName;
            public int Score;
            public int Kills;
            public int Deaths;
            public int Coins;
            public bool IsAlive;
            public int TeamId;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (currentMatchState == MatchState.Playing)
            {
                matchTimer -= Time.deltaTime;

                if (matchTimer <= 0)
                {
                    EndRound();
                }

                CheckWinCondition();
            }
        }

        public void StartMatch(MatchType type, int duration)
        {
            matchType = type;
            matchDuration = duration;
            currentRound = 1;

            ClearPlayerData();
            SetState(MatchState.Countdown);

            Invoke(nameof(BeginRound), 3f);
        }

        public void RegisterPlayer(int playerId, string playerName, int teamId = 0)
        {
            if (playerData.ContainsKey(playerId)) return;

            playerData[playerId] = new PlayerMatchData
            {
                PlayerId = playerId,
                PlayerName = playerName,
                Score = 0,
                Kills = 0,
                Deaths = 0,
                Coins = 0,
                IsAlive = true,
                TeamId = teamId
            };
        }

        public void UnregisterPlayer(int playerId)
        {
            if (playerData.ContainsKey(playerId))
            {
                playerData.Remove(playerId);
            }
        }

        private void BeginRound()
        {
            SetState(MatchState.Playing);
            matchTimer = matchDuration;

            foreach (var key in playerData.Keys)
            {
                var data = playerData[key];
                data.IsAlive = true;
                playerData[key] = data;
            }
        }

        public void AddScore(int playerId, int amount)
        {
            if (!playerData.ContainsKey(playerId)) return;

            var data = playerData[playerId];
            data.Score += amount;
            playerData[playerId] = data;

            OnScoreUpdated?.Invoke(data);
        }

        public void RecordKill(int killerId, int victimId)
        {
            if (killerId == victimId && !friendlyFire) return;

            if (playerData.ContainsKey(killerId))
            {
                var killer = playerData[killerId];
                killer.Kills++;
                killer.Score += 10;
                killer.Coins += 5;
                playerData[killerId] = killer;
                OnScoreUpdated?.Invoke(killer);
            }

            if (playerData.ContainsKey(victimId))
            {
                var victim = playerData[victimId];
                victim.Deaths++;
                victim.IsAlive = false;
                playerData[victimId] = victim;
                OnScoreUpdated?.Invoke(victim);
            }

            if (matchType == MatchType.LastManStanding)
            {
                CheckLastManStanding();
            }
        }

        public void RecordDeath(int playerId)
        {
            if (playerData.ContainsKey(playerId))
            {
                var data = playerData[playerId];
                data.Deaths++;
                data.IsAlive = false;
                playerData[playerId] = data;
                OnScoreUpdated?.Invoke(data);
            }
        }

        public void RespawnPlayer(int playerId)
        {
            if (playerData.ContainsKey(playerId))
            {
                var data = playerData[playerId];
                data.IsAlive = true;
                playerData[playerId] = data;
            }
        }

        private void EndRound()
        {
            SetState(MatchState.RoundEnd);

            OnRoundEnded?.Invoke(currentRound);

            if (currentRound < maxRounds)
            {
                currentRound++;
                Invoke(nameof(BeginRound), 5f);
            }
            else
            {
                EndMatch();
            }
        }

        private void EndMatch()
        {
            SetState(MatchState.MatchEnd);

            int winnerId = GetWinnerId();
            OnMatchEnded?.Invoke(winnerId);

            SaveMatchResults(winnerId);
        }

        private void CheckWinCondition()
        {
            switch (matchType)
            {
                case MatchType.FreeForAll:
                    foreach (var data in playerData.Values)
                    {
                        if (data.Score >= scoreToWin)
                        {
                            EndMatch();
                            return;
                        }
                    }
                    break;

                case MatchType.LastManStanding:
                    int aliveCount = 0;
                    int lastAliveId = -1;

                    foreach (var data in playerData.Values)
                    {
                        if (data.IsAlive)
                        {
                            aliveCount++;
                            lastAliveId = data.PlayerId;
                        }
                    }

                    if (aliveCount == 1)
                    {
                        EndMatch();
                    }
                    break;
            }
        }

        private void CheckLastManStanding()
        {
            int aliveCount = 0;
            foreach (var data in playerData.Values)
            {
                if (data.IsAlive) aliveCount++;
            }

            if (aliveCount <= 1)
            {
                EndMatch();
            }
        }

        private int GetWinnerId()
        {
            int bestScore = -1;
            int winnerId = 0;

            foreach (var data in playerData.Values)
            {
                if (data.Score > bestScore)
                {
                    bestScore = data.Score;
                    winnerId = data.PlayerId;
                }
            }

            return winnerId;
        }

        public PlayerMatchData[] GetResults()
        {
            var results = new List<PlayerMatchData>(playerData.Values);
            results.Sort((a, b) => b.Score.CompareTo(a.Score));
            return results.ToArray();
        }

        public PlayerMatchData GetPlayerData(int playerId)
        {
            return playerData.ContainsKey(playerId) ? playerData[playerId] : default;
        }

        public int GetPlayerRank(int playerId)
        {
            var results = GetResults();
            for (int i = 0; i < results.Length; i++)
            {
                if (results[i].PlayerId == playerId)
                {
                    return i + 1;
                }
            }
            return -1;
        }

        private void SaveMatchResults(int winnerId)
        {
            var saveManager = SaveSystem.SaveManager.Instance;
            if (saveManager == null) return;

            if (playerData.ContainsKey(winnerId))
            {
                saveManager.RecordWin();
            }
            else
            {
                saveManager.RecordLoss();
            }

            foreach (var data in playerData.Values)
            {
                saveManager.AddScore(data.Score);
                saveManager.AddCoins(data.Coins);

                for (int i = 0; i < data.Kills; i++)
                {
                    saveManager.AddKill();
                }
            }

            saveManager.RecordMatchPlayed();
            saveManager.SaveGame();
        }

        private void SetState(MatchState state)
        {
            currentMatchState = state;
            OnMatchStateChanged?.Invoke(state);
        }

        private void ClearPlayerData()
        {
            playerData.Clear();
        }

        public MatchState GetCurrentState() => currentMatchState;
        public float GetMatchTimer() => matchTimer;
        public int GetCurrentRound() => currentRound;
        public MatchType GetMatchType() => matchType;
        public int GetPlayerCount() => playerData.Count;
    }
}
