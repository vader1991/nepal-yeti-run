#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using NepalYetiRun.Player;
using NepalYetiRun.World;
using NepalYetiRun.Input;

namespace NepalYetiRun.Editor
{
    public static class PrefabSetupUtility
    {
        [MenuItem("NepalYetiRun/Setup/Create Placeholder Prefabs")]
        public static void CreatePlaceholders()
        {
            EnsureFolder("Assets/Prefabs");
            EnsureFolder("Assets/Prefabs/Players");
            EnsureFolder("Assets/Prefabs/Chunks");

            CreatePlayerPrefab("Player_Boy", new Color(0.2f, 0.5f, 1f));
            CreatePlayerPrefab("Player_Girl", new Color(1f, 0.4f, 0.6f));
            CreatePlayerPrefab("Player_Lakhe", new Color(0.8f, 0.1f, 0.1f));

            CreateObstaclePrefab("Obstacle_JumpOver", ObstacleKind.JumpOver, new Vector3(2f, 0.5f, 0.6f), new Vector3(0f, 0.25f, 0f));
            CreateObstaclePrefab("Obstacle_SlideUnder", ObstacleKind.SlideUnder, new Vector3(2f, 0.6f, 0.6f), new Vector3(0f, 1.4f, 0f));
            CreateObstaclePrefab("Obstacle_LaneBlocker", ObstacleKind.LaneBlocker, new Vector3(1.8f, 1.8f, 0.8f), new Vector3(0f, 0.9f, 0f));
            CreateObstaclePrefab("Obstacle_RiverRock", ObstacleKind.RiverRock, new Vector3(1.4f, 0.8f, 1.4f), new Vector3(0f, 0.4f, 0f));
            CreateObstaclePrefab("Obstacle_AvalancheDebris", ObstacleKind.AvalancheDebris, new Vector3(1.6f, 1.2f, 1.6f), new Vector3(0f, 0.6f, 0f));

            CreateChunkPrefabs();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Nepal Yeti Run", "Placeholder player/obstacle/chunk prefabs created under Assets/Prefabs.", "OK");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string name = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void CreatePlayerPrefab(string name, Color color)
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = name;
            root.tag = "Player";
            root.transform.position = Vector3.zero;
            var r = root.GetComponent<Renderer>();
            if (r != null)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                EnsureFolder("Assets/Art");
                string matPath = "Assets/Art/" + name + "_Mat.mat";
                AssetDatabase.CreateAsset(mat, matPath);
                r.sharedMaterial = mat;
            }
            var cc = root.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.center = new Vector3(0, 1f, 0);
            cc.radius = 0.4f;
            // Replace default capsule collider conflict? CharacterController acts as collider.
            var col = root.GetComponent<CapsuleCollider>();
            if (col != null) Object.DestroyImmediate(col);

            root.AddComponent<SwipeInput>();
            root.AddComponent<PlayerController>();
            root.AddComponent<PlayerCollision>();

            // simple face marker
            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "Mask";
            head.transform.SetParent(root.transform, false);
            head.transform.localScale = new Vector3(0.5f, 0.2f, 0.2f);
            head.transform.localPosition = new Vector3(0, 1.5f, 0.4f);
            var hc = head.GetComponent<Collider>(); if (hc != null) Object.DestroyImmediate(hc);

