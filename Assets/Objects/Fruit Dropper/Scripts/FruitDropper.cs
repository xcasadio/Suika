using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class FruitDropper : MonoBehaviour
{
    [Header("Input")]
    private PlayerInput _playerInput;
    private InputAction _move;
    private InputAction _drop;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float leftBoundary = -2.5f;
    [SerializeField] private float rightBoundary = 2.5f;

    [Header("Fruit Settings")]
    [SerializeField] private GameObject[] spawnableFruitPrefabs; // Only first few fruits can be spawned
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnDelay = 0.5f;

    [Header("Preview")]
    [SerializeField] private SpriteRenderer previewRenderer;

    private GameObject currentFruit;
    private bool canDrop = true;
    private bool isMoving = false;

    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _move = _playerInput.actions.FindAction("Move");
        _drop = _playerInput.actions.FindAction("Drop");
        
        _drop.performed += OnDropPerformed;
        
        _playerInput.ActivateInput();
        
        SpawnNewFruit();
    }

    void OnDestroy()
    {
        if (_drop != null)
            _drop.performed -= OnDropPerformed;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver())
            return;

        HandleMovement();
    }

    private void HandleMovement()
    {
        var moveValue = _move.ReadValue<Vector2>();
        
        if (moveValue.x != 0f && currentFruit != null)
        {
            float newX = transform.position.x + moveValue.x * moveSpeed * Time.deltaTime;
            newX = Mathf.Clamp(newX, leftBoundary, rightBoundary);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            
            if (currentFruit != null)
            {
                currentFruit.transform.position = spawnPoint.position;
            }
        }
    }

    private void OnDropPerformed(InputAction.CallbackContext context)
    {
        if (canDrop && currentFruit != null)
        {
            DropFruit();
        }
    }

    private void DropFruit()
    {
        if (currentFruit == null || !canDrop) return;
        
        Fruit fruit = currentFruit.GetComponent<Fruit>();
        if (fruit != null)
        {
            fruit.Drop();
        }

        currentFruit = null;
        canDrop = false;

        StartCoroutine(SpawnNextFruit());
    }

    private IEnumerator SpawnNextFruit()
    {
        yield return new WaitForSeconds(spawnDelay);
        
        if (GameManager.Instance == null || !GameManager.Instance.IsGameOver())
        {
            SpawnNewFruit();
        }
    }

    private void SpawnNewFruit()
    {
        if (spawnableFruitPrefabs == null || spawnableFruitPrefabs.Length == 0)
        {
            Debug.LogError("No spawnable fruit prefabs assigned!");
            return;
        }

        // Randomly select from the first few fruit types (typically 0-4)
        int randomIndex = Random.Range(0, Mathf.Min(5, spawnableFruitPrefabs.Length));
        
        if (spawnableFruitPrefabs[randomIndex] == null)
        {
            Debug.LogError($"Fruit prefab at index {randomIndex} is null!");
            return;
        }

        currentFruit = Instantiate(spawnableFruitPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
        currentFruit.transform.SetParent(transform);
        
        canDrop = true;
    }

    public GameObject GetCurrentFruit()
    {
        return currentFruit;
    }

    public bool CanDrop()
    {
        return canDrop;
    }
}
