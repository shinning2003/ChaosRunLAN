using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace ChaosRun.UI
{
    public class EmoteSystem : MonoBehaviour
    {
        public static EmoteSystem Instance { get; private set; }

        [Header("Emote Wheel")]
        [SerializeField] private GameObject emoteWheelPrefab;
        [SerializeField] private Transform emoteWheelParent;
        [SerializeField] private float emoteDisplayDuration = 2f;
        [SerializeField] private float emoteWheelRadius = 60f;

        [Header("Emote Data")]
        [SerializeField] private List<EmoteData> emotes;

        private GameObject activeWheel;
        private int playerId;

        public event Action<int, int> OnEmoteUsed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializeDefaultEmotes();
        }

        private void InitializeDefaultEmotes()
        {
            if (emotes == null || emotes.Count == 0)
            {
                emotes = new List<EmoteData>
                {
                    new EmoteData { Id = 0, Name = "Laugh", Icon = null, Sound = null, UnlockCost = 0 },
                    new EmoteData { Id = 1, Name = "Cry", Icon = null, Sound = null, UnlockCost = 100 },
                    new EmoteData { Id = 2, Name = "Angry", Icon = null, Sound = null, UnlockCost = 100 },
                    new EmoteData { Id = 3, Name = "Heart", Icon = null, Sound = null, UnlockCost = 200 },
                    new EmoteData { Id = 4, Name = "Thumbs Up", Icon = null, Sound = null, UnlockCost = 100 },
                    new EmoteData { Id = 5, Name = "Thumbs Down", Icon = null, Sound = null, UnlockCost = 100 },
                    new EmoteData { Id = 6, Name = "Dance", Icon = null, Sound = null, UnlockCost = 300 },
                    new EmoteData { Id = 7, Name = "Sleep", Icon = null, Sound = null, UnlockCost = 150 },
                    new EmoteData { Id = 8, Name = "Flex", Icon = null, Sound = null, UnlockCost = 250 },
                    new EmoteData { Id = 9, Name = "Confused", Icon = null, Sound = null, UnlockCost = 150 },
                    new EmoteData { Id = 10, Name = "GG", Icon = null, Sound = null, UnlockCost = 200 },
                    new EmoteData { Id = 11, Name = "Noob", Icon = null, Sound = null, UnlockCost = 500 }
                };
            }
        }

        public void ShowEmoteWheel(int playerId)
        {
            this.playerId = playerId;

            if (activeWheel != null)
            {
                HideEmoteWheel();
                return;
            }

            activeWheel = Instantiate(emoteWheelPrefab, emoteWheelParent);
            SetupEmoteWheel();
        }

        private void SetupEmoteWheel()
        {
            if (activeWheel == null) return;

            var buttons = activeWheel.GetComponentsInChildren<UnityEngine.UI.Button>();
            int count = Mathf.Min(buttons.Length, emotes.Count);

            for (int i = 0; i < count; i++)
            {
                int idx = i;
                buttons[i].onClick.RemoveAllListeners();
                buttons[i].onClick.AddListener(() => UseEmote(idx));

                var img = buttons[i].GetComponentInChildren<UnityEngine.UI.Image>();
                if (img != null && emotes[idx].Icon != null)
                {
                    img.sprite = emotes[idx].Icon;
                }
            }
        }

        public void UseEmote(int emoteId)
        {
            if (emoteId < 0 || emoteId >= emotes.Count) return;

            HideEmoteWheel();
            OnEmoteUsed?.Invoke(playerId, emoteId);

            var emote = emotes[emoteId];
            Audio.AudioManager.Instance?.PlayEmote();

            Network.NetworkManager.Instance?.SendMessage(
                (int)Network.MessageTypes.Emote,
                $"{playerId}:{emoteId}"
            );
        }

        public void DisplayEmote(int playerId, int emoteId)
        {
            if (emoteId < 0 || emoteId >= emotes.Count) return;

            var emote = emotes[emoteId];
            Debug.Log($"Player {playerId} used emote: {emote.Name}");
        }

        private void HideEmoteWheel()
        {
            if (activeWheel != null)
            {
                Destroy(activeWheel);
                activeWheel = null;
            }
        }

        public bool UnlockEmote(int emoteId)
        {
            if (emoteId < 0 || emoteId >= emotes.Count) return false;

            var emote = emotes[emoteId];
            return SaveSystem.SaveManager.Instance.SpendCoins(emote.UnlockCost);
        }

        public bool IsEmoteUnlocked(int emoteId)
        {
            return emoteId == 0 || SaveSystem.SaveManager.Instance.GetCoins() >= emotes[emoteId].UnlockCost;
        }

        public List<EmoteData> GetAllEmotes()
        {
            return emotes;
        }
    }

    [Serializable]
    public class EmoteData
    {
        public int Id;
        public string Name;
        public Sprite Icon;
        public AudioClip Sound;
        public int UnlockCost;
    }

    public class EmoteBubble : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI emoteText;
        [SerializeField] private float displayDuration = 2f;
        [SerializeField] private float floatSpeed = 1f;

        private float timer;

        public void Show(string text)
        {
            if (emoteText != null)
            {
                emoteText.text = text;
            }
            timer = displayDuration;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!gameObject.activeSelf) return;

            timer -= Time.deltaTime;
            transform.position += Vector3.up * floatSpeed * Time.deltaTime;

            if (timer <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
