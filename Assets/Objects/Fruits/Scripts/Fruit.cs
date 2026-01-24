using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Fruit Data")]
    [SerializeField] private FruitData _fruitData;
    [SerializeField] private int _playerNumber = 1; // Numéro du joueur (1 ou 2)
    
    [Header("State")]
    [SerializeField] private bool _hasBeenDropped = false;
    [SerializeField] private bool _isMerging = false;
    
    [Header("Game Over Settings")]
    [SerializeField] private float _gameOverDelay = 2f; // Temps dans la zone avant game over
    [SerializeField] private float _immunityAfterDrop = 1f; // Immunité après avoir été lâché
    
    private float _timeInGameOverZone = 0f;
    private float _timeSinceDropped = 0f;

    public FruitData FruitData => _fruitData;
    public bool HasBeenDropped => _hasBeenDropped;
    public bool IsMerging => _isMerging;

    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (_fruitData != null)
        {
            ApplyFruitData();
        }
    }

    private void Update()
    {
        if (_hasBeenDropped)
        {
            _timeSinceDropped += Time.deltaTime;
        }
    }

    public void Initialize(FruitData data, int playerNumber = 1)
    {
        _fruitData = data;
        _playerNumber = playerNumber;
        ApplyFruitData();
    }

    private void ApplyFruitData()
    {
        if (_fruitData == null) return;

        if (_spriteRenderer != null && _fruitData.sprite != null)
        {
            _spriteRenderer.sprite = _fruitData.sprite;
            _spriteRenderer.color = _fruitData.color;
        }

        transform.localScale = Vector3.one * _fruitData.size;
    }

    //physics
    private const string HELD_FRUIT_LAYER = "HeldFruit";
    private const string DEFAULT_LAYER = "Default";
    
    public void ActivateAfterMerge()
    {
        _hasBeenDropped = true;
        _isMerging = false;
        _timeSinceDropped = 0f; // Reset pour l'immunité game over
        
        gameObject.layer = LayerMask.NameToLayer(DEFAULT_LAYER);
        
        // Activer la physique AVANT le collider pour éviter les chevauchements
        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            _rigidbody.WakeUp();
            
            // Force vers le haut pour pousser le fruit hors des autres
            _rigidbody.AddForce(Vector2.up * 2f, ForceMode2D.Impulse);
        }
        
        // Activer le collider après un court délai pour laisser la physique se stabiliser
        StartCoroutine(EnableColliderDelayed(0.05f));
    }
    
    private IEnumerator EnableColliderDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (_collider != null)
        {
            _collider.enabled = true;
        }
    }
    
    public void Drop()
    {
        _hasBeenDropped = true;
        
        gameObject.layer = LayerMask.NameToLayer(DEFAULT_LAYER);
        
        if (_collider != null)
        {
            _collider.enabled = true;
        }
        
        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            Debug.Log($"[Fruit] Dropped! Player: {_playerNumber}, Position: {transform.position}, Velocity: {_rigidbody.linearVelocity}, GravityScale: {_rigidbody.gravityScale}");
        }
    }

    /// <summary>
    /// Gèle le fruit avant qu'il soit lâché
    /// </summary>
    public void Freeze()
    {
        _hasBeenDropped = false;
        
        // Changer le layer pour éviter les collisions avec le dropper
        gameObject.layer = LayerMask.NameToLayer(HELD_FRUIT_LAYER);
        
        // Réactiver le collider (le layer empêche les collisions indésirables)
        if (_collider != null)
        {
            _collider.enabled = true;
        }
        
        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.angularVelocity = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isMerging) return;
        if (!_hasBeenDropped) return;

        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null) return;

        if (otherFruit._isMerging) return;

        if (_fruitData == null || otherFruit._fruitData == null) return;
        
        if (_fruitData.name != otherFruit._fruitData.name) return;

        if (_fruitData.nextFruit == null) return;

        if (gameObject.GetInstanceID() > collision.gameObject.GetInstanceID()) return;

        StartCoroutine(MergeFruits(otherFruit));
    }

    private IEnumerator MergeFruits(Fruit otherFruit)
    {
        _isMerging = true;
        otherFruit._isMerging = true;

        if (_rigidbody != null) _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        if (otherFruit._rigidbody != null) otherFruit._rigidbody.bodyType = RigidbodyType2D.Kinematic;

        if (_collider != null) _collider.enabled = false;
        if (otherFruit._collider != null) otherFruit._collider.enabled = false;

        // Calculer le point de fusion (milieu entre les deux fruits)
        Vector3 mergePosition = (transform.position + otherFruit.transform.position) / 2f;

        // Animation de fusion (optionnelle - les deux fruits se rapprochent)
        float mergeDuration = 0.1f;
        float elapsed = 0f;
        Vector3 startPos1 = transform.position;
        Vector3 startPos2 = otherFruit.transform.position;

        while (elapsed < mergeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / mergeDuration;
            
            transform.position = Vector3.Lerp(startPos1, mergePosition, t);
            otherFruit.transform.position = Vector3.Lerp(startPos2, mergePosition, t);
            
            // Effet de rétrécissement
            float scale = Mathf.Lerp(1f, 0.5f, t);
            transform.localScale = Vector3.one * _fruitData.size * scale;
            otherFruit.transform.localScale = Vector3.one * _fruitData.size * scale;
            
            yield return null;
        }

        // Ajouter le score et créer le nouveau fruit
        FruitData nextFruit = _fruitData.nextFruit;
        BaseGameManager gameManager = GetGameManager();
        
        if (gameManager != null)
        {
            gameManager.AddScore(_playerNumber, _fruitData.score);
            
            if (nextFruit != null && nextFruit.prefab != null)
            {
                Fruit newFruit = gameManager.SpawnMergedFruit(_playerNumber, nextFruit, mergePosition);
                if (newFruit != null)
                {
                    newFruit.ActivateAfterMerge();
                }
            }
        }
        else
        {
            Debug.LogWarning("[Fruit] Aucun GameManager trouvé pour la fusion!");
        }

        Destroy(otherFruit.gameObject);
        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_hasBeenDropped) return;
        if (_isMerging) return;
        if (_timeSinceDropped < _immunityAfterDrop) return;
        
        if (collision.CompareTag("GameOverLine"))
        {
            _timeInGameOverZone += Time.deltaTime;
            
            if (_timeInGameOverZone >= _gameOverDelay)
            {
                BaseGameManager gameManager = GetGameManager();
                gameManager?.TriggerGameOver(_playerNumber);
            }
        }
    }
    
    /// <summary>
    /// Retourne le BaseGameManager actif (SinglePlayer ou MultiPlayer)
    /// </summary>
    private BaseGameManager GetGameManager()
    {
        if (MultiPlayerGameManager.Instance != null)
            return MultiPlayerGameManager.Instance;
        
        if (SinglePlayerGameManager.Instance != null)
            return SinglePlayerGameManager.Instance;
        
        return null;
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("GameOverLine"))
        {
            _timeInGameOverZone = 0f;
        }
    }
}