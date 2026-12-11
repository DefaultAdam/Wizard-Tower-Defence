using UnityEngine;

// builds visual tiles and frames camera for the compact tutorial map
public class TutorialMapBuilder : MonoBehaviour
{
    public Grid grid;
    public GameObject groundTilePrefab;
    public GameObject pathTilePrefab;
    public GameObject fortressTilePrefab;

    void Start()
    {
        if (grid == null)
        {
            grid = FindObjectOfType<Grid>();

            if (grid == null)
            {
                return;
            }
        }

        BuildAllTiles();
        FrameTutorialCamera();
    }

    void BuildAllTiles()
    {
        GameObject container = new GameObject("TutorialTiles");

        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                Grid.CellType type = grid.GetCellType(cell);
                Vector3 pos = grid.GetCellCenter(cell);

                GameObject prefab = groundTilePrefab;
                float yOffset = -0.05f;

                if (type == Grid.CellType.Path)
                {
                    prefab = pathTilePrefab;
                }

                else if (type == Grid.CellType.Fortress)
                {
                    prefab = fortressTilePrefab;
                    yOffset = 0f;
                }

                if (prefab != null)
                {
                    Vector3 spawnPos = new Vector3(pos.x, pos.y + yOffset, pos.z);
                    GameObject tile = Instantiate(prefab, spawnPos, Quaternion.identity);
                    tile.transform.SetParent(container.transform);
                }
            }
        }
    }

    void FrameTutorialCamera()
    {
        Camera cam = Camera.main;

        Vector3 center = new Vector3(grid.width * 0.45f, 0f, grid.height * 0.45f);
        cam.transform.position = new Vector3(center.x, 17f, center.z - 7f);
        cam.transform.LookAt(center);
    }
}
