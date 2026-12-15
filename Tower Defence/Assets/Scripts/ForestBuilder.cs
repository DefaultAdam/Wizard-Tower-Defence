using System.Collections.Generic;
using UnityEngine;

public class ForestBuilder : MonoBehaviour
{
    public string resourcePath = "Trees";
    public int seed = 7;
    public float distanceFromWall = 3f;
    public float depth = 26f;
    public float density = 0.05f;
    public int maxTrees = 450;
    public float minSpacing = 2.4f;
    public float heightMinRatio = 0.9f;
    public float heightMaxRatio = 1.5f;
    public float corridorExtra = 1f;
    public float sink = 0.05f;
    public bool castShadows = false;
    public Color treeTint = new Color(0.62f, 0.72f, 0.85f, 1f);
    public Color grassColour = new Color(0.20f, 0.32f, 0.13f, 1f);
    public Color lightGrassColour = new Color(0.27f, 0.41f, 0.16f, 1f);
    public Color dirtColour = new Color(0.31f, 0.22f, 0.13f, 1f);
    public int floorTextureSize = 1024;
    public float floorExtra = 6f;
    public float pathHalfWidth = 3.2f;
    public float pathFlare = 2.5f;

    private class TreeTemplate
    {
        public GameObject source;
        public float height;
        public float bottom;
    }

    private GameObject templateHolder;
    private List<TreeTemplate> templates;
    private Dictionary<Material, Material> tintedMaterials = new Dictionary<Material, Material>();
    private Material floorMaterial;
    private Texture2D floorTexture;
    private List<Mesh> floorMeshes = new List<Mesh>();

    public void Build(MapBuilder builder, Transform parent)
    {
        LoadTemplates();

        if (templates.Count == 0 || builder == null || builder.grid == null)
        {
            return;
        }

        Bounds outer = builder.GetOuterBounds();
        List<Vector3> gates = builder.GetGateCentres();
        float groundTop = GetGroundTop(builder);

        GameObject root = new GameObject("Forest");
        root.transform.SetParent(parent, false);

        BuildFloor(root.transform, builder, outer, gates, groundTop);
        ScatterTrees(root.transform, builder, outer, gates, groundTop);
    }

    void LoadTemplates()
    {
        if (templates != null)
        {
            return;
        }

        templates = new List<TreeTemplate>();

        GameObject[] prefabs = Resources.LoadAll<GameObject>(resourcePath);

        if (prefabs.Length == 0)
        {
            return;
        }

        templateHolder = new GameObject("TreeTemplates");
        templateHolder.transform.SetParent(transform, false);
        templateHolder.transform.position = new Vector3(0f, -1000f, 0f);

        foreach (GameObject prefab in prefabs)
        {
            GameObject copy = Instantiate(prefab, templateHolder.transform);
            copy.name = prefab.name;
            copy.transform.localPosition = Vector3.zero;

            foreach (Collider treeCollider in copy.GetComponentsInChildren<Collider>())
            {
                DestroyImmediate(treeCollider);
            }

            Bounds bounds = Measure(copy);

            if (bounds.size.y <= 0.01f)
            {
                DestroyImmediate(copy);
                continue;
            }

            ApplyTint(copy);

            TreeTemplate template = new TreeTemplate();
            template.source = copy;
            template.height = bounds.size.y;
            template.bottom = bounds.min.y - templateHolder.transform.position.y;
            templates.Add(template);
        }

        templateHolder.SetActive(false);
    }

    Bounds Measure(GameObject target)
    {
        Bounds bounds = new Bounds(target.transform.position, Vector3.zero);
        bool first = true;

        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>())
        {
            if (first)
            {
                bounds = renderer.bounds;
                first = false;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        return bounds;
    }

    void ApplyTint(GameObject target)
    {
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>())
        {
            Material[] materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = GetTinted(materials[i]);
            }

            renderer.sharedMaterials = materials;

            if (!castShadows)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }

    Material GetTinted(Material source)
    {
        if (source == null)
        {
            return null;
        }

        Material tinted;

        if (!tintedMaterials.TryGetValue(source, out tinted))
        {
            tinted = new Material(source);

            if (tinted.HasProperty("_Color"))
            {
                tinted.color = source.color * treeTint;
            }

            tinted.enableInstancing = true;
            tintedMaterials.Add(source, tinted);
        }

        return tinted;
    }

    float GetGroundTop(MapBuilder builder)
    {
        GameObject ground = GameObject.Find(builder.groundName);

        if (ground == null)
        {
            return 0f;
        }

        Renderer renderer = ground.GetComponent<Renderer>();

        if (renderer != null)
        {
            return renderer.bounds.max.y;
        }

        return ground.transform.position.y;
    }

