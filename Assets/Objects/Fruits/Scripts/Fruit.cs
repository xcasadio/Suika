using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Fruit Data")]
    [SerializeField] private FruitData _fruitData;
    
    [Header("State")]
    [SerializeField] private bool _hasBeenDropped = false;
    [SerializeField] private bool _isMerging = false;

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
        
        // Layer par défaut pour les collisions
        gameObject.layer = LayerMask.NameToLayer(DEFAULT_LAYER);
        
        // Activer le collider
        if (_collider != null)
        {
            _collider.enabled = true;
        }
        
        // Activer la physique et réveiller le Rigidbody
        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            _rigidbody.WakeUp();
            // Petit impulse vers le bas pour s'assurer qu'il tombe
            _rigidbody.AddForce(Vector2.down * 0.1f, ForceMode2D.Impulse);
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
        Debug.Log($"[Fruit] Collision entre {gameObject.name} et {collision.gameObject.name}");
        
        // Ne pas fusionner si déjà en cours de fusion
        if (_isMerging)
        {
            Debug.Log("[Fruit] Annulé: déjà en fusion");
            return;
        }
        
        // Ne pas fusionner si pas encore lâché
        if (!_hasBeenDropped)
        {
            Debug.Log("[Fruit] Annulé: pas encore lâché");
            return;
        }

        // Vérifie si c'est un autre fruit
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null)
        {
            Debug.Log("[Fruit] Annulé: l'autre objet n'est pas un Fruit");
            return;
        }

        // Vérifie que l'autre fruit n'est pas en fusion
        if (otherFruit._isMerging)
        {
            Debug.Log("[Fruit] Annulé: l'autre fruit est en fusion");
            return;
        }

        // Vérifie que les deux fruits ont les mêmes données
        if (_fruitData == null || otherFruit._fruitData == null)
        {
            Debug.Log($"[Fruit] Annulé: FruitData null (this: {_fruitData}, other: {otherFruit._fruitData})");
            return;
        }
        
        // Comparer par nom car les références ScriptableObject peuvent différer
        if (_fruitData.name != otherFruit._fruitData.name)
        {
            Debug.Log($"[Fruit] Annulé: types différents ({_fruitData.name} vs {otherFruit._fruitData.name})");
            return;
        }

        // Vérifie qu'il y a un fruit suivant (pas de fusion pour la pastèque)
        if (_fruitData.nextFruit == null)
        {
            Debug.Log("[Fruit] Annulé: pas de fruit suivant (c'est la pastèque)");
            return;
        }

        // Un seul fruit gère la fusion (celui avec le plus petit InstanceID)
        if (gameObject.GetInstanceID() > collision.gameObject.GetInstanceID())
        {
            Debug.Log("[Fruit] Annulé: l'autre fruit gère la fusion");
            return;
        }

        Debug.Log($"[Fruit] FUSION! {_fruitData.name} -> {_fruitData.nextFruit.name}");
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
                Debug.Log($"[Fruit] Spawn du nouveau fruit: {nextFruit.name} à {mergePosition}");
                Fruit newFruit = GameManager.Instance.SpawnMergedFruit(nextFruit, mergePosition);
                if (newFruit != null)
                {
                    newFruit.ActivateAfterMerge();
                    Debug.Log($"[Fruit] Nouveau fruit créé avec succès!");
                }
                else
                {
                    Debug.LogError("[Fruit] SpawnMergedFruit a retourné null!");
                }
            }
            else
            {
                Debug.LogError($"[Fruit] nextFruit ou prefab null! nextFruit={nextFruit}, prefab={nextFruit?.prefab}");
            }
        }
        else
        {
            Debug.LogWarning("[Fruit] GameManager.Instance est NULL! Création directe du fruit...");
            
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
        // Vérifier si c'est la ligne de game over
        if (!_hasBeenDropped) return;
        if (_isMerging) return;
        
        if (collision.CompareTag("GameOverLine"))
        {
            // TODO: Implémenter un délai avant game over
            // GameManager.Instance?.TriggerGameOver();
        }
    }
}