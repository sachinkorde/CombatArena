using UnityEngine;

public enum GameStates
{
    Playing,
    Paused,
    Won,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameStates currentState { get; private set; }

    public int playerScore;
    public int playerLives;
    public Health playerHealth;
    public Health enemyHealth;

    public GameObject popup;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        currentState = GameStates.Playing;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
