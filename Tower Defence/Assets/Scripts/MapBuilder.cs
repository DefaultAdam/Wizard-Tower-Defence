using System.Collections.Generic;
using UnityEngine;

public class MapBuilder : MonoBehaviour
{
    public static MapBuilder instance;

    public Grid grid;
    public string oldMapName = "DungeonTiles";
    public string groundName = "Ground";
    public float groundMargin = 2f;
    public float wallHeightRatio = 0.69f;
    public float lowerWallShare = 0.82f;
    public float wallThickness = 1f;
    public int gateWidth = 7;
    public float wallTowerOverlap = 0.4f;
    public Color lowerWallColour = new Color(0.259f, 0.255f, 0.255f, 1f);
    public Color upperWallColour = new Color(0.11f, 0.11f, 0.11f, 1f);

    private GameObject oldMap;
    private GameObject templateHolder;
    private GameObject groundTemplate;
    private GameObject pathTemplate;
    private GameObject wallTemplate;
    private GameObject towerTemplate;
    private GameObject mapRoot;
    private Material lowerMaterial;
    private Material upperMaterial;
    private float wallHeight;
    private Bounds[] towerBounds = new Bounds[4];
    private bool towersBuilt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateOnSceneLoad()
    {
        if (FindObjectOfType<MapBuilder>() != null)
        {
            return;
        }

        if (GameObject.Find("DungeonTiles") == null)
        {
            return;
        }

        new GameObject("MapBuilder").AddComponent<MapBuilder>();
    }

    void Awake()
    {
        instance = this;

        if (grid == null)
        {
            grid = FindObjectOfType<Grid>();
        }

        CaptureTemplates();
    }

    void Start()
    {
        Build();
    }

    void CaptureTemplates()
    {
        oldMap = GameObject.Find(oldMapName);

        if (oldMap == null)
        {
            return;
        }

        templateHolder = new GameObject("MapTemplates");
        templateHolder.transform.SetParent(transform, false);
        templateHolder.SetActive(false);

        foreach (Transform child in oldMap.transform)
        {
            if (groundTemplate == null && child.name.StartsWith("GroundTile"))
            {
                groundTemplate = CopyTemplate(child.gameObject);
            }
            else if (pathTemplate == null && child.name.StartsWith("PathTile"))
            {
                pathTemplate = CopyTemplate(child.gameObject);
            }
            else if (wallTemplate == null && child.name.StartsWith("WallTile"))
            {
                wallTemplate = CopyTemplate(child.gameObject);
            }
            else if (towerTemplate == null && child.name.StartsWith("TowerD"))
            {
                towerTemplate = CopyTemplate(child.gameObject);
            }
        }
    }

    GameObject CopyTemplate(GameObject source)
    {
        GameObject copy = Instantiate(source, templateHolder.transform);
        copy.name = source.name.Replace("(Clone)", "");
        return copy;
    }

    public void Build()
    {
        if (grid == null || groundTemplate == null || pathTemplate == null)
        {
            return;
        }

        if (oldMap != null)
        {
            oldMap.SetActive(false);
        }

        if (mapRoot != null)
        {
            Destroy(mapRoot);
        }

        mapRoot = new GameObject("GeneratedMap");
        mapRoot.transform.SetParent(transform, false);

        BuildGroundPlane();
        BuildFloor();
        BuildWalls();
    }

    void BuildGroundPlane()
    {
        GameObject plane = GameObject.Find(groundName);

        if (plane == null)
        {
            return;
        }

        float sizeX = grid.width * grid.cellSize + groundMargin;
        float sizeZ = grid.height * grid.cellSize + groundMargin;

        plane.transform.position = new Vector3(
            grid.transform.position.x + grid.width * grid.cellSize * 0.5f,
            plane.transform.position.y,
            grid.transform.position.z + grid.height * grid.cellSize * 0.5f
        );

        plane.transform.localScale = new Vector3(sizeX, plane.transform.localScale.y, sizeZ);
    }

