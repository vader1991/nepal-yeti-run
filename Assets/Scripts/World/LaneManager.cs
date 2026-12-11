using UnityEngine;

namespace NepalYetiRun.World
{
    public class LaneManager : MonoBehaviour
    {
        [SerializeField] private float laneOffset = 2.2f;
        [SerializeField] private int laneCount = 3;

        public float LaneOffset => laneOffset;
        public int LaneCount => laneCount;

        public float XForLane(int laneIndex)
        {
            int clamped = Mathf.Clamp(laneIndex, 0, laneCount - 1);
            int center = laneCount / 2;
            return (clamped - center) * laneOffset;
        }
    }
}
