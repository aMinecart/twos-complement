using UnityEngine;

public class TreeSpawner2 : MonoBehaviour
{
    public GameObject prefab;
    public int numberOfInstances = 15000;

    [Header("Valid tree height (normalized 0-1)")]
    public float minNormHeight = 0.30f;
    public float maxNormHeight = 0.44f;

    public void GenTrees(int[,] mazeGen, float[,] heights)
    {
        float heightScale = 50f;
        if (Terrain.activeTerrain != null)
        {
            heightScale = Terrain.activeTerrain.terrainData.size.y;
        }
 
        for (int i = 0; i < numberOfInstances; i++)
        {
            float xPos = 1f*Random.Range(1,449);
            float zPos = 1f*Random.Range(1,449);
            float normH = heights[(int)(4.55333333*zPos), (int)(4.55333333*xPos)];
            float yPos = normH * heightScale;
 
            float X = (((float)xPos/450f)*(2f*5f+2f)-1f);
            float Z = (((float)zPos/450f)*(2f*5f+2f)-1f);
 
            float varyX = 0f; //1.5f * (0.5f * perlin(0.37f * X, 0.37f * (Z - 34f)) + 0.45f * perlin(0.511f * X, 0.511f * (Z - 81f)));
            float varyZ = 0f; //1.5f * (0.5f * perlin(0.37f * (X - 43f), 0.37f * Z) + 0.45f * perlin(0.511f * (X + 73f), 0.511f * Z));
 
            float mzMag = mazeMag(X + varyX, Z + varyZ, mazeGen);
 
            if ((mzMag > 0.025f) && (mzMag < 0.4f) && (normH > minNormHeight) && (normH < maxNormHeight))
            {
                GameObject tree = Instantiate(prefab, transform);
 
                tree.transform.localPosition = new Vector3(xPos, yPos - 1.5f, zPos);
            }
        }
    }

    float mazeMag(float x, float z, int[,] mazeGen)
    {
        if((x<0f)||(x>=2f*5f)||(z<0f)||(z>=2f*5f)) return 1f;

        float mi_x = (float)mazeGen[(int)x, (int)z]*(1f-intr(x)) + (float)mazeGen[(int)x+1, (int)z]*intr(x);
        float mi_x1 = (float)mazeGen[(int)x, (int)z+1]*(1f-intr(x)) + (float)mazeGen[(int)x+1, (int)z+1]*intr(x);
        float mi_xz = 1f - (mi_x*(1f-intr(z)) + mi_x1*intr(z));

        return mi_xz;
    }

    float intr(float x)
    {
        return 3f*Mathf.Pow(Mod(x, 1f), 2) - 2f*Mathf.Pow(Mod(x, 1f), 3);
    }

    float perlin(float x, float z)
    {
        return 2f*Mathf.PerlinNoise(x, z) - 1f;
    }

    float Mod(float x, float m)
    {
        return ((x % m) + m) % m;
    }
}