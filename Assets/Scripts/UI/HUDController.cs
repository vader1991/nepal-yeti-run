using UnityEngine;
using UnityEngine.UI;
using NepalYetiRun.Core;

namespace NepalYetiRun.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Text distanceText;
        [SerializeField] private Text coinText;
        [SerializeField] private GameObject chaseWarning;
        [SerializeField] private Text chaseText;

        private void Update()
        {
            if (GameManager.Instance == null) return;
            var run = GameManager.Instance.CurrentRun;
            if (distanceText != null) distanceText.text = Mathf.FloorToInt(run.distanceMeters).ToString() + " m";
            if (coinText != null) coinText.text = run.coins.ToString();
            if (chaseWarning != null) chaseWarning.SetActive(run.yetiChasing);
            if (chaseText != null) chaseText.text = run.yetiChasing ? "YETI IS CHASING!" : "";
        }
    }
}
