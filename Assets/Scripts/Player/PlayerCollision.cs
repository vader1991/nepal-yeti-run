using UnityEngine;
using NepalYetiRun.Core;
using NepalYetiRun.World;
using NepalYetiRun.Enemies;

namespace NepalYetiRun.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerCollision : MonoBehaviour
    {
        [SerializeField] private YetiController yeti;
        [SerializeField] private float invulnerabilitySeconds = 0.5f;
        private float invulnerableUntil;
        private PlayerController player;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        public void Configure(YetiController yetiController)
        {
            yeti = yetiController;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Running) return;
            if (Time.time < invulnerableUntil) return;

            var obstacle = hit.collider.GetComponentInParent<Obstacle>();
            if (obstacle != null)
            {
                HandleObstacleHit(obstacle);
                return;
            }

            var pickup = hit.collider.GetComponentInParent<CoinPickup>();
            if (pickup != null)
            {
                pickup.Collect();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Running) return;
            if (Time.time < invulnerableUntil) return;

            var obstacle = other.GetComponentInParent<Obstacle>();
            if (obstacle != null)
            {
                HandleObstacleHit(obstacle);
                return;
            }

            var pickup = other.GetComponentInParent<CoinPickup>();
            if (pickup != null)
            {
                pickup.Collect();
                return;
            }

            var river = other.GetComponentInParent<RiverSlideSection>();
            if (river != null)
            {
                river.Enter(player);
                return;
            }

            var avalanche = other.GetComponentInParent<AvalancheSection>();
            if (avalanche != null)
            {
                avalanche.TriggerSection();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var river = other.GetComponentInParent<RiverSlideSection>();
            if (river != null)
            {
                river.Exit(player);
            }
        }

        private void HandleObstacleHit(Obstacle obstacle)
        {
            if (obstacle == null || obstacle.Consumed) return;
            obstacle.Consume();

            if (yeti == null) yeti = FindObjectOfType<YetiController>();
            GameManager.Instance.RegisterHit();

            if (yeti != null && yeti.IsChasing)
            {
                GameManager.Instance.TriggerGameOver();
                yeti.CatchPlayer(transform);
            }
            else
            {
                if (yeti != null) yeti.BeginChase(transform);
                GameManager.Instance.SetYetiChasing(true);
                invulnerableUntil = Time.time + invulnerabilitySeconds;
            }
        }
    }
}
