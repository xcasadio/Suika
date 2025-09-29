using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Fruit Settings")]
    [SerializeField] private GameObject[] fruitPrefabs; // Array of fruit prefabs ordered by type
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnDelay = 1f;

    [Header("Game Boundaries")]
    [SerializeField] private Transform topBoundary;
    [SerializeField] private Transform container;
    [SerializeField] private float gameOverDelay = 2f;

    [Header("UI")]
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;

    private int currentScore = 0;
    private bool isGameOver = false;
    private bool canSpawn = true;

    // Score values for each fruit type
    private readonly int[] fruitScores = { 1, 3, 6, 10, 15, 21, 28, 36, 45 };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateScoreUI();
    }

    public void InstantiateFruit(Vector3 position, int fruitTypeIndex)
    {
        if (fruitTypeIndex >= fruitPrefabs.Length)
        {
            Debug.LogWarning($"Max fruit type reached! Index: {fruitTypeIndex}");
            return;
        }

        if (fruitPrefabs[fruitTypeIndex] == null)
        {
            Debug.LogError($"Fruit prefab at index {fruitTypeIndex} is null!");
            return;
        }

        GameObject newFruit = Instantiate(fruitPrefabs[fruitTypeIndex], position, Quaternion.identity);
        
        if (container != null)
            newFruit.transform.SetParent(container);
    }

    public void AddScore(int fruitTypeIndex)
    {
        if (fruitTypeIndex < fruitScores.Length)
        {
            currentScore += fruitScores[fruitTypeIndex];
            UpdateScoreUI();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";
        
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateScore(currentScore);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        
        // Play game over sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverSound();
        
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(gameOverDelay);
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        
        if (UIManager.Instance != null)
            UIManager.Instance.ShowGameOver(currentScore);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool CanSpawn()
    {
        return canSpawn && !isGameOver;
    }

    public void SetCanSpawn(bool value)
    {
        canSpawn = value;
    }

    public int GetFruitPrefabCount()
    {
        return fruitPrefabs.Length;
    }
}
