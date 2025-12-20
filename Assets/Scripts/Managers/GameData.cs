using UnityEngine;

/// <summary>
/// Stocke les données de la dernière partie pour les afficher sur l'écran Game Over.
/// Persiste entre les scènes grâce à DontDestroyOnLoad.
/// </summary>
public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }

    [Header("Last Game Data")]
    public int LastScore = 0;
    public int BestScore = 0;
    public string LastSceneName = "";

    private void Awake()
    {
        // Singleton qui persiste entre les scènes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Charger le meilleur score
        BestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    /// <summary>
    /// Sauvegarde les données de fin de partie
    /// </summary>
    public void SaveGameOver(int score, string sceneName)
    {
        LastScore = score;
        LastSceneName = sceneName;
        
        // Mettre à jour le meilleur score
        if (score > BestScore)
        {
            BestScore = score;
            PlayerPrefs.SetInt("BestScore", BestScore);
            PlayerPrefs.Save();
        }
    }
}
