using UnityEngine;
using UnityEngine.AI;


public class AgentMovement : MonoBehaviour
{

    public GameObject goal;
    NavMeshAgent _agent;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        _agent.destination = goal.transform.position; 
    }
}
