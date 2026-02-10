using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SinglePlayerGameManager : BaseGameManager
{
    public static SinglePlayerGameManager Instance { get; private set; }

    [Header("Game State")]
    [SerializeField] private int _currentScore = 0;
    [SerializeField] private int _bestScore = 0;
    [SerializeField] private bool _isGameOver = false;

    [Header("Single Player Settings")]
    [SerializeField] private Transform _fruitsContainer;

    [Header("Single Player Events")]
    public UnityEvent<int> OnScoreChanged;
    public UnityEvent<int> OnBestScoreChanged;
    public UnityEvent OnGameOver;
    public UnityEvent OnNewHighscore;

    private bool _hasBeatenBestScore = false;

    public int CurrentScore => _currentScore;
    public int BestScore => _bestScore;
    public bool IsGameOver => _isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        _bestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    private void Start()
    {
        OnScoreChanged?.Invoke(_currentScore);
        OnBestScoreChanged?.Invoke(_bestScore);
    }

    public override void AddScore(int playerNumber, int points)
    {
        if (_isGameOver) return;

        _currentScore += points;
        OnScoreChanged?.Invoke(_currentScore);

        if (_currentScore > _bestScore)
        {
            _bestScore = _currentScore;
            PlayerPrefs.SetInt("BestScore", _bestScore);
            OnBestScoreChanged?.Invoke(_bestScore);

            if (!_hasBeatenBestScore)
            {
                _hasBeatenBestScore = true;
                OnNewHighscore?.Invoke();
                AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateHighscoreSound());
            }
        }
    }

    public override Fruit SpawnMergedFruit(int playerNumber, FruitData fruitData, Vector3 position)
    {
        if (fruitData == null || fruitData.prefab == null)
        {
            Debug.LogWarning("FruitData ou prefab manquant !");
            return null;
        }

        return SpawnMergedFruit(fruitData, position, _fruitsContainer != null ? _fruitsContainer : null, playerNumber);
    }

    public override void TriggerGameOver(int playerNumber)
    {
        if (_isGameOver) return;

        _isGameOver = true;
        OnGameOver?.Invoke();
        AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateGameOverSound());
        Debug.Log("Game Over! Score final: " + _currentScore);

        if (GameData.Instance != null)
        {
            GameData.Instance.SaveGameOver(_currentScore, SceneManager.GetActiveScene().name);
        }

        Invoke(nameof(LoadGameOverScene), _gameOverDelay);
    }

    private void LoadGameOverScene()
    {
        if (!string.IsNullOrEmpty(_gameOverSceneName))
        {
            if (SceneTransition.Instance != null)
                SceneTransition.Instance.LoadScene(_gameOverSceneName);
            else
                SceneManager.LoadScene(_gameOverSceneName);
        }
    }

    public override void RestartGame()
    {
        _currentScore = 0;
        _isGameOver = false;
        _hasBeatenBestScore = false;

        if (_fruitsContainer != null)
        {
            foreach (Transform child in _fruitsContainer)
            {
                Destroy(child.gameObject);
            }
        }
        else
        {
            Fruit[] allFruits = FindObjectsByType<Fruit>(FindObjectsSortMode.None);

            foreach (Fruit fruit in allFruits)
            {
                Destroy(fruit.gameObject);
            }
        }

        OnScoreChanged?.Invoke(_currentScore);
    }
}
