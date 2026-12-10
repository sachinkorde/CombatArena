using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameStates
{
    Playing,
    Won,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health enemyHealth;
    [SerializeField] private PopUp popup;
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int pointsPerHit = 10;

    public GameStates currentState { get; private set; }
    public int Lives { get; private set; }
    public int Score { get; private set; }

    public event Action<int> OnLivesChanged;
    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        Instance = this;
        currentState = GameStates.Playing;
        Lives = maxLives;
        Score = 0;
    }

    private void OnEnable()
    {
        playerHealth.OnDeath += HandlePlayerDeath;
        enemyHealth.OnDeath += HandleEnemyDeath;
        enemyHealth.OnHealthChanged += HandleEnemyHit;
    }

    private void OnDisable()
    {
        playerHealth.OnDeath -= HandlePlayerDeath;
        enemyHealth.OnDeath -= HandleEnemyDeath;
        enemyHealth.OnHealthChanged -= HandleEnemyHit;
    }

    private void Start()
    {
        popup.Hide();
    }

    private void Update()
    {
        if (currentState != GameStates.Playing && Input.GetKeyDown(KeyCode.R))
            Restart();
    }

    private void HandleEnemyHit(int current, int max)
    {
        if (currentState != GameStates.Playing) return;

        Score += pointsPerHit;
        OnScoreChanged?.Invoke(Score);
    }

    private void HandlePlayerDeath()
    {
        Lives--;
        OnLivesChanged?.Invoke(Lives);

        if (Lives > 0)
        {
            player.Respawn(playerSpawnPoint.position);
            playerHealth.ResetHealth();
            return;
        }

        playerHealth.gameObject.SetActive(false);
        EndGame(GameStates.GameOver);
    }

    private void HandleEnemyDeath()
    {
        enemyHealth.gameObject.SetActive(false);
        EndGame(GameStates.Won);
    }

    private void EndGame(GameStates result)
    {
        if (currentState != GameStates.Playing) return;

        currentState = result;

        popup.Show(
            result == GameStates.Won ? "YOU WIN!" : "YOU LOSE!",
            "Score",
            Score.ToString(),
            Lives.ToString());
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}