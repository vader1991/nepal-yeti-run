using UnityEngine;
using NepalYetiRun.Services;
using NepalYetiRun.Input;

namespace NepalYetiRun.Player
{
    public enum CharacterType
    {
        Boy = 0,
        Girl = 1,
        Lakhe = 2
    }

    public class CharacterSelector : MonoBehaviour
    {
        [SerializeField] private GameObject boyPrefab;
        [SerializeField] private GameObject girlPrefab;
        [SerializeField] private GameObject lakhePrefab;
        [SerializeField] private Transform spawnPoint;

        public GameObject ActiveCharacter { get; private set; }
        public CharacterType ActiveType { get; private set; }

        public GameObject SpawnSelected()
        {
            var save = SaveService.Load();
            return Spawn((CharacterType)save.selectedCharacter);
        }

        public GameObject Spawn(CharacterType type)
        {
            if (ActiveCharacter != null) Destroy(ActiveCharacter);
            ActiveType = type;
            GameObject prefab = type switch
            {
                CharacterType.Girl => girlPrefab,
                CharacterType.Lakhe => lakhePrefab,
                _ => boyPrefab
            };

            Vector3 pos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, 1f, 0f);
            Quaternion rot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            if (prefab != null)
            {
                ActiveCharacter = Instantiate(prefab, pos, rot);
            }
            else
            {
                ActiveCharacter = CreateFallback(type, pos, rot);
            }
            return ActiveCharacter;
        }

        private GameObject CreateFallback(CharacterType type, Vector3 pos, Quaternion rot)
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = "Player_" + type;
            root.tag = "Player";
            root.transform.SetPositionAndRotation(pos, rot);
            var col = root.GetComponent<CapsuleCollider>();
            if (col != null) Destroy(col);

            var cc = root.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.center = new Vector3(0f, 1f, 0f);
            cc.radius = 0.4f;
            root.AddComponent<SwipeInput>();
            root.AddComponent<PlayerController>();
            root.AddComponent<PlayerCollision>();

            var r = root.GetComponent<Renderer>();
            if (r != null)
            {
                Color c = type switch
                {
                    CharacterType.Girl => new Color(1f, 0.4f, 0.6f),
                    CharacterType.Lakhe => new Color(0.8f, 0.1f, 0.1f),
                    _ => new Color(0.2f, 0.5f, 1f)
                };
                r.material.color = c;
            }

            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "Head";
            head.transform.SetParent(root.transform, false);
            head.transform.localScale = new Vector3(0.5f, 0.2f, 0.2f);
            head.transform.localPosition = new Vector3(0f, 1.5f, 0.4f);
            var hc = head.GetComponent<Collider>();
            if (hc != null) Destroy(hc);
            return root;
        }

        public static void SaveSelection(CharacterType type)
        {
            var data = SaveService.Load();
            data.selectedCharacter = (int)type;
            SaveService.Save(data);
        }
    }
}
