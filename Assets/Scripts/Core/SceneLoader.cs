using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaosRun.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Loading Screen")]
        [SerializeField] private GameObject loadingScreenPrefab;
        [SerializeField] private float minLoadTime = 1f;

        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string lobbyScene = "Lobby";
        [SerializeField] private string[] gameScenes;

        private GameObject loadingScreen;
        private bool isLoading;

        public event Action<float> OnLoadProgress;
        public event Action OnLoadComplete;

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

        public void LoadMainMenu()
        {
            StartCoroutine(LoadSceneAsync(mainMenuScene));
        }

        public void LoadLobby()
        {
            StartCoroutine(LoadSceneAsync(lobbyScene));
        }

        public void LoadGameScene(string mapName)
        {
            string sceneName = $"Game_{mapName}";

            bool sceneExists = false;
            foreach (var s in gameScenes)
            {
                if (s == sceneName)
                {
                    sceneExists = true;
                    break;
                }
            }

            if (!sceneExists && gameScenes.Length > 0)
            {
                sceneName = gameScenes[0];
            }

            StartCoroutine(LoadSceneAsync(sceneName));
        }

        public void LoadGameSceneByIndex(int index)
        {
            if (index >= 0 && index < gameScenes.Length)
            {
                StartCoroutine(LoadSceneAsync(gameScenes[index]));
            }
        }

        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            if (isLoading) yield break;
            isLoading = true;

            ShowLoadingScreen();

            float startTime = Time.time;
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;

            while (!asyncLoad.isDone)
            {
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                OnLoadProgress?.Invoke(progress);

                if (asyncLoad.progress >= 0.9f)
                {
                    float elapsed = Time.time - startTime;
                    if (elapsed >= minLoadTime)
                    {
                        asyncLoad.allowSceneActivation = true;
                    }
                }

                yield return null;
            }

            OnLoadProgress?.Invoke(1f);
            OnLoadComplete?.Invoke();

            isLoading = false;
            HideLoadingScreen();
        }

        private void ShowLoadingScreen()
        {
            if (loadingScreenPrefab != null)
            {
                loadingScreen = Instantiate(loadingScreenPrefab);
                DontDestroyOnLoad(loadingScreen);
            }
        }

        private void HideLoadingScreen()
        {
            if (loadingScreen != null)
            {
                Destroy(loadingScreen);
                loadingScreen = null;
            }
        }

        public void ReloadCurrentScene()
        {
            StartCoroutine(LoadSceneAsync(SceneManager.GetActiveScene().name));
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public string GetSceneNameForMap(string mapName)
        {
            return $"Game_{mapName}";
        }
    }

    public class LoadingScreenController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Slider progressBar;
        [SerializeField] private TMPro.TextMeshProUGUI progressText;
        [SerializeField] private TMPro.TextMeshProUGUI tipText;
        [SerializeField] private string[] loadingTips;

        private void Start()
        {
            if (tipText != null && loadingTips != null && loadingTips.Length > 0)
            {
                tipText.text = loadingTips[UnityEngine.Random.Range(0, loadingTips.Length)];
            }

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.OnLoadProgress += UpdateProgress;
            }
        }

        private void UpdateProgress(float progress)
        {
            if (progressBar != null)
            {
                progressBar.value = progress;
            }
            if (progressText != null)
            {
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }
        }

        private void OnDestroy()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.OnLoadProgress -= UpdateProgress;
            }
        }
    }
}
