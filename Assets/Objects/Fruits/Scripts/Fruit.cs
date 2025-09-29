using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField]
    private FruitType _type;

    [SerializeField]
    private int _score;

    [Header("Merge Settings")]
    [SerializeField] private float mergeDelay = 0.1f;
    [SerializeField] private GameObject mergeEffectPrefab;

    private bool isMerging = false;
    private bool isTouchingTopBar = false;
    private Rigidbody2D rb;
    private bool hasDropped = false;

    public enum FruitType
    {
        Cherry = 0,
        Strawberry = 1,
        Raspberry = 2,
        Orange = 3,
        Apple = 4,
        Apricot = 5,
        Grapefruit = 6,
        HoneydewMelon = 7,
        WaterMelon = 8
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    public void Drop()
    {
        if (!hasDropped && rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            hasDropped = true;
            
            // Play drop sound
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayDropSound();
        }
    }

    public bool HasDropped()
    {
        return hasDropped;
    }

    public FruitType GetFruitType()
    {
        return _type;
    }

    public void SetFruitType(FruitType type)
    {
        _type = type;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("TopBoundary") && hasDropped)
        {
            isTouchingTopBar = true;
            StartCoroutine(WaitForGameOver());
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("TopBoundary") && hasDropped)
        {
            isTouchingTopBar = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("TopBoundary"))
        {
            isTouchingTopBar = false;
        }
    }

    private IEnumerator WaitForGameOver()
    {
        yield return new WaitForSeconds(2f);
        
        if (isTouchingTopBar && hasDropped)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerging || !hasDropped) return;

        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        
        if (otherFruit != null && 
            otherFruit._type == _type && 
            !otherFruit.isMerging && 
            otherFruit.hasDropped &&
            _type != FruitType.WaterMelon &&
            gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
        {
            StartCoroutine(MergeFruits(otherFruit));
        }
    }

    private IEnumerator MergeFruits(Fruit otherFruit)
    {
        isMerging = true;
        otherFruit.isMerging = true;

        Vector3 mergePosition = (transform.position + otherFruit.transform.position) / 2f;

        // Play merge sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMergeSound((int)_type);

        yield return new WaitForSeconds(mergeDelay);

        if (GameManager.Instance != null)
        {
            int nextFruitIndex = (int)_type + 1;
            GameManager.Instance.InstantiateFruit(mergePosition, nextFruitIndex);
            GameManager.Instance.AddScore((int)_type);
        }

        if (mergeEffectPrefab != null)
        {
            Instantiate(mergeEffectPrefab, mergePosition, Quaternion.identity);
        }

        Destroy(otherFruit.gameObject);
        Destroy(gameObject);
    }
}