using UnityEngine;
using NepalYetiRun.Core;

namespace NepalYetiRun.Enemies
{
    public class YetiController : MonoBehaviour
    {
        [SerializeField] private float chaseOffset = 6.5f;
        [SerializeField] private float catchDistance = 1.2f;
        [SerializeField] private float smooth = 6f;
        [SerializeField] private Animator animator;
        [SerializeField] private AudioSource growlSource;

        private Transform target;
        private bool chasing;
        private bool catching;
        private Vector3 velocity;

        public bool IsChasing => chasing;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        public void BeginChase(Transform player)
        {
            if (chasing) return;
            target = player;
            chasing = true;
            catching = false;
            gameObject.SetActive(true);
            Vector3 pos = player.position;
            pos.z -= chaseOffset;
            pos.y = player.position.y;
            transform.position = pos;
            if (animator != null) animator.SetBool("Chasing", true);
            if (growlSource != null && !growlSource.isPlaying) growlSource.Play();
            if (GameManager.Instance != null) GameManager.Instance.SetYetiChasing(true);
        }

        public void CatchPlayer(Transform player)
        {
            if (catching) return;
            catching = true;
            chasing = false;
            target = player;
            if (animator != null) animator.SetTrigger("Catch");
            if (growlSource != null) growlSource.Stop();
            transform.position = new Vector3(player.position.x, player.position.y, player.position.z - 0.5f);
            if (GameManager.Instance != null) GameManager.Instance.FinalizeGameOver();
        }

        public void ResetYeti()
        {
            chasing = false;
            catching = false;
            target = null;
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!chasing || target == null) return;
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Running) return;

            Vector3 desired = new Vector3(target.position.x, target.position.y, target.position.z - chaseOffset);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, 1f / Mathf.Max(0.01f, smooth));

            Vector3 look = target.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 8f);
            }

            float dz = target.position.z - transform.position.z;
            if (dz < catchDistance)
            {
                // Failsafe: if somehow overlapping, treat as catch (second-hit path already handled in collision).
                transform.position = new Vector3(target.position.x, target.position.y, target.position.z - catchDistance);
            }
        }
    }
}
