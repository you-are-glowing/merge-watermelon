using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Merge Watermelon/Fruit Config", fileName = "FruitConfig")]
public class FruitConfig : ScriptableObject
{
    public Fruit fruitPrefab;
    public List<FruitDefinition> fruits = new List<FruitDefinition>();

    public int Count => fruits == null ? 0 : fruits.Count;
    public int MaxLevel => Mathf.Max(0, Count - 1);

    public FruitDefinition GetDefinition(int level)
    {
        if (fruits == null || fruits.Count == 0)
        {
            return null;
        }

        return fruits[Mathf.Clamp(level, 0, fruits.Count - 1)];
    }

    public Sprite GetSprite(int level)
    {
        FruitDefinition definition = GetDefinition(level);
        return definition == null ? null : definition.sprite;
    }

    public Fruit CreateFruit(int level, Vector3 position, Transform parent, MergeController mergeController, bool startHeld)
    {
        if (fruitPrefab == null)
        {
            Debug.LogError("FruitConfig is missing the fruit prefab.");
            return null;
        }

        FruitDefinition definition = GetDefinition(level);
        if (definition == null)
        {
            Debug.LogError("FruitConfig has no fruit definitions.");
            return null;
        }

        Fruit fruit = Instantiate(fruitPrefab, position, Quaternion.identity, parent);
        fruit.Initialize(level, definition, mergeController);
        fruit.SetHeld(startHeld);
        return fruit;
    }
}
