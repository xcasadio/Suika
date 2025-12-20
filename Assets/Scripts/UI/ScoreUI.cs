using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _bestScoreText;
    
    [Header("Format")]
    [SerializeField] private string _scoreFormat = "{0}";
    [SerializeField] private string _bestScoreFormat = "{0}";

    private void Start()
    {
        // S'abonner aux events du GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged.AddListener(UpdateScore);
            GameManager.Instance.OnBestScoreChanged.AddListener(UpdateBestScore);
            
            // Afficher les scores initiaux
            UpdateScore(GameManager.Instance.CurrentScore);
            UpdateBestScore(GameManager.Instance.BestScore);
        }
        else
        {
            Debug.LogWarning("[ScoreUI] GameManager non trouvé!");
        }
    }

    private void OnDestroy()
    {
        // Se désabonner des events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged.RemoveListener(UpdateScore);
            GameManager.Instance.OnBestScoreChanged.RemoveListener(UpdateBestScore);
        }
    }

    private void UpdateScore(int score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = string.Format(_scoreFormat, score);
        }
    }

    private void UpdateBestScore(int bestScore)
    {
        if (_bestScoreText != null)
        {
            _bestScoreText.text = string.Format(_bestScoreFormat, bestScore);
        }
    }
}
