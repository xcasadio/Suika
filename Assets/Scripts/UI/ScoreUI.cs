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
        if (SinglePlayerGameManager.Instance != null)
        {
            SinglePlayerGameManager.Instance.OnScoreChanged.AddListener(UpdateScore);
            SinglePlayerGameManager.Instance.OnBestScoreChanged.AddListener(UpdateBestScore);
            
            UpdateScore(SinglePlayerGameManager.Instance.CurrentScore);
            UpdateBestScore(SinglePlayerGameManager.Instance.BestScore);
        }
        else
        {
            Debug.LogWarning("[ScoreUI] GameManager non trouvé!");
        }
    }

    private void OnDestroy()
    {
        if (SinglePlayerGameManager.Instance != null)
        {
            SinglePlayerGameManager.Instance.OnScoreChanged.RemoveListener(UpdateScore);
            SinglePlayerGameManager.Instance.OnBestScoreChanged.RemoveListener(UpdateBestScore);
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
