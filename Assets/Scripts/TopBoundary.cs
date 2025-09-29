using UnityEngine;

public class TopBoundary : MonoBehaviour
{
    // This script is attached to the top boundary trigger that detects game over
    // The actual game over logic is handled in the Fruit script
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fruit fruit = collision.GetComponent<Fruit>();
        if (fruit != null && fruit.HasDropped())
        {
            Debug.Log($"Fruit {fruit.GetFruitType()} touching top boundary!");
        }
    }
}
