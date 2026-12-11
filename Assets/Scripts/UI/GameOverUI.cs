using UnityEngine;
using UnityEngine.UI;
using NepalYetiRun.Core;
using NepalYetiRun.Services;

namespace NepalYetiRun.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text distanceText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text bestText;
        [SerializeField] private Text statusText;
        private bool shown;

        private void Start()
        {
            if (panel != null) panel.SetActive(false);
        }

        private void Update()
        {
            if (shown || GameManager.Instance == null) return;
            if (GameManager.Instance.State == GameState.GameOver)
            {
                Show();
            }
        }

        private void Show()
        {
            shown = true;
            var run = GameManager.Instance.CurrentRun;
            SaveService.UpdateBest(Mathf.FloorToInt(run.distanceMeters), run.coins);
            var data = SaveService.Load();

            if (panel != null) panel.SetActive(true);
            if (distanceText != null) distanceText.text = "Distance: " + Mathf.FloorToInt(run.distanceMeters) + " m";
            if (coinsText != null) coinsText.text = "Coins: " + run.coins;
            if (bestText != null) bestText.text = "Best: " + data.bestDistance + " m";
            if (statusText != null) statusText.text = "The Yeti caught you!";
        }

        public void Retry()
        {
            if (GameManager.Instance != null) GameManager.Instance.StartRun();
        }

        public void Menu()
        {
            if (GameManager.Instance != null) GameManager.Instance.GoToMenu();
        }
    }
}
