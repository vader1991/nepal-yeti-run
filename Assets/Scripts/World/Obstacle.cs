using UnityEngine;

namespace NepalYetiRun.World
{
    public enum ObstacleKind
    {
        JumpOver,
        SlideUnder,
        LaneBlocker,
        RiverRock,
        AvalancheDebris
    }

    public class Obstacle : MonoBehaviour
    {
        [SerializeField] private ObstacleKind kind = ObstacleKind.LaneBlocker;
        [SerializeField] private GameObject breakEffect;
        public ObstacleKind Kind => kind;
        public bool Consumed { get; private set; }

        public void Consume()
        {
            if (Consumed) return;
            Consumed = true;
            if (breakEffect != null)
            {
                Instantiate(breakEffect, transform.position, Quaternion.identity);
            }
            gameObject.SetActive(false);
        }

        public void ResetObstacle()
        {
            Consumed = false;
            gameObject.SetActive(true);
        }
    }
}
