using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace ChaosRun.UI
{
    public class ChatSystem : MonoBehaviour
    {
        public static ChatSystem Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject chatPanel;
        [SerializeField] private TMP_InputField chatInput;
        [SerializeField] private Transform chatMessagesParent;
        [SerializeField] private GameObject chatMessagePrefab;
        [SerializeField] private int maxMessages = 50;
        [SerializeField] private float messageDuration = 10f;

        [Header("Quick Messages")]
        [SerializeField] private string[] quickMessages;

        private List<ChatMessageData> messages = new List<ChatMessageData>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializeQuickMessages();
        }

        private void InitializeQuickMessages()
        {
            if (quickMessages == null || quickMessages.Length == 0)
            {
                quickMessages = new string[]
                {
                    "GG!",
                    "Nice run!",
                    "Let's go!",
                    "Wait for me!",
                    "Haha!",
                    "Oops!",
                    "No way!",
                    "So close!"
                };
            }
        }

        public void ToggleChat()
        {
            if (chatPanel != null)
            {
                chatPanel.SetActive(!chatPanel.activeSelf);
                if (chatPanel.activeSelf && chatInput != null)
                {
                    chatInput.Select();
                }
            }
        }

        public void SendMessage(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            int senderId = Network.NetworkManager.Instance?.LocalPlayerId ?? 0;
            string senderName = PlayerPrefs.GetString("PlayerName", "Player");

            AddMessage(senderId, senderName, text);

            Network.NetworkManager.Instance?.SendMessage(
                (int)Network.MessageTypes.ChatMessage,
                $"{senderId}|{senderName}|{text}"
            );

            if (chatInput != null)
            {
                chatInput.text = "";
            }
        }

        public void SendQuickMessage(int index)
        {
            if (index >= 0 && index < quickMessages.Length)
            {
                SendMessage(quickMessages[index]);
            }
        }

        public void ReceiveMessage(int senderId, string senderName, string text)
        {
            AddMessage(senderId, senderName, text);
        }

        private void AddMessage(int senderId, string senderName, string text)
        {
            ChatMessageData msg = new ChatMessageData
            {
                SenderId = senderId,
                SenderName = senderName,
                Text = text,
                Timestamp = Time.time
            };

            messages.Add(msg);

            if (messages.Count > maxMessages)
            {
                messages.RemoveAt(0);
            }

            DisplayMessage(msg);
            CleanupOldMessages();
        }

        private void DisplayMessage(ChatMessageData msg)
        {
            if (chatMessagePrefab == null || chatMessagesParent == null) return;

            GameObject msgObj = Instantiate(chatMessagePrefab, chatMessagesParent);
            ChatMessageDisplay display = msgObj.GetComponent<ChatMessageDisplay>();

            if (display != null)
            {
                display.SetMessage(msg);
            }

            Destroy(msgObj, messageDuration);
        }

        private void CleanupOldMessages()
        {
            float currentTime = Time.time;
            messages.RemoveAll(m => currentTime - m.Timestamp > messageDuration);
        }

        public string[] GetQuickMessages()
        {
            return quickMessages;
        }

        public List<ChatMessageData> GetRecentMessages(int count = 10)
        {
            int start = Mathf.Max(0, messages.Count - count);
            return messages.GetRange(start, messages.Count - start);
        }
    }

    [Serializable]
    public class ChatMessageData
    {
        public int SenderId;
        public string SenderName;
        public string Text;
        public float Timestamp;
    }

    public class ChatMessageDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI senderNameText;
        [SerializeField] private TextMeshProUGUI messageText;

        public void SetMessage(ChatMessageData data)
        {
            if (senderNameText != null)
            {
                senderNameText.text = data.SenderName;
            }
            if (messageText != null)
            {
                messageText.text = data.Text;
            }
        }
    }
}
