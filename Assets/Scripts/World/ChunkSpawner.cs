using System.Collections.Generic;
using UnityEngine;
using NepalYetiRun.Core;

namespace NepalYetiRun.World
{
    [System.Serializable]
    public class BiomeChunkSet
    {
        public string name;
        public float minDistance;
        public float maxDistance;
        public GameObject[] chunks;
    }

    public class ChunkSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float chunkLength = 24f;
        [SerializeField] private int visibleChunks = 7;
        [SerializeField] private List<BiomeChunkSet> biomes = new List<BiomeChunkSet>();
        [SerializeField] private GameObject fallbackChunk;
        [SerializeField] private float laneOffset = 2.2f;

        public void SetPlayer(Transform t) { player = t; }

        private readonly Queue<GameObject> active = new Queue<GameObject>();
        private float nextSpawnZ;
        private int spawnedCount;

        private void Start()
        {
            nextSpawnZ = 0f;
            for (int i = 0; i < visibleChunks; i++)
            {
                SpawnNext(i < 2);
            }
        }

        private void Update()
        {
            if (player == null || GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Running) return;

            while (active.Count > 0)
            {
                GameObject oldest = active.Peek();
                if (oldest == null) { active.Dequeue(); continue; }
                if (player.position.z - oldest.transform.position.z > chunkLength * 2f)
                {
                    active.Dequeue();
                    Destroy(oldest);
                    SpawnNext(false);
                }
                else
                {
                    break;
                }
            }
        }

        private void SpawnNext(bool safe)
        {
            GameObject prefab = safe ? fallbackChunk : PickChunk();
            if (prefab == null) prefab = fallbackChunk;

            Vector3 pos = new Vector3(0f, 0f, nextSpawnZ);
            GameObject chunk = prefab != null ? Instantiate(prefab, pos, Quaternion.identity, transform) : CreateRuntimeChunk(pos, safe);
            PrepareChunk(chunk);
            active.Enqueue(chunk);
            nextSpawnZ += chunkLength;
            spawnedCount++;
        }

        private GameObject CreateRuntimeChunk(Vector3 pos, bool safe)
        {
            var root = new GameObject("RuntimeChunk_" + spawnedCount);
            root.transform.SetPositionAndRotation(pos, Quaternion.identity);
            root.transform.SetParent(transform, false);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(root.transform, false);
            ground.transform.localScale = new Vector3(8f, 0.5f, chunkLength);
            ground.transform.localPosition = new Vector3(0f, -0.25f, chunkLength / 2f);

            Color groundColor = ColorForDistance();
            var r = ground.GetComponent<Renderer>();
            if (r != null) r.material.color = groundColor;

            for (int lane = -1; lane <= 1; lane++)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = "Lane_" + lane;
                marker.transform.SetParent(root.transform, false);
                marker.transform.localScale = new Vector3(0.1f, 0.06f, chunkLength);
                marker.transform.localPosition = new Vector3(lane * 2.2f, 0.01f, chunkLength / 2f);
                var mc = marker.GetComponent<Collider>();
                if (mc != null) Destroy(mc);
            }

            if (!safe)
            {
                int pattern = Random.Range(0, 6);
                float z = chunkLength * 0.5f;
                if (pattern == 0) SpawnObstacle(root, ObstacleKind.LaneBlocker, 0, z);
                else if (pattern == 1) { SpawnObstacle(root, ObstacleKind.JumpOver, -1, z); SpawnObstacle(root, ObstacleKind.JumpOver, 1, z + 3f); }
                else if (pattern == 2) SpawnObstacle(root, ObstacleKind.SlideUnder, 0, z);
                else if (pattern == 3) { SpawnObstacle(root, ObstacleKind.LaneBlocker, -1, z); SpawnObstacle(root, ObstacleKind.LaneBlocker, 1, z); }
                else if (pattern == 4) CreateRiverSection(root);
                else CreateAvalancheSection(root);

                SpawnCoin(root, Random.Range(-1, 2), z - 3f);
                SpawnCoin(root, Random.Range(-1, 2), z - 1.5f);
            }

