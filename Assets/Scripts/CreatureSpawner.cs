using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class CreatureSpawner : ClickSpawner
{
    [Header("What to spawn")]
    [SerializeField] private CreatureSpecies species;
    [SerializeField] private WorldGenerator worldGenerator;

    [Header("Limit")]
    [Tooltip("How many creatures can the player place per round")]
    [SerializeField, Min(1)]
    private int maxCreatures = 5;

    [Header("Events")]
    public UnityEvent<Creature> OnCreatureSpawned;
    private int creatureCount;

    public CreatureSpecies Species
    {
        get => species;
        set => species = value;
    }

    public int MaxCreatures => maxCreatures;
    public int CreaturesLeft => maxCreatures -creatureCount;

    protected override bool CanSpawn => (worldGenerator == null || worldGenerator.IsGenerated) && CreaturesLeft >0;

    protected override void Spawn(Vector3 groundPoint)
    {
        if (species == null || species.Prefab == null)
        {
            Debug.LogWarning("CreatureSpawner: assign a Species that has a Prefab.", this);
            return;
        }

        if (!NavMesh.SamplePosition(groundPoint, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
        {
            Debug.Log("Clicked point not on NavMesh.");
            return;
        }

        Creature creature = Instantiate(species.Prefab, navHit.position, Quaternion.identity);
        creature.Initialize(species, worldGenerator);
        creatureCount++;

        OnCreatureSpawned?.Invoke(creature);
    }
}
