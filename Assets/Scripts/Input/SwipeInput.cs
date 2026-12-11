using UnityEngine;

namespace NepalYetiRun.Input
{
    public struct SwipeAction
    {
        public bool Jump;
        public bool Slide;
        public bool Left;
        public bool Right;
        public bool Any => Jump || Slide || Left || Right;
    }

    public class SwipeInput : MonoBehaviour
    {
        [SerializeField] private float minSwipeDistance = 70f;
        [SerializeField] private float maxSwipeTime = 0.75f;
        [SerializeField] private float directionBias = 1.2f;

        private Vector2 startPos;
        private float startTime;
        private bool tracking;
        private int activeFingerId = -1;
        private SwipeAction queued;

        public SwipeAction Consume()
        {
            var a = queued;
            queued = default;
            return a;
        }

        private void Update()
        {
            ReadTouch();
            ReadMouse();
        }

        private void ReadTouch()
        {
            if (UnityEngine.Input.touchCount == 0) return;
            for (int i = 0; i < UnityEngine.Input.touchCount; i++)
            {
                Touch t = UnityEngine.Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && !tracking)
                {
                    tracking = true;
                    activeFingerId = t.fingerId;
                    startPos = t.position;
                    startTime = Time.unscaledTime;
                }
                else if (activeFingerId == t.fingerId && (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled))
                {
                    tracking = false;
                    activeFingerId = -1;
                    Resolve(t.position);
                }
            }
        }

        private void ReadMouse()
        {
            if (UnityEngine.Input.touchSupported && UnityEngine.Input.touchCount > 0) return;
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                tracking = true;
                startPos = UnityEngine.Input.mousePosition;
                startTime = Time.unscaledTime;
            }
            else if (UnityEngine.Input.GetMouseButtonUp(0) && tracking)
            {
                tracking = false;
                Resolve(UnityEngine.Input.mousePosition);
            }
        }

        private void Resolve(Vector2 endPos)
        {
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed > maxSwipeTime) return;
            Vector2 delta = endPos - startPos;
            if (delta.magnitude < minSwipeDistance) return;

            float ax = Mathf.Abs(delta.x);
            float ay = Mathf.Abs(delta.y);
            if (ay > ax * directionBias)
            {
                if (delta.y > 0) queued.Jump = true;
                else queued.Slide = true;
            }
            else if (ax > ay * directionBias)
            {
                if (delta.x > 0) queued.Right = true;
                else queued.Left = true;
            }
            else
            {
                if (Mathf.Abs(delta.y) >= Mathf.Abs(delta.x))
                {
                    if (delta.y > 0) queued.Jump = true; else queued.Slide = true;
                }
                else
                {
                    if (delta.x > 0) queued.Right = true; else queued.Left = true;
                }
            }
        }
    }
}
