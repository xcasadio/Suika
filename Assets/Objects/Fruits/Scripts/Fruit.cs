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

    [Header("Animation Settings")]
    [SerializeField] private float _mergeShrinkDuration = 0.15f;
    [SerializeField] private float _spawnBounceDuration = 0.25f;
    [SerializeField] private float _appearDuration = 0.2f;

    private float _timeInGameOverZone = 0f;
    private float _timeSinceDropped = 0f;
    private Coroutine _spawnAnimCoroutine;
    private bool _hasLanded = false;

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

        // Commencer invisible pour le bounce
        transform.localScale = Vector3.zero;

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

        // Animation de pop bounce
        StartCoroutine(PlaySpawnBounce(_fruitData.size, _spawnBounceDuration, AnimationHelper.BounceOut));
    }

    /// <summary>
    /// Animation d'apparition au dropper (scale de 0 a taille cible avec easing)
    /// </summary>
    public void PlayAppearAnimation()
    {
        if (_fruitData == null) return;
        _spawnAnimCoroutine = StartCoroutine(PlaySpawnBounce(_fruitData.size, _appearDuration, AnimationHelper.EaseOutBack));
    }

    /// <summary>
    /// Annule l'animation de spawn et force le scale final
    /// </summary>
    public void CancelSpawnAnimation()
    {
        if (_spawnAnimCoroutine != null)
        {
            StopCoroutine(_spawnAnimCoroutine);
            _spawnAnimCoroutine = null;
        }
        if (_fruitData != null)
        {
            transform.localScale = Vector3.one * _fruitData.size;
        }
    }

    private IEnumerator PlaySpawnBounce(float targetSize, float duration, AnimationCurve curve)
    {
        transform.localScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = curve.Evaluate(t) * targetSize;
            transform.localScale = Vector3.one * scale;
            yield return null;
        }

        transform.localScale = Vector3.one * targetSize;
        _spawnAnimCoroutine = null;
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

        // Annuler l'animation de spawn si elle est en cours
        CancelSpawnAnimation();

        gameObject.layer = LayerMask.NameToLayer(DEFAULT_LAYER);

        if (_collider != null)
        {
            _collider.enabled = true;
        }

        if (_rigidbody != null)
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        // Squash-stretch au moment du drop
        StartCoroutine(PlayDropSquash());
    }

    private IEnumerator PlayDropSquash()
    {
        if (_fruitData == null) yield break;

        float size = _fruitData.size;

        // Squash : etire horizontalement, compresse verticalement
        float squashDuration = 0.05f;
        float elapsed = 0f;
        while (elapsed < squashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / squashDuration);
            float sx = Mathf.Lerp(1f, 1.15f, t) * size;
            float sy = Mathf.Lerp(1f, 0.85f, t) * size;
            transform.localScale = new Vector3(sx, sy, size);
            yield return null;
        }

        // Retour a la normale
        float stretchDuration = 0.1f;
        elapsed = 0f;
        while (elapsed < stretchDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / stretchDuration);
            float sx = Mathf.Lerp(1.15f, 1f, t) * size;
            float sy = Mathf.Lerp(0.85f, 1f, t) * size;
            transform.localScale = new Vector3(sx, sy, size);
            yield return null;
        }

        transform.localScale = Vector3.one * size;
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

        // Squash d'atterrissage (premier impact significatif)
        if (!_hasLanded)
        {
            float impactVelocity = collision.relativeVelocity.magnitude;
            if (impactVelocity > 1.5f)
            {
                _hasLanded = true;
                StartCoroutine(PlayLandingSquash(Mathf.Clamp01(impactVelocity * 0.08f)));
            }
        }

        // Merge detection
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null) return;

        if (otherFruit._isMerging) return;

        if (_fruitData == null || otherFruit._fruitData == null) return;

        if (_fruitData.name != otherFruit._fruitData.name) return;

        if (_fruitData.nextFruit == null) return;

        if (gameObject.GetInstanceID() > collision.gameObject.GetInstanceID()) return;

        StartCoroutine(MergeFruits(otherFruit));
    }

    private IEnumerator PlayLandingSquash(float intensity)
    {
        if (_fruitData == null) yield break;

        float size = _fruitData.size;
        float squashX = 1f + 0.2f * intensity;
        float squashY = 1f - 0.2f * intensity;

        // Squash
        float squashDuration = 0.06f;
        float elapsed = 0f;
        while (elapsed < squashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / squashDuration);
            float sx = Mathf.Lerp(1f, squashX, t) * size;
            float sy = Mathf.Lerp(1f, squashY, t) * size;
            transform.localScale = new Vector3(sx, sy, size);
            yield return null;
        }

        // Retour elastique
        float returnDuration = 0.12f;
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration);
            float bounce = AnimationHelper.BounceOut.Evaluate(t);
            float sx = Mathf.Lerp(squashX, 1f, bounce) * size;
            float sy = Mathf.Lerp(squashY, 1f, bounce) * size;
            transform.localScale = new Vector3(sx, sy, size);
            yield return null;
        }

        transform.localScale = Vector3.one * size;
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

        // Animation de fusion avec easing accelere
        float elapsed = 0f;
        Vector3 startPos1 = transform.position;
        Vector3 startPos2 = otherFruit.transform.position;

        while (elapsed < _mergeShrinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _mergeShrinkDuration);
            float easedT = AnimationHelper.EaseInQuad.Evaluate(t);

            transform.position = Vector3.Lerp(startPos1, mergePosition, easedT);
            otherFruit.transform.position = Vector3.Lerp(startPos2, mergePosition, easedT);

            // Shrink accelere
            float scale = Mathf.Lerp(1f, 0f, easedT);
            transform.localScale = Vector3.one * _fruitData.size * scale;
            otherFruit.transform.localScale = Vector3.one * _fruitData.size * scale;

            yield return null;
        }

        // VFX et audio de merge
        MergeVFX.PlayMergeBurst(mergePosition, _fruitData.color, _fruitData.size);
        ScreenShake.Shake(_fruitData.size * 0.02f, 0.15f);
        AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateMergeSound(_fruitData.size));

        // Ajouter le score et créer le nouveau fruit
        FruitData nextFruit = _fruitData.nextFruit;
        BaseGameManager gameManager = GetGameManager();
        
        if (gameManager != null)
        {
            gameManager.AddScore(_playerNumber, _fruitData.score);
            FloatingScorePopup.Show(mergePosition, _fruitData.score, _fruitData.color);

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