    void BuildFloor()
    {
        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                Grid.CellType type = grid.GetCellType(cell);

                if (type == Grid.CellType.Fortress)
                {
                    continue;
                }

                GameObject template = (type == Grid.CellType.Path) ? pathTemplate : groundTemplate;
                Place(template, cell);
            }
        }
    }

    void BuildWalls()
    {
        float towerHeight = BuildTowers();
        wallHeight = towerHeight * wallHeightRatio;
        CreateWallMaterials();

        HashSet<Vector2Int> gates = GetGapCells();
        float overlap = wallTowerOverlap;

        float noMin = float.NegativeInfinity;
        float noMax = float.PositiveInfinity;

        BuildSide(true, -1, grid.width, gates,
            towersBuilt ? towerBounds[0].max.x - overlap : noMin,
            towersBuilt ? towerBounds[1].min.x + overlap : noMax);
        BuildSide(true, grid.height, grid.width, gates,
            towersBuilt ? towerBounds[2].max.x - overlap : noMin,
            towersBuilt ? towerBounds[3].min.x + overlap : noMax);
        BuildSide(false, -1, grid.height, gates,
            towersBuilt ? towerBounds[0].max.z - overlap : noMin,
            towersBuilt ? towerBounds[2].min.z + overlap : noMax);
        BuildSide(false, grid.width, grid.height, gates,
            towersBuilt ? towerBounds[1].max.z - overlap : noMin,
            towersBuilt ? towerBounds[3].min.z + overlap : noMax);
    }

    float BuildTowers()
    {
        towersBuilt = false;

        if (towerTemplate == null)
        {
            return 3f;
        }

        for (int i = 0; i < 4; i++)
        {
            int x = (i % 2 == 0) ? -1 : grid.width;
            int y = (i < 2) ? -1 : grid.height;

            GameObject tower = Place(towerTemplate, new Vector2Int(x, y));
            towerBounds[i] = MeasureBounds(tower);
        }

        towersBuilt = true;

        float height = towerBounds[0].max.y;
        return height > 0f ? height : 3f;
    }

    Bounds MeasureBounds(GameObject target)
    {
        Bounds bounds = new Bounds(target.transform.position, Vector3.zero);

        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>())
        {
            if (renderer is ParticleSystemRenderer)
            {
                continue;
            }

            bounds.Encapsulate(renderer.bounds);
        }

        return bounds;
    }

    void CreateWallMaterials()
    {
        if (lowerMaterial != null)
        {
            Destroy(lowerMaterial);
        }

        if (upperMaterial != null)
        {
            Destroy(upperMaterial);
        }

        Material source = null;

        if (wallTemplate != null)
        {
            Renderer renderer = wallTemplate.GetComponentInChildren<Renderer>(true);

            if (renderer != null)
            {
                source = renderer.sharedMaterial;
            }
        }

        if (source == null)
        {
            source = new Material(Shader.Find("Standard"));
        }

        lowerMaterial = new Material(source);
        lowerMaterial.color = lowerWallColour;

        upperMaterial = new Material(source);
        upperMaterial.color = upperWallColour;
    }

    void BuildSide(bool alongX, int fixedIndex, int length, HashSet<Vector2Int> gates, float minLimit, float maxLimit)
    {
        int runStart = -1;

        for (int i = 0; i <= length; i++)
        {
            bool open = i == length || IsGate(alongX, fixedIndex, i, gates);

            if (!open && runStart < 0)
            {
                runStart = i;
            }
            else if (open && runStart >= 0)
            {
                CreateWallRun(alongX, fixedIndex, runStart, i - 1, minLimit, maxLimit);
                runStart = -1;
            }
        }
    }

    bool IsGate(bool alongX, int fixedIndex, int index, HashSet<Vector2Int> gates)
    {
        int half = gateWidth / 2;

        foreach (Vector2Int gate in gates)
        {
            if (alongX && gate.y == fixedIndex && Mathf.Abs(gate.x - index) <= half)
            {
                return true;
            }

            if (!alongX && gate.x == fixedIndex && Mathf.Abs(gate.y - index) <= half)
            {
                return true;
            }
        }

        return false;
    }

    void CreateWallRun(bool alongX, int fixedIndex, int first, int last, float minLimit, float maxLimit)
    {
        float cell = grid.cellSize;
        Vector3 origin = grid.transform.position;
        float offset = alongX ? origin.x : origin.z;

        float start = Mathf.Max(offset + first * cell, minLimit);
        float end = Mathf.Min(offset + (last + 1) * cell, maxLimit);

        if (end <= start)
        {
            return;
        }

        float runLength = end - start;
        float along = (start + end) * 0.5f - offset;
        float across = (fixedIndex + 0.5f) * cell;

        float lowerHeight = wallHeight * lowerWallShare;
        float upperHeight = wallHeight - lowerHeight;

        Vector3 centre = alongX
            ? new Vector3(origin.x + along, 0f, origin.z + across)
            : new Vector3(origin.x + across, 0f, origin.z + along);

        Vector3 size = alongX
            ? new Vector3(runLength, 1f, wallThickness)
            : new Vector3(wallThickness, 1f, runLength);

        CreateWallBlock(centre, size, 0f, lowerHeight, lowerMaterial);
        CreateWallBlock(centre, size, lowerHeight, upperHeight, upperMaterial);
    }

    void CreateWallBlock(Vector3 centre, Vector3 size, float bottom, float height, Material material)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(block.GetComponent<Collider>());

        block.name = "Wall";
        block.transform.SetParent(mapRoot.transform, false);
        block.transform.position = new Vector3(centre.x, bottom + height * 0.5f, centre.z);
        block.transform.localScale = new Vector3(size.x, height, size.z);
        block.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    HashSet<Vector2Int> GetGapCells()
    {
        HashSet<Vector2Int> gaps = new HashSet<Vector2Int>();

        for (int i = 0; i < 3; i++)
        {
            Vector2Int[] path = grid.GetPath(i);

            if (path == null || path.Length == 0)
            {
                continue;
            }

            Vector2Int start = path[0];

            if (start.x == 0)
            {
                gaps.Add(new Vector2Int(-1, start.y));
            }
            else if (start.x == grid.width - 1)
            {
                gaps.Add(new Vector2Int(grid.width, start.y));
            }
            else if (start.y == 0)
            {
                gaps.Add(new Vector2Int(start.x, -1));
            }
            else if (start.y == grid.height - 1)
            {
                gaps.Add(new Vector2Int(start.x, grid.height));
            }
        }

        return gaps;
    }

    GameObject Place(GameObject template, Vector2Int cell)
    {
        Vector3 position = grid.GetCellCenter(cell);
        position.y = template.transform.localPosition.y;

        return Instantiate(template, position, template.transform.rotation, mapRoot.transform);
    }
}
