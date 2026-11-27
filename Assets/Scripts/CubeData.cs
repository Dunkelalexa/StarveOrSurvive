using UnityEngine;

public class CubeData : MonoBehaviour
{
    public int x;
    public int y;
    public int z;

    public enum Type { Land, Water };     //we use enum to have variation of ints used as categories
    public Type terrainType;
}
