using UnityEngine;
using NepalYetiRun.Core;

namespace NepalYetiRun.World
{
    public class AvalancheSection : MonoBehaviour
    {
        [SerializeField] private GameObject[] debrisSpawners;
        [SerializeField] private float speedBoost = 4f;
        [SerializeField] private AudioClip warningSfx;
        private bool triggered;

        public void TriggerSection()
        {
            if (triggered) return;
            triggered = true;
            if (warningSfx != null) AudioSource.PlayClipAtPoint(warningSfx, transform.position, 0.9f);
            foreach (var s in debrisSpawners)
            {
                if (s != null) s.SetActive(true);
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ApplySpeedBoost(speedBoost);
            }
        }
    }
}
