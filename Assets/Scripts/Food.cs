using UnityEngine;

public class Food : MonoBehaviour, IEdible
{
    [SerializeField] private float nutrition = 40f;

    private bool eaten;

    public Vector3 Position => transform.position;
    public bool IsAvailable => !eaten;

    public float Consume()
    {
        if (eaten) return 0f;

        eaten = true;
        Destroy(gameObject); 
        return nutrition;
    }
}