    void BuildFloor(Transform parent, MapBuilder builder, Bounds outer, List<Vector3> gates, float groundTop)
    {
        ClearFloor();

        float reach = distanceFromWall + depth + floorExtra;
        Vector3 origin = builder.grid.transform.position;
        float gridMinX = origin.x + 0.1f;
        float gridMaxX = origin.x + builder.grid.width * builder.grid.cellSize - 0.1f;
        float gridMinZ = origin.z + 0.1f;
        float gridMaxZ = origin.z + builder.grid.height * builder.grid.cellSize - 0.1f;

        float minX = outer.min.x - reach;
        float maxX = outer.max.x + reach;
        float minZ = outer.min.z - reach;
        float maxZ = outer.max.z + reach;
        float top = groundTop - 0.05f;

        Rect area = new Rect(minX, minZ, maxX - minX, maxZ - minZ);

        floorTexture = CreateFloorTexture(area, outer, gates);
        floorMaterial = CreateFloorMaterial();

        CreateStrip(parent, area, minX, maxX, minZ, gridMinZ, top);
        CreateStrip(parent, area, minX, maxX, gridMaxZ, maxZ, top);
        CreateStrip(parent, area, minX, gridMinX, gridMinZ, gridMaxZ, top);
        CreateStrip(parent, area, gridMaxX, maxX, gridMinZ, gridMaxZ, top);
    }

    void ClearFloor()
    {
        if (floorMaterial != null)
        {
            Destroy(floorMaterial);
        }

        if (floorTexture != null)
        {
            Destroy(floorTexture);
        }

        foreach (Mesh mesh in floorMeshes)
        {
            Destroy(mesh);
        }

        floorMeshes.Clear();
    }

    void CreateStrip(Transform parent, Rect area, float minX, float maxX, float minZ, float maxZ, float top)
    {
        Mesh mesh = new Mesh();
        Vector3 up = Vector3.up;

        mesh.vertices = new Vector3[]
        {
            new Vector3(minX, top, minZ),
            new Vector3(maxX, top, minZ),
            new Vector3(minX, top, maxZ),
            new Vector3(maxX, top, maxZ)
        };

        mesh.uv = new Vector2[]
        {
            GetUV(area, minX, minZ),
            GetUV(area, maxX, minZ),
            GetUV(area, minX, maxZ),
            GetUV(area, maxX, maxZ)
        };

        mesh.normals = new Vector3[] { up, up, up, up };
        mesh.triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        mesh.RecalculateBounds();
        floorMeshes.Add(mesh);

        GameObject strip = new GameObject("ForestFloor");
        strip.transform.SetParent(parent, false);

        MeshFilter filter = strip.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshRenderer renderer = strip.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = floorMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    Vector2 GetUV(Rect area, float x, float z)
    {
        return new Vector2((x - area.xMin) / area.width, (z - area.yMin) / area.height);
    }

    Material CreateFloorMaterial()
    {
        Shader shader = null;

        foreach (Material tinted in tintedMaterials.Values)
        {
            shader = tinted.shader;
            break;
        }

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        material.color = Color.white;
        material.mainTexture = floorTexture;

        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", 0f);
        }

        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", 0f);
        }

