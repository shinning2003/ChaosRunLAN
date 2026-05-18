using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace ChaosRun.Core
{
    public class DailyRewards : MonoBehaviour
    {
        public static DailyRewards Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject rewardsPanel;
        [SerializeField] private Transform dayItemsParent;
        [SerializeField] private GameObject dayItemPrefab;
        [SerializeField] private Button claimButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI dayCounterText;
        [SerializeField] private TextMeshProUGUI rewardText;

        [Header("Reward Data")]
        [SerializeField] private List<DailyRewardData> rewardSchedule;

        [Header("Settings")]
        [SerializeField] private int streakResetHours = 24;

        private int currentDay;
        private DateTime lastClaimDate;
        private bool canClaim;

        public event Action<int, int> OnRewardClaimed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializeRewardSchedule();
            LoadRewardState();
        }

        private void Start()
        {
            SetupButtons();
            CheckDailyReward();
        }

        private void InitializeRewardSchedule()
        {
            if (rewardSchedule != null && rewardSchedule.Count > 0) return;

            rewardSchedule = new List<DailyRewardData>
            {
                new DailyRewardData { Day = 1, Coins = 100, Description = "100 Coins" },
                new DailyRewardData { Day = 2, Coins = 200, Description = "200 Coins" },
                new DailyRewardData { Day = 3, Coins = 300, Description = "300 Coins" },
                new DailyRewardData { Day = 4, Coins = 400, UnlockId = 1, Description = "400 Coins + Skin" },
                new DailyRewardData { Day = 5, Coins = 500, Description = "500 Coins" },
                new DailyRewardData { Day = 6, Coins = 600, Description = "600 Coins" },
                new DailyRewardData { Day = 7, Coins = 1000, UnlockId = 2, Description = "1000 Coins + Character!" }
            };
        }

        private void SetupButtons()
        {
            if (claimButton != null)
            {
                claimButton.onClick.AddListener(ClaimReward);
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(HideRewards);
            }
        }

        private void LoadRewardState()
        {
            currentDay = PlayerPrefs.GetInt("DailyRewardDay", 1);
            string lastClaimStr = PlayerPrefs.GetString("DailyRewardLastClaim", "");

            if (DateTime.TryParse(lastClaimStr, out DateTime lastClaim))
            {
                lastClaimDate = lastClaim;
            }
        }

        private void SaveRewardState()
        {
            PlayerPrefs.SetInt("DailyRewardDay", currentDay);
            PlayerPrefs.SetString("DailyRewardLastClaim", DateTime.Now.ToString());
            PlayerPrefs.Save();
        }

        private void CheckDailyReward()
        {
            DateTime now = DateTime.Now;
            TimeSpan timeSinceLastClaim = now - lastClaimDate;

            canClaim = timeSinceLastClaim.TotalHours >= streakResetHours;

            if (timeSinceLastClaim.TotalHours >= streakResetHours * 2)
            {
                currentDay = 1;
            }

            UpdateUI();

            if (canClaim && !PlayerPrefs.HasKey("DailyRewardShownToday"))
            {
                ShowRewards();
                PlayerPrefs.SetInt("DailyRewardShownToday", 1);
            }
        }

        private void UpdateUI()
        {
            if (dayCounterText != null)
            {
                dayCounterText.text = $"Day {currentDay}";
            }

            if (claimButton != null)
            {
                claimButton.interactable = canClaim;
                var btnText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null)
                {
                    btnText.text = canClaim ? "CLAIM" : "COME BACK TOMORROW";
                }
            }

            if (currentDay <= rewardSchedule.Count)
            {
                if (rewardText != null)
                {
                    rewardText.text = rewardSchedule[currentDay - 1].Description;
                }
            }

            UpdateDayItems();
        }

        private void UpdateDayItems()
        {
            if (dayItemsParent == null || dayItemPrefab == null) return;

            foreach (Transform child in dayItemsParent)
            {
                Destroy(child.gameObject);
            }

            for (int i = 1; i <= 7; i++)
            {
                GameObject item = Instantiate(dayItemPrefab, dayItemsParent);
                var dayItem = item.GetComponent<DailyRewardItem>();

                if (dayItem != null && i <= rewardSchedule.Count)
                {
                    bool claimed = i < currentDay;
                    bool isToday = i == currentDay;
                    dayItem.Setup(rewardSchedule[i - 1], claimed, isToday);
                }
            }
        }

        public void ShowRewards()
        {
            if (rewardsPanel != null) rewardsPanel.SetActive(true);
            UpdateUI();
        }

        public void HideRewards()
        {
            if (rewardsPanel != null) rewardsPanel.SetActive(false);
        }

        private void ClaimReward()
        {
            if (!canClaim) return;
            if (currentDay > rewardSchedule.Count) return;

            var reward = rewardSchedule[currentDay - 1];

            SaveSystem.SaveManager.Instance?.AddCoins(reward.Coins);

            if (reward.UnlockId > 0)
            {
                if (currentDay == 4)
                {
                    SaveSystem.SaveManager.Instance?.UnlockSkin(reward.UnlockId);
                }
                else if (currentDay == 7)
                {
                    SaveSystem.SaveManager.Instance?.UnlockCharacter(reward.UnlockId);
                }
            }

            SaveSystem.SaveManager.Instance?.SaveGame();

            currentDay = (currentDay % 7) + 1;
            lastClaimDate = DateTime.Now;
            canClaim = false;

            SaveRewardState();

            OnRewardClaimed?.Invoke(reward.Coins, reward.UnlockId);

            UpdateUI();

            PlayerPrefs.DeleteKey("DailyRewardShownToday");
        }

        public bool CanClaimReward() => canClaim;
        public int GetCurrentDay() => currentDay;
        public int GetCoinsForToday()
        {
            if (currentDay <= rewardSchedule.Count)
            {
                return rewardSchedule[currentDay - 1].Coins;
            }
            return 0;
        }
    }

    [Serializable]
    public class DailyRewardData
    {
        public int Day;
        public int Coins;
        public int UnlockId;
        public string Description;
    }

    public class DailyRewardItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI dayText;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private Image background;
        [SerializeField] private GameObject claimedOverlay;
        [SerializeField] private GameObject todayIndicator;

        [SerializeField] private Color claimedColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private Color todayColor = new Color(1f, 0.84f, 0f, 0.3f);
        [SerializeField] private Color upcomingColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

        public void Setup(DailyRewardData data, bool claimed, bool isToday)
        {
            if (dayText != null) dayText.text = $"Day {data.Day}";
            if (rewardText != null) rewardText.text = data.Description;

            if (background != null)
            {
                if (claimed)
                {
                    background.color = claimedColor;
                }
                else if (isToday)
                {
                    background.color = todayColor;
                }
                else
                {
                    background.color = upcomingColor;
                }
            }

            if (claimedOverlay != null) claimedOverlay.SetActive(claimed);
            if (todayIndicator != null) todayIndicator.SetActive(isToday);
        }
    }
}
