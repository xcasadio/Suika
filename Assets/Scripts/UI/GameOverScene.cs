using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Gère l'écran de Game Over (scène dédiée)
/// </summary>
public class GameOverScene : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string _titleSceneName = "title-scene";
    
    [Header("UI References")]
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _bestScoreText;
    [SerializeField] private TMP_Text _newBestText; // Optionnel: "NEW BEST!"

    private void Start()
    {
        // Afficher les scores depuis GameData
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
            
            // Afficher "NEW BEST!" si c'est un nouveau record
            if (_newBestText != null)
            {
                _newBestText.gameObject.SetActive(
                    GameData.Instance.LastScore >= GameData.Instance.BestScore
                );
            }
        }
        
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Rejouer la dernière scène
    /// </summary>
    public void Retry()
    {
        if (GameData.Instance != null && !string.IsNullOrEmpty(GameData.Instance.LastSceneName))
        {
            SceneManager.LoadScene(GameData.Instance.LastSceneName);
        }
        else
        {
            // Fallback: retour au titre
            SceneManager.LoadScene(_titleSceneName);
        }
    }

    /// <summary>
    /// Retour au titre
    /// </summary>
    public void GoToTitle()
    {
        SceneManager.LoadScene(_titleSceneName);
    }
}
