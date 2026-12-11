using UnityEngine;
using NepalYetiRun.Enemies;
using NepalYetiRun.Player;
using NepalYetiRun.UI;

namespace NepalYetiRun.Core
{
    public class RunController : MonoBehaviour
    {
        [SerializeField] private CharacterSelector characterSelector;
        [SerializeField] private YetiController yeti;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private HUDController hud;
        [SerializeField] private GameOverUI gameOverUI;

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                var go = new GameObject("GameManager");
                go.AddComponent<GameManager>();
            }
            GameManager.Instance.SetState(GameState.Running);
            if (yeti != null) yeti.ResetYeti();

            GameObject player = null;
            if (characterSelector != null)
            {
                player = characterSelector.SpawnSelected();
            }

            if (player != null)
            {
                var collision = player.GetComponent<PlayerCollision>();
                if (collision != null) collision.Configure(yeti);
                if (followCamera != null) followCamera.SetTarget(player.transform);
                var spawner = FindObjectOfType<NepalYetiRun.World.ChunkSpawner>();
                if (spawner != null)
                {
                    spawner.SetPlayer(player.transform);
                }
            }
        }
    }
}