            return root;
        }

        private Color ColorForDistance()
        {
            float d = GameManager.Instance != null ? GameManager.Instance.CurrentRun.distanceMeters : 0f;
            if (d < 300f) return new Color(0.55f, 0.35f, 0.25f); // Kathmandu
            if (d < 700f) return new Color(0.6f, 0.3f, 0.2f);    // Bhaktapur
            if (d < 1200f) return new Color(0.25f, 0.5f, 0.25f);  // Hills
            if (d < 1800f) return new Color(0.6f, 0.65f, 0.7f);   // ABC
            return new Color(0.85f, 0.9f, 0.95f);                  // Everest
        }

        private void SpawnObstacle(GameObject root, ObstacleKind kind, int lane, float z)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = kind.ToString();
            go.transform.SetParent(root.transform, false);
            float x = (lane - 1) * laneOffset;
            Vector3 scale;
            Vector3 localPos;
            switch (kind)
            {
                case ObstacleKind.JumpOver:
                    scale = new Vector3(1.8f, 0.6f, 0.6f); localPos = new Vector3(x, 0.3f, z); break;
                case ObstacleKind.SlideUnder:
                    scale = new Vector3(1.8f, 0.8f, 0.8f); localPos = new Vector3(x, 1.5f, z); break;
                case ObstacleKind.RiverRock:
                    scale = new Vector3(1.4f, 0.8f, 1.4f); localPos = new Vector3(x, 0.4f, z); break;
                case ObstacleKind.AvalancheDebris:
                    scale = new Vector3(1.6f, 1.2f, 1.6f); localPos = new Vector3(x, 0.6f, z); break;
                default:
                    scale = new Vector3(1.8f, 1.8f, 0.8f); localPos = new Vector3(x, 0.9f, z); break;
            }
            go.transform.localScale = scale;
            go.transform.localPosition = localPos;
            var obs = go.AddComponent<Obstacle>();
            var field = typeof(Obstacle).GetField("kind", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(obs, kind);
            var rend = go.GetComponent<Renderer>();
            if (rend != null) rend.material.color = new Color(0.5f, 0.2f, 0.2f);
        }

        private void SpawnCoin(GameObject root, int lane, float z)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Coin";
            go.transform.SetParent(root.transform, false);
            go.transform.localScale = Vector3.one * 0.6f;
            go.transform.localPosition = new Vector3((lane - 1) * laneOffset, 1f, z);
            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
            go.AddComponent<CoinPickup>();
            var rend = go.GetComponent<Renderer>();
            if (rend != null) rend.material.color = new Color(1f, 0.85f, 0.1f);
        }

        private void CreateRiverSection(GameObject root)
        {
            var trigger = new GameObject("RiverTrigger");
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.localPosition = new Vector3(0f, 1f, chunkLength / 2f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(7f, 3f, chunkLength);
            trigger.AddComponent<RiverSlideSection>();

            var water = GameObject.CreatePrimitive(PrimitiveType.Cube);
            water.name = "Water";
            water.transform.SetParent(root.transform, false);
            water.transform.localScale = new Vector3(7.5f, 0.1f, chunkLength);
            water.transform.localPosition = new Vector3(0f, 0.02f, chunkLength / 2f);
            var wc = water.GetComponent<Collider>(); if (wc != null) Destroy(wc);
            var wr = water.GetComponent<Renderer>(); if (wr != null) wr.material.color = new Color(0.2f, 0.5f, 0.9f, 0.8f);

            SpawnObstacle(root, ObstacleKind.RiverRock, -1, 8f);
            SpawnObstacle(root, ObstacleKind.RiverRock, 1, 16f);
        }

        private void CreateAvalancheSection(GameObject root)
        {
            var trigger = new GameObject("AvalancheTrigger");
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.localPosition = new Vector3(0f, 1f, 2f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(7f, 3f, 2f);
            trigger.AddComponent<AvalancheSection>();
            SpawnObstacle(root, ObstacleKind.AvalancheDebris, 0, 10f);
            SpawnObstacle(root, ObstacleKind.AvalancheDebris, -1, 18f);
        }

        private GameObject PickChunk()
        {
            float dist = GameManager.Instance != null ? GameManager.Instance.CurrentRun.distanceMeters : 0f;
            List<GameObject> pool = new List<GameObject>();

            foreach (var biome in biomes)
            {
                if (dist >= biome.minDistance && dist <= biome.maxDistance && biome.chunks != null)
                {
                    foreach (var c in biome.chunks) if (c != null) pool.Add(c);
                }
            }

            if (pool.Count == 0)
            {
                // loop last biome
                for (int i = biomes.Count - 1; i >= 0; i--)
                {
                    if (biomes[i].chunks != null && biomes[i].chunks.Length > 0)
                    {
                        pool.AddRange(biomes[i].chunks);
                        break;
                    }
                }
            }

            if (pool.Count == 0) return fallbackChunk;
            return pool[Random.Range(0, pool.Count)];
        }

        private void PrepareChunk(GameObject chunk)
        {
            foreach (var o in chunk.GetComponentsInChildren<Obstacle>(true))
            {
                o.ResetObstacle();
            }
            foreach (var c in chunk.GetComponentsInChildren<CoinPickup>(true))
            {
                c.gameObject.SetActive(true);
            }
        }
    }
}
