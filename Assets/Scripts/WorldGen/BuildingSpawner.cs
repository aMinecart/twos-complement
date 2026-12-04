using UnityEngine;

public class BuildingSpawner : MonoBehaviour
{
    public GameObject prefab;
    public int size = 5;

    [Header("Valid building height (normalized 0-1)")]
    public float minNormHeight = 0.30f;
    public float maxNormHeight = 0.44f;

    public void GenBuildings(int[,] mazeGen, float[,] heights)
    {
        float heightScale = 50f;
        if (Terrain.activeTerrain != null)
        {
            heightScale = Terrain.activeTerrain.terrainData.size.y;
        }

        for (int n = 1; n < 2*size; n++)
        {
            for (int m = 1; m < 2*size; m++)
            {
                float xPos = 450f*(n+1f)/(2f*size+2f);
                float zPos = 450f*(m+1f)/(2f*size+2f);
                //float normH = heights[(int)(4.55333333*zPos), (int)(4.55333333*xPos)];
                float yPos = 29.5f; //normH * heightScale;
    
                int mzMag = mazeGen[n, m];
    
                if (mzMag == 0)
                {
                    GameObject building = Instantiate(prefab, transform);
    
                    building.transform.localPosition = new Vector3(xPos, yPos, zPos);
                }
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