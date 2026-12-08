using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class TerrainGen2 : MonoBehaviour
{
    [Header("Terrain")]
    public int resolution = 2049;
    public float width = 450f;
    public float heightScale = 100f;

    [Header("Generation")]
    public float sampleScale = 1.0f;
    public int lvlSeed = 42;
    public int mazeSize = 5;
    public Transform player;
    public GameObject lvlEnd;

    private Terrain terrain;
    private float time_last = 0f;
    private float[,] heights;
    private int[,] mazeGen;

    void Start()
    {
        lvlSeed = GameManager.runSeed+1;
        Debug.Log($"lvlSeed: {lvlSeed}");
        Generate();
        
    }

    void Generate()
    {
        // Create TerrainData
        TerrainData data = new TerrainData();

        data.heightmapResolution = resolution;
        data.size = new Vector3(width, heightScale, width);

        // Generate heights
        heights = new float[resolution, resolution];

        mazeGen = generateMaze(mazeSize, lvlSeed);
        int[,] wallGen = genWalls(mazeSize);

        int[,] visited = new int[2*mazeSize+1,2*mazeSize+1];
        int[] foundEnd = findEnd(1, 1, mazeGen, visited);
        Debug.Log(string.Format("dist: {0:D}; X: {1:D}; Z: {2:D}", foundEnd[0], foundEnd[1], foundEnd[2]));
        float[] endPos = {450f*(foundEnd[1]+1f)/(2f*mazeSize+2f), 450f*(foundEnd[2]+1f)/(2f*mazeSize+2f)};

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float worldX = x * sampleScale;
                float worldZ = z * sampleScale;
                float endX = (450f*(foundEnd[1]+1f)/(2f*mazeSize+2f));
                float endZ = (450f*(foundEnd[2]+1f)/(2f*mazeSize+2f));

                float h = HeightFunction(worldX, worldZ, wallGen);

                float endD = Mathf.Sqrt(Mathf.Pow((worldX*450f/2049f)-endX,2f)+Mathf.Pow((worldZ*450f/2049f)-endZ,2f));
                if(endD<25f) h = 0.3f;
                else if (endD<37.5f) 
                {
                    float intrEnd = intr((endD-25f)/12.5f);
                    h = intrEnd*h + 0.3f*(1f-intrEnd);
                }

                heights[z, x] = Mathf.Clamp01(h);
            }
        }

        data.SetHeights(0, 0, heights);

        // Create Terrain GameObject
        GameObject terrainObject = Terrain.CreateTerrainGameObject(data);
        terrain = terrainObject.GetComponent<Terrain>();
        terrainObject.layer = 3;

        // Optional: generate colors/material
        GenerateTerrainTexture(data, heights, mazeGen);

        GameObject endStructure = Instantiate(lvlEnd, transform);
        endStructure.transform.localPosition = new Vector3(450f*(foundEnd[1]+1f)/(2f*mazeSize+2f), 30f, 450f*(foundEnd[2]+1f)/(2f*mazeSize+2f));
        float end_yaw = 0f;
        if (mazeGen[foundEnd[1]+1,foundEnd[2]]==1) end_yaw = 180f;
        else if (mazeGen[foundEnd[1]-1,foundEnd[2]]==1) end_yaw = 0f;
        else if (mazeGen[foundEnd[1],foundEnd[2]+1]==1) end_yaw = 90f;
        else end_yaw = 270f;
        endStructure.transform.rotation = Quaternion.Euler(new Vector3(0f, end_yaw, 0f));

        BuildingSpawner building_spawner = transform.parent.GetComponentInChildren<BuildingSpawner>();

        if (building_spawner != null)
        {
            building_spawner.GenBuildings(mazeGen, heights);
        }

        TreeSpawner2 tree_spawner = transform.parent.GetComponentInChildren<TreeSpawner2>();

        if (tree_spawner != null)
        {
            tree_spawner.GenTrees(mazeGen, heights, endPos);
        }

        //Builds the Navmesh after the map is generated :D
        BuildNavMesh navMeshScript = GetComponent<BuildNavMesh>();
        navMeshScript.enabled = true;

        BountySpawner bounty_spawner = transform.parent.GetComponentInChildren<BountySpawner>();

        if (bounty_spawner != null)
        {
            bounty_spawner.GenBounties(mazeGen, heights);
        }

        PlayerSpawnPoint player_spawn = transform.parent.GetComponentInChildren<PlayerSpawnPoint>();

        if (player_spawn != null)
        {
            player_spawn.SetSpawn(mazeGen, heights);
        }
    }

    void Update()
    {
        HeatController heat_controller = player.GetComponent<HeatController>();
        float heat = Mathf.Clamp01(heat_controller.currentHeat);

        if(heat>0f)
        {
            if((Time.time-time_last)>=(5f/Mathf.Pow(heat,2f)))
            {
                PatrolSpawner patrol_spawner = transform.parent.GetComponentInChildren<PatrolSpawner>();
                float[] plr_pos = {player.position.x, player.position.z};
                patrol_spawner.SpawnPatrol(mazeGen, heights, 20f+60f/heat, plr_pos);

                time_last = Time.time;
            }
        }
    }

    float HeightFunction(float x, float z, int[,] mazeGen)
    {
        float X = (x/(float)resolution)*(2f*(float)mazeSize+2f)-1f;
        float Z = (z/(float)resolution)*(2f*(float)mazeSize+2f)-1f;

        float varyX = 0f; //1.5f*(0.5f*perlin(0.37f*X, 0.37f*(Z-34f)) + 0.45f*perlin(0.511f*X, 0.511f*(Z-81f)));
        float varyZ = 0f; //1.5f*(0.5f*perlin(0.37f*(X-43f), 0.37f*Z) + 0.45f*perlin(0.511f*(X+73f), 0.511f*Z));

        float mzMag = mazeMag(X + varyX, Z + varyZ, mazeGen);

	    float mntVal = perlin(0.5f*X, 0.5f*Z) + 1.7f*perlin(0.897f*X, 0.897f*(Z+41f))+1.4f*perlin(1.77f*X, 1.77f*(Z+83f))+1.25f*perlin(2.57f*X, 2.57f*(Z+127f))+1.1f*perlin(4.157f*X, 4.157f*(Z+171f))+0.9f*perlin(7.157f*X, 7.157f*(Z+221f));
        float baseVal = 0.25f+mzMag*(3f*mzMag+3f+mntVal)+0.1f*mntVal;
        float wVal = perlin(0.5f*X+51f, 0.5f*Z)+1.7f*perlin(0.897f*X, 0.897f*(Z+147f))+1.4f*perlin(1.77f*X, 1.77f*(Z+183f))+1.25f*perlin(2.57f*X, 2.57f*(Z+227f))+1.1f*perlin(4.157f*X, 4.157f*(Z+271f))+0.9f*perlin(7.157f*X, 7.157f*(Z+321f));

        float height = (baseVal - Mathf.Pow(0.125f*wVal, 2))*0.05f;
        height += (Mathf.Sqrt(Mathf.Pow(height,2) + 0.0004f)-height)*(0.5f/(1f+Mathf.Pow(50f*mzMag, 4)));
        return height + 0.3f;
    }

    float mazeMag(float x, float z, int[,] mazeGen)
    {
        if((x<0f)||(x>=2f*(float)mazeSize)||(z<0f)||(z>=2f*(float)mazeSize)) return 1f;

        float mi_x = (float)mazeGen[(int)x, (int)z]*(1f-intr(x)) + (float)mazeGen[(int)x+1, (int)z]*intr(x);
        float mi_x1 = (float)mazeGen[(int)x, (int)z+1]*(1f-intr(x)) + (float)mazeGen[(int)x+1, (int)z+1]*intr(x);
        float mi_xz = 1f - (mi_x*(1f-intr(z)) + mi_x1*intr(z));

        return mi_xz;
    }

    int[,] genWalls(int size)
    {
        int[,] maze = new int[2*size+1,2*size+1];
        for(int n=0; n<2*size+1; n++)
        {
            for(int m=0; m<2*size+1; m++)
            {
                if(!((n==0)||(n==2*size)||(m==0)||(m==2*size))) maze[n,m] = 1;
            }
        }
        return maze;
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

    int[] findEnd(int x, int z, int[,] mazeGen, int[,] visited)
    {
        int[] maxD = {0,0,0};
        int[] tempD = {0,0,0};
        int[,] dirs = {{0,1},{0,-1},{1,0},{-1,0}};
        visited[x,z] = 1;
        int leaf = 1;
        for(int n=0; n<4; n++)
        {
            if((mazeGen[x+dirs[n,0],z+dirs[n,1]]==1) && visited[x+dirs[n,0],z+dirs[n,1]]==0)
            {
                leaf = 0;
                tempD = findEnd(x+dirs[n,0], z+dirs[n,1], mazeGen, visited);
                if(tempD[0]>maxD[0])
                {
                    maxD[0] = tempD[0];
                    maxD[1] = tempD[1];
                    maxD[2] = tempD[2];
                }
            }
        }
        if(leaf==1) return new int[] {1,x,z};
        maxD[0] += 1;
        return maxD;
    }

    int[,] generateMaze(int size, int seed)
    {
        Random.InitState(lvlSeed);

        int[,] maze = new int[2*size+1,2*size+1];
        int is_filled = 0;

        int[] loc = {2*Random.Range(1,size+1)-1, 2*Random.Range(1,size+1)-1};
        maze[loc[0], loc[1]] = 1;
        int ornt = 0;
        int[] nloc = {0, 0};
        int[,] ornts = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};

        for(int i=0; i<2000; i++)
        {
            for(int j=0; j<200; j++)
            {
                ornt = Random.Range(0,4);
                nloc = new int[] {loc[0]+2*ornts[ornt, 0], loc[1]+2*ornts[ornt, 1]};
                if((nloc[0]>=0)&&(nloc[0]<=2*size)&&(nloc[1]>=0)&&(nloc[1]<=2*size)) break;
                else
                {
                    for(int k=0; k<200; k++)
                    {
                        loc = new int[] {2*Random.Range(1,size+1)-1, 2*Random.Range(1,size+1)-1};
                        if(maze[loc[0], loc[1]]==1) break;
                        if(k==199) Debug.Log("error 3");
                    }
                }
                if(j==199) Debug.Log("error 2");
            }
            
            if(maze[nloc[0], nloc[1]]==0)
            {
                maze[loc[0]+ornts[ornt, 0], loc[1]+ornts[ornt, 1]] = 1;
                maze[nloc[0], nloc[1]] = 1;
                loc = new int[] {nloc[0], nloc[1]};
            }
            else
            {
                for(int j=0; j<2000; j++)
                {
                    loc = new int[] {2*Random.Range(1,size+1)-1, 2*Random.Range(1,size+1)-1};
                    if(maze[loc[0], loc[1]]==1) break;
                    if(j==1999) Debug.Log("error 4");
                }
            }
            
            is_filled = 1;
            for(int n=0; n<size; n++)
            {
                for(int m=0; m<size; m++)
                {
                    if(maze[2*n+1, 2*m+1]==0) is_filled = 0;
                }
            }
            if(is_filled==1) break;
            if(i==1999) Debug.Log("error 1");
        }

        var outStr = new StringBuilder();
        for(int n=0; n<2*size+1; n++)
        {
            for(int m=0; m<2*size+1; m++)
            {
                if(maze[n, m]==0) outStr.Append("##");
                else outStr.Append("    ");
            }
            outStr.Append("\n");
        }
        Debug.Log(outStr.ToString());
        return maze;
    }

    Color ColorFunction(int x, int z, float height, int[,] mazeGen)
    {
        float X = ((float)x/(float)resolution)*(2f*(float)mazeSize+2f)-1f;
        float Z = ((float)z/(float)resolution)*(2f*(float)mazeSize+2f)-1f;

        float varyX = 0f; //1.5f*(0.5f*perlin(0.37f*X, 0.37f*(Z-34f)) + 0.45f*perlin(0.511f*X, 0.511f*(Z-81f)));
        float varyZ = 0f; //1.5f*(0.5f*perlin(0.37f*(X-43f), 0.37f*Z) + 0.45f*perlin(0.511f*(X+73f), 0.511f*Z));

        float mzMag = mazeMag(X + varyX, Z + varyZ, mazeGen);

        if (mzMag < 0.005f) return new Color(1f, 0.8f, 0.4f);

        float h = height + 0.022f*perlin(7.157f*X, 7.157f*(Z-171f))+0.018f*perlin(13.157f*X, 13.157f*(Z-221f));

        if (height < 0.29f) return new Color(1f, 0.8f, 0.4f);
        if (height < 0.31f) return new Color(1f-((height-0.29f)/0.02f), 0.8f+0.2f*((height-0.29f)/0.02f), 0.4f-0.4f*((height-0.29f)/0.02f));
        if (h < 0.45f) return new Color(0f, 1f, 0f);
        if (h < 0.48f) return new Color(0f+0.5f*((h-0.45f)/0.03f), 1f-0.7f*((h-0.45f)/0.03f), 0f+0.1f*((h-0.45f)/0.03f));
        if (h < 0.6f) return new Color(0.5f, 0.3f, 0.1f);
        if (h < 0.65f) return new Color(0.5f+0.5f*((h-0.6f)/0.05f), 0.3f+0.7f*((h-0.6f)/0.05f), 0.1f+0.9f*((h-0.6f)/0.05f));
        return new Color(1f, 1f, 1f);
    }

    void GenerateTerrainTexture(TerrainData data, float[,] heights, int[,] mazeGen)
    {
        int textureResolution = resolution;

        Texture2D texture = new Texture2D(
            textureResolution,
            textureResolution,
            TextureFormat.RGBA32,
            false
        );

        for (int z = 0; z < textureResolution; z++)
        {
            for (int x = 0; x < textureResolution; x++)
            {
                float h = heights[z, x];

                Color color = ColorFunction(x, z, h, mazeGen);

                texture.SetPixel(x, z, color);
            }
        }

        texture.Apply();

        // For a simple prototype, use a material
        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.mainTexture = texture;

        terrain.materialTemplate = material;
    }
}