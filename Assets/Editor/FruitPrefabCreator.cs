using UnityEngine;
using UnityEditor;
using System.IO;

public class FruitPrefabCreator : EditorWindow
{
    private string prefabPath = "Assets/Objects/Fruits/Prefabs/";
    private PhysicsMaterial2D physicsMaterial;

    // Fruit configurations
    private readonly FruitData[] fruitConfigs = new FruitData[]
    {
        new FruitData("Cherry", new Color(1f, 0f, 0f), 0.3f, 0.5f),
        new FruitData("Strawberry", new Color(1f, 0.2f, 0.2f), 0.4f, 0.6f),
        new FruitData("Raspberry", new Color(0.8f, 0f, 0.4f), 0.5f, 0.7f),
        new FruitData("Orange", new Color(1f, 0.5f, 0f), 0.6f, 0.8f),
        new FruitData("Apple", new Color(1f, 0.8f, 0f), 0.7f, 0.9f),
        new FruitData("Apricot", new Color(1f, 0.6f, 0.2f), 0.8f, 1.0f),
        new FruitData("Grapefruit", new Color(1f, 0.9f, 0.3f), 0.9f, 1.1f),
        new FruitData("HoneydewMelon", new Color(0.7f, 1f, 0.3f), 1.0f, 1.3f),
        new FruitData("WaterMelon", new Color(0.1f, 0.8f, 0.1f), 1.2f, 1.5f)
    };

    [System.Serializable]
    private class FruitData
    {
        public string name;
        public Color color;
        public float scale;
        public float mass;

        public FruitData(string name, Color color, float scale, float mass)
        {
            this.name = name;
            this.color = color;
            this.scale = scale;
            this.mass = mass;
        }
    }

    [MenuItem("Suika/Fruit Prefab Creator")]
    public static void ShowWindow()
    {
        GetWindow<FruitPrefabCreator>("Fruit Prefab Creator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Fruit Prefab Creator", EditorStyles.boldLabel);
        GUILayout.Space(10);

        prefabPath = EditorGUILayout.TextField("Prefab Path:", prefabPath);
        physicsMaterial = (PhysicsMaterial2D)EditorGUILayout.ObjectField("Physics Material:", physicsMaterial, typeof(PhysicsMaterial2D), false);

        GUILayout.Space(10);

        if (GUILayout.Button("Create All Fruit Prefabs", GUILayout.Height(40)))
        {
            CreateAllFruitPrefabs();
        }

        GUILayout.Space(20);
        GUILayout.Label("Individual Fruits:", EditorStyles.boldLabel);

        foreach (var config in fruitConfigs)
        {
            if (GUILayout.Button($"Create {config.name}"))
            {
                CreateFruitPrefab(config);
            }
        }
    }

    private void CreateAllFruitPrefabs()
    {
        if (!Directory.Exists(prefabPath))
        {
            Directory.CreateDirectory(prefabPath);
        }

        foreach (var config in fruitConfigs)
        {
            CreateFruitPrefab(config);
        }

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Success", "All fruit prefabs created successfully!", "OK");
    }

    private void CreateFruitPrefab(FruitData config)
    {
        // Create the GameObject
        GameObject fruitObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fruitObj.name = config.name;

        // Remove the 3D collider (we'll use 2D)
        DestroyImmediate(fruitObj.GetComponent<Collider>());

        // Set scale
        fruitObj.transform.localScale = Vector3.one * config.scale;

        // Setup SpriteRenderer (convert MeshRenderer to SpriteRenderer)
        DestroyImmediate(fruitObj.GetComponent<MeshRenderer>());
        DestroyImmediate(fruitObj.GetComponent<MeshFilter>());

        var spriteRenderer = fruitObj.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        spriteRenderer.color = config.color;

        // Add Rigidbody2D
        var rb = fruitObj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.mass = config.mass;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Add CircleCollider2D
        var collider = fruitObj.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        if (physicsMaterial != null)
        {
            collider.sharedMaterial = physicsMaterial;
        }

        // Add Fruit script
        var fruitScript = fruitObj.AddComponent<Fruit>();
        
        // Set the fruit type using reflection
        var typeField = typeof(Fruit).GetField("_type", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (typeField != null)
        {
            int typeIndex = System.Array.IndexOf(fruitConfigs, config);
            typeField.SetValue(fruitScript, (Fruit.FruitType)typeIndex);
        }

        // Create prefab
        string localPath = $"{prefabPath}{config.name}.prefab";
        
        // Delete existing prefab if it exists
        if (File.Exists(localPath))
        {
            AssetDatabase.DeleteAsset(localPath);
        }

        PrefabUtility.SaveAsPrefabAsset(fruitObj, localPath);
        DestroyImmediate(fruitObj);

        Debug.Log($"Created prefab: {localPath}");
    }
}
