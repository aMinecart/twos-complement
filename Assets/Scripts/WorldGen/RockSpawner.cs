using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    public GameObject prefab1;
    public GameObject prefab2;
    public GameObject prefab3;
    public GameObject prefab4;
    public GameObject prefab5;
    public GameObject prefab6;
    public GameObject prefab7;
    public int numberOfInstances = 3000;

    [Header("Valid rock height (normalized 0-1)")]
    public float minNormHeight = 0.30f;
    public float maxNormHeight = 0.44f;

    public void GenRocks(int[,] mazeGen, float[,] heights, float[] endPos)
    {
        float heightScale = 50f;
        if (Terrain.activeTerrain != null)
        {
            heightScale = Terrain.activeTerrain.terrainData.size.y;
        }
 
        for (int i = 0; i < numberOfInstances; i++)
        {
            Random.InitState(i+66000);
            float xPos = 1f*Random.Range(1,449);
            float zPos = 1f*Random.Range(1,449);
            if(Mathf.Sqrt(Mathf.Pow(xPos-endPos[0],2f)+Mathf.Pow(zPos-endPos[1],2f))<25f) continue;
            float normH = heights[(int)(4.55333333*zPos), (int)(4.55333333*xPos)];
            float yPos = normH * heightScale;
 
            float X = (((float)xPos/450f)*(2f*5f+2f)-1f);
            float Z = (((float)zPos/450f)*(2f*5f+2f)-1f);
 
            float varyX = 1.5f * (0.5f * perlin(0.37f * X, 0.37f * (Z - 34f)) + 0.45f * perlin(0.511f * X, 0.511f * (Z - 81f)));
            float varyZ = 1.5f * (0.5f * perlin(0.37f * (X - 43f), 0.37f * Z) + 0.45f * perlin(0.511f * (X + 73f), 0.511f * Z));
 
            float mzMag = mazeMag(X + varyX, Z + varyZ, mazeGen);
 
            if ((mzMag > 0.025f) && (normH > minNormHeight) && (normH < maxNormHeight))
            {
                Random.InitState((int)(450*xPos+yPos));
                int pref = Random.Range(0,3);
                GameObject rock;
                float rock_offset = 0f;
                if(pref==0) 
                {
                    int pref1 = Random.Range(0,2);
                    if(pref1==0) rock = Instantiate(prefab1, transform);
                    else rock = Instantiate(prefab2, transform);
                    rock_offset = 0.0f;
                }
                else if(pref<3) 
                {
                    int pref1 = Random.Range(0,3);
                    if(pref1==0) rock = Instantiate(prefab3, transform);
                    else if(pref1==1) rock = Instantiate(prefab4, transform);
                    else rock = Instantiate(prefab5, transform);
                    rock_offset = 0.0f;
                }
                else 
                {
                    int pref1 = Random.Range(0,2);
                    if(pref1==0) rock = Instantiate(prefab6, transform);
                    else rock = Instantiate(prefab7, transform);
                    rock_offset = 0.0f;
                }
                rock_offset = 0f;
 
                rock.transform.localPosition = new Vector3(xPos, yPos + rock_offset, zPos);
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