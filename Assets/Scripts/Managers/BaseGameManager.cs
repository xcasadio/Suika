using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Classe de base abstraite contenant les fonctionnalités communes à tous les GameManagers
/// </summary>
public abstract class BaseGameManager : MonoBehaviour
{
    [Header("Fruit Data")]
    [Tooltip("Liste ordonnée des fruits du plus petit au plus grand")]
    [SerializeField] protected FruitData[] _fruitDataList;

    [Header("Settings")]
    [SerializeField] protected float _gameOverDelay = 2f;
    [SerializeField] protected string _gameOverSceneName = "gameover-scene";

    [Header("Events")]
    public UnityEvent<Fruit> OnFruitMerged;

    public FruitData[] FruitDataList => _fruitDataList;

    public abstract void RestartGame();

    public abstract Fruit SpawnMergedFruit(int playerNumber, FruitData fruitData, Vector3 position);
    public abstract void TriggerGameOver(int playerNumber);
    public abstract void AddScore(int playerNumber, int points);

    public Fruit SpawnMergedFruit(FruitData fruitData, Vector3 position, Transform parent, int playerNumber = 1)
    {
        GameObject newFruitObj = Instantiate(fruitData.prefab, position, Quaternion.identity, parent);
        Fruit newFruit = newFruitObj.GetComponent<Fruit>();

        if (newFruit != null)
        {
            newFruit.Initialize(fruitData, playerNumber);
            OnFruitMerged?.Invoke(newFruit);
        }

        return newFruit;
    }

    /// <summary>
    /// Retourne les données du fruit suivant dans la chaîne d'évolution
    /// </summary>
    public FruitData GetNextFruitData(FruitData currentFruit)
    {
        if (currentFruit == null || currentFruit.nextFruit == null)
            return null;

        return currentFruit.nextFruit;
    }

    /// <summary>
    /// Retourne un fruit aléatoire parmi les petits fruits
    /// </summary>
    public FruitData GetRandomSmallFruit(int maxIndex = 5)
    {
        if (_fruitDataList == null || _fruitDataList.Length == 0)
            return null;

        int clampedMax = Mathf.Min(maxIndex, _fruitDataList.Length);
        return _fruitDataList[Random.Range(0, clampedMax)];
    }
}
