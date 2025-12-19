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

    /// <summary>
    /// Appelé quand le fruit est lâché par le dropper
    /// </summary>
    public void Drop()
    {
        _hasBeenDropped = true;
        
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
        if (_fruitData != otherFruit._fruitData) return;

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

        // Ajouter le score
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(_fruitData.score);
            
            // Créer le nouveau fruit
            FruitData nextFruit = _fruitData.nextFruit;
            if (nextFruit != null)
            {
                Fruit newFruit = GameManager.Instance.SpawnMergedFruit(nextFruit, mergePosition);
                if (newFruit != null)
                {
                    newFruit._hasBeenDropped = true; // Le fruit fusionné est déjà actif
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