using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace ChaosRun.Network
{
    public class LANServerDiscovery : MonoBehaviour
    {
        public static LANServerDiscovery Instance { get; private set; }

        [Header("Discovery Settings")]
        [SerializeField] private int broadcastPort = 7777;
        [SerializeField] private int serverListenPort = 7778;
        [SerializeField] private float broadcastInterval = 1.5f;
        [SerializeField] private float discoveryTimeout = 10f;

        [Header("Server Info")]
        [SerializeField] private string gameVersion = "1.0.0";
        [SerializeField] private int maxPlayers = 5;

        private UdpClient broadcastClient;
        private UdpClient listenClient;
        private bool isHost = false;
        private bool isSearching = false;

        public event Action<ServerInfo> OnServerFound;
        public event Action OnDiscoveryTimeout;

        public struct ServerInfo
        {
            public string ServerName;
            public string HostIP;
            public int Port;
            public int CurrentPlayers;
            public int MaxPlayers;
            public string GameVersion;
            public int Ping;
            public bool HasPassword;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartHosting(string serverName, bool hasPassword = false)
        {
            isHost = true;
            isSearching = false;

            try
            {
                broadcastClient = new UdpClient();
                broadcastClient.EnableBroadcast = true;

                listenClient = new UdpClient(new IPEndPoint(IPAddress.Any, serverListenPort));
                listenClient.BeginReceive(OnBroadcastReceived, null);

                string localIP = GetLocalIPAddress();
                Debug.Log($"[LAN] Hosting server: {serverName} on {localIP}:{broadcastPort}");

                InvokeRepeating(nameof(BroadcastServer), 0f, broadcastInterval);
            }
            catch (Exception e)
            {
                Debug.LogError($"[LAN] Failed to start hosting: {e.Message}");
            }
        }

        public void StopHosting()
        {
            isHost = false;
            CancelInvoke(nameof(BroadcastServer));
            Cleanup();
        }

        public void StartDiscovery()
        {
            isSearching = true;
            isHost = false;

            try
            {
                if (listenClient == null)
                {
                    listenClient = new UdpClient(new IPEndPoint(IPAddress.Any, broadcastPort));
                }
                listenClient.BeginReceive(OnServerResponseReceived, null);

                Debug.Log("[LAN] Starting server discovery...");
                InvokeRepeating(nameof(CleanupOldServers), 0f, 2f);
                Invoke(nameof(TriggerDiscoveryTimeout), discoveryTimeout);
            }
            catch (Exception e)
            {
                Debug.LogError($"[LAN] Failed to start discovery: {e.Message}");
            }
        }

        public void StopDiscovery()
        {
            isSearching = false;
            CancelInvoke(nameof(CleanupOldServers));
            CancelInvoke(nameof(TriggerDiscoveryTimeout));
            Cleanup();
        }

        private void BroadcastServer()
        {
            if (!isHost) return;

            try
            {
                string localIP = GetLocalIPAddress();
                string message = $"CHAOSRUN_HOST|{gameVersion}|{ServerManager.Instance?.RoomName ?? "Room"}|{ServerManager.Instance?.GetPlayerCount() ?? 0}|{maxPlayers}|{(ServerManager.Instance?.HasPassword() ?? false).ToString()}|{localIP}|{broadcastPort}";
                byte[] data = Encoding.UTF8.GetBytes(message);

                IPEndPoint broadcastEP = new IPEndPoint(IPAddress.Broadcast, broadcastPort);
                broadcastClient?.Send(data, data.Length, broadcastEP);

                IPEndPoint localEP = new IPEndPoint(IPAddress.Parse(localIP), broadcastPort);
                broadcastClient?.Send(data, data.Length, localEP);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[LAN] Broadcast error: {e.Message}");
            }
        }

        private void OnBroadcastReceived(IAsyncResult result)
        {
            if (listenClient == null) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = listenClient.EndReceive(result, ref remoteEP);
                string message = Encoding.UTF8.GetString(data);

                if (message.StartsWith("CHAOSRUN_HOST|"))
                {
                    string[] parts = message.Split('|');
                    if (parts.Length >= 8)
                    {
                        ServerInfo info = new ServerInfo
                        {
                            GameVersion = parts[1],
                            ServerName = parts[2],
                            CurrentPlayers = int.Parse(parts[3]),
                            MaxPlayers = int.Parse(parts[4]),
                            HasPassword = bool.Parse(parts[5]),
                            HostIP = parts[6],
                            Port = int.Parse(parts[7]),
                            Ping = Mathf.RoundToInt((Time.time * 1000) % 100)
                        };

                        OnServerFound?.Invoke(info);
                    }
                }

                listenClient.BeginReceive(OnBroadcastReceived, null);
            }
            catch
            {
                listenClient?.BeginReceive(OnBroadcastReceived, null);
            }
        }

        private void OnServerResponseReceived(IAsyncResult result)
        {
            if (listenClient == null) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = listenClient.EndReceive(result, ref remoteEP);
                string message = Encoding.UTF8.GetString(data);

                if (message.StartsWith("CHAOSRUN_HOST|"))
                {
                    string[] parts = message.Split('|');
                    if (parts.Length >= 8)
                    {
                        ServerInfo info = new ServerInfo
                        {
                            GameVersion = parts[1],
                            ServerName = parts[2],
                            CurrentPlayers = int.Parse(parts[3]),
                            MaxPlayers = int.Parse(parts[4]),
                            HasPassword = bool.Parse(parts[5]),
                            HostIP = parts[6],
                            Port = int.Parse(parts[7]),
                            Ping = Mathf.RoundToInt((Time.time * 1000) % 100)
                        };

                        OnServerFound?.Invoke(info);
                    }
                }

                listenClient.BeginReceive(OnServerResponseReceived, null);
            }
            catch
            {
                listenClient?.BeginReceive(OnServerResponseReceived, null);
            }
        }

        private string GetLocalIPAddress()
        {
            string localIP = "127.0.0.1";

            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        string ipStr = ip.ToString();
                        if (ipStr.StartsWith("192.168.") || ipStr.StartsWith("10.") || ipStr.StartsWith("172."))
                        {
                            localIP = ipStr;
                            break;
                        }
                        localIP = ipStr;
                    }
                }
            }
            catch
            {
                Debug.LogWarning("[LAN] Could not determine local IP, using 127.0.0.1");
            }

            return localIP;
        }

        private void CleanupOldServers()
        {
        }

        private void TriggerDiscoveryTimeout()
        {
            OnDiscoveryTimeout?.Invoke();
        }

        private void Cleanup()
        {
            try
            {
                broadcastClient?.Close();
                broadcastClient = null;
                listenClient?.Close();
                listenClient = null;
            }
            catch { }
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        private void OnApplicationQuit()
        {
            Cleanup();
        }
    }
}
