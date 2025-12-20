using UnityEngine;
using UnityEngine.InputSystem;

public class FruitDropper : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private float _leftLimit = -2.5f;
    [SerializeField] private float _rightLimit = 2.5f;
    [Tooltip("Assigner le Collider du container pour calculer automatiquement les limites")]
    [SerializeField] private Collider2D _containerCollider;
    [Tooltip("Marge par rapport aux bords du container")]
    [SerializeField] private float _marginFromWalls = 0.5f;

    [Header("Fruit Spawning")]
    [SerializeField] private Transform _fruitSpawnPoint;
    [SerializeField] private float _dropCooldown = 0.5f;
    [SerializeField] private int _maxRandomFruitIndex = 3; // Seuls Cherry, Strawberry, Raspberry peuvent spawn
    
    [Header("Fruit Data (si pas de GameManager)")]
    [Tooltip("Liste des fruits utilisable si GameManager n'est pas configuré")]
    [SerializeField] private FruitData[] _localFruitDataList;

    [Header("Preview")]
    [SerializeField] private Transform _nextFruitPreviewPoint;
    [SerializeField] private GameObject _nextFruitPreview;

    [Header("References")]
    [SerializeField] private Transform _fruitsContainer;

    // Input
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _dropAction;

    // State
    private Fruit _currentFruit;
    private FruitData _nextFruitData;
    private bool _canDrop = true;
    private float _dropTimer = 0f;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        // Setup input actions - chercher dans toutes les action maps
        _moveAction = _playerInput.actions.FindAction("Move");
        _dropAction = _playerInput.actions.FindAction("Fire") 
                   ?? _playerInput.actions.FindAction("Drop")
                   ?? _playerInput.actions.FindAction("Attack")
                   ?? _playerInput.actions.FindAction("Submit");
        
        // Activer les actions trouvées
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

        // Calculer les limites automatiquement si un container est assigné
        CalculateLimitsFromContainer();

        // Préparer le premier fruit
        _nextFruitData = GetRandomFruitData();
        SpawnNextFruit();
    }

    /// <summary>
    /// Calcule les limites de déplacement à partir du collider du container
    /// </summary>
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
        
        // Ne PAS forcer la position au démarrage - laisser le dropper où il est placé dans l'éditeur
        // ClampPosition() sera appelé pendant le mouvement
    }

    /// <summary>
    /// Force la position du dropper dans les limites
    /// </summary>
    private void ClampPosition()
    {
        float clampedX = Mathf.Clamp(transform.position.x, _leftLimit, _rightLimit);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void Update()
    {
        HandleMovement();
        HandleDropCooldown();
        HandleDrop();
        UpdateCurrentFruitPosition();
    }

    /// <summary>
    /// Met à jour la position du fruit actuel pour qu'il suive le dropper
    /// </summary>
    private void UpdateCurrentFruitPosition()
    {
        if (_currentFruit != null)
        {
            Vector3 spawnPos = _fruitSpawnPoint != null ? _fruitSpawnPoint.position : transform.position;
            _currentFruit.transform.position = spawnPos;
        }
    }

    /// <summary>
    /// Gère le déplacement horizontal du dropper
    /// </summary>
    private void HandleMovement()
    {
        if (_moveAction == null) return;
        
        Vector2 moveValue = _moveAction.ReadValue<Vector2>();

        if (moveValue.x != 0f)
        {
            // Calculer la nouvelle position
            float newX = transform.position.x + (moveValue.x * _speed * Time.deltaTime);
            
            // Appliquer les limites
            newX = Mathf.Clamp(newX, _leftLimit, _rightLimit);
            
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }

    /// <summary>
    /// Gère le cooldown entre les drops
    /// </summary>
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

    /// <summary>
    /// Gère l'input pour lâcher le fruit
    /// </summary>
    private void HandleDrop()
    {
        if (_dropAction == null) return;
        
        if (_dropAction.WasPressedThisFrame() && _canDrop && _currentFruit != null)
        {
            DropFruit();
        }
    }

    /// <summary>
    /// Lâche le fruit actuel
    /// </summary>
    private void DropFruit()
    {
        if (_currentFruit == null) return;

        Vector3 fruitWorldPos = _currentFruit.transform.position;
        _currentFruit.transform.SetParent(_fruitsContainer, true);
        _currentFruit.transform.position = fruitWorldPos;
        _currentFruit.Drop();

        // Reset
        _currentFruit = null;
        _canDrop = false;
        _dropTimer = _dropCooldown;

        // Préparer le prochain fruit
        _nextFruitData = GetRandomFruitData();
        UpdateNextFruitPreview();
    }

    /// <summary>
    /// Spawn le prochain fruit sur le dropper
    /// </summary>
    private void SpawnNextFruit()
    {
        if (_nextFruitData == null || _nextFruitData.prefab == null)
        {
            Debug.LogError("[FruitDropper] Impossible de spawner: FruitData ou prefab manquant!");
            return;
        }

        // Position de spawn
        Vector3 spawnPos = _fruitSpawnPoint != null ? _fruitSpawnPoint.position : transform.position;

        // Créer le fruit SANS parent pour éviter les interférences physiques
        GameObject fruitObj = Instantiate(_nextFruitData.prefab, spawnPos, Quaternion.identity);
        _currentFruit = fruitObj.GetComponent<Fruit>();

        if (_currentFruit != null)
        {
            _currentFruit.Initialize(_nextFruitData);
            _currentFruit.Freeze(); // Empêche le fruit de tomber et change le layer
        }
    }

    /// <summary>
    /// Obtient un FruitData aléatoire (parmi les petits fruits)
    /// </summary>
    private FruitData GetRandomFruitData()
    {
        FruitData[] fruits = null;
        
        // Utiliser le GameManager si disponible
        if (GameManager.Instance != null && GameManager.Instance.FruitDataList != null && GameManager.Instance.FruitDataList.Length > 0)
        {
            fruits = GameManager.Instance.FruitDataList;
        }
        // Sinon utiliser la liste locale
        else if (_localFruitDataList != null && _localFruitDataList.Length > 0)
        {
            fruits = _localFruitDataList;
            Debug.Log("[FruitDropper] Utilisation de la liste locale de fruits");
        }
        
        if (fruits == null || fruits.Length == 0)
        {
            Debug.LogError("[FruitDropper] Aucune liste de fruits configurée! Ajoutez des FruitData dans 'Local Fruit Data List' ou configurez le GameManager.");
            return null;
        }
        
        int maxIndex = Mathf.Min(_maxRandomFruitIndex, fruits.Length);
        if (maxIndex <= 0) maxIndex = 1;
        
        return fruits[Random.Range(0, maxIndex)];
    }

    /// <summary>
    /// Met à jour l'aperçu du prochain fruit
    /// </summary>
    private void UpdateNextFruitPreview()
    {
        // Détruire l'ancien aperçu
        if (_nextFruitPreview != null)
        {
            Destroy(_nextFruitPreview);
        }

        // Créer le nouvel aperçu si on a un point de preview et un fruit
        if (_nextFruitPreviewPoint != null && _nextFruitData != null && _nextFruitData.prefab != null)
        {
            _nextFruitPreview = Instantiate(_nextFruitData.prefab, _nextFruitPreviewPoint.position, Quaternion.identity, _nextFruitPreviewPoint);
            
            // Désactiver la physique et les collisions sur le preview
            Rigidbody2D rb = _nextFruitPreview.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;
            
            Collider2D col = _nextFruitPreview.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            // Optionnel: rendre le preview semi-transparent
            SpriteRenderer sr = _nextFruitPreview.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 0.7f;
                sr.color = c;
            }
        }
    }

    /// <summary>
    /// Appelé quand le jeu est game over
    /// </summary>
    public void OnGameOver()
    {
        _canDrop = false;
        
        // Détruire le fruit actuel s'il existe
        if (_currentFruit != null)
        {
            Destroy(_currentFruit.gameObject);
            _currentFruit = null;
        }

        // Détruire le preview
        if (_nextFruitPreview != null)
        {
            Destroy(_nextFruitPreview);
        }
    }

    /// <summary>
    /// Réinitialise le dropper pour une nouvelle partie
    /// </summary>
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