        return material;
    }

    bool IsSideGate(Vector3 gate, Bounds outer)
    {
        float offsetX = gate.x - outer.center.x;
        float offsetZ = gate.z - outer.center.z;

        return Mathf.Abs(offsetX) / outer.extents.x > Mathf.Abs(offsetZ) / outer.extents.z;
    }

    Texture2D CreateFloorTexture(Rect area, Bounds outer, List<Vector3> gates)
    {
        int size = floorTextureSize;

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGB24, true);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.anisoLevel = 4;

        int count = gates.Count;
        bool[] sideGate = new bool[count];
        float[] direction = new float[count];

        for (int i = 0; i < count; i++)
        {
            sideGate[i] = IsSideGate(gates[i], outer);
            direction[i] = sideGate[i]
                ? Mathf.Sign(gates[i].x - outer.center.x)
                : Mathf.Sign(gates[i].z - outer.center.z);
        }

        float offset = 100f + seed * 17f;
        Color32[] pixels = new Color32[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float worldX = area.xMin + (x + 0.5f) / size * area.width;
                float worldZ = area.yMin + (y + 0.5f) / size * area.height;

                float patch = Mathf.PerlinNoise(worldX * 0.06f + offset, worldZ * 0.06f + offset);
                float mid = Mathf.PerlinNoise(worldX * 0.3f + offset * 2f, worldZ * 0.3f + offset * 2f);
                float fine = Mathf.PerlinNoise(worldX * 2.2f + offset * 3f, worldZ * 2.2f + offset * 3f);
                float light = Mathf.Clamp01((patch - 0.3f) / 0.4f);

                Color colour = Color.Lerp(grassColour, lightGrassColour, light) * (0.88f + 0.16f * mid + 0.12f * fine);

                float dirt = GetPathStrength(worldX, worldZ, gates, sideGate, direction, offset);

                if (dirt > 0f)
                {
                    Color path = dirtColour * (0.82f + 0.2f * mid + 0.16f * fine);
                    colour = Color.Lerp(colour, path, dirt);
                }

                colour.a = 1f;
                pixels[y * size + x] = colour;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        return texture;
    }

    float GetPathStrength(float x, float z, List<Vector3> gates, bool[] sideGate, float[] direction, float offset)
    {
        float best = 0f;

        for (int i = 0; i < gates.Count; i++)
        {
            Vector3 gate = gates[i];
            float along;
            float across;

            if (sideGate[i])
            {
                along = (x - gate.x) * direction[i];
                across = z - gate.z;
            }
            else
            {
                along = (z - gate.z) * direction[i];
                across = x - gate.x;
            }

            if (along < -2f || Mathf.Abs(across) > 14f)
            {
                continue;
            }

            float sway = (Mathf.PerlinNoise(along * 0.07f + offset + i * 31f, 5.5f) - 0.5f) * 3f;
            float wobble = (Mathf.PerlinNoise(x * 0.35f + offset, z * 0.35f + offset) - 0.5f) * 1.8f;
            float half = pathHalfWidth + pathFlare * Mathf.Exp(-Mathf.Max(along, 0f) / 5f) + wobble;
            float distance = Mathf.Abs(across - sway);

            float strength = 1f - Mathf.Clamp01((distance - (half - 1f)) / 1.6f);
            strength = strength * strength * (3f - 2f * strength);

            if (along < 0f)
            {
                strength *= Mathf.Clamp01((along + 2f) / 2f);
            }

            best = Mathf.Max(best, strength);
        }

        return best;
    }

    void ScatterTrees(Transform parent, MapBuilder builder, Bounds outer, List<Vector3> gates, float groundTop)
    {
        float reach = distanceFromWall + depth;
        float innerWidth = outer.size.x + 2f * distanceFromWall;
        float innerHeight = outer.size.z + 2f * distanceFromWall;
        float outerWidth = outer.size.x + 2f * reach;
        float outerHeight = outer.size.z + 2f * reach;
        float area = outerWidth * outerHeight - innerWidth * innerHeight;
        int target = Mathf.Min(maxTrees, Mathf.RoundToInt(area * density));

        System.Random random = new System.Random(seed * 7919 + builder.grid.width * 131 + builder.grid.height);
        List<Vector2> placed = new List<Vector2>();
        float wallHeight = Mathf.Max(builder.WallHeight, 1f);
        float minSpacingSqr = minSpacing * minSpacing;
        float corridorHalf = builder.gateWidth * builder.grid.cellSize * 0.5f + corridorExtra;
        int attempts = target * 40;

        for (int i = 0; i < attempts && placed.Count < target; i++)
        {
            float x = outer.min.x - reach + (float)random.NextDouble() * outerWidth;
            float z = outer.min.z - reach + (float)random.NextDouble() * outerHeight;

            float dx = Mathf.Max(Mathf.Max(outer.min.x - x, x - outer.max.x), 0f);
            float dz = Mathf.Max(Mathf.Max(outer.min.z - z, z - outer.max.z), 0f);
            float distance = Mathf.Sqrt(dx * dx + dz * dz);

            if (distance < distanceFromWall || distance > reach)
            {
                continue;
            }

            float edge = (distance - distanceFromWall) / depth;

            if ((float)random.NextDouble() > 1f - 0.7f * edge * edge)
            {
                continue;
            }

            if (InCorridor(x, z, outer, gates, corridorHalf))
            {
                continue;
            }

            if (TooClose(placed, x, z, minSpacingSqr))
            {
                continue;
            }

            placed.Add(new Vector2(x, z));
            PlaceTree(parent, random, x, z, wallHeight, groundTop);
        }
    }

    bool InCorridor(float x, float z, Bounds outer, List<Vector3> gates, float half)
    {
        Vector3 centre = outer.center;

        foreach (Vector3 gate in gates)
        {
            if (IsSideGate(gate, outer))
            {
                if (Mathf.Abs(z - gate.z) < half && (x - gate.x) * Mathf.Sign(gate.x - centre.x) > -1f)
                {
                    return true;
                }
            }
            else
            {
                if (Mathf.Abs(x - gate.x) < half && (z - gate.z) * Mathf.Sign(gate.z - centre.z) > -1f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    bool TooClose(List<Vector2> placed, float x, float z, float minSqr)
    {
        foreach (Vector2 other in placed)
        {
            float dx = other.x - x;
            float dz = other.y - z;

            if (dx * dx + dz * dz < minSqr)
            {
                return true;
            }
        }

        return false;
    }

    void PlaceTree(Transform parent, System.Random random, float x, float z, float wallHeight, float groundTop)
    {
        TreeTemplate template = templates[random.Next(templates.Count)];

        float targetHeight = wallHeight * Mathf.Lerp(heightMinRatio, heightMaxRatio, (float)random.NextDouble());
        float scale = targetHeight / template.height;
        float yaw = (float)random.NextDouble() * 360f;

        Vector3 position = new Vector3(x, groundTop - template.bottom * scale - sink, z);
        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f) * template.source.transform.rotation;

        GameObject tree = Instantiate(template.source, position, rotation, parent);
        tree.name = template.source.name;
        tree.transform.localScale = template.source.transform.localScale * scale;
    }
}
