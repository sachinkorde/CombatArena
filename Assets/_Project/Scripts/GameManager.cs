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

    [SerializeField] private LevelData levelData;
    [SerializeField] private PopUp popup;

    public GameStates currentState { get; private set; }
    public int Lives { get; private set; }
    public int Score { get; private set; }

    public event Action<int> OnLivesChanged;
    public event Action<int> OnScoreChanged;

    private Player player;
    private Health playerHealth;
    private Health enemyHealth;

    private void Awake()
    {
        Instance = this;
        currentState = GameStates.Playing;
        Lives = levelData.MaxLives;
        Score = 0;

        SpawnCharacters();
    }

    private void SpawnCharacters()
    {
        player = Instantiate(levelData.PlayerPrefab, levelData.PlayerSpawnPosition, Quaternion.identity);
        Enemy enemy = Instantiate(levelData.EnemyPrefab, levelData.EnemySpawnPosition, Quaternion.identity);
        enemy.Init(player.transform);

        playerHealth = player.GetComponent<Health>();
        enemyHealth = enemy.GetComponent<Health>();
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

        Score += levelData.PointsPerHit;
        OnScoreChanged?.Invoke(Score);
    }

    private void HandlePlayerDeath()
    {
        Lives--;
        OnLivesChanged?.Invoke(Lives);

        if (Lives > 0)
        {
            player.Respawn(levelData.PlayerSpawnPosition);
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