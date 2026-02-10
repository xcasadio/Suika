using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MultiPlayerGameManager : BaseGameManager
{
    public static MultiPlayerGameManager Instance { get; private set; }

    [Header("Player 1")]
    [SerializeField] private int _player1Score = 0;
    [SerializeField] private bool _player1GameOver = false;
    [SerializeField] private Transform _player1FruitsContainer;

    [Header("Player 2")]
    [SerializeField] private int _player2Score = 0;
    [SerializeField] private bool _player2GameOver = false;
    [SerializeField] private Transform _player2FruitsContainer;

    [Header("Multi Player Events")]
    public UnityEvent<int> OnPlayer1ScoreChanged;
    public UnityEvent<int> OnPlayer2ScoreChanged;
    public UnityEvent<int> OnPlayer1GameOver; // Winner (1=Player1, 2=Player2, 0=Draw)
    public UnityEvent<int> OnPlayer2GameOver; // Winner

    public int Player1Score => _player1Score;
    public int Player2Score => _player2Score;
    public bool IsPlayer1GameOver => _player1GameOver;
    public bool IsPlayer2GameOver => _player2GameOver;
    public bool IsGameOver => _player1GameOver || _player2GameOver;

    private int _winner = -1; // -1 = en cours, 0 = égalité, 1 = joueur 1, 2 = joueur 2
    private bool _gameEnded = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        OnPlayer1ScoreChanged?.Invoke(_player1Score);
        OnPlayer2ScoreChanged?.Invoke(_player2Score);
    }

    /// <summary>
    /// Ajoute des points au score d'un joueur
    /// </summary>
    /// <param name="playerNumber">1 pour joueur 1, 2 pour joueur 2</param>
    /// <param name="points">Nombre de points à ajouter</param>
    public override void AddScore(int playerNumber, int points)
    {
        if (_gameEnded) return;

        if (playerNumber == 1)
        {
            if (_player1GameOver) return;
            _player1Score += points;
            OnPlayer1ScoreChanged?.Invoke(_player1Score);
        }
        else if (playerNumber == 2)
        {
            if (_player2GameOver) return;
            _player2Score += points;
            OnPlayer2ScoreChanged?.Invoke(_player2Score);
        }
    }

    /// <summary>
    /// Spawn un fruit fusionné pour un joueur spécifique
    /// </summary>
    public override Fruit SpawnMergedFruit(int playerNumber, FruitData fruitData, Vector3 position)
    {
        if (fruitData == null || fruitData.prefab == null)
        {
            Debug.LogWarning("[MultiPlayerGameManager] FruitData ou prefab manquant!");
            return null;
        }

        Transform parent = playerNumber == 1 ? _player1FruitsContainer : _player2FruitsContainer;
        if (parent == null)
        {
            Debug.LogWarning($"[MultiPlayerGameManager] Container pour joueur {playerNumber} manquant!");
        }

        return SpawnMergedFruit(fruitData, position, parent, playerNumber);
    }

    /// <summary>
    /// Déclenche le game over pour un joueur spécifique
    /// </summary>
    /// <param name="playerNumber">1 pour joueur 1, 2 pour joueur 2</param>
    public override void TriggerGameOver(int playerNumber)
    {
        if (_gameEnded) return;

        bool bothGameOverSameFrame = false;

        if (playerNumber == 1)
        {
            if (_player1GameOver) return; // Déjà en game over
            _player1GameOver = true;
            OnPlayer1GameOver?.Invoke(playerNumber);
            Debug.Log($"[MultiPlayerGameManager] Joueur 1 est Game Over!");

            // Vérifier si joueur 2 est déjà game over
            if (_player2GameOver)
            {
                bothGameOverSameFrame = true;
            }
        }
        else if (playerNumber == 2)
        {
            if (_player2GameOver) return; // Déjà en game over
            _player2GameOver = true;
            OnPlayer2GameOver?.Invoke(playerNumber);
            Debug.Log($"[MultiPlayerGameManager] Joueur 2 est Game Over!");

            // Vérifier si joueur 1 est déjà game over
            if (_player1GameOver)
            {
                bothGameOverSameFrame = true;
            }
        }

        // Déterminer le gagnant
        DetermineWinner(bothGameOverSameFrame);
    }

    private void DetermineWinner(bool bothGameOverSameFrame)
    {
        if (_gameEnded) return;

        // Si les deux sont game over
        if (_player1GameOver && _player2GameOver)
        {
            if (bothGameOverSameFrame)
            {
                // Égalité si les deux perdent exactement en même temps
                _winner = 0;
                Debug.Log("[MultiPlayerGameManager] ÉGALITÉ! Les deux joueurs ont perdu simultanément.");
            }
            else
            {
                // Le dernier à tenir gagne (normalement déjà géré, mais par sécurité)
                _winner = 0;
                Debug.Log("[MultiPlayerGameManager] ÉGALITÉ!");
            }
            EndGame();
        }
        // Si seulement joueur 1 est game over → joueur 2 gagne
        else if (_player1GameOver && !_player2GameOver)
        {
            _winner = 2;
            Debug.Log("[MultiPlayerGameManager] JOUEUR 2 GAGNE!");
            EndGame();
        }
        // Si seulement joueur 2 est game over → joueur 1 gagne
        else if (_player2GameOver && !_player1GameOver)
        {
            _winner = 1;
            Debug.Log("[MultiPlayerGameManager] JOUEUR 1 GAGNE!");
            EndGame();
        }
    }

    private void EndGame()
    {
        if (_gameEnded) return;
        _gameEnded = true;
        AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateGameOverSound());

        // Sauvegarder les données
        if (GameData.Instance != null)
        {
            // Sauvegarder le meilleur score des deux joueurs
            int bestScore = Mathf.Max(_player1Score, _player2Score);
            GameData.Instance.SaveGameOver(bestScore, SceneManager.GetActiveScene().name);
            
            // Stocker les infos du match pour l'écran de fin
            GameData.Instance.LastScore = _winner; // 0=égalité, 1=J1, 2=J2
            PlayerPrefs.SetInt("Player1Score", _player1Score);
            PlayerPrefs.SetInt("Player2Score", _player2Score);
            PlayerPrefs.Save();
        }

        // Charger la scène de game over après un délai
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

    /// <summary>
    /// Redémarre la partie (nettoie tous les fruits des deux joueurs)
    /// </summary>
    public override void RestartGame()
    {
        _player1Score = 0;
        _player2Score = 0;
        _player1GameOver = false;
        _player2GameOver = false;
        _winner = -1;
        _gameEnded = false;

        // Nettoyer les fruits du joueur 1
        if (_player1FruitsContainer != null)
        {
            foreach (Transform child in _player1FruitsContainer)
            {
                Destroy(child.gameObject);
            }
        }

        // Nettoyer les fruits du joueur 2
        if (_player2FruitsContainer != null)
        {
            foreach (Transform child in _player2FruitsContainer)
            {
                Destroy(child.gameObject);
            }
        }

        OnPlayer1ScoreChanged?.Invoke(_player1Score);
        OnPlayer2ScoreChanged?.Invoke(_player2Score);
    }

    /// <summary>
    /// Retourne le numéro du gagnant (0=égalité, 1=joueur1, 2=joueur2, -1=en cours)
    /// </summary>
    public int GetWinner()
    {
        return _winner;
    }
}