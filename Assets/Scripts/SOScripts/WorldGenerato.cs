using UnityEngine;

[CreateAssetMenu(fileName = "WorldGenerato", menuName = "Scriptable Objects/WorldGenerato")]
public class WorldGenerato : ScriptableObject
{
    [Header("World Dimensions")]
    public int widht = 32;
    public int depth = 32;


    [Header("Generation Settings")]
    [Range(0f, 1f)]
    public float scale = 1f;
    public int heightMultiplier = 8;
    public int waterLevel = 3;                  //the treshold from where water is going to be filled

    [Header("Prefabs and Materials")]
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private Material landMaterial;
    [SerializeField] private Material waterMaterial;

  


    public int Widht => widht;
    public int Depth => depth;
    public float Scale => scale;
    public int HeightMultiplier => heightMultiplier;
    public int WaterLevel => waterLevel;
    public GameObject CubePrefab => cubePrefab;
    public Material LandMaterial => landMaterial;
    public Material WaterMaterial => waterMaterial;

    
}
