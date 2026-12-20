using UnityEngine;
using UnityEngine.Events;

public class FoodSpawner : ClickSpawner
{
    [Header("What to spawn")]
    [SerializeField] private Food foodPrefab;
    [SerializeField] private float heightOffset = 0.1f;

    [Header("Limit")]
    [Tooltip("How many foods can the player spawn per round")]
    [SerializeField, Min(1)]private int maxFood = 20;

    [Header("Events")]
    public UnityEvent<Food> OnFoodSpawned;

    private int foodCount;

    public int MaxFood => maxFood;
    public int FoodLeft => maxFood - foodCount;

    protected override bool CanSpawn => FoodLeft>0;


    protected override void Spawn(Vector3 groundPoint)
    {
        if (foodPrefab == null)
        {
            Debug.LogWarning("Food prefab not assigned on FoodSpawner.", this);
            return;
        }

        Food food = Instantiate(foodPrefab, groundPoint + Vector3.up * heightOffset, Quaternion.identity);
        foodCount++;

        OnFoodSpawned?.Invoke(food);
    }
}
