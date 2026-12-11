using System;

namespace NepalYetiRun.Core
{
    [Serializable]
    public class RunStats
    {
        public float distanceMeters;
        public int coins;
        public int obstaclesDodged;
        public int hitCount;
        public bool yetiChasing;
        public float runTimeSeconds;
    }
}
