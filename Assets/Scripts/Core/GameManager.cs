using UnityEngine;
using UnityEngine.SceneManagement;

namespace NepalYetiRun.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Boot;
        public RunStats CurrentRun { get; private set; } = new RunStats();
        public float BaseSpeed = 9f;
        public float MaxSpeed = 22f;
        public float SpeedRampPerSecond = 0.08f;
        public float CurrentSpeed { get; private set; }

        public event System.Action<GameState> OnStateChanged;
        public event System.Action OnRunStarted;
        public event System.Action OnRunEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CurrentSpeed = BaseSpeed;
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            SetState(GameState.Menu);
            SceneManager.LoadScene("MainMenu");
        }

        public void StartRun()
        {
            CurrentRun = new RunStats();
            CurrentSpeed = BaseSpeed;
            Time.timeScale = 1f;
            SetState(GameState.Running);
            SceneManager.LoadScene("Run");
            OnRunStarted?.Invoke();
        }

        public void TickRun(float deltaTime)
        {
            if (State != GameState.Running) return;
            CurrentRun.runTimeSeconds += deltaTime;
            CurrentRun.distanceMeters += CurrentSpeed * deltaTime;
            CurrentSpeed = Mathf.Min(MaxSpeed, CurrentSpeed + SpeedRampPerSecond * deltaTime);
        }

        public void ApplySpeedBoost(float amount)
        {
            CurrentSpeed = Mathf.Clamp(CurrentSpeed + amount, BaseSpeed, MaxSpeed);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            CurrentRun.coins += amount;
        }

        public void Pause()
        {
            if (State != GameState.Running) return;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Running);
        }

        public void TriggerGameOver()
        {
            if (State == GameState.GameOver || State == GameState.Caught) return;
            Time.timeScale = 1f;
            SetState(GameState.Caught);
        }

        public void FinalizeGameOver()
        {
            if (State == GameState.GameOver) return;
            SetState(GameState.GameOver);
            OnRunEnded?.Invoke();
        }

        public void SetYetiChasing(bool chasing)
        {
            CurrentRun.yetiChasing = chasing;
        }

        public void RegisterObstacleDodged()
        {
            CurrentRun.obstaclesDodged++;
        }

        public void RegisterHit()
        {
            CurrentRun.hitCount++;
        }

        public void SetState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
