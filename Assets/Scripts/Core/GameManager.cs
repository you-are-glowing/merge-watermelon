using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string BestScoreKey = "MergeWatermelon.BestScore";

    public static GameManager Instance { get; private set; }

    [Header("Scene References")]
    [SerializeField] private FruitSpawner fruitSpawner;
    [SerializeField] private DangerLine dangerLine;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private SimpleAudioPlayer audioPlayer;

    public event Action<int> ScoreChanged;
    public event Action<int> BestScoreChanged;
    public event Action<int, int> GameEnded;
    public event Action GameStarted;

    public GameState State { get; private set; } = GameState.Ready;
    public int Score { get; private set; }
    public int BestScore { get; private set; }
    public bool IsPlaying => State == GameState.Playing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        ResolveReferences();
    }

    private void Start()
    {
        if (gameUI != null)
        {
            gameUI.Initialize(this, fruitSpawner);
        }

        StartGame();
    }

    public void StartGame()
    {
        State = GameState.Playing;
        Score = 0;
        ScoreChanged?.Invoke(Score);
        BestScoreChanged?.Invoke(BestScore);
        GameStarted?.Invoke();

        if (dangerLine != null)
        {
            dangerLine.ResetTimer();
        }

        if (fruitSpawner != null)
        {
            fruitSpawner.BeginGame();
        }
    }

    public void AddScore(int amount)
    {
        if (amount <= 0 || State != GameState.Playing)
        {
            return;
        }

        Score += amount;
        ScoreChanged?.Invoke(Score);

        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
            BestScoreChanged?.Invoke(BestScore);
        }
    }

    public void EndGame()
    {
        if (State == GameState.GameOver)
        {
            return;
        }

        State = GameState.GameOver;

        if (fruitSpawner != null)
        {
            fruitSpawner.StopSpawning();
        }

        if (audioPlayer != null)
        {
            audioPlayer.PlayGameOver();
        }

        GameEnded?.Invoke(Score, BestScore);
    }

    public void RestartGame()
    {
        if (audioPlayer != null)
        {
            audioPlayer.PlayClick();
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex >= 0)
        {
            SceneManager.LoadScene(activeScene.buildIndex);
        }
        else
        {
            SceneManager.LoadScene(activeScene.name);
        }
    }

    private void ResolveReferences()
    {
        if (fruitSpawner == null)
        {
            fruitSpawner = FindFirstObjectByType<FruitSpawner>();
        }

        if (dangerLine == null)
        {
            dangerLine = FindFirstObjectByType<DangerLine>();
        }

        if (gameUI == null)
        {
            gameUI = FindFirstObjectByType<GameUI>();
        }

        if (audioPlayer == null)
        {
            audioPlayer = FindFirstObjectByType<SimpleAudioPlayer>();
        }
    }
}