            string path = "Assets/Prefabs/Players/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static void CreateObstaclePrefab(string name, ObstacleKind kind, Vector3 scale, Vector3 localPos)
        {
            var root = new GameObject(name);
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.SetParent(root.transform, false);
            box.transform.localScale = scale;
            box.transform.localPosition = localPos;
            box.tag = "Obstacle";
            var obs = root.AddComponent<Obstacle>();
            var so = new SerializedObject(obs);
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.ApplyModifiedPropertiesWithoutUndo();
            string path = "Assets/Prefabs/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static void CreateChunkPrefabs()
        {
            CreateGroundChunk("Chunk_Kathmandu", new Color(0.55f, 0.35f, 0.25f), "Kathmandu");
            CreateGroundChunk("Chunk_Bhaktapur", new Color(0.6f, 0.3f, 0.2f), "Bhaktapur");
            CreateGroundChunk("Chunk_Hills", new Color(0.25f, 0.5f, 0.25f), "Hills");
            CreateGroundChunk("Chunk_ABC", new Color(0.6f, 0.65f, 0.7f), "ABC");
            CreateGroundChunk("Chunk_Everest", new Color(0.85f, 0.9f, 0.95f), "Everest");
            CreateRiverChunk();
            CreateAvalancheChunk();
        }

        private static void CreateGroundChunk(string name, Color groundColor, string label)
        {
            var root = new GameObject(name);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(root.transform, false);
            ground.transform.localScale = new Vector3(8f, 0.5f, 24f);
            ground.transform.localPosition = new Vector3(0f, -0.25f, 12f);
            var r = ground.GetComponent<Renderer>();
            if (r != null) { var m = new Material(Shader.Find("Standard")); m.color = groundColor; r.sharedMaterial = m; }

            // lane markers
            for (int lane = -1; lane <= 1; lane++)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = "LaneMarker_" + lane;
                marker.transform.SetParent(root.transform, false);
                marker.transform.localScale = new Vector3(0.1f, 0.05f, 24f);
                marker.transform.localPosition = new Vector3(lane * 2.2f, 0.01f, 12f);
                var mc = marker.GetComponent<Collider>(); if (mc != null) Object.DestroyImmediate(mc);
            }

            // simple landmark prop
            var prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prop.name = "Landmark_" + label;
            prop.transform.SetParent(root.transform, false);
            prop.transform.localScale = new Vector3(1.5f, 3f, 1.5f);
            prop.transform.localPosition = new Vector3(4.5f, 1.5f, 12f);
            var pc = prop.GetComponent<Collider>(); if (pc != null) Object.DestroyImmediate(pc);

            AddObstacleToChunk(root, "Obstacle_LaneBlocker", new Vector3(0f, 0f, 14f));
            AddObstacleToChunk(root, "Obstacle_JumpOver", new Vector3(-2.2f, 0f, 8f));
            AddObstacleToChunk(root, "Obstacle_SlideUnder", new Vector3(2.2f, 0f, 18f));

            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Chunks/" + name + ".prefab");
            Object.DestroyImmediate(root);
        }

        private static void CreateRiverChunk()
        {
            var root = new GameObject("Chunk_River");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "RiverBed";
            ground.transform.SetParent(root.transform, false);
            ground.transform.localScale = new Vector3(8f, 0.5f, 24f);
            ground.transform.localPosition = new Vector3(0f, -0.5f, 12f);
            var r = ground.GetComponent<Renderer>();
            if (r != null) { var m = new Material(Shader.Find("Standard")); m.color = new Color(0.2f, 0.45f, 0.8f); r.sharedMaterial = m; }

            var trigger = new GameObject("RiverTrigger");
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.localPosition = new Vector3(0, 1f, 12f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(7f, 3f, 24f);
            trigger.AddComponent<RiverSlideSection>();

            AddObstacleToChunk(root, "Obstacle_RiverRock", new Vector3(0f, 0f, 10f));
            AddObstacleToChunk(root, "Obstacle_RiverRock", new Vector3(-2.2f, 0f, 18f));

            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Chunks/Chunk_River.prefab");
            Object.DestroyImmediate(root);
        }

        private static void CreateAvalancheChunk()
        {
            var root = new GameObject("Chunk_Avalanche");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "SnowGround";
            ground.transform.SetParent(root.transform, false);
            ground.transform.localScale = new Vector3(8f, 0.5f, 24f);
            ground.transform.localPosition = new Vector3(0f, -0.25f, 12f);
            var r = ground.GetComponent<Renderer>();
            if (r != null) { var m = new Material(Shader.Find("Standard")); m.color = new Color(0.9f, 0.95f, 1f); r.sharedMaterial = m; }

            var trigger = new GameObject("AvalancheTrigger");
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.localPosition = new Vector3(0, 1f, 2f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(7f, 3f, 2f);
            var avalanche = trigger.AddComponent<AvalancheSection>();
            var so = new SerializedObject(avalanche);
            so.FindProperty("speedBoost").floatValue = 4f;
            so.ApplyModifiedPropertiesWithoutUndo();

            AddObstacleToChunk(root, "Obstacle_AvalancheDebris", new Vector3(2.2f, 0f, 10f));
            AddObstacleToChunk(root, "Obstacle_AvalancheDebris", new Vector3(-2.2f, 0f, 16f));

            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Chunks/Chunk_Avalanche.prefab");
            Object.DestroyImmediate(root);
        }

        private static void AddObstacleToChunk(GameObject root, string prefabName, Vector3 localPos)
        {
            string path = "Assets/Prefabs/" + prefabName + ".prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
            inst.transform.localPosition = localPos;
        }
    }
}
#endif
