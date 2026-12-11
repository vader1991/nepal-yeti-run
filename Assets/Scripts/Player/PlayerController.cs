using UnityEngine;
using NepalYetiRun.Core;
using NepalYetiRun.Input;

namespace NepalYetiRun.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Lanes")]
        [SerializeField] private float laneOffset = 2.2f;
        [SerializeField] private float laneChangeSpeed = 14f;

        [Header("Jump/Slide")]
        [SerializeField] private float jumpHeight = 2.2f;
        [SerializeField] private float gravity = -28f;
        [SerializeField] private float slideDuration = 0.85f;
        [SerializeField] private float slideHeightScale = 0.45f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.12f;

        [Header("Refs")]
        [SerializeField] private SwipeInput swipeInput;
        [SerializeField] private Animator animator;

        private CharacterController controller;
        private int laneIndex = 1;
        private float verticalVelocity;
        private float slideTimer;
        private float lastGroundedTime;
        private float lastJumpPressedTime = -999f;
        private float originalHeight;
        private Vector3 originalCenter;
        private bool isSliding;
        private bool riverMode;

        public bool IsSliding => isSliding;
        public bool IsGrounded => controller != null && controller.isGrounded;
        public int LaneIndex => laneIndex;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            originalHeight = controller.height;
            originalCenter = controller.center;
            if (swipeInput == null) swipeInput = FindObjectOfType<SwipeInput>();
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Running) return;

            SwipeAction action = swipeInput != null ? swipeInput.Consume() : default;
            if (action.Left) MoveLane(-1);
            if (action.Right) MoveLane(1);
            if (action.Jump) lastJumpPressedTime = Time.time;
            if (action.Slide) StartSlide();

            if (controller.isGrounded)
            {
                lastGroundedTime = Time.time;
                if (verticalVelocity < 0f) verticalVelocity = -2f;
            }

            bool canJump = (Time.time - lastGroundedTime) <= coyoteTime && !isSliding && !riverMode;
            bool wantsJump = (Time.time - lastJumpPressedTime) <= jumpBufferTime;
            if (canJump && wantsJump)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                lastJumpPressedTime = -999f;
                lastGroundedTime = -999f;
                if (animator != null) animator.SetTrigger("Jump");
            }

            verticalVelocity += gravity * Time.deltaTime;

            float targetX = (laneIndex - 1) * laneOffset;
            float dx = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime) - transform.position.x;
            float forward = GameManager.Instance.CurrentSpeed * Time.deltaTime;

            Vector3 motion = new Vector3(dx, verticalVelocity * Time.deltaTime, forward);
            controller.Move(motion);

            if (isSliding)
            {
                slideTimer -= Time.deltaTime;
                if (slideTimer <= 0f) EndSlide();
            }

            if (animator != null)
            {
                animator.SetBool("Grounded", controller.isGrounded);
                animator.SetBool("Sliding", isSliding);
                animator.SetFloat("Speed", GameManager.Instance.CurrentSpeed);
            }

            GameManager.Instance.TickRun(Time.deltaTime);
        }

        public void SetRiverMode(bool enabled)
        {
            riverMode = enabled;
            if (riverMode && isSliding) EndSlide();
        }

        private void MoveLane(int dir)
        {
            int next = Mathf.Clamp(laneIndex + dir, 0, 2);
            if (next == laneIndex) return;
            laneIndex = next;
            if (animator != null) animator.SetTrigger(dir < 0 ? "TurnLeft" : "TurnRight");
        }

        private void StartSlide()
        {
            if (isSliding || !controller.isGrounded || riverMode) return;
            isSliding = true;
            slideTimer = slideDuration;
            controller.height = originalHeight * slideHeightScale;
            float delta = originalHeight - controller.height;
            controller.center = originalCenter - new Vector3(0f, delta / 2f, 0f);
            if (animator != null) animator.SetTrigger("Slide");
        }

        private void EndSlide()
        {
            if (!isSliding) return;
            isSliding = false;
            controller.height = originalHeight;
            controller.center = originalCenter;
        }

        public void ForceLane(int index)
        {
            laneIndex = Mathf.Clamp(index, 0, 2);
        }

        public void ResetMotion()
        {
            verticalVelocity = 0f;
            EndSlide();
        }
    }
}
