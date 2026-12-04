using System.Collections.Generic;
using UnityEngine;

public class MapBuilder : MonoBehaviour
{
    public static MapBuilder instance;

    public Grid grid;
    public string oldMapName = "DungeonTiles";
    public string groundName = "Ground";
    public float groundMargin = 2f;

    private GameObject oldMap;
    private GameObject templateHolder;
    private GameObject groundTemplate;
    private GameObject pathTemplate;
    private GameObject wallTemplate;
    private GameObject towerTemplate;
    private GameObject mapRoot;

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
        if (wallTemplate == null)
        {
            return;
        }

        HashSet<Vector2Int> gaps = GetGapCells();

        for (int x = -1; x <= grid.width; x++)
        {
            for (int y = -1; y <= grid.height; y++)
            {
                bool onRing = x == -1 || x == grid.width || y == -1 || y == grid.height;

                if (!onRing)
                {
                    continue;
                }

                Vector2Int cell = new Vector2Int(x, y);
                bool corner = (x == -1 || x == grid.width) && (y == -1 || y == grid.height);

                if (corner && towerTemplate != null)
                {
                    Place(towerTemplate, cell);
                }
                else if (!gaps.Contains(cell))
                {
                    Place(wallTemplate, cell);
                }
            }
        }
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

    void Place(GameObject template, Vector2Int cell)
    {
        Vector3 position = grid.GetCellCenter(cell);
        position.y = template.transform.localPosition.y;

        Instantiate(template, position, template.transform.rotation, mapRoot.transform);
    }
}
