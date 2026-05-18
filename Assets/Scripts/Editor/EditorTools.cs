#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace ChaosRun.Editor
{
    public class BuildHelper : EditorWindow
    {
        private bool buildAndroid = true;
        private bool developmentBuild = false;
        private bool autoIncrement = true;
        private string buildPath = "Builds/Android";

        [MenuItem("ChaosRun/Build Helper")]
        public static void ShowWindow()
        {
            GetWindow<BuildHelper>("ChaosRun Build Helper");
        }

        private void OnGUI()
        {
            GUILayout.Label("Build Settings", EditorStyles.boldLabel);

            buildAndroid = EditorGUILayout.Toggle("Build for Android", buildAndroid);
            developmentBuild = EditorGUILayout.Toggle("Development Build", developmentBuild);
            autoIncrement = EditorGUILayout.Toggle("Auto Increment Version", autoIncrement);

            EditorGUILayout.Space();

            GUILayout.Label("Build Path", EditorStyles.boldLabel);
            buildPath = EditorGUILayout.TextField("Path", buildPath);

            EditorGUILayout.Space();

            if (GUILayout.Button("Build APK", GUILayout.Height(40)))
            {
                BuildAPK();
            }

            if (GUILayout.Button("Build and Run", GUILayout.Height(40)))
            {
                BuildAndRun();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Open Build Folder"))
            {
                EditorUtility.RevealInFinder(buildPath);
            }

            EditorGUILayout.Space();
            GUILayout.Label("Quick Actions", EditorStyles.boldLabel);

            if (GUILayout.Button("Switch to Android Platform"))
            {
                SwitchToAndroid();
            }

            if (GUILayout.Button("Set Quality to Low"))
            {
                SetQualityLow();
            }

            if (GUILayout.Button("Set Quality to Medium"))
            {
                SetQualityMedium();
            }

            if (GUILayout.Button("Set Quality to High"))
            {
                SetQualityHigh();
            }
        }

        private void BuildAPK()
        {
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = $"{buildPath}/ChaosRun.apk",
                target = BuildTarget.Android,
                options = developmentBuild ? BuildOptions.Development : BuildOptions.None
            };

            if (autoIncrement)
            {
                PlayerSettings.Android.bundleVersionCode++;
            }

            Debug.Log("[Build] Building APK...");
            BuildPipeline.BuildPlayer(options);
            Debug.Log("[Build] APK build complete");
        }

        private void BuildAndRun()
        {
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = $"{buildPath}/ChaosRun.apk",
                target = BuildTarget.Android,
                options = BuildOptions.AutoRunPlayer | (developmentBuild ? BuildOptions.Development : BuildOptions.None)
            };

            BuildPipeline.BuildPlayer(options);
        }

        private string[] GetEnabledScenes()
        {
            var scenes = new System.Collections.Generic.List<string>();

            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    scenes.Add(scene.path);
                }
            }

            return scenes.ToArray();
        }

        private void SwitchToAndroid()
        {
            BuildTargetGroup targetGroup = BuildTargetGroup.Android;
            EditorUserBuildSettings.SwitchActiveBuildTarget(targetGroup, BuildTarget.Android);
            Debug.Log("[Build] Switched to Android platform");
        }

        private void SetQualityLow()
        {
            QualitySettings.SetQualityLevel(0, true);
            Debug.Log("[Build] Quality set to Low");
        }

        private void SetQualityMedium()
        {
            QualitySettings.SetQualityLevel(1, true);
            Debug.Log("[Build] Quality set to Medium");
        }

        private void SetQualityHigh()
        {
            QualitySettings.SetQualityLevel(2, true);
            Debug.Log("[Build] Quality set to High");
        }
    }

    public class SceneSetupHelper : EditorWindow
    {
        [MenuItem("ChaosRun/Scene Setup Helper")]
        public static void ShowWindow()
        {
            GetWindow<SceneSetupHelper>("Scene Setup Helper");
        }

        private void OnGUI()
        {
            GUILayout.Label("Scene Setup", EditorStyles.boldLabel);

            if (GUILayout.Button("Add GameBootstrap to Scene"))
            {
                AddGameBootstrap();
            }

            if (GUILayout.Button("Add CameraFollow to Main Camera"))
            {
                AddCameraFollow();
            }

            if (GUILayout.Button("Add EventSystem"))
            {
                AddEventSystem();
            }

            if (GUILayout.Button("Add Canvas"))
            {
                AddCanvas();
            }

            EditorGUILayout.Space();
            GUILayout.Label("Map Setup", EditorStyles.boldLabel);

            if (GUILayout.Button("Add Spawn Points"))
            {
                AddSpawnPoints();
            }

            if (GUILayout.Button("Add MapManager"))
            {
                AddMapManager();
            }
        }

        private void AddGameBootstrap()
        {
            if (FindObjectOfType<Core.GameBootstrap>() == null)
            {
                GameObject obj = new GameObject("GameBootstrap");
                obj.AddComponent<Core.GameBootstrap>();
                Debug.Log("[Setup] Added GameBootstrap");
            }
        }

        private void AddCameraFollow()
        {
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<Utils.CameraFollow>() == null)
            {
                mainCam.gameObject.AddComponent<Utils.CameraFollow>();
                Debug.Log("[Setup] Added CameraFollow to Main Camera");
            }
        }

        private void AddEventSystem()
        {
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject obj = new GameObject("EventSystem");
                obj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                obj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                Debug.Log("[Setup] Added EventSystem");
            }
        }

        private void AddCanvas()
        {
            if (FindObjectOfType<UnityEngine.Canvas>() == null)
            {
                GameObject obj = new GameObject("Canvas");
                var canvas = obj.AddComponent<UnityEngine.Canvas>();
                canvas.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay;
                obj.AddComponent<UnityEngine.CanvasScaler>();
                obj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                Debug.Log("[Setup] Added Canvas");
            }
        }

        private void AddSpawnPoints()
        {
            GameObject parent = new GameObject("SpawnPoints");
            Vector3[] positions = new Vector3[]
            {
                new Vector3(-10, 0, 0),
                new Vector3(-5, 0, 0),
                new Vector3(0, 0, 0),
                new Vector3(5, 0, 0),
                new Vector3(10, 0, 0)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject sp = new GameObject($"SpawnPoint_{i}");
                sp.transform.position = positions[i];
                sp.transform.SetParent(parent.transform);
            }

            Debug.Log("[Setup] Added 5 spawn points");
        }

        private void AddMapManager()
        {
            if (FindObjectOfType<Maps.MapManager>() == null)
            {
                GameObject obj = new GameObject("MapManager");
                obj.AddComponent<Maps.MapManager>();
                Debug.Log("[Setup] Added MapManager");
            }
        }
    }

    public class PrefabHelper : EditorWindow
    {
        [MenuItem("ChaosRun/Prefab Helper")]
        public static void ShowWindow()
        {
            GetWindow<PrefabHelper>("Prefab Helper");
        }

        private GameObject playerPrefabSource;
        private string prefabPath = "Assets/Prefabs/Player/PlayerPrefab.prefab";

        private void OnGUI()
        {
            GUILayout.Label("Player Prefab Setup", EditorStyles.boldLabel);

            playerPrefabSource = (GameObject)EditorGUILayout.ObjectField(
                "Source GameObject",
                playerPrefabSource,
                typeof(GameObject),
                true
            );

            prefabPath = EditorGUILayout.TextField("Prefab Path", prefabPath);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Player Prefab"))
            {
                CreatePlayerPrefab();
            }

            if (GUILayout.Button("Create Bot Prefab"))
            {
                CreateBotPrefab();
            }

            EditorGUILayout.Space();
            GUILayout.Label("Prefab Validation", EditorStyles.boldLabel);

            if (GUILayout.Button("Validate Player Prefab"))
            {
                ValidatePlayerPrefab();
            }
        }

        private void CreatePlayerPrefab()
        {
            if (playerPrefabSource == null)
            {
                Debug.LogError("[Prefab] No source GameObject selected");
                return;
            }

            string directory = System.IO.Path.GetDirectoryName(prefabPath);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(playerPrefabSource, prefabPath);
            Debug.Log($"[Prefab] Created player prefab at {prefabPath}");
        }

        private void CreateBotPrefab()
        {
            if (playerPrefabSource == null)
            {
                Debug.LogError("[Prefab] No source GameObject selected");
                return;
            }

            GameObject botPrefab = Instantiate(playerPrefabSource);
            botPrefab.name = "BotPrefab";

            var ai = botPrefab.AddComponent<AI.AIBotController>();
            ai.BotId = 99;
            ai.BotName = "Bot";

            string botPath = "Assets/Prefabs/Player/BotPrefab.prefab";
            string directory = System.IO.Path.GetDirectoryName(botPath);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            PrefabUtility.SaveAsPrefabAsset(botPrefab, botPath);
            DestroyImmediate(botPrefab);

            Debug.Log($"[Prefab] Created bot prefab at {botPath}");
        }

        private void ValidatePlayerPrefab()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("[Prefab] Prefab not found");
                return;
            }

            bool valid = true;

            if (prefab.GetComponent<Player.PlayerController>() == null)
            {
                Debug.LogWarning("[Prefab] Missing PlayerController");
                valid = false;
            }

            if (prefab.GetComponent<Core.PlayerStats>() == null)
            {
                Debug.LogWarning("[Prefab] Missing PlayerStats");
                valid = false;
            }

            if (prefab.GetComponent<Rigidbody2D>() == null)
            {
                Debug.LogWarning("[Prefab] Missing Rigidbody2D");
                valid = false;
            }

            if (prefab.GetComponent<Collider2D>() == null)
            {
                Debug.LogWarning("[Prefab] Missing Collider2D");
                valid = false;
            }

            if (valid)
            {
                Debug.Log("[Prefab] Player prefab is valid");
            }
            else
            {
                Debug.LogWarning("[Prefab] Player prefab has missing components");
            }
        }
    }
}
#endif
