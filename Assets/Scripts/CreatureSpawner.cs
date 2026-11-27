using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class CreatureSpawner : ClickSpawner
{
    [Header("References")]
    public GameObject creaturePrefab;

    protected override void spawn(Vector3 point)
    {
        if(NavMesh.SamplePosition(point, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
        {
            GameObject creature = Instantiate(creaturePrefab, point, Quaternion.identity);
        }
    }
       
}
