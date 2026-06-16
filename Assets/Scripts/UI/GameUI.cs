using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Text finalScoreText;
    [SerializeField] private Text finalBestScoreText;

    [Header("Preview")]
    [SerializeField] private Image nextFruitImage;

    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;

    private GameManager gameManager;
    private FruitSpawner fruitSpawner;

    public void Initialize(GameManager manager, FruitSpawner spawner)
    {
        Unsubscribe();
        gameManager = manager;
        fruitSpawner = spawner;

        if (gameManager != null)
        {
            gameManager.ScoreChanged += SetScore;
            gameManager.BestScoreChanged += SetBestScore;
            gameManager.GameEnded += ShowGameOver;
            gameManager.GameStarted += HideGameOver;

            SetScore(gameManager.Score);
            SetBestScore(gameManager.BestScore);
        }

        if (fruitSpawner != null)
        {
            fruitSpawner.UpcomingFruitChanged += SetNextFruit;
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(Restart);
            restartButton.onClick.AddListener(Restart);
        }

        HideGameOver();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void SetScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score {score}";
        }
    }

    private void SetBestScore(int bestScore)
    {
        if (bestScoreText != null)
        {
            bestScoreText.text = $"Best {bestScore}";
        }

        if (finalBestScoreText != null)
        {
            finalBestScoreText.text = $"Best {bestScore}";
        }
    }

    private void SetNextFruit(int level, Sprite sprite)
    {
        if (nextFruitImage == null)
        {
            return;
        }

        nextFruitImage.preserveAspect = true;
        nextFruitImage.sprite = sprite;
        nextFruitImage.enabled = sprite != null;
    }

    private void ShowGameOver(int score, int bestScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = $"Score {score}";
        }

        if (finalBestScoreText != null)
        {
            finalBestScoreText.text = $"Best {bestScore}";
        }
    }

    private void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void Restart()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }

    private void Unsubscribe()
    {
        if (gameManager != null)
        {
            gameManager.ScoreChanged -= SetScore;
            gameManager.BestScoreChanged -= SetBestScore;
            gameManager.GameEnded -= ShowGameOver;
            gameManager.GameStarted -= HideGameOver;
        }

        if (fruitSpawner != null)
        {
            fruitSpawner.UpcomingFruitChanged -= SetNextFruit;
        }
    }
}
