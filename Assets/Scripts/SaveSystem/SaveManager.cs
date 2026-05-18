using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ChaosRun.SaveSystem
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private const string SaveFileName = "chaosrun_save.json";
        private GameSaveData currentSave;
        private string savePath;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            savePath = Path.Combine(Application.persistentDataPath, SaveFileName);
            LoadGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause) SaveGame();
        }

        public void SaveGame()
        {
            try
            {
                string json = JsonUtility.ToJson(currentSave, true);
                File.WriteAllText(savePath, json);
                Debug.Log("[Save] Game saved successfully");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Failed to save: {e.Message}");
            }
        }

        public void LoadGame()
        {
            try
            {
                if (File.Exists(savePath))
                {
                    string json = File.ReadAllText(savePath);
                    currentSave = JsonUtility.FromJson<GameSaveData>(json);
                    Debug.Log("[Save] Game loaded successfully");
                }
                else
                {
                    CreateNewSave();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Failed to load: {e.Message}");
                CreateNewSave();
            }
        }

        private void CreateNewSave()
        {
            currentSave = new GameSaveData
            {
                PlayerName = "Player",
                Coins = 0,
                TotalScore = 0,
                TotalWins = 0,
                TotalLosses = 0,
                TotalKills = 0,
                SelectedCharacter = 0,
                SelectedSkin = 0,
                UnlockedCharacters = new List<int> { 0 },
                UnlockedSkins = new List<int> { 0 },
                UnlockedAbilities = new List<int> { 0, 1, 2 },
                EquippedAbilities = new List<int> { 0, 1, 2 },
                Settings = new GameSettings(),
                Achievements = new List<AchievementData>(),
                LastPlayed = DateTime.Now.ToString()
            };

            InitializeAchievements();
            SaveGame();
        }

        private void InitializeAchievements()
        {
            currentSave.Achievements.Add(new AchievementData { Id = "first_win", Name = "First Victory", Description = "Win your first match", IsUnlocked = false });
            currentSave.Achievements.Add(new AchievementData { Id = "kill_10", Name = "Killer", Description = "Get 10 kills", IsUnlocked = false, Progress = 0, RequiredProgress = 10 });
            currentSave.Achievements.Add(new AchievementData { Id = "score_1000", Name = "High Scorer", Description = "Reach 1000 total score", IsUnlocked = false, Progress = 0, RequiredProgress = 1000 });
            currentSave.Achievements.Add(new AchievementData { Id = "play_50", Name = "Veteran", Description = "Play 50 matches", IsUnlocked = false, Progress = 0, RequiredProgress = 50 });
            currentSave.Achievements.Add(new AchievementData { Id = "win_10", Name = "Champion", Description = "Win 10 matches", IsUnlocked = false, Progress = 0, RequiredProgress = 10 });
            currentSave.Achievements.Add(new AchievementData { Id = "unlock_all", Name = "Collector", Description = "Unlock all characters", IsUnlocked = false });
            currentSave.Achievements.Add(new AchievementData { Id = "hotspot_hero", Name = "Hotspot Hero", Description = "Host 10 matches", IsUnlocked = false, Progress = 0, RequiredProgress = 10 });
            currentSave.Achievements.Add(new AchievementData { Id = "speed_demon", Name = "Speed Demon", Description = "Win a match with speed boost", IsUnlocked = false });
            currentSave.Achievements.Add(new AchievementData { Id = "no_damage", Name = "Untouchable", Description = "Win without taking damage", IsUnlocked = false });
            currentSave.Achievements.Add(new AchievementData { Id = "comeback", Name = "Comeback King", Description = "Win from last place", IsUnlocked = false });
        }

        public void SetPlayerName(string name)
        {
            currentSave.PlayerName = name;
            PlayerPrefs.SetString("PlayerName", name);
        }

        public string GetPlayerName()
        {
            return currentSave.PlayerName;
        }

        public void AddCoins(int amount)
        {
            currentSave.Coins += amount;
        }

        public bool SpendCoins(int amount)
        {
            if (currentSave.Coins >= amount)
            {
                currentSave.Coins -= amount;
                return true;
            }
            return false;
        }

        public int GetCoins()
        {
            return currentSave.Coins;
        }

        public void AddScore(int score)
        {
            currentSave.TotalScore += score;
            CheckAchievementProgress("score_1000", currentSave.TotalScore);
        }

        public void RecordWin()
        {
            currentSave.TotalWins++;
            CheckAchievementProgress("first_win", currentSave.TotalWins >= 1 ? 1 : 0);
            CheckAchievementProgress("win_10", currentSave.TotalWins);
        }

        public void RecordLoss()
        {
            currentSave.TotalLosses++;
        }

        public void AddKill()
        {
            currentSave.TotalKills++;
            CheckAchievementProgress("kill_10", currentSave.TotalKills);
        }

        public void RecordMatchPlayed()
        {
            int totalMatches = currentSave.TotalWins + currentSave.TotalLosses + 1;
            CheckAchievementProgress("play_50", totalMatches);
        }

        public void UnlockCharacter(int characterId)
        {
            if (!currentSave.UnlockedCharacters.Contains(characterId))
            {
                currentSave.UnlockedCharacters.Add(characterId);
            }
        }

        public bool IsCharacterUnlocked(int characterId)
        {
            return currentSave.UnlockedCharacters.Contains(characterId);
        }

        public void UnlockSkin(int skinId)
        {
            if (!currentSave.UnlockedSkins.Contains(skinId))
            {
                currentSave.UnlockedSkins.Add(skinId);
            }
        }

        public bool IsSkinUnlocked(int skinId)
        {
            return currentSave.UnlockedSkins.Contains(skinId);
        }

        public void UnlockAbility(int abilityId)
        {
            if (!currentSave.UnlockedAbilities.Contains(abilityId))
            {
                currentSave.UnlockedAbilities.Add(abilityId);
            }
        }

        public bool IsAbilityUnlocked(int abilityId)
        {
            return currentSave.UnlockedAbilities.Contains(abilityId);
        }

        public void SetSelectedCharacter(int id)
        {
            currentSave.SelectedCharacter = id;
            PlayerPrefs.SetInt("SelectedCharacter", id);
        }

        public int GetSelectedCharacter()
        {
            return currentSave.SelectedCharacter;
        }

        public void SetSelectedSkin(int id)
        {
            currentSave.SelectedSkin = id;
            PlayerPrefs.SetInt("SelectedSkin", id);
        }

        public int GetSelectedSkin()
        {
            return currentSave.SelectedSkin;
        }

        public void SetEquippedAbilities(List<int> abilities)
        {
            currentSave.EquippedAbilities = abilities;
        }

        public List<int> GetEquippedAbilities()
        {
            return currentSave.EquippedAbilities;
        }

        public void SaveSettings(GameSettings settings)
        {
            currentSave.Settings = settings;
        }

        public GameSettings GetSettings()
        {
            return currentSave.Settings;
        }

        public List<AchievementData> GetAchievements()
        {
            return currentSave.Achievements;
        }

        public void UnlockAchievement(string id)
        {
            for (int i = 0; i < currentSave.Achievements.Count; i++)
            {
                if (currentSave.Achievements[i].Id == id && !currentSave.Achievements[i].IsUnlocked)
                {
                    currentSave.Achievements[i].IsUnlocked = true;
                    Debug.Log($"[Achievement] Unlocked: {currentSave.Achievements[i].Name}");
                }
            }
        }

        private void CheckAchievementProgress(string id, int progress)
        {
            for (int i = 0; i < currentSave.Achievements.Count; i++)
            {
                if (currentSave.Achievements[i].Id == id)
                {
                    currentSave.Achievements[i].Progress = progress;
                    if (progress >= currentSave.Achievements[i].RequiredProgress && !currentSave.Achievements[i].IsUnlocked)
                    {
                        UnlockAchievement(id);
                    }
                    break;
                }
            }
        }

        public void ResetSave()
        {
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }
            CreateNewSave();
        }

        public int GetTotalMatches()
        {
            return currentSave.TotalWins + currentSave.TotalLosses;
        }

        public float GetWinRate()
        {
            int total = GetTotalMatches();
            return total > 0 ? (float)currentSave.TotalWins / total * 100f : 0f;
        }
    }

    [Serializable]
    public class GameSaveData
    {
        public string PlayerName;
        public int Coins;
        public int TotalScore;
        public int TotalWins;
        public int TotalLosses;
        public int TotalKills;
        public int SelectedCharacter;
        public int SelectedSkin;
        public List<int> UnlockedCharacters;
        public List<int> UnlockedSkins;
        public List<int> UnlockedAbilities;
        public List<int> EquippedAbilities;
        public GameSettings Settings;
        public List<AchievementData> Achievements;
        public string LastPlayed;
    }

    [Serializable]
    public class GameSettings
    {
        public float MasterVolume = 1f;
        public float MusicVolume = 0.8f;
        public float SFXVolume = 1f;
        public bool VibrationEnabled = true;
        public int GraphicsQuality = 1;
        public bool ShowFPS = false;
        public int ControlScheme = 0;
        public float JoystickSize = 1f;
        public string Language = "en";
    }

    [Serializable]
    public class AchievementData
    {
        public string Id;
        public string Name;
        public string Description;
        public bool IsUnlocked;
        public int Progress;
        public int RequiredProgress;
    }
}
