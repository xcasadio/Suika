using UnityEngine;

[CreateAssetMenu(fileName = "FruitConfig", menuName = "Suika/Fruit Configuration")]
public class FruitConfig : ScriptableObject
{
    [System.Serializable]
    public class FruitData
    {
        public Fruit.FruitType type;
        public Sprite sprite;
        public Color color = Color.white;
        public float scale = 1f;
        public int score;
    }

    [Header("Fruit Data")]
    public FruitData[] fruitsData = new FruitData[9];

    [Header("Physics")]
    public PhysicsMaterial2D fruitPhysicsMaterial;
    public float defaultBounciness = 0.3f;
    public float defaultFriction = 0.4f;

    public FruitData GetFruitData(Fruit.FruitType type)
    {
        foreach (var data in fruitsData)
        {
            if (data.type == type)
                return data;
        }
        return null;
    }

    public FruitData GetFruitData(int index)
    {
        if (index >= 0 && index < fruitsData.Length)
            return fruitsData[index];
        return null;
    }
}
