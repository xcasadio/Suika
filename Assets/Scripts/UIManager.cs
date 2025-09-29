using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button menuButton;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private TextMeshProUGUI nextFruitText;

    private int highScore = 0;
    private const string HIGH_SCORE_KEY = "HighScore";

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

        LoadHighScore();
    }

    private void Start()
    {
        SetupButtons();
        ShowGameplayUI();
    }

    private void SetupButtons()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
        
        if (menuButton != null)
            menuButton.onClick.AddListener(OnMenuClicked);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
            UpdateHighScoreDisplay();
        }
    }

    public void UpdateHighScoreDisplay()
    {
        if (highScoreText != null)
            highScoreText.text = $"Best: {highScore}";
    }

    public void ShowGameOver(int finalScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {finalScore}\nHigh Score: {highScore}";
            }
        }

        HideGameplayUI();
    }

    public void ShowGameplayUI()
    {
        if (gameplayPanel != null)
            gameplayPanel.SetActive(true);
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void HideGameplayUI()
    {
        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        UpdateHighScoreDisplay();
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
    }

    private void OnRestartClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }

    private void OnQuitClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.QuitGame();
    }

    private void OnMenuClicked()
    {
        // To be implemented when we have a main menu
        Debug.Log("Return to menu (not implemented yet)");
    }

    public int GetHighScore()
    {
        return highScore;
    }
}
