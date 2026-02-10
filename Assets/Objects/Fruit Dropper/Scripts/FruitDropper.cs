using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FruitDropper : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private float _leftLimit = -2.5f;
    [SerializeField] private float _rightLimit = 2.5f;
    [Tooltip("Used to compute movement limits")]
    [SerializeField] private Collider2D _containerCollider;
    [SerializeField] private float _marginFromWalls = 0.5f;

    [Header("Fruit Spawning")]
    [SerializeField] private Transform _fruitSpawnPoint;
    [SerializeField] private float _dropCooldown = 0.5f;
    [SerializeField] private int _maxRandomFruitIndex = 3; // Cherry, Strawberry and Raspberry

    [Header("Preview")]
    [SerializeField] private Transform _nextFruitPreviewPoint;
    [SerializeField] private GameObject _nextFruitPreview;

    [Header("References")]
    [SerializeField] private Transform _fruitsContainer;
    [SerializeField] private int _playerNumber = 1; // 1 ou 2 pour le mode multijoueur

    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _dropAction;

    private Fruit _currentFruit;
    private FruitData _nextFruitData;
    private bool _canDrop = true;
    private float _dropTimer = 0f;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        
        // Auto-détecter le numéro du joueur depuis le nom du container parent
        if (_fruitsContainer != null && _fruitsContainer.name.ToLower().Contains("p2"))
        {
            _playerNumber = 2;
            Debug.Log("[FruitDropper] Auto-détection: Joueur 2");
        }
        else if (_fruitsContainer != null && _fruitsContainer.name.ToLower().Contains("p1"))
        {
            _playerNumber = 1;
            Debug.Log("[FruitDropper] Auto-détection: Joueur 1");
        }
        else
        {
            Debug.LogWarning($"[FruitDropper] Impossible de détecter le numéro du joueur. Container: {(_fruitsContainer != null ? _fruitsContainer.name : "null")}. Par défaut: Joueur {_playerNumber}");
        }
    }

    private void Start()
    {
        _moveAction = _playerInput.actions.FindAction("Move");
        _dropAction = _playerInput.actions.FindAction("Fire") 
                   ?? _playerInput.actions.FindAction("Drop")
                   ?? _playerInput.actions.FindAction("Attack")
                   ?? _playerInput.actions.FindAction("Submit");
        
        _moveAction?.Enable();
        _dropAction?.Enable();
        
        if (_moveAction == null)
        {
            Debug.LogError("[FruitDropper] Action 'Move' non trouvée! Vérifiez votre Input Actions asset.");
        }
        
        if (_dropAction == null)
        {
            Debug.LogError("[FruitDropper] Action 'Fire/Drop/Attack/Submit' non trouvée!");
        }

        CalculateLimitsFromContainer();

        _nextFruitData = GetRandomFruitData();
        SpawnNextFruit();
    }

    private void CalculateLimitsFromContainer()
    {
        if (_containerCollider != null)
        {
            Bounds bounds = _containerCollider.bounds;
            _leftLimit = bounds.min.x + _marginFromWalls;
            _rightLimit = bounds.max.x - _marginFromWalls;
            Debug.Log($"[FruitDropper] Limites: gauche={_leftLimit:F2}, droite={_rightLimit:F2}, position actuelle={transform.position.x:F2}");
        }
        else
        {
            Debug.LogWarning($"[FruitDropper] Pas de Container Collider assigné! Limites manuelles: gauche={_leftLimit}, droite={_rightLimit}");
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleDropCooldown();
        HandleDrop();
        UpdateCurrentFruitPosition();
    }

    private void UpdateCurrentFruitPosition()
    {
        if (_currentFruit != null)
        {
            Vector3 spawnPos = _fruitSpawnPoint != null ? _fruitSpawnPoint.position : transform.position;
            _currentFruit.transform.position = spawnPos;
        }
    }

    private void HandleMovement()
    {
        if (_moveAction == null) return;
        
        Vector2 moveValue = _moveAction.ReadValue<Vector2>();

        if (moveValue.x != 0f)
        {
            float newX = transform.position.x + (moveValue.x * _speed * Time.deltaTime);
            newX = Mathf.Clamp(newX, _leftLimit, _rightLimit);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }

    private void HandleDropCooldown()
    {
        if (!_canDrop)
        {
            _dropTimer -= Time.deltaTime;
            if (_dropTimer <= 0f)
            {
                _canDrop = true;
                SpawnNextFruit();
            }
        }
    }

    private void HandleDrop()
    {
        if (_dropAction == null) return;
        
        if (_dropAction.WasPressedThisFrame() && _canDrop && _currentFruit != null)
        {
            DropFruit();
        }
    }

    private void DropFruit()
    {
        if (_currentFruit == null) return;

        Vector3 fruitWorldPos = _currentFruit.transform.position;
        _currentFruit.transform.SetParent(_fruitsContainer, true);
        _currentFruit.transform.position = fruitWorldPos;
        _currentFruit.Drop();
        AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateDropSound(), 0.5f);

        // Reset
        _currentFruit = null;
        _canDrop = false;
        _dropTimer = _dropCooldown;

        _nextFruitData = GetRandomFruitData();
        UpdateNextFruitPreview();
    }

    private void SpawnNextFruit()
    {
        if (_nextFruitData == null || _nextFruitData.prefab == null)
        {
            Debug.LogError("[FruitDropper] Impossible de spawner: FruitData ou prefab manquant!");
            return;
        }

        Vector3 spawnPos = _fruitSpawnPoint != null ? _fruitSpawnPoint.position : transform.position;

        // Créer le fruit SANS parent pour éviter les interférences physiques
        GameObject fruitObj = Instantiate(_nextFruitData.prefab, spawnPos, Quaternion.identity);
        _currentFruit = fruitObj.GetComponent<Fruit>();

        if (_currentFruit != null)
        {
            _currentFruit.Initialize(_nextFruitData, _playerNumber);
            _currentFruit.Freeze(); // Empêche le fruit de tomber et change le layer
            _currentFruit.PlayAppearAnimation(); // Animation de scale bounce
        }
    }

    private FruitData GetRandomFruitData()
    {
        BaseGameManager gameManager = GetGameManager();
        
        if (gameManager == null || gameManager.FruitDataList == null || gameManager.FruitDataList.Length == 0)
        {
            Debug.LogError("[FruitDropper] Aucun GameManager trouvé ou FruitDataList vide!");
            return null;
        }
        
        return gameManager.GetRandomSmallFruit(_maxRandomFruitIndex);
    }

    /// <summary>
    /// Retourne le BaseGameManager actif (SinglePlayer ou MultiPlayer)
    /// </summary>
    private BaseGameManager GetGameManager()
    {
        // Essayer MultiPlayerGameManager d'abord (mode 2 joueurs)
        if (MultiPlayerGameManager.Instance != null)
            return MultiPlayerGameManager.Instance;
        
        // Sinon, utiliser SinglePlayerGameManager (mode solo)
        if (SinglePlayerGameManager.Instance != null)
            return SinglePlayerGameManager.Instance;
        
        return null;
    }
    
    /// <summary>
    /// Retourne le numéro du joueur (1 ou 2) - utilisé pour le mode multijoueur
    /// </summary>
    public int GetPlayerNumber()
    {
        return _playerNumber;
    }

    private void UpdateNextFruitPreview()
    {
        if (_nextFruitPreview != null)
        {
            Destroy(_nextFruitPreview);
        }

        if (_nextFruitPreviewPoint != null && _nextFruitData != null && _nextFruitData.prefab != null)
        {
            _nextFruitPreview = Instantiate(_nextFruitData.prefab, _nextFruitPreviewPoint.position, Quaternion.identity, _nextFruitPreviewPoint);
            
            // Désactiver la physique et les collisions sur le preview
            Rigidbody2D rb = _nextFruitPreview.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;
            
            Collider2D col = _nextFruitPreview.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            // Rendre le preview semi-transparent
            SpriteRenderer sr = _nextFruitPreview.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 0.7f;
                sr.color = c;
            }

            // Animation d'apparition du preview
            StartCoroutine(AnimatePreviewAppear(_nextFruitPreview, 0.15f));
        }
    }

    private IEnumerator AnimatePreviewAppear(GameObject preview, float duration)
    {
        if (preview == null) yield break;

        Vector3 targetScale = preview.transform.localScale;
        preview.transform.localScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < duration && preview != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = AnimationHelper.EaseOutBack.Evaluate(t);
            preview.transform.localScale = targetScale * scale;
            yield return null;
        }

        if (preview != null)
        {
            preview.transform.localScale = targetScale;
        }
    }

    public void OnGameOver()
    {
        _canDrop = false;
        
        if (_currentFruit != null)
        {
            Destroy(_currentFruit.gameObject);
            _currentFruit = null;
        }

        if (_nextFruitPreview != null)
        {
            Destroy(_nextFruitPreview);
        }
    }

    public void Reset()
    {
        _canDrop = true;
        _dropTimer = 0f;
        _nextFruitData = GetRandomFruitData();
        SpawnNextFruit();
        UpdateNextFruitPreview();
    }

    // Visualisation des limites dans l'éditeur
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 leftPos = new Vector3(_leftLimit, transform.position.y, 0);
        Vector3 rightPos = new Vector3(_rightLimit, transform.position.y, 0);
        
        Gizmos.DrawLine(leftPos + Vector3.up * 2, leftPos + Vector3.down * 2);
        Gizmos.DrawLine(rightPos + Vector3.up * 2, rightPos + Vector3.down * 2);
    }
}
