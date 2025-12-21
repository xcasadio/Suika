using UnityEngine;

[CreateAssetMenu(fileName = "FruitData", menuName = "Suika/Fruit Data")]
public class FruitData : ScriptableObject
{
    [Header("Fruit Properties")]
    public string fruitName;
    public int score;
    public float size = 1f;
    
    [Header("References")]
    public GameObject prefab;
    public FruitData nextFruit; // Fruit after merging
    
    [Header("Visuals")]
    public Sprite sprite;
    public Color color = Color.white;
}
