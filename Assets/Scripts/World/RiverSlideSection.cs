using UnityEngine;
using NepalYetiRun.Player;

namespace NepalYetiRun.World
{
    public class RiverSlideSection : MonoBehaviour
    {
        [SerializeField] private bool slowJump = true;
        [SerializeField] private GameObject waterFx;

        public void Enter(PlayerController player)
        {
            if (player == null) return;
            player.SetRiverMode(true);
            if (waterFx != null) waterFx.SetActive(true);
        }

        public void Exit(PlayerController player)
        {
            if (player == null) return;
            player.SetRiverMode(false);
            if (waterFx != null) waterFx.SetActive(false);
        }
    }
}
