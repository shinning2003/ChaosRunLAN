using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.UI
{
    public class TutorialSystem : MonoBehaviour
    {
        public static TutorialSystem Instance { get; private set; }

        [Header("Tutorial Steps")]
        [SerializeField] private List<TutorialStep> tutorialSteps;
        [SerializeField] private GameObject tutorialPanel;
        [SerializeField] private TextMeshProUGUI stepTitleText;
        [SerializeField] private TextMeshProUGUI stepDescriptionText;
        [SerializeField] private Image stepImage;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private Button backButton;
        [SerializeField] private TextMeshProUGUI stepCounterText;
        [SerializeField] private GameObject highlightPrefab;

        [Header("Settings")]
        [SerializeField] private float highlightDuration = 3f;
        [SerializeField] private bool showOnFirstLaunch = true;

        private int currentStepIndex = 0;
        private GameObject activeHighlight;
        private bool isTutorialActive;

        public event Action OnTutorialStarted;
        public event Action OnTutorialCompleted;
        public event Action<int> OnStepChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializeDefaultSteps();
        }

        private void Start()
        {
            SetupButtons();

            if (showOnFirstLaunch && !HasCompletedTutorial())
            {
                Invoke(nameof(StartTutorial), 1f);
            }
        }

        private void InitializeDefaultSteps()
        {
            if (tutorialSteps != null && tutorialSteps.Count > 0) return;

            tutorialSteps = new List<TutorialStep>
            {
                new TutorialStep
                {
                    title = "Welcome to Chaos Run!",
                    description = "A fast-paced multiplayer racing battle game. Compete with friends on local WiFi - no internet needed!",
                    targetElement = null,
                    highlightTarget = false
                },
                new TutorialStep
                {
                    title = "Movement",
                    description = "Use the joystick on the left to move your character. Push left or right to run!",
                    targetElement = "Joystick",
                    highlightTarget = true
                },
                new TutorialStep
                {
                    title = "Jump",
                    description = "Tap the JUMP button to leap into the air. You can double-jump for extra height!",
                    targetElement = "JumpButton",
                    highlightTarget = true
                },
                new TutorialStep
                {
                    title = "Slide",
                    description = "Tap SLIDE to duck under obstacles. Sliding also makes you harder to hit!",
                    targetElement = "SlideButton",
                    highlightTarget = true
                },
                new TutorialStep
                {
                    title = "Dash",
                    description = "Tap DASH for a quick burst of speed. Use it to dodge attacks or catch opponents!",
                    targetElement = "DashButton",
                    highlightTarget = true
                },
                new TutorialStep
                {
                    title = "Abilities",
                    description = "Use the 3 ability buttons at the bottom to unleash powerful attacks. Each has a cooldown!",
                    targetElement = "AbilityButtons",
                    highlightTarget = true
                },
                new TutorialStep
                {
                    title = "Collect Coins",
                    description = "Grab coins scattered around the map. Use them to unlock new characters, skins, and abilities!",
                    targetElement = null,
                    highlightTarget = false
                },
                new TutorialStep
                {
                    title = "Multiplayer",
                    description = "Create a match and turn on your hotspot. Friends can join automatically - no internet required!",
                    targetElement = null,
                    highlightTarget = false
                },
                new TutorialStep
                {
                    title = "Ready to Play!",
                    description = "You're all set! Jump into a match and show them what you've got. Good luck!",
                    targetElement = null,
                    highlightTarget = false
                }
            };
        }

        private void SetupButtons()
        {
            if (nextButton != null) nextButton.onClick.AddListener(NextStep);
            if (skipButton != null) skipButton.onClick.AddListener(SkipTutorial);
            if (backButton != null) backButton.onClick.AddListener(PreviousStep);
        }

        public void StartTutorial()
        {
            currentStepIndex = 0;
            isTutorialActive = true;

            if (tutorialPanel != null) tutorialPanel.SetActive(true);
            ShowCurrentStep();

            OnTutorialStarted?.Invoke();
        }

        public void CompleteTutorial()
        {
            isTutorialActive = false;
            HideHighlight();

            if (tutorialPanel != null) tutorialPanel.SetActive(false);

            PlayerPrefs.SetInt("TutorialCompleted", 1);
            SaveSystem.SaveManager.Instance?.UnlockAchievement("tutorial_complete");

            OnTutorialCompleted?.Invoke();
        }

        private void NextStep()
        {
            if (currentStepIndex < tutorialSteps.Count - 1)
            {
                currentStepIndex++;
                ShowCurrentStep();
            }
            else
            {
                CompleteTutorial();
            }
        }

        private void PreviousStep()
        {
            if (currentStepIndex > 0)
            {
                currentStepIndex--;
                ShowCurrentStep();
            }
        }

        private void SkipTutorial()
        {
            CompleteTutorial();
        }

        private void ShowCurrentStep()
        {
            if (currentStepIndex < 0 || currentStepIndex >= tutorialSteps.Count) return;

            var step = tutorialSteps[currentStepIndex];

            if (stepTitleText != null) stepTitleText.text = step.title;
            if (stepDescriptionText != null) stepDescriptionText.text = step.description;
            if (stepCounterText != null) stepCounterText.text = $"{currentStepIndex + 1}/{tutorialSteps.Count}";

            if (nextButton != null)
            {
                var nextText = nextButton.GetComponentInChildren<TextMeshProUGUI>();
                if (nextText != null)
                {
                    nextText.text = currentStepIndex == tutorialSteps.Count - 1 ? "START" : "NEXT";
                }
            }

            HideHighlight();

            if (step.highlightTarget && !string.IsNullOrEmpty(step.targetElement))
            {
                ShowHighlight(step.targetElement);
            }

            OnStepChanged?.Invoke(currentStepIndex);
        }

        private void ShowHighlight(string targetName)
        {
            GameObject target = GameObject.Find(targetName);
            if (target == null) return;

            if (highlightPrefab != null)
            {
                activeHighlight = Instantiate(highlightPrefab, target.transform);
                activeHighlight.transform.localPosition = Vector3.zero;
                activeHighlight.transform.localScale = Vector3.one * 1.2f;

                Destroy(activeHighlight, highlightDuration);
            }
        }

        private void HideHighlight()
        {
            if (activeHighlight != null)
            {
                Destroy(activeHighlight);
                activeHighlight = null;
            }
        }

        private bool HasCompletedTutorial()
        {
            return PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
        }

        public void ForceShowTutorial()
        {
            PlayerPrefs.SetInt("TutorialCompleted", 0);
            StartTutorial();
        }

        public bool IsTutorialActive() => isTutorialActive;
        public int GetCurrentStep() => currentStepIndex;
        public int GetTotalSteps() => tutorialSteps.Count;
    }

    [Serializable]
    public class TutorialStep
    {
        public string title;
        public string description;
        public string targetElement;
        public bool highlightTarget;
    }

    public class TutorialHighlight : MonoBehaviour
    {
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseAmount = 0.1f;

        private Vector3 originalScale;

        private void Start()
        {
            originalScale = transform.localScale;
        }

        private void Update()
        {
            float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = originalScale + Vector3.one * pulse;
        }
    }
}
