using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 2.5f;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderInterval = 3f;

    [Header("Perception")]
    [SerializeField] private LayerMask foodLayer;
    [SerializeField] private float foodDetectionRadius = 12f;
    [SerializeField] private float eatDistance = 1.5f;

    [Header("Events")]
    public UnityEvent OnEat;

    private NavMeshAgent agent;
    private IEdible target;
    private float nextWanderTime;

    public bool HasReachedDestination => !agent.pathPending && agent.remainingDistance < 0.5f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (!Edible.IsValid(target))
        {
            target = null;

            if (SenseNearestFood(out IEdible food))
                target = food;
        }

        if (target != null)
        {
            ChaseFood();
            return;
        }

        if (Time.time >= nextWanderTime || HasReachedDestination)
        {
            PickNewDestination();
        }
    }

    public void MoveTo(Vector3 destination)
    {
        if (!agent.enabled) return;

        if (NavMesh.SamplePosition(destination, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    public bool SenseNearestFood(out IEdible nearest)
    {
        nearest = null;
        float bestDistSqr = Mathf.Infinity;

        Collider[] hits = Physics.OverlapSphere(transform.position, foodDetectionRadius, foodLayer);
        foreach (Collider hit in hits)
        {
            if (!hit.TryGetComponent(out IEdible edible) || !edible.IsAvailable)
                continue;

            float distSqr = (edible.Position - transform.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                nearest = edible;
            }
        }

        return nearest != null;
    }

    void ChaseFood()
    {
        MoveTo(target.Position);

        float distance = Vector3.Distance(transform.position, target.Position);
        if (distance <= eatDistance)
        {
            Eat();
        }
    }

    void PickNewDestination()
    {
        nextWanderTime = Time.time + wanderInterval;

        Vector3 offset = Random.insideUnitSphere * wanderRadius;
        offset.y = 0f;
        MoveTo(transform.position + offset);
    }

    void Eat()
    {
        target.Consume();
        target = null;

        OnEat?.Invoke();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, foodDetectionRadius);
    }
}

