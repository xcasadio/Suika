using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Fruit Data")]
    [Tooltip("Liste ordonnée des fruits du plus petit au plus grand")]
    [SerializeField] private FruitData[] _fruitDataList;

    [Header("Game State")]
    [SerializeField] private int _currentScore = 0;
    [SerializeField] private int _bestScore = 0;
    [SerializeField] private bool _isGameOver = false;

    [Header("Settings")]
    [SerializeField] private float _gameOverDelay = 2f;
    [SerializeField] private Transform _fruitsContainer;
    [SerializeField] private string _gameOverSceneName = "gameover-scene";

    [Header("Events")]
    public UnityEvent<int> OnScoreChanged;
    public UnityEvent<int> OnBestScoreChanged;
    public UnityEvent OnGameOver;
    public UnityEvent<Fruit> OnFruitMerged;

    public int CurrentScore => _currentScore;
    public int BestScore => _bestScore;
    public bool IsGameOver => _isGameOver;
    public FruitData[] FruitDataList => _fruitDataList;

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

    public void AddScore(int points)
    {
        if (_isGameOver) return;

        _currentScore += points;
        OnScoreChanged?.Invoke(_currentScore);

        if (_currentScore > _bestScore)
        {
            _bestScore = _currentScore;
            PlayerPrefs.SetInt("BestScore", _bestScore);
            OnBestScoreChanged?.Invoke(_bestScore);
        }
    }

    public FruitData GetNextFruitData(FruitData currentFruit)
    {
        if (currentFruit == null || currentFruit.nextFruit == null)
            return null;

        return currentFruit.nextFruit;
    }

    public Fruit SpawnMergedFruit(FruitData fruitData, Vector3 position)
    {
        if (fruitData == null || fruitData.prefab == null)
        {
            Debug.LogWarning("FruitData ou prefab manquant !");
            return null;
        }

        Transform parent = _fruitsContainer != null ? _fruitsContainer : null;
        GameObject newFruitObj = Instantiate(fruitData.prefab, position, Quaternion.identity, parent);
        Fruit newFruit = newFruitObj.GetComponent<Fruit>();

        if (newFruit != null)
        {
            newFruit.Initialize(fruitData);
            OnFruitMerged?.Invoke(newFruit);
        }

        return newFruit;
    }

    public void TriggerGameOver()
    {
        if (_isGameOver) return;

        _isGameOver = true;
        OnGameOver?.Invoke();
        Debug.Log("Game Over! Score final: " + _currentScore);
        
        if (GameData.Instance != null)
        {
            GameData.Instance.SaveGameOver(_currentScore, SceneManager.GetActiveScene().name);
        }
        
        if (!string.IsNullOrEmpty(_gameOverSceneName))
        {
            SceneManager.LoadScene(_gameOverSceneName);
        }
    }

    public void RestartGame()
    {
        _currentScore = 0;
        _isGameOver = false;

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

    public FruitData GetRandomSmallFruit(int maxIndex = 5)
    {
        if (_fruitDataList == null || _fruitDataList.Length == 0)
            return null;

        int clampedMax = Mathf.Min(maxIndex, _fruitDataList.Length);
        return _fruitDataList[Random.Range(0, clampedMax)];
    }
}
