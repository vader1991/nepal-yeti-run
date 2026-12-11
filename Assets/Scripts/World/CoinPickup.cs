using UnityEngine;
using NepalYetiRun.Core;

namespace NepalYetiRun.World
{
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        [SerializeField] private AudioClip pickupSfx;

        public void Collect()
        {
            if (GameManager.Instance != null) GameManager.Instance.AddCoins(value);
            if (pickupSfx != null) AudioSource.PlayClipAtPoint(pickupSfx, transform.position, 0.6f);
            gameObject.SetActive(false);
        }
    }
}
