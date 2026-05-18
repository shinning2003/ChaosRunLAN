#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.Editor
{
    public class SceneAutoSetup : EditorWindow
    {
        [MenuItem("ChaosRun/Auto Setup All Scenes")]
        public static void ShowWindow()
        {
            GetWindow<SceneAutoSetup>("Scene Auto Setup");
        }

        private Vector2 scrollPos;
        private bool setupMainMenu = true;
        private bool setupLobby = true;
        private bool setupGameScenes = true;
        private bool addAllToBuild = true;

        private string[] sceneNames = new string[]
        {
            "MainMenu",
            "Lobby",
            "Game_Jungle",
            "Game_CyberCity",
            "Game_LavaWorld",
            "Game_IceMap",
            "Game_SpaceStation",
            "Game_Factory",
            "Game_TempleRuins"
        };

        private void OnGUI()
        {
            GUILayout.Label("Chaos Run - Scene Auto Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            GUILayout.Label("Scenes to Create", EditorStyles.boldLabel);
            setupMainMenu = EditorGUILayout.Toggle("MainMenu Scene", setupMainMenu);
            setupLobby = EditorGUILayout.Toggle("Lobby Scene", setupLobby);
            setupGameScenes = EditorGUILayout.Toggle("Game Scenes (7 maps)", setupGameScenes);
            addAllToBuild = EditorGUILayout.Toggle("Add All to Build Settings", addAllToBuild);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create All Scenes", GUILayout.Height(40)))
            {
                CreateAllScenes();
            }

            EditorGUILayout.Space();
            GUILayout.Label("Individual Scene Setup", EditorStyles.boldLabel);

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            foreach (var sceneName in sceneNames)
            {
                if (GUILayout.Button($"Create: {sceneName}", GUILayout.Height(25)))
                {
                    CreateScene(sceneName);
                }
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();

            if (GUILayout.Button("Setup Current Scene", GUILayout.Height(30)))
            {
                SetupCurrentScene();
            }
        }

        private void CreateAllScenes()
        {
            string scenesPath = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(scenesPath))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            if (setupMainMenu) CreateScene("MainMenu");
            if (setupLobby) CreateScene("Lobby");
            if (setupGameScenes)
            {
                CreateScene("Game_Jungle");
                CreateScene("Game_CyberCity");
                CreateScene("Game_LavaWorld");
                CreateScene("Game_IceMap");
                CreateScene("Game_SpaceStation");
                CreateScene("Game_Factory");
                CreateScene("Game_TempleRuins");
            }

            if (addAllToBuild)
            {
                AddAllScenesToBuild();
            }

            Debug.Log("[SceneSetup] All scenes created successfully!");
            EditorUtility.DisplayDialog("Scene Setup", "All scenes created successfully!\nCheck Console for details.", "OK");
        }

        private void CreateScene(string sceneName)
        {
            string scenePath = $"Assets/Scenes/{sceneName}.unity";

            if (AssetDatabase.LoadAssetAtPath<UnityEngine.SceneAsset>(scenePath) != null)
            {
                Debug.Log($"[SceneSetup] Scene {sceneName} already exists, skipping");
                return;
            }

            Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, scenePath);

            EditorSceneManager.OpenScene(scenePath);
            SetupSceneHierarchy(sceneName);

            EditorSceneManager.SaveScene(newScene);
            Debug.Log($"[SceneSetup] Created scene: {sceneName}");
        }

        private void SetupSceneHierarchy(string sceneName)
        {
            switch (sceneName)
            {
                case "MainMenu":
                    SetupMainMenuScene();
                    break;
                case "Lobby":
                    SetupLobbyScene();
                    break;
                default:
                    SetupGameScene(sceneName);
                    break;
            }
        }

        private void SetupMainMenuScene()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                mainCam.backgroundColor = new Color(0.1f, 0.1f, 0.18f, 1f);
            }

            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(canvasObj.transform, false);
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.18f);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            GameObject logoObj = new GameObject("Logo");
            logoObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI logoText = CreateText(logoObj, "CHAOS RUN", 72, new Color(1f, 0.84f, 0f), TextAlignmentOptions.Center);
            RectTransform logoRect = logoObj.GetComponent<RectTransform>();
            logoRect.anchorMin = new Vector2(0.5f, 0.85f);
            logoRect.anchorMax = new Vector2(0.5f, 0.85f);
            logoRect.anchoredPosition = Vector2.zero;
            logoRect.sizeDelta = new Vector2(600, 100);

            GameObject subtitleObj = new GameObject("Subtitle");
            subtitleObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI subtitleText = CreateText(subtitleObj, "LAN Multiplayer", 28, new Color(0.7f, 0.7f, 0.9f), TextAlignmentOptions.Center);
            RectTransform subtitleRect = subtitleObj.GetComponent<RectTransform>();
            subtitleRect.anchorMin = new Vector2(0.5f, 0.75f);
            subtitleRect.anchorMax = new Vector2(0.5f, 0.75f);
            subtitleRect.anchoredPosition = Vector2.zero;
            subtitleRect.sizeDelta = new Vector2(400, 40);

            float yPos = 0.58f;
            float btnSpacing = 0.08f;

            CreateButton(canvasObj, "CreateMatchButton", "CREATE MATCH", yPos, () => {});
            yPos -= btnSpacing;
            CreateButton(canvasObj, "JoinMatchButton", "JOIN MATCH", yPos, () => {});
            yPos -= btnSpacing;
            CreateButton(canvasObj, "SettingsButton", "SETTINGS", yPos, () => {});
            yPos -= btnSpacing;
            CreateButton(canvasObj, "ShopButton", "SHOP", yPos, () => {});

            GameObject versionObj = new GameObject("VersionText");
            versionObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI versionText = CreateText(versionObj, "v1.0.0 - LAN Only", 14, new Color(0.5f, 0.5f, 0.5f), TextAlignmentOptions.Center);
            RectTransform versionRect = versionObj.GetComponent<RectTransform>();
            versionRect.anchorMin = new Vector2(0.5f, 0.05f);
            versionRect.anchorMax = new Vector2(0.5f, 0.05f);
            versionRect.anchoredPosition = Vector2.zero;
            versionRect.sizeDelta = new Vector2(200, 20);

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            GameObject bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<Core.GameBootstrap>();

            GameObject uiManager = new GameObject("UIManager");
            uiManager.AddComponent<UI.UIManager>();

            GameObject audioManager = new GameObject("AudioManager");
            audioManager.AddComponent<Audio.AudioManager>();

            GameObject mainMenuController = new GameObject("MainMenuController");
            mainMenuController.AddComponent<UI.MainMenuController>();
        }

        private void SetupLobbyScene()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                mainCam.backgroundColor = new Color(0.09f, 0.09f, 0.15f, 1f);
            }

            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(canvasObj.transform, false);
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.09f, 0.09f, 0.15f);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI titleText = CreateText(titleObj, "LOBBY", 48, new Color(1f, 0.84f, 0f), TextAlignmentOptions.Center);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.9f);
            titleRect.anchorMax = new Vector2(0.5f, 0.9f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = new Vector2(300, 60);

            GameObject roomObj = new GameObject("RoomNameText");
            roomObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI roomText = CreateText(roomObj, "Room: Chaos Room", 24, Color.white, TextAlignmentOptions.Center);
            RectTransform roomRect = roomObj.GetComponent<RectTransform>();
            roomRect.anchorMin = new Vector2(0.5f, 0.82f);
            roomRect.anchorMax = new Vector2(0.5f, 0.82f);
            roomRect.anchoredPosition = Vector2.zero;
            roomRect.sizeDelta = new Vector2(400, 35);

            GameObject playerListPanel = new GameObject("PlayerListPanel");
            playerListPanel.transform.SetParent(canvasObj.transform, false);
            Image panelImage = playerListPanel.AddComponent<Image>();
            panelImage.color = new Color(0.15f, 0.15f, 0.25f);
            RectTransform panelRect = playerListPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.2f, 0.3f);
            panelRect.anchorMax = new Vector2(0.8f, 0.75f);
            panelRect.sizeDelta = Vector2.zero;

            GameObject scrollObj = new GameObject("PlayerListScroll");
            scrollObj.transform.SetParent(playerListPanel.transform, false);
            ScrollRect scroll = scrollObj.AddComponent<ScrollRect>();
            Image scrollImage = scrollObj.AddComponent<Image>();
            scrollImage.color = Color.clear;
            RectTransform scrollRect = scrollObj.GetComponent<RectTransform>();
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.sizeDelta = Vector2.zero;

            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(scrollObj.transform, false);
            RectTransform contentRect = contentObj.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 300);
            contentObj.AddComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            contentObj.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.content = contentRect;
            scroll.viewport = scrollRect;

            GameObject readyBtn = CreateButton(canvasObj, "ReadyButton", "READY", 0.2f, () => {});
            GameObject startBtn = CreateButton(canvasObj, "StartButton", "START MATCH", 0.12f, () => {});
            GameObject leaveBtn = CreateButton(canvasObj, "LeaveButton", "LEAVE", 0.04f, () => {});

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            GameObject lobbyUI = new GameObject("LobbyUI");
            lobbyUI.AddComponent<UI.LobbyUI>();
        }

        private void SetupGameScene(string sceneName)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                mainCam.backgroundColor = new Color(0.2f, 0.3f, 0.4f, 1f);
                mainCam.orthographic = true;
                mainCam.orthographicSize = 8;
            }

            GameObject worldObj = new GameObject("World");

            GameObject spawnPoints = new GameObject("SpawnPoints");
            spawnPoints.transform.SetParent(worldObj.transform);
            Vector3[] positions = new Vector3[]
            {
                new Vector3(-8, 0, 0),
                new Vector3(-4, 0, 0),
                new Vector3(0, 0, 0),
                new Vector3(4, 0, 0),
                new Vector3(8, 0, 0)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject sp = new GameObject($"SpawnPoint_{i}");
                sp.transform.position = positions[i];
                sp.transform.SetParent(spawnPoints.transform);
            }

            GameObject groundObj = new GameObject("Ground");
            groundObj.transform.SetParent(worldObj.transform);
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.transform.SetParent(groundObj.transform);
            ground.transform.localScale = new Vector3(40, 0.5f, 1);
            ground.transform.position = new Vector3(0, -3, 0);
            ground.GetComponent<Renderer>().material.color = new Color(0.3f, 0.3f, 0.3f);
            DestroyImmediate(ground.GetComponent<Collider>());
            BoxCollider2D groundCollider = ground.AddComponent<BoxCollider2D>();
            groundCollider.size = new Vector2(40, 0.5f);

            GameObject platform1 = CreatePlatform(worldObj, "Platform_1", new Vector3(-5, 1, 0), new Vector2(4, 0.3f));
            GameObject platform2 = CreatePlatform(worldObj, "Platform_2", new Vector3(5, 2, 0), new Vector2(4, 0.3f));
            GameObject platform3 = CreatePlatform(worldObj, "Platform_3", new Vector3(0, 3.5f, 0), new Vector2(6, 0.3f));

            GameObject walls = new GameObject("Walls");
            walls.transform.SetParent(worldObj.transform);
            GameObject leftWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftWall.transform.SetParent(walls.transform);
            leftWall.transform.localScale = new Vector3(0.5f, 20, 1);
            leftWall.transform.position = new Vector3(-20, 5, 0);
            leftWall.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
            DestroyImmediate(leftWall.GetComponent<Collider>());
            leftWall.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 20);

            GameObject rightWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightWall.transform.SetParent(walls.transform);
            rightWall.transform.localScale = new Vector3(0.5f, 20, 1);
            rightWall.transform.position = new Vector3(20, 5, 0);
            rightWall.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
            DestroyImmediate(rightWall.GetComponent<Collider>());
            rightWall.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 20);

            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(worldObj.transform);
            GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bg.transform.SetParent(bgObj.transform);
            bg.transform.localScale = new Vector3(50, 30, 1);
            bg.transform.position = new Vector3(0, 5, 5);
            bg.GetComponent<Renderer>().material.color = new Color(0.15f, 0.2f, 0.3f);
            DestroyImmediate(bg.GetComponent<Collider>());

            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject timerObj = new GameObject("TimerText");
            timerObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI timerText = CreateText(timerObj, "03:00", 48, Color.white, TextAlignmentOptions.Center);
            RectTransform timerRect = timerObj.GetComponent<RectTransform>();
            timerRect.anchorMin = new Vector2(0.5f, 0.92f);
            timerRect.anchorMax = new Vector2(0.5f, 0.92f);
            timerRect.anchoredPosition = Vector2.zero;
            timerRect.sizeDelta = new Vector2(200, 60);

            GameObject healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(canvasObj.transform, false);
            Slider healthBar = healthBarObj.AddComponent<Slider>();
            healthBar.minValue = 0;
            healthBar.maxValue = 100;
            healthBar.value = 100;
            healthBar.fillRect = CreateImage(healthBarObj, "Fill", new Color(0.3f, 0.8f, 0.3f)).GetComponent<RectTransform>();
            healthBarObj.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
            RectTransform healthRect = healthBarObj.GetComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(0.02f, 0.92f);
            healthRect.anchorMax = new Vector2(0.3f, 0.92f);
            healthRect.anchoredPosition = Vector2.zero;
            healthRect.sizeDelta = new Vector2(0, 25);

            GameObject scoreObj = new GameObject("ScoreText");
            scoreObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI scoreText = CreateText(scoreObj, "Score: 0", 24, new Color(1f, 0.84f, 0f), TextAlignmentOptions.Right);
            RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0.98f, 0.92f);
            scoreRect.anchorMax = new Vector2(0.98f, 0.92f);
            scoreRect.anchoredPosition = Vector2.zero;
            scoreRect.sizeDelta = new Vector2(200, 35);

            CreateAbilityButton(canvasObj, "Ability1Button", "1", new Vector2(0.75f, 0.08f));
            CreateAbilityButton(canvasObj, "Ability2Button", "2", new Vector2(0.85f, 0.08f));
            CreateAbilityButton(canvasObj, "Ability3Button", "3", new Vector2(0.95f, 0.08f));

            GameObject joystickArea = new GameObject("JoystickArea");
            joystickArea.transform.SetParent(canvasObj.transform, false);
            Image joystickImage = joystickArea.AddComponent<Image>();
            joystickImage.color = new Color(1f, 1f, 1f, 0.15f);
            RectTransform joystickRect = joystickArea.GetComponent<RectTransform>();
            joystickRect.anchorMin = new Vector2(0.05f, 0.05f);
            joystickRect.anchorMax = new Vector2(0.05f, 0.05f);
            joystickRect.anchoredPosition = Vector2.zero;
            joystickRect.sizeDelta = new Vector2(150, 150);

            CreateActionButton(canvasObj, "JumpButton", "JUMP", new Vector2(0.88f, 0.22f));
            CreateActionButton(canvasObj, "SlideButton", "SLIDE", new Vector2(0.75f, 0.15f));
            CreateActionButton(canvasObj, "DashButton", "DASH", new Vector2(0.88f, 0.08f));

            GameObject pauseBtn = new GameObject("PauseButton");
            pauseBtn.transform.SetParent(canvasObj.transform, false);
            Button pauseButton = pauseBtn.AddComponent<Button>();
            TextMeshProUGUI pauseText = CreateText(pauseBtn, "Text", 20, Color.white, TextAlignmentOptions.Center);
            pauseText.text = "||";
            RectTransform pauseRect = pauseBtn.GetComponent<RectTransform>();
            pauseRect.anchorMin = new Vector2(0.95f, 0.95f);
            pauseRect.anchorMax = new Vector2(0.95f, 0.95f);
            pauseRect.anchoredPosition = Vector2.zero;
            pauseRect.sizeDelta = new Vector2(50, 50);

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            GameObject mapManager = new GameObject("MapManager");
            mapManager.AddComponent<Maps.MapManager>();
            mapManager.AddComponent<Maps.MapElements>();

            GameObject matchManager = new GameObject("MatchManager");
            matchManager.AddComponent<Core.MatchManager>();

            GameObject hudController = new GameObject("HUDController");
            hudController.AddComponent<UI.HUDController>();

            GameObject securityValidator = new GameObject("SecurityValidator");
            securityValidator.AddComponent<Core.SecurityValidator>();

            GameObject particlePool = new GameObject("ParticlePool");
            particlePool.AddComponent<Utils.ParticlePool>();
        }

        private GameObject CreatePlatform(GameObject parent, string name, Vector3 position, Vector2 size)
        {
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = name;
            platform.transform.SetParent(parent.transform);
            platform.transform.position = position;
            platform.transform.localScale = new Vector3(size.x, size.y, 1);
            platform.GetComponent<Renderer>().material.color = new Color(0.4f, 0.4f, 0.4f);
            DestroyImmediate(platform.GetComponent<Collider>());
            platform.AddComponent<BoxCollider2D>().size = size;
            return platform;
        }

        private GameObject CreateButton(GameObject parent, string name, string text, float yPos, System.Action onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            Button button = btnObj.AddComponent<Button>();
            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(0.3f, 0.3f, 0.5f);
            TextMeshProUGUI btnText = CreateText(btnObj, "Text", 24, Color.white, TextAlignmentOptions.Center);
            btnText.text = text;
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, yPos);
            btnRect.anchorMax = new Vector2(0.5f, yPos);
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(300, 50);
            return btnObj;
        }

        private GameObject CreateAbilityButton(GameObject parent, string name, string text, Vector2 anchorPos)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            Button button = btnObj.AddComponent<Button>();
            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(0.4f, 0.2f, 0.6f);
            TextMeshProUGUI btnText = CreateText(btnObj, "Text", 28, Color.white, TextAlignmentOptions.Center);
            btnText.text = text;
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = anchorPos;
            btnRect.anchorMax = anchorPos;
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(60, 60);
            return btnObj;
        }

        private GameObject CreateActionButton(GameObject parent, string name, string text, Vector2 anchorPos)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            Button button = btnObj.AddComponent<Button>();
            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(0.2f, 0.4f, 0.6f);
            TextMeshProUGUI btnText = CreateText(btnObj, "Text", 16, Color.white, TextAlignmentOptions.Center);
            btnText.text = text;
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = anchorPos;
            btnRect.anchorMax = anchorPos;
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(70, 70);
            return btnObj;
        }

        private TextMeshProUGUI CreateText(GameObject parent, string name, int fontSize, Color color, TextAlignmentOptions alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent.transform, false);
            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.sizeDelta = Vector2.zero;
            return text;
        }

        private GameObject CreateImage(GameObject parent, string name, Color color)
        {
            GameObject imgObj = new GameObject(name);
            imgObj.transform.SetParent(parent.transform, false);
            Image img = imgObj.AddComponent<Image>();
            img.color = color;
            RectTransform rect = imgObj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            return imgObj;
        }

        private void AddAllScenesToBuild()
        {
            EditorBuildSettingsScene[] buildScenes = new EditorBuildSettingsScene[sceneNames.Length];
            for (int i = 0; i < sceneNames.Length; i++)
            {
                buildScenes[i] = new EditorBuildSettingsScene($"Assets/Scenes/{sceneNames[i]}.unity", true);
            }
            EditorBuildSettings.scenes = buildScenes;
            Debug.Log("[SceneSetup] Added all scenes to Build Settings");
        }

        private void SetupCurrentScene()
        {
            string currentScene = EditorSceneManager.GetActiveScene().name;
            SetupSceneHierarchy(currentScene);
            EditorSceneManager.SaveOpenScenes();
            Debug.Log($"[SceneSetup] Setup current scene: {currentScene}");
        }
    }
}
#endif
