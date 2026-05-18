using UnityEngine;

namespace ChaosRun.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            InitializeManagers();
            LoadInitialScene();
        }

        private void InitializeManagers()
        {
            if (FindObjectOfType<Network.LANServerDiscovery>() == null)
            {
                GameObject discoveryObj = new GameObject("LANServerDiscovery");
                discoveryObj.AddComponent<Network.LANServerDiscovery>();
                DontDestroyOnLoad(discoveryObj);
            }

            if (FindObjectOfType<Network.NetworkManager>() == null)
            {
                GameObject netObj = new GameObject("NetworkManager");
                netObj.AddComponent<Network.NetworkManager>();
                DontDestroyOnLoad(netObj);
            }

            if (FindObjectOfType<Network.ServerManager>() == null)
            {
                GameObject serverObj = new GameObject("ServerManager");
                serverObj.AddComponent<Network.ServerManager>();
                DontDestroyOnLoad(serverObj);
            }

            if (FindObjectOfType<SaveSystem.SaveManager>() == null)
            {
                GameObject saveObj = new GameObject("SaveManager");
                saveObj.AddComponent<SaveSystem.SaveManager>();
                DontDestroyOnLoad(saveObj);
            }

            if (FindObjectOfType<Audio.AudioManager>() == null)
            {
                GameObject audioObj = new GameObject("AudioManager");
                audioObj.AddComponent<Audio.AudioManager>();
                DontDestroyOnLoad(audioObj);
            }

            if (FindObjectOfType<GameManager>() == null)
            {
                GameObject gameObj = new GameObject("GameManager");
                gameObj.AddComponent<GameManager>();
                DontDestroyOnLoad(gameObj);
            }

            Debug.Log("[Bootstrap] All managers initialized");
        }

        private void LoadInitialScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        private void OnApplicationQuit()
        {
            SaveSystem.SaveManager.Instance?.SaveGame();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                SaveSystem.SaveManager.Instance?.SaveGame();
            }
        }
    }
}
