using UnityEngine;

namespace MetroPulse
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public float Distance { get; private set; }
        public int Coins { get; private set; }
        public bool IsRunning { get; private set; } = true;
        public bool IsGameOver { get; private set; }

        Transform player;
        float startZ;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SetPlayer(Transform value)
        {
            player = value;
            startZ = value.position.z;
        }

        void Update()
        {
            if (!IsRunning || IsGameOver || !player) return;
            Distance = Mathf.Max(0f, player.position.z - startZ);
        }

        public void AddCoin(int amount = 1)
        {
            if (!IsGameOver) Coins += amount;
        }

        public void Crash()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            IsRunning = false;
            Debug.Log("METRO PULSE: run ended. Distance: " + Mathf.FloorToInt(Distance) + "m");
        }

        public void Restart()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}
