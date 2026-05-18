using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace ChaosRun.Network
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [Header("Network Settings")]
        [SerializeField] private int serverPort = 7779;
        [SerializeField] private int maxClients = 4;
        [SerializeField] private float heartbeatInterval = 0.5f;
        [SerializeField] private float reconnectTimeout = 5f;
        [SerializeField] private int maxReconnectAttempts = 3;

        [Header("State")]
        public bool IsHost { get; private set; }
        public bool IsConnected { get; private set; }
        public int LocalPlayerId { get; private set; } = -1;
        public string HostIP { get; private set; }

        private UdpClient udpClient;
        private IPEndPoint hostEndPoint;
        private List<NetworkPlayer> connectedClients = new List<NetworkPlayer>();
        private Dictionary<int, Action<NetworkMessage>> messageHandlers = new Dictionary<int, Action<NetworkMessage>>();
        private Queue<NetworkMessage> incomingMessages = new Queue<NetworkMessage>();
        private object messageLock = new object();

        public event Action<int> OnClientConnected;
        public event Action<int> OnClientDisconnected;
        public event Action<NetworkMessage> OnMessageReceived;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            RegisterDefaultHandlers();
        }

        private void Update()
        {
            lock (messageLock)
            {
                while (incomingMessages.Count > 0)
                {
                    NetworkMessage msg = incomingMessages.Dequeue();
                    ProcessMessage(msg);
                }
            }
        }

        public void StartHost()
        {
            IsHost = true;
            LocalPlayerId = 0;
            IsConnected = true;
            HostIP = GetLocalIP();

            try
            {
                udpClient = new UdpClient(serverPort);
                udpClient.EnableBroadcast = true;
                udpClient.BeginReceive(OnDataReceived, null);
                Debug.Log($"[Network] Host started on {HostIP}:{serverPort}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Network] Failed to start host: {e.Message}");
            }

            InvokeRepeating(nameof(SendHeartbeat), heartbeatInterval, heartbeatInterval);
        }

        public void StartClient(string hostIP)
        {
            IsHost = false;
            HostIP = hostIP;
            LocalPlayerId = -1;

            try
            {
                if (udpClient != null)
                {
                    udpClient.Close();
                }
                udpClient = new UdpClient(0);
                udpClient.BeginReceive(OnDataReceived, null);
                hostEndPoint = new IPEndPoint(IPAddress.Parse(hostIP), serverPort);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Network] Failed to start client: {e.Message}");
                return;
            }

            Debug.Log($"[Network] Connecting to host at {hostIP}:{serverPort}");
            SendConnectRequest(hostIP);
        }

        public void Disconnect()
        {
            if (IsHost)
            {
                BroadcastMessage(new NetworkMessage
                {
                    MessageType = (int)MessageTypes.ServerShutdown,
                    SenderId = 0,
                    Data = "Host disconnected"
                });
            }
            else if (IsConnected)
            {
                SendMessage((int)MessageTypes.Disconnect, LocalPlayerId.ToString());
            }

            IsConnected = false;
            connectedClients.Clear();
            CancelInvoke(nameof(SendHeartbeat));
            Cleanup();
        }

        public void SendMessage(int messageType, string data, int targetId = -1)
        {
            NetworkMessage msg = new NetworkMessage
            {
                MessageType = messageType,
                SenderId = LocalPlayerId,
                TargetId = targetId,
                Data = data,
                Timestamp = Time.time
            };

            if (IsHost)
            {
                if (targetId >= 0)
                {
                    SendToClient(targetId, msg);
                }
                else
                {
                    BroadcastMessage(msg);
                }
            }
            else
            {
                SendToHost(msg);
            }
        }

        public void RegisterHandler(int messageType, Action<NetworkMessage> handler)
        {
            messageHandlers[messageType] = handler;
        }

        private void ProcessMessage(NetworkMessage msg)
        {
            if (messageHandlers.ContainsKey(msg.MessageType))
            {
                messageHandlers[msg.MessageType]?.Invoke(msg);
            }
            OnMessageReceived?.Invoke(msg);
        }

        private void OnDataReceived(IAsyncResult result)
        {
            if (udpClient == null || !udpClient.Client.IsBound) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = udpClient.EndReceive(result, ref remoteEP);
                string message = Encoding.UTF8.GetString(data);

                NetworkMessage msg = MessageSerializer.Deserialize(message);
                msg.Timestamp = Time.time;

                if (IsHost)
                {
                    msg.SenderId = GetPlayerIdFromEndpoint(remoteEP);
                }

                lock (messageLock)
                {
                    incomingMessages.Enqueue(msg);
                }

                udpClient.BeginReceive(OnDataReceived, null);
            }
            catch
            {
                udpClient?.BeginReceive(OnDataReceived, null);
            }
        }

        private void BroadcastMessage(NetworkMessage msg)
        {
            byte[] data = MessageSerializer.SerializeBytes(msg);
            foreach (var client in connectedClients)
            {
                if (client.EndPoint != null)
                {
                    try
                    {
                        udpClient.Send(data, data.Length, client.EndPoint);
                    }
                    catch { }
                }
            }
        }

        private void SendToClient(int clientId, NetworkMessage msg)
        {
            foreach (var client in connectedClients)
            {
                if (client.PlayerId == clientId && client.EndPoint != null)
                {
                    try
                    {
                        byte[] data = MessageSerializer.SerializeBytes(msg);
                        udpClient.Send(data, data.Length, client.EndPoint);
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[Network] Failed to send to client {clientId}: {e.Message}");
                    }
                    break;
                }
            }
        }

        private void SendToHost(NetworkMessage msg)
        {
            if (hostEndPoint == null || udpClient == null) return;

            try
            {
                byte[] data = MessageSerializer.SerializeBytes(msg);
                udpClient.Send(data, data.Length, hostEndPoint);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Network] Failed to send to host: {e.Message}");
            }
        }

        private void SendConnectRequest(string hostIP)
        {
            NetworkMessage msg = new NetworkMessage
            {
                MessageType = (int)MessageTypes.ConnectRequest,
                SenderId = -1,
                Data = PlayerPrefs.GetString("PlayerName", "Player")
            };

            SendToHost(msg);
        }

        private void SendHeartbeat()
        {
            if (!IsConnected) return;

            SendMessage((int)MessageTypes.Heartbeat, Time.time.ToString());
        }

        private void RegisterDefaultHandlers()
        {
            RegisterHandler((int)MessageTypes.ConnectRequest, OnConnectRequest);
            RegisterHandler((int)MessageTypes.ConnectResponse, OnConnectResponse);
            RegisterHandler((int)MessageTypes.Heartbeat, OnHeartbeat);
            RegisterHandler((int)MessageTypes.PlayerState, OnPlayerState);
            RegisterHandler((int)MessageTypes.PlayerInput, OnPlayerInput);
            RegisterHandler((int)MessageTypes.AbilityUsed, OnAbilityUsed);
            RegisterHandler((int)MessageTypes.AbilityEffect, OnAbilityEffect);
            RegisterHandler((int)MessageTypes.MatchStart, OnMatchStart);
            RegisterHandler((int)MessageTypes.MatchEnd, OnMatchEnd);
            RegisterHandler((int)MessageTypes.ScoreUpdate, OnScoreUpdate);
            RegisterHandler((int)MessageTypes.PlayerJoined, OnPlayerJoined);
            RegisterHandler((int)MessageTypes.PlayerLeft, OnPlayerLeft);
            RegisterHandler((int)MessageTypes.Disconnect, OnDisconnect);
            RegisterHandler((int)MessageTypes.ChatMessage, OnChatMessage);
            RegisterHandler((int)MessageTypes.Emote, OnEmote);
        }

        private void OnConnectRequest(NetworkMessage msg)
        {
            if (!IsHost) return;

            if (connectedClients.Count >= maxClients)
            {
                NetworkMessage reject = new NetworkMessage
                {
                    MessageType = (int)MessageTypes.ConnectResponse,
                    SenderId = 0,
                    Data = "-1|Server full"
                };
                byte[] data = MessageSerializer.SerializeBytes(reject);
                udpClient.Send(data, data.Length, GetEndpointFromMessage(msg));
                return;
            }

            int newId = connectedClients.Count + 1;
            var endPoint = GetEndpointFromMessage(msg);
            connectedClients.Add(new NetworkPlayer
            {
                PlayerId = newId,
                PlayerName = msg.Data,
                EndPoint = endPoint,
                LastHeartbeat = Time.time
            });

            SendMessage((int)MessageTypes.ConnectResponse, $"{newId}|{GetPlayerListString()}", msg.SenderId);

            BroadcastMessage(new NetworkMessage
            {
                MessageType = (int)MessageTypes.PlayerJoined,
                SenderId = newId,
                Data = msg.Data
            });

            OnClientConnected?.Invoke(newId);
            Debug.Log($"[Network] Player {newId} ({msg.Data}) connected");
        }

        private void OnConnectResponse(NetworkMessage msg)
        {
            if (IsHost) return;

            string[] parts = msg.Data.Split('|');
            int assignedId = int.Parse(parts[0]);

            if (assignedId < 0)
            {
                Debug.LogError($"[Network] Connection rejected: {parts[1]}");
                return;
            }

            LocalPlayerId = assignedId;
            IsConnected = true;

            if (parts.Length > 1)
            {
                Debug.Log($"[Network] Connected as player {LocalPlayerId}. Players: {parts[1]}");
            }
            else
            {
                Debug.Log($"[Network] Connected as player {LocalPlayerId}");
            }
        }

        private void OnHeartbeat(NetworkMessage msg)
        {
            if (IsHost)
            {
                for (int i = 0; i < connectedClients.Count; i++)
                {
                    if (connectedClients[i].PlayerId == msg.SenderId)
                    {
                        var client = connectedClients[i];
                        client.LastHeartbeat = Time.time;
                        connectedClients[i] = client;
                        break;
                    }
                }

                float sentTime = float.TryParse(msg.Data, out float t) ? t : 0;
                if (sentTime > 0)
                {
                    SendMessage((int)MessageTypes.Heartbeat, $"PONG|{sentTime}", msg.SenderId);
                }
            }
            else if (msg.Data.StartsWith("PONG|"))
            {
                float sentTime = float.Parse(msg.Data.Substring(5));
                int ping = Mathf.RoundToInt((Time.time - sentTime) * 1000);
                LANConnectionManager.Instance?.ReceivePingResponse(sentTime);
            }
        }

        private void OnPlayerState(NetworkMessage msg)
        {
            if (!IsHost) return;

            PlayerStateData state = MessageSerializer.DeserializePlayerState(msg.Data);
            BroadcastMessage(new NetworkMessage
            {
                MessageType = (int)MessageTypes.PlayerState,
                SenderId = msg.SenderId,
                Data = msg.Data
            });
        }

        private void OnPlayerInput(NetworkMessage msg)
        {
            if (!IsHost) return;

            InputData input = MessageSerializer.DeserializeInput(msg.Data);
            BroadcastMessage(new NetworkMessage
            {
                MessageType = (int)MessageTypes.PlayerInput,
                SenderId = msg.SenderId,
                Data = msg.Data
            });
        }

        private void OnAbilityUsed(NetworkMessage msg)
        {
            if (!IsHost) return;

            BroadcastMessage(new NetworkMessage
            {
                MessageType = (int)MessageTypes.AbilityEffect,
                SenderId = msg.SenderId,
                Data = msg.Data
            });
        }

        private void OnAbilityEffect(NetworkMessage msg)
        {
        }

        private void OnMatchStart(NetworkMessage msg)
        {
            Debug.Log($"[Network] Match started: {msg.Data}");
        }

        private void OnMatchEnd(NetworkMessage msg)
        {
            Debug.Log($"[Network] Match ended: {msg.Data}");
        }

        private void OnScoreUpdate(NetworkMessage msg)
        {
        }

        private void OnPlayerJoined(NetworkMessage msg)
        {
            Debug.Log($"[Network] Player joined: {msg.Data} (ID: {msg.SenderId})");
        }

        private void OnPlayerLeft(NetworkMessage msg)
        {
            Debug.Log($"[Network] Player left: {msg.Data} (ID: {msg.SenderId})");
        }

        private void OnDisconnect(NetworkMessage msg)
        {
            if (IsHost)
            {
                RemovePlayer(msg.SenderId);
                BroadcastMessage(new NetworkMessage
                {
                    MessageType = (int)MessageTypes.PlayerLeft,
                    SenderId = msg.SenderId,
                    Data = msg.Data
                });
            }
        }

        private void OnChatMessage(NetworkMessage msg)
        {
            if (IsHost)
            {
                BroadcastMessage(new NetworkMessage
                {
                    MessageType = (int)MessageTypes.ChatMessage,
                    SenderId = msg.SenderId,
                    Data = msg.Data
                });
            }
        }

        private void OnEmote(NetworkMessage msg)
        {
            if (IsHost)
            {
                BroadcastMessage(new NetworkMessage
                {
                    MessageType = (int)MessageTypes.Emote,
                    SenderId = msg.SenderId,
                    Data = msg.Data
                });
            }
        }

        private int GetPlayerIdFromEndpoint(IPEndPoint endPoint)
        {
            foreach (var client in connectedClients)
            {
                if (client.EndPoint != null && client.EndPoint.Address.Equals(endPoint.Address) && client.EndPoint.Port == endPoint.Port)
                {
                    return client.PlayerId;
                }
            }
            return -1;
        }

        private IPEndPoint GetEndpointFromMessage(NetworkMessage msg)
        {
            foreach (var client in connectedClients)
            {
                if (client.PlayerId == msg.SenderId)
                {
                    return client.EndPoint;
                }
            }
            return null;
        }

        private string GetPlayerListString()
        {
            string list = "";
            for (int i = 0; i < connectedClients.Count; i++)
            {
                list += connectedClients[i].PlayerName;
                if (i < connectedClients.Count - 1) list += ", ";
            }
            return list;
        }

        private void RemovePlayer(int playerId)
        {
            for (int i = 0; i < connectedClients.Count; i++)
            {
                if (connectedClients[i].PlayerId == playerId)
                {
                    connectedClients.RemoveAt(i);
                    OnClientDisconnected?.Invoke(playerId);
                    Debug.Log($"[Network] Player {playerId} disconnected");
                    break;
                }
            }
        }

        private void Cleanup()
        {
            try
            {
                if (udpClient != null)
                {
                    udpClient.Close();
                    udpClient = null;
                }
            }
            catch { }
        }

        private string GetLocalIP()
        {
            string ip = "127.0.0.1";
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var addr in host.AddressList)
                {
                    if (addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        string s = addr.ToString();
                        if (s.StartsWith("192.168.") || s.StartsWith("10.") || s.StartsWith("172."))
                        {
                            ip = s;
                            break;
                        }
                        ip = s;
                    }
                }
            }
            catch { }
            return ip;
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        private void OnApplicationQuit()
        {
            Disconnect();
        }
    }

    public class NetworkPlayer
    {
        public int PlayerId;
        public string PlayerName;
        public IPEndPoint EndPoint;
        public float LastHeartbeat;
        public bool IsActive = true;
    }

    [Serializable]
    public struct NetworkMessage
    {
        public int MessageType;
        public int SenderId;
        public int TargetId;
        public string Data;
        public float Timestamp;
    }

    public enum MessageTypes
    {
        ConnectRequest = 1,
        ConnectResponse = 2,
        Disconnect = 3,
        Heartbeat = 4,
        PlayerState = 10,
        PlayerInput = 11,
        AbilityUsed = 20,
        AbilityEffect = 21,
        MatchStart = 30,
        MatchEnd = 31,
        ScoreUpdate = 32,
        PlayerJoined = 40,
        PlayerLeft = 41,
        ServerShutdown = 50,
        ChatMessage = 60,
        Emote = 61,
        Custom = 100
    }
}
