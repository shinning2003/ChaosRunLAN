using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace ChaosRun.Network
{
    public class LANConnectionManager : MonoBehaviour
    {
        public static LANConnectionManager Instance { get; private set; }

        [Header("Connection Settings")]
        [SerializeField] private float pingInterval = 1f;
        [SerializeField] private float pingTimeout = 3f;
        [SerializeField] private int maxReconnectAttempts = 5;
        [SerializeField] private float reconnectDelay = 2f;

        [Header("State")]
        private ConnectionState connectionState;
        private int reconnectAttempts;
        private float pingTimer;
        private float lastPingTime;
        private int currentPing;

        public event Action<ConnectionState> OnConnectionStateChanged;
        public event Action<int> OnPingUpdated;
        public event Action OnReconnectStart;
        public event Action OnReconnectSuccess;
        public event Action OnReconnectFailed;

        public enum ConnectionState
        {
            Disconnected,
            Connecting,
            Connected,
            Reconnecting,
            Timeout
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
            if (connectionState == ConnectionState.Connected)
            {
                pingTimer -= Time.deltaTime;
                if (pingTimer <= 0)
                {
                    pingTimer = pingInterval;
                    SendPing();
                }
            }
        }

        public void Connect(string hostIP, int port)
        {
            SetState(ConnectionState.Connecting);
            reconnectAttempts = 0;

            NetworkManager.Instance.StartClient(hostIP);
        }

        public void Disconnect()
        {
            SetState(ConnectionState.Disconnected);
            NetworkManager.Instance?.Disconnect();
        }

        public void TryReconnect()
        {
            if (reconnectAttempts >= maxReconnectAttempts)
            {
                SetState(ConnectionState.Timeout);
                OnReconnectFailed?.Invoke();
                return;
            }

            SetState(ConnectionState.Reconnecting);
            OnReconnectStart?.Invoke();

            reconnectAttempts++;

            Invoke(nameof(ExecuteReconnect), reconnectDelay);
        }

        private void ExecuteReconnect()
        {
            string hostIP = NetworkManager.Instance?.HostIP;
            if (string.IsNullOrEmpty(hostIP))
            {
                TryReconnect();
                return;
            }

            NetworkManager.Instance.StartClient(hostIP);
            SetState(ConnectionState.Connected);
            OnReconnectSuccess?.Invoke();
        }

        private void SendPing()
        {
            lastPingTime = Time.time;

            NetworkManager.Instance?.SendMessage(
                (int)MessageTypes.Heartbeat,
                $"PING|{Time.time}"
            );
        }

        public void ReceivePingResponse(float sentTime)
        {
            currentPing = Mathf.RoundToInt((Time.time - sentTime) * 1000);
            OnPingUpdated?.Invoke(currentPing);
        }

        public void HandleConnectionLost()
        {
            if (connectionState == ConnectionState.Connected)
            {
                SetState(ConnectionState.Disconnected);
                TryReconnect();
            }
        }

        public void HandleConnectionRestored()
        {
            reconnectAttempts = 0;
            SetState(ConnectionState.Connected);
        }

        private void SetState(ConnectionState state)
        {
            connectionState = state;
            OnConnectionStateChanged?.Invoke(state);
        }

        public ConnectionState GetState() => connectionState;
        public int GetCurrentPing() => currentPing;
        public int GetReconnectAttempts() => reconnectAttempts;

        public string GetStateString()
        {
            return connectionState switch
            {
                ConnectionState.Disconnected => "Disconnected",
                ConnectionState.Connecting => "Connecting...",
                ConnectionState.Connected => "Connected",
                ConnectionState.Reconnecting => "Reconnecting...",
                ConnectionState.Timeout => "Connection Timeout",
                _ => "Unknown"
            };
        }
    }

    public class NetworkStatistics : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private int packetsSent;
        [SerializeField] private int packetsReceived;
        [SerializeField] private int bytesSent;
        [SerializeField] private int bytesReceived;
        [SerializeField] private float packetsPerSecond;
        [SerializeField] private float bytesPerSecond;

        [Header("Display")]
        [SerializeField] private TMPro.TextMeshProUGUI statsText;
        [SerializeField] private bool showStats = false;

        private int lastPacketsSent;
        private int lastPacketsReceived;
        private int lastBytesSent;
        private int lastBytesReceived;
        private float statsTimer;

        private void Update()
        {
            if (!showStats) return;

            statsTimer += Time.deltaTime;

            if (statsTimer >= 1f)
            {
                statsTimer = 0;

                packetsPerSecond = packetsSent - lastPacketsSent;
                bytesPerSecond = bytesSent - lastBytesSent;

                lastPacketsSent = packetsSent;
                lastPacketsReceived = packetsReceived;
                lastBytesSent = bytesSent;
                lastBytesReceived = bytesReceived;

                UpdateStatsDisplay();
            }
        }

        public void RecordSent(int bytes)
        {
            packetsSent++;
            bytesSent += bytes;
        }

        public void RecordReceived(int bytes)
        {
            packetsReceived++;
            bytesReceived += bytes;
        }

        private void UpdateStatsDisplay()
        {
            if (statsText == null) return;

            statsText.text = $"PPS: {packetsPerSecond:F0}\nBPS: {bytesPerSecond:F0}\n" +
                           $"Sent: {packetsSent} ({bytesSent}B)\n" +
                           $"Recv: {packetsReceived} ({bytesReceived}B)";
        }

        public void ResetStats()
        {
            packetsSent = 0;
            packetsReceived = 0;
            bytesSent = 0;
            bytesReceived = 0;
            packetsPerSecond = 0;
            bytesPerSecond = 0;
        }
    }

    public class NetworkLagCompensation : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float interpolationTime = 0.1f;
        [SerializeField] private int historySize = 20;
        [SerializeField] private bool useExtrapolation = true;
        [SerializeField] private float extrapolationLimit = 0.2f;

        private Dictionary<int, PositionHistory> positionHistories = new Dictionary<int, PositionHistory>();

        private struct PositionHistory
        {
            public List<PositionSnapshot> snapshots;
            public Vector2 extrapolatedVelocity;
        }

        private struct PositionSnapshot
        {
            public Vector2 position;
            public float timestamp;
        }

        public void UpdateRemotePosition(int playerId, Vector2 position, float timestamp)
        {
            if (!positionHistories.ContainsKey(playerId))
            {
                positionHistories[playerId] = new PositionHistory
                {
                    snapshots = new List<PositionSnapshot>(),
                    extrapolatedVelocity = Vector2.zero
                };
            }

            var history = positionHistories[playerId];

            if (history.snapshots.Count >= historySize)
            {
                history.snapshots.RemoveAt(0);
            }

            history.snapshots.Add(new PositionSnapshot
            {
                position = position,
                timestamp = timestamp
            });

            positionHistories[playerId] = history;
        }

        public Vector2 GetInterpolatedPosition(int playerId)
        {
            if (!positionHistories.ContainsKey(playerId)) return Vector2.zero;

            var history = positionHistories[playerId];
            if (history.snapshots.Count < 2)
            {
                return history.snapshots.Count > 0 ? history.snapshots[0].position : Vector2.zero;
            }

            float targetTime = Time.time - interpolationTime;

            for (int i = 1; i < history.snapshots.Count; i++)
            {
                if (history.snapshots[i].timestamp >= targetTime)
                {
                    float t = Mathf.InverseLerp(
                        history.snapshots[i - 1].timestamp,
                        history.snapshots[i].timestamp,
                        targetTime
                    );

                    return Vector2.Lerp(
                        history.snapshots[i - 1].position,
                        history.snapshots[i].position,
                        t
                    );
                }
            }

            if (useExtrapolation)
            {
                var last = history.snapshots[history.snapshots.Count - 1];
                var prev = history.snapshots[history.snapshots.Count - 2];

                float timeDiff = last.timestamp - prev.timestamp;
                if (timeDiff > 0)
                {
                    Vector2 velocity = (last.position - prev.position) / timeDiff;
                    float extrapolationTime = Time.time - last.timestamp;

                    if (extrapolationTime < extrapolationLimit)
                    {
                        return last.position + velocity * extrapolationTime;
                    }
                }
            }

            return history.snapshots[history.snapshots.Count - 1].position;
        }

        public void ClearHistory(int playerId)
        {
            if (positionHistories.ContainsKey(playerId))
            {
                positionHistories.Remove(playerId);
            }
        }

        public void ClearAllHistory()
        {
            positionHistories.Clear();
        }
    }
}
