#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using NepalYetiRun.Core;
using NepalYetiRun.Input;
using NepalYetiRun.Player;
using NepalYetiRun.World;
using NepalYetiRun.Enemies;
using NepalYetiRun.UI;
using NepalYetiRun.Services;

namespace NepalYetiRun.Editor
{
    public static class SceneSetupUtility
    {
        [MenuItem("NepalYetiRun/Setup/Build Scenes")]
        public static void BuildScenes()
        {
            BuildScenesInternal(true);
        }

        public static void BuildScenesInternal(bool showDialog)
        {
            EnsureFolders();
            CreateBootScene();
            CreateMenuScene();
            CreateRunScene();
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (showDialog)
            {
                EditorUtility.DisplayDialog("Nepal Yeti Run", "Scenes created. Open Boot scene and press Play. Wire prefabs/chunks as noted in README.", "OK");
            }
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        private static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var boot = new GameObject("Boot");
            boot.AddComponent<SceneBootstrap>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Boot.unity");
        }

        private static void CreateMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera");
            var camera = cam.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.16f, 0.22f, 1f);
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0, 1, -10);

            var canvasGo = CreateCanvas();
            var menu = canvasGo.AddComponent<MenuUI>();
            CreateText(canvasGo.transform, "Title", "Nepal Yeti Run", 56, new Vector2(0, 320), new Vector2(900, 120));
            CreateText(canvasGo.transform, "Subtitle", "Kathmandu  Bhaktapur  Hills  ABC  Everest", 22, new Vector2(0, 240), new Vector2(1000, 50));
            var best = CreateText(canvasGo.transform, "Best", "Best: 0 m", 26, new Vector2(0, 160), new Vector2(500, 50));
            var coins = CreateText(canvasGo.transform, "Coins", "Coins: 0", 26, new Vector2(0, 115), new Vector2(500, 50));
            var selected = CreateText(canvasGo.transform, "Selected", "Selected: Boy", 24, new Vector2(0, 70), new Vector2(500, 50));

            var play = CreateButton(canvasGo.transform, "Play", new Vector2(0, -20), new Vector2(320, 90));
            var boy = CreateButton(canvasGo.transform, "Boy", new Vector2(-240, -140), new Vector2(200, 80));
            var girl = CreateButton(canvasGo.transform, "Girl", new Vector2(0, -140), new Vector2(200, 80));
            var lakhe = CreateButton(canvasGo.transform, "Lakhe", new Vector2(240, -140), new Vector2(200, 80));
            UnityEventTools.AddPersistentListener(play.onClick, menu.Play);
            UnityEventTools.AddPersistentListener(boy.onClick, menu.SelectBoy);
            UnityEventTools.AddPersistentListener(girl.onClick, menu.SelectGirl);
            UnityEventTools.AddPersistentListener(lakhe.onClick, menu.SelectLakhe);

            SerializedObject so = new SerializedObject(menu);
            so.FindProperty("bestText").objectReferenceValue = best;
            so.FindProperty("coinsText").objectReferenceValue = coins;
            so.FindProperty("selectedText").objectReferenceValue = selected;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        }

        private static void CreateRunScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var game = new GameObject("GameManager");
            game.AddComponent<GameManager>();
            game.AddComponent<AudioManager>();

            var input = new GameObject("SwipeInput").AddComponent<SwipeInput>();

            var spawn = new GameObject("PlayerSpawn");
            spawn.transform.position = new Vector3(0, 1, 0);

            var selectorGo = new GameObject("CharacterSelector");
            var selector = selectorGo.AddComponent<CharacterSelector>();
            // Prefabs are assigned in Editor after creation.

            var yetiGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            yetiGo.name = "Yeti";
            yetiGo.transform.position = new Vector3(0, 1, -8);
            yetiGo.transform.localScale = new Vector3(1.2f, 1.4f, 1.2f);
            var yeti = yetiGo.AddComponent<YetiController>();
            yetiGo.SetActive(false);

            var camera = Camera.main;
            FollowCamera follow = null;
            if (camera != null)
            {
                follow = camera.gameObject.AddComponent<FollowCamera>();
                camera.transform.position = new Vector3(0, 5.5f, -7.5f);
            }

            var spawnerGo = new GameObject("ChunkSpawner");
            var spawner = spawnerGo.AddComponent<ChunkSpawner>();

            var run = new GameObject("RunController").AddComponent<RunController>();

            // UI
            var canvasGo = CreateCanvas();
            var hud = canvasGo.AddComponent<HUDController>();
            var dist = CreateText(canvasGo.transform, "Distance", "0 m", 28, new Vector2(-280, 260), new Vector2(300, 50));
            dist.alignment = TextAnchor.MiddleLeft;
            var coin = CreateText(canvasGo.transform, "Coins", "0", 28, new Vector2(280, 260), new Vector2(200, 50));
            coin.alignment = TextAnchor.MiddleRight;
            var chase = CreateText(canvasGo.transform, "Chase", "", 26, new Vector2(0, 210), new Vector2(500, 50));
            chase.color = Color.red;
            var chaseWarning = chase.gameObject;
            var hudSo = new SerializedObject(hud);
            hudSo.FindProperty("distanceText").objectReferenceValue = dist;
            hudSo.FindProperty("coinText").objectReferenceValue = coin;
            hudSo.FindProperty("chaseWarning").objectReferenceValue = chaseWarning;
            hudSo.FindProperty("chaseText").objectReferenceValue = chase;
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            var pause = canvasGo.AddComponent<PauseUI>();
            var gameOver = canvasGo.AddComponent<GameOverUI>();
            var overPanel = CreatePanel(canvasGo.transform, "GameOverPanel");
            overPanel.SetActive(false);
            var status = CreateText(overPanel.transform, "Status", "The Yeti caught you!", 30, new Vector2(0, 120), new Vector2(700, 60));
            var d2 = CreateText(overPanel.transform, "FinalDistance", "Distance: 0 m", 24, new Vector2(0, 50), new Vector2(500, 40));
            var c2 = CreateText(overPanel.transform, "FinalCoins", "Coins: 0", 24, new Vector2(0, 10), new Vector2(500, 40));
            var b2 = CreateText(overPanel.transform, "Best", "Best: 0 m", 24, new Vector2(0, -30), new Vector2(500, 40));
            var goSo = new SerializedObject(gameOver);
            goSo.FindProperty("panel").objectReferenceValue = overPanel;
            goSo.FindProperty("distanceText").objectReferenceValue = d2;
            goSo.FindProperty("coinsText").objectReferenceValue = c2;
            goSo.FindProperty("bestText").objectReferenceValue = b2;
            goSo.FindProperty("statusText").objectReferenceValue = status;
            goSo.ApplyModifiedPropertiesWithoutUndo();

            var runSo = new SerializedObject(run);
            runSo.FindProperty("characterSelector").objectReferenceValue = selector;
            runSo.FindProperty("yeti").objectReferenceValue = yeti;
            runSo.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;
            runSo.FindProperty("followCamera").objectReferenceValue = follow;
            runSo.FindProperty("hud").objectReferenceValue = hud;
            runSo.FindProperty("gameOverUI").objectReferenceValue = gameOver;
            runSo.ApplyModifiedPropertiesWithoutUndo();

            var selectorSo = new SerializedObject(selector);
            selectorSo.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;
            selectorSo.ApplyModifiedPropertiesWithoutUndo();

            var spawnerSo = new SerializedObject(spawner);
            // player ref set at runtime by wiring manually or after spawn; keep serialized.
            spawnerSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Run.unity");
        }

        private static GameObject CreateCanvas()
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<GraphicRaycaster>();

            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            return canvasGo;
        }

        private static Text CreateText(Transform parent, string name, string value, int size, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.text = value;
            txt.fontSize = size;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            var rect = txt.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = sizeDelta;
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name + "Button");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
            var btn = go.AddComponent<Button>();
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var t = CreateText(go.transform, "Label", name, 28, Vector2.zero, size);
            t.color = Color.white;
            return btn;
        }

        private static GameObject CreatePanel(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0.75f);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(800, 500);
            return go;
        }

        private static void AddScenesToBuildSettings()
        {
            var scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Run.unity", true)
            };
            EditorBuildSettings.scenes = scenes;
        }
    }
}
#endif
