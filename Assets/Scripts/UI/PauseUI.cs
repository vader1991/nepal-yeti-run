using UnityEngine;
using NepalYetiRun.Core;

namespace NepalYetiRun.UI
{
    public class PauseUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;

        private void Start()
        {
            if (panel != null) panel.SetActive(false);
        }

        public void TogglePause()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State == GameState.Running) Pause();
            else if (GameManager.Instance.State == GameState.Paused) Resume();
        }

        public void Pause()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.Pause();
            if (panel != null) panel.SetActive(true);
        }

        public void Resume()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.Resume();
            if (panel != null) panel.SetActive(false);
        }

        public void GoMenu()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.GoToMenu();
        }
    }
}
