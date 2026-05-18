using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

namespace ChaosRun.UI
{
    public class ResultsScreen : MonoBehaviour
    {
        [Header("Main Display")]
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private TextMeshProUGUI winnerNameText;
        [SerializeField] private TextMeshProUGUI winnerTitleText;
        [SerializeField] private Image winnerCharacterImage;

        [Header("Stats")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI killsText;
        [SerializeField] private TextMeshProUGUI deathsText;
        [SerializeField] private TextMeshProUGUI coinsEarnedText;
        [SerializeField] private TextMeshProUGUI rankText;

        [Header("Player Rankings")]
        [SerializeField] private Transform rankingListParent;
        [SerializeField] private GameObject rankingItemPrefab;

        [Header("Rewards")]
        [SerializeField] private GameObject rewardsPanel;
        [SerializeField] private TextMeshProUGUI coinsRewardText;
        [SerializeField] private TextMeshProUGUI xpRewardText;
        [SerializeField] private GameObject newUnlockPanel;
        [SerializeField] private TextMeshProUGUI newUnlockText;

        [Header("Buttons")]
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button backToLobbyButton;
        [SerializeField] private Button shareButton;

        [Header("Animations")]
        [SerializeField] private float animationDuration = 0.5f;
        [SerializeField] private AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private Core.MatchManager.PlayerMatchData[] results;
        private int localPlayerId;

        private void Start()
        {
            SetupButtons();
        }

        private void SetupButtons()
        {
            if (playAgainButton != null) playAgainButton.onClick.AddListener(OnPlayAgain);
            if (backToLobbyButton != null) backToLobbyButton.onClick.AddListener(OnBackToLobby);
            if (shareButton != null) shareButton.onClick.AddListener(OnShare);
        }

        public void ShowResults(int winnerId, Core.MatchManager.PlayerMatchData[] playerResults, int localId)
        {
            results = playerResults;
            localPlayerId = localId;

            gameObject.SetActive(true);

            DisplayWinner(winnerId);
            DisplayPlayerStats();
            DisplayRankings();
            DisplayRewards();

            Invoke(nameof(AnimateIn), 0.1f);
        }

        private void DisplayWinner(int winnerId)
        {
            string winnerName = "Unknown";

            foreach (var result in results)
            {
                if (result.PlayerId == winnerId)
                {
                    winnerName = result.PlayerName;
                    break;
                }
            }

            if (winnerNameText != null) winnerNameText.text = winnerName;

            bool isLocalWinner = winnerId == localPlayerId;

            if (victoryPanel != null) victoryPanel.SetActive(isLocalWinner);
            if (defeatPanel != null) defeatPanel.SetActive(!isLocalWinner);

            if (winnerTitleText != null)
            {
                winnerTitleText.text = isLocalWinner ? "VICTORY!" : "DEFEAT";
            }

            if (isLocalWinner)
            {
                Audio.AudioManager.Instance?.PlayVictory();
            }
            else
            {
                Audio.AudioManager.Instance?.PlayDefeat();
            }
        }

        private void DisplayPlayerStats()
        {
            foreach (var result in results)
            {
                if (result.PlayerId == localPlayerId)
                {
                    if (scoreText != null) scoreText.text = result.Score.ToString();
                    if (killsText != null) killsText.text = result.Kills.ToString();
                    if (deathsText != null) deathsText.text = result.Deaths.ToString();
                    if (coinsEarnedText != null) coinsEarnedText.text = $"+{result.Coins}";

                    int rank = Core.MatchManager.Instance?.GetPlayerRank(localPlayerId) ?? -1;
                    if (rankText != null) rankText.text = $"#{rank}";
                    break;
                }
            }
        }

        private void DisplayRankings()
        {
            if (rankingListParent == null) return;

            foreach (Transform child in rankingListParent)
            {
                Destroy(child.gameObject);
            }

            var sortedResults = new List<Core.MatchManager.PlayerMatchData>(results);
            sortedResults.Sort((a, b) => b.Score.CompareTo(a.Score));

            for (int i = 0; i < sortedResults.Count; i++)
            {
                if (rankingItemPrefab != null)
                {
                    GameObject item = Instantiate(rankingItemPrefab, rankingListParent);
                    RankingItemDisplay display = item.GetComponent<RankingItemDisplay>();

                    if (display != null)
                    {
                        display.SetRanking(i + 1, sortedResults[i], sortedResults[i].PlayerId == localPlayerId);
                    }
                }
            }
        }

        private void DisplayRewards()
        {
            int totalCoins = 0;
            int totalXP = 0;

            foreach (var result in results)
            {
                if (result.PlayerId == localPlayerId)
                {
                    totalCoins = result.Coins;
                    totalXP = result.Score / 10;
                    break;
                }
            }

            if (coinsRewardText != null) coinsRewardText.text = $"+{totalCoins} Coins";
            if (xpRewardText != null) xpRewardText.text = $"+{totalXP} XP";

            if (rewardsPanel != null)
            {
                rewardsPanel.SetActive(true);
            }
        }

        private void AnimateIn()
        {
            CanvasGroup cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

            StartCoroutine(AnimateCanvasGroup(cg, 0, 1));
        }

        private System.Collections.IEnumerator AnimateCanvasGroup(CanvasGroup cg, float from, float to)
        {
            float elapsed = 0;
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                float t = animationCurve.Evaluate(elapsed / animationDuration);
                cg.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            cg.alpha = to;
        }

        private void OnPlayAgain()
        {
            Core.SceneLoader.Instance?.LoadLobby();
        }

        private void OnBackToLobby()
        {
            Core.SceneLoader.Instance?.LoadLobby();
        }

        private void OnShare()
        {
            string shareText = $"I {results[0].PlayerName} in Chaos Run! Score: {results[0].Score}";
            ShareResult(shareText);
        }

        private void ShareResult(string text)
        {
#if UNITY_ANDROID
            using (AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent"))
            using (AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri"))
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("setAction", "android.intent.action.SEND");
                    intent.Call<AndroidJavaObject>("setType", "text/plain");
                    intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                    intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.SUBJECT", "Chaos Run Result");

                    activity.Call("startActivity", intent.Call<AndroidJavaObject>("createChooser", intent, "Share via"));
                }
            }
#endif
        }

        public void Hide()
        {
            CanvasGroup cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

            StartCoroutine(AnimateCanvasGroup(cg, 1, 0));
            Invoke(nameof(Deactivate), animationDuration);
        }

        private void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }

    public class RankingItemDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI killsText;
        [SerializeField] private Image background;
        [SerializeField] private Color highlightColor = new Color(1f, 0.84f, 0f, 0.3f);
        [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

        public void SetRanking(int rank, Core.MatchManager.PlayerMatchData data, bool isLocalPlayer)
        {
            if (rankText != null)
            {
                rankText.text = $"#{rank}";
                if (rank == 1) rankText.color = new Color(1f, 0.84f, 0f);
                else if (rank == 2) rankText.color = new Color(0.75f, 0.75f, 0.75f);
                else if (rank == 3) rankText.color = new Color(0.8f, 0.4f, 0.2f);
            }

            if (nameText != null) nameText.text = data.PlayerName;
            if (scoreText != null) scoreText.text = data.Score.ToString();
            if (killsText != null) killsText.text = $"{data.Kills}K/{data.Deaths}D";

            if (background != null)
            {
                background.color = isLocalPlayer ? highlightColor : normalColor;
            }
        }
    }
}
