using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Fruit Data")]
    [SerializeField] private FruitData _fruitData;
    
    [Header("State")]
    [SerializeField] private bool _hasBeenDropped = false;
    [SerializeField] private bool _isMerging = false;
    
    [Header("Game Over Settings")]
    [SerializeField] private float _gameOverDelay = 2f; // Temps dans la zone avant game over
    [SerializeField] private float _immunityAfterDrop = 1f; // Immunité après avoir été lâché
    
    private float _timeInGameOverZone = 0f;
    private float _timeSinceDropped = 0f;

    // Propriétés publiques
    public FruitData FruitData => _fruitData;
    public bool HasBeenDropped => _hasBeenDropped;
    public bool IsMerging => _isMerging;

    // Composants cachés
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
        // Appliquer les visuels si FruitData est assigné
        if (_fruitData != null)
        {
            ApplyFruitData();
        }
    }

    private void Update()
    {
        // Compter le temps depuis le drop
        if (_hasBeenDropped)
        {
            _timeSinceDropped += Time.deltaTime;
        }
    }

    /// <summary>
    /// Initialise le fruit avec ses données
    /// </summary>
    public void Initialize(FruitData data)
    {
        _fruitData = data;
        ApplyFruitData();
    }

    /// <summary>
    /// Applique les données visuelles du fruit
    /// </summary>
    private void ApplyFruitData()
    {
        if (_fruitData == null) return;

        // Appliquer le sprite si disponible
        if (_spriteRenderer != null && _fruitData.sprite != null)
        {
            _spriteRenderer.sprite = _fruitData.sprite;
            _spriteRenderer.color = _fruitData.color;
        }

        // Appliquer la taille
        transform.localScale = Vector3.one * _fruitData.size;
    }

    // Layer names
    private const string HELD_FRUIT_LAYER = "HeldFruit";
    private const string DEFAULT_LAYER = "Default";
    
    /// <summary>
    /// Active le fruit après une fusion (pas de freeze, directement actif)
    /// </summary>
    public void ActivateAfterMerge()
    {
        _hasBeenDropped = true;
        _isMerging = false;
        _timeSinceDropped = 0f; // Reset pour l'immunité game over
        
        // Layer par défaut pour les collisions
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
    
    private System.Collections.IEnumerator EnableColliderDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (_collider != null)
        {
            _collider.enabled = true;
        }
    }
    
    /// <summary>
    /// Appelé quand le fruit est lâché par le dropper
    /// </summary>
    public void Drop()
    {
        _hasBeenDropped = true;
        
        // Remettre le layer par défaut pour les collisions
        gameObject.layer = LayerMask.NameToLayer(DEFAULT_LAYER);
        
        // Réactiver le collider
        if (_collider != null)
        {
            _collider.enabled = true;
        }
        
        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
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
        // Ne pas fusionner si déjà en cours de fusion
        if (_isMerging) return;
        
        // Ne pas fusionner si pas encore lâché
        if (!_hasBeenDropped) return;

        // Vérifie si c'est un autre fruit
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null) return;

        // Vérifie que l'autre fruit n'est pas en fusion
        if (otherFruit._isMerging) return;

        // Vérifie que les deux fruits ont les mêmes données
        if (_fruitData == null || otherFruit._fruitData == null) return;
        
        // Comparer par nom car les références ScriptableObject peuvent différer
        if (_fruitData.name != otherFruit._fruitData.name) return;

        // Vérifie qu'il y a un fruit suivant (pas de fusion pour la pastèque)
        if (_fruitData.nextFruit == null) return;

        // Un seul fruit gère la fusion (celui avec le plus petit InstanceID)
        if (gameObject.GetInstanceID() > collision.gameObject.GetInstanceID()) return;

        // Lancer la fusion !
        StartCoroutine(MergeFruits(otherFruit));
    }

    /// <summary>
    /// Coroutine de fusion de deux fruits
    /// </summary>
    private IEnumerator MergeFruits(Fruit otherFruit)
    {
        // Marquer les deux fruits comme en fusion
        _isMerging = true;
        otherFruit._isMerging = true;

        // Désactiver la physique des deux fruits
        if (_rigidbody != null) _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        if (otherFruit._rigidbody != null) otherFruit._rigidbody.bodyType = RigidbodyType2D.Kinematic;

        // Désactiver les colliders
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
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(_fruitData.score);
            
            // Créer le nouveau fruit via GameManager
            if (nextFruit != null && nextFruit.prefab != null)
            {
                Fruit newFruit = GameManager.Instance.SpawnMergedFruit(nextFruit, mergePosition);
                if (newFruit != null)
                {
                    newFruit.ActivateAfterMerge();
                }
            }
        }
        else
        {
            // Fallback: créer le fruit directement sans GameManager
            if (nextFruit != null && nextFruit.prefab != null)
            {
                GameObject newFruitObj = Instantiate(nextFruit.prefab, mergePosition, Quaternion.identity);
                Fruit newFruit = newFruitObj.GetComponent<Fruit>();
                if (newFruit != null)
                {
                    newFruit.Initialize(nextFruit);
                    newFruit.ActivateAfterMerge();
                    Debug.Log($"[Fruit] Fruit créé en fallback: {nextFruit.name}");
                }
            }
        }

        // Détruire les deux fruits originaux
        Destroy(otherFruit.gameObject);
        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_hasBeenDropped) return;
        if (_isMerging) return;
        
        // Immunité temporaire après avoir été lâché
        if (_timeSinceDropped < _immunityAfterDrop) return;
        
        if (collision.CompareTag("GameOverLine"))
        {
            _timeInGameOverZone += Time.deltaTime;
            
            // Game over seulement après un délai
            if (_timeInGameOverZone >= _gameOverDelay)
            {
                GameManager.Instance?.TriggerGameOver();
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Reset le timer si le fruit sort de la zone
        if (collision.CompareTag("GameOverLine"))
        {
            _timeInGameOverZone = 0f;
        }
    }
}