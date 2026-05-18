using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace ChaosRun.UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("Timer")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI roundText;

        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI positionText;
        [SerializeField] private TextMeshProUGUI killsText;

        [Header("Health")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("Abilities")]
        [SerializeField] private Image[] abilityIcons;
        [SerializeField] private Image[] abilityCooldownOverlays;
        [SerializeField] private TextMeshProUGUI[] abilityCooldownTexts;
        [SerializeField] private Button[] abilityButtons;

        [Header("Controls")]
        [SerializeField] private RectTransform joystickArea;
        [SerializeField] private RectTransform joystickHandle;
        [SerializeField] private Button jumpButton;
        [SerializeField] private Button slideButton;
        [SerializeField] private Button dashButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button emoteButton;

        [Header("Minimap")]
        [SerializeField] private RectTransform minimapContainer;
        [SerializeField] private RectTransform minimapPlayerDot;
        [SerializeField] private RectTransform[] minimapEnemyDots;

        [Header("Notifications")]
        [SerializeField] private GameObject notificationPrefab;
        [SerializeField] private Transform notificationContainer;
        [SerializeField] private float notificationDuration = 3f;

        private float joystickRadius = 50f;
        private int joystickTouchId = -1;
        private bool joystickActive;
        private Vector2 joystickStartPos;

        private void Start()
        {
            SetupControlButtons();
            UpdatePlayerInfo();
            SubscribeToEvents();
        }

        private void SetupControlButtons()
        {
            if (jumpButton != null) jumpButton.onClick.AddListener(OnJumpPressed);
            if (slideButton != null) slideButton.onClick.AddListener(OnSlidePressed);
            if (dashButton != null) dashButton.onClick.AddListener(OnDashPressed);
            if (pauseButton != null) pauseButton.onClick.AddListener(OnPausePressed);
            if (emoteButton != null) emoteButton.onClick.AddListener(OnEmotePressed);

            for (int i = 0; i < abilityButtons.Length; i++)
            {
                int idx = i;
                abilityButtons[i].onClick.AddListener(() => OnAbilityPressed(idx));
            }
        }

        private void SubscribeToEvents()
        {
            Core.MatchManager mm = Core.MatchManager.Instance;
            if (mm != null)
            {
                mm.OnMatchStateChanged += OnMatchStateChanged;
                mm.OnScoreUpdated += OnScoreUpdated;
            }

            Core.GameManager gm = Core.GameManager.Instance;
            if (gm != null)
            {
                gm.OnTimerUpdated += OnTimerUpdated;
            }
        }

        private void Update()
        {
            ProcessJoystickInput();
            UpdateAbilityCooldowns();
        }

        private void ProcessJoystickInput()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (joystickArea != null && RectTransformUtility.RectangleContainsScreenPoint(joystickArea, touch.position))
                {
                    if (touch.phase == TouchPhase.Began && joystickTouchId == -1)
                    {
                        joystickTouchId = touch.fingerId;
                        joystickActive = true;
                        joystickStartPos = touch.position;
                    }

                    if (touch.fingerId == joystickTouchId && joystickActive)
                    {
                        Vector2 delta = touch.position - joystickStartPos;
                        float distance = delta.magnitude;

                        if (distance > joystickRadius)
                        {
                            delta = delta.normalized * joystickRadius;
                        }

                        if (joystickHandle != null)
                        {
                            joystickHandle.anchoredPosition = delta;
                        }

                        float input = delta.x / joystickRadius;
                        float deadZone = 0.15f;
                        input = Mathf.Abs(input) > deadZone ? input : 0;

                        Player.PlayerController controller = GetLocalPlayerController();
                        if (controller != null)
                        {
                            controller.SetInput(input, false, false, false);
                        }
                    }
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (touch.fingerId == joystickTouchId)
                    {
                        joystickTouchId = -1;
                        joystickActive = false;
                        if (joystickHandle != null) joystickHandle.anchoredPosition = Vector2.zero;
                    }
                }
            }
        }

        private Player.PlayerController GetLocalPlayerController()
        {
            var controllers = FindObjectsOfType<Player.PlayerController>();
            foreach (var c in controllers)
            {
                if (c.IsLocalPlayer) return c;
            }
            return null;
        }

        private void OnJumpPressed()
        {
            var controller = GetLocalPlayerController();
            if (controller != null)
            {
                controller.SetInput(controller.CurrentSpeed > 0.1f ? Mathf.Sign(controller.CurrentSpeed) : 0, true, false, false);
            }
            Audio.AudioManager.Instance?.PlayJump();
        }

        private void OnSlidePressed()
        {
            var controller = GetLocalPlayerController();
            if (controller != null)
            {
                controller.StartSlide();
            }
            Audio.AudioManager.Instance?.PlaySlide();
        }

        private void OnDashPressed()
        {
            var controller = GetLocalPlayerController();
            if (controller != null)
            {
                controller.StartDash();
            }
            Audio.AudioManager.Instance?.PlayDash();
        }

        private void OnPausePressed()
        {
            Core.GameManager.Instance?.PauseGame();
            UIManager.Instance?.ShowPause();
        }

        private void OnEmotePressed()
        {
            EmoteSystem.Instance?.ShowEmoteWheel(Network.NetworkManager.Instance?.LocalPlayerId ?? 0);
        }

        private void OnAbilityPressed(int index)
        {
            Abilities.AbilityManager.Instance?.UseAbilityByIndex(index, GetAimDirection(), GetAimTarget());
            Audio.AudioManager.Instance?.PlayAbility();
        }

        private Vector2 GetAimDirection()
        {
            var controller = GetLocalPlayerController();
            if (controller != null)
            {
                return new Vector2(Mathf.Sign(controller.CurrentSpeed), 0.5f).normalized;
            }
            return Vector2.right;
        }

        private Vector2 GetAimTarget()
        {
            return GetLocalPlayerController()?.transform.position + (Vector3)GetAimDirection() * 5f ?? Vector2.right * 5f;
        }

        private void UpdatePlayerInfo()
        {
            if (playerNameText != null)
            {
                playerNameText.text = PlayerPrefs.GetString("PlayerName", "Player");
            }
        }

        private void UpdateAbilityCooldowns()
        {
            var am = Abilities.AbilityManager.Instance;
            if (am == null) return;

            for (int i = 0; i < abilityCooldownOverlays.Length && i < 3; i++)
            {
                float percent = am.GetCooldownPercent(i);

                if (abilityCooldownOverlays[i] != null)
                {
                    abilityCooldownOverlays[i].fillAmount = 1f - percent;
                    abilityCooldownOverlays[i].gameObject.SetActive(percent < 1f);
                }

                if (abilityCooldownTexts[i] != null)
                {
                    var ability = am.EquippedAbilities[i];
                    if (ability != null && !ability.IsReady)
                    {
                        abilityCooldownTexts[i].text = ability.CooldownTimer.ToString("F1");
                    }
                    else
                    {
                        abilityCooldownTexts[i].text = "";
                    }
                }
            }
        }

        private void OnMatchStateChanged(Core.MatchManager.MatchState state)
        {
            switch (state)
            {
                case Core.MatchManager.MatchState.Countdown:
                    ShowNotification("Get Ready!");
                    break;
                case Core.MatchManager.MatchState.Playing:
                    ShowNotification("GO!");
                    break;
                case Core.MatchManager.MatchState.RoundEnd:
                    ShowNotification("Round End!");
                    break;
                case Core.MatchManager.MatchState.MatchEnd:
                    ShowNotification("Match Over!");
                    break;
            }
        }

        private void OnScoreUpdated(Core.MatchManager.PlayerMatchData data)
        {
            if (scoreText != null) scoreText.text = data.Score.ToString();
            if (coinsText != null) coinsText.text = data.Coins.ToString();
            if (killsText != null) killsText.text = data.Kills.ToString();
        }

        private void OnTimerUpdated(int timer)
        {
            if (timerText != null)
            {
                int minutes = timer / 60;
                int seconds = timer % 60;
                timerText.text = $"{minutes:00}:{seconds:00}";
            }
        }

        public void UpdateHealth(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.value = current / max;
            }
            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
            }
        }

        public void UpdatePosition(int position, int total)
        {
            if (positionText != null)
            {
                positionText.text = $"{position}/{total}";
            }
        }

        private void ShowNotification(string text)
        {
            if (notificationPrefab == null || notificationContainer == null) return;

            GameObject notif = Instantiate(notificationPrefab, notificationContainer);
            var notifText = notif.GetComponent<TextMeshProUGUI>();
            if (notifText != null)
            {
                notifText.text = text;
            }

            Destroy(notif, notificationDuration);
        }

        private void OnDestroy()
        {
            Core.MatchManager mm = Core.MatchManager.Instance;
            if (mm != null)
            {
                mm.OnMatchStateChanged -= OnMatchStateChanged;
                mm.OnScoreUpdated -= OnScoreUpdated;
            }

            Core.GameManager gm = Core.GameManager.Instance;
            if (gm != null)
            {
                gm.OnTimerUpdated -= OnTimerUpdated;
            }
        }
    }
}
