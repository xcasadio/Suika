using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string _gameSceneName = "one-player-scene";
    
    [Header("Optional References")]
    [SerializeField] private GameObject _titlePanel;
    [SerializeField] private GameObject _loadingPanel;

    private void Start()
    {
        // S'assurer que le jeu n'est pas en pause
        Time.timeScale = 1f;
        
        // Afficher le titre, cacher le loading
        if (_titlePanel != null) _titlePanel.SetActive(true);
        if (_loadingPanel != null) _loadingPanel.SetActive(false);
    }

    /// <summary>
    /// Lance le jeu (appelé par le bouton Play)
    /// </summary>
    public void PlayGame()
    {
        if (_loadingPanel != null) _loadingPanel.SetActive(true);
        if (_titlePanel != null) _titlePanel.SetActive(false);
        
        SceneManager.LoadScene(_gameSceneName);
    }

    /// <summary>
    /// Quitte le jeu (appelé par le bouton Quit)
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
