using UnityEngine;

namespace NepalYetiRun.Core
{
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private GameManager gameManagerPrefab;

        private void Awake()
        {
            if (GameManager.Instance == null)
            {
                if (gameManagerPrefab != null)
                {
                    Instantiate(gameManagerPrefab);
                }
                else
                {
                    var go = new GameObject("GameManager");
                    go.AddComponent<GameManager>();
                }
            }

            if (GameManager.Instance.State == GameState.Boot)
            {
                GameManager.Instance.GoToMenu();
            }
        }
    }
}
