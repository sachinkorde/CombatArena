using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private Image[] lifeIcons;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Color activeLifeColor = Color.red;
    [SerializeField] private Color lostLifeColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    private void Start()
    {
        GameManager.Instance.OnLivesChanged += UpdateLives;
        GameManager.Instance.OnScoreChanged += UpdateScore;

        UpdateLives(GameManager.Instance.Lives);
        UpdateScore(GameManager.Instance.Score);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnLivesChanged -= UpdateLives;
        GameManager.Instance.OnScoreChanged -= UpdateScore;
    }

    private void UpdateLives(int lives)
    {
        for (int i = 0; i < lifeIcons.Length; i++)
            lifeIcons[i].color = i < lives ? activeLifeColor : lostLifeColor;
    }

    private void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }
}