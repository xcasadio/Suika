using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverScene : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string _titleSceneName = "title-scene";
    
    [Header("UI References")]
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _bestScoreText;
    [SerializeField] private TMP_Text _newBestText;

    private void Start()
    {
        if (GameData.Instance != null)
        {
            if (_finalScoreText != null)
            {
                _finalScoreText.text = GameData.Instance.LastScore.ToString();
            }
            
            if (_bestScoreText != null)
            {
                _bestScoreText.text = GameData.Instance.BestScore.ToString();
            }
            
            if (_newBestText != null)
            {
                _newBestText.gameObject.SetActive(GameData.Instance.LastScore >= GameData.Instance.BestScore
                );
            }
        }
        
        Time.timeScale = 1f;
    }

    public void Retry()
    {
        if (GameData.Instance != null && !string.IsNullOrEmpty(GameData.Instance.LastSceneName))
        {
            SceneManager.LoadScene(GameData.Instance.LastSceneName);
        }
        else
        {
            SceneManager.LoadScene(_titleSceneName);
        }
    }

    public void GoToTitle()
    {
        SceneManager.LoadScene(_titleSceneName);
    }
}
