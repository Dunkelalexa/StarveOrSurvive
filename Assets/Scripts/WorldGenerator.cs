
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private WorldGenerato world;

    

    private float _offsetX;
    private float _offsetY;

    private void Start()
    {
        _offsetX = Random.Range(0f, 1000f);                          //starting points
        _offsetY = Random.Range(0f, 1000f);

        GenerateWorld();
    }

    private void GenerateWorld()
    {
        for (int x = 0; x < world.Widht; x++)
        {

            for (int z = 0; z < world.Depth; z++)
            {
                int height = CalculateHeight(x, z);

                if (height < 0) height = 0;

                SpawnCubes(x, z, height);           //spawns the cube in the exact point
            }

        }
    }

    private int CalculateHeight(int x, int z)
    {
        float sampleX = (x + _offsetX) * world.Scale;
        float sampleZ = (z + _offsetY) * world.Scale;

        float noise = Mathf.PerlinNoise(sampleX, sampleZ);
        int height = Mathf.RoundToInt(noise * world.HeightMultiplier);

        return height;
    }

    private void SpawnCubes(int x, int z, int height)
    {
        for (int y = 0; y <= height; y++)                               //ALL THIS IS FOR LAND it spawns a lot of cubes
        {
            GameObject landCube = Instantiate(world.CubePrefab, new Vector3(x, y, z), Quaternion.identity, transform);

            CubeData data = landCube.AddComponent<CubeData>();
            data.x = x;
            data.y = y;
            data.z = z;
            data.terrainType = CubeData.Type.Land;     //we are just saying that this cube's type is land

            Renderer renderer = landCube.GetComponent<Renderer>();
            renderer.material = world.LandMaterial;
        }

        if (height < world.WaterLevel)
        {
            for (int y = height +1; y <= world.WaterLevel; y++)
            {
                GameObject waterCube= Instantiate(world.CubePrefab, new Vector3(x,y,z), Quaternion.identity, transform);

                CubeData data = waterCube.AddComponent<CubeData>();
                data.x = x;
                data.y = y;
                data.z = z;
                data.terrainType = CubeData.Type.Water  ;     //we are just saying that this cube's type is land

                Renderer renderer = waterCube.GetComponent<Renderer>();
                renderer.material = world.WaterMaterial;
            }
        }
    }
}
