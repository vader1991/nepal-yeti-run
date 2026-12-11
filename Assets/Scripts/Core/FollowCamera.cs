using UnityEngine;

namespace NepalYetiRun.Core
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5.5f, -7.5f);
        [SerializeField] private float smooth = 6f;
        [SerializeField] private float lookAhead = 6f;

        public void SetTarget(Transform t)
        {
            target = t;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = new Vector3(target.position.x * 0.35f, target.position.y + offset.y, target.position.z + offset.z);
            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
            Vector3 lookPoint = target.position + Vector3.forward * lookAhead + Vector3.up * 1.2f;
            transform.LookAt(lookPoint);
        }
    }
}
