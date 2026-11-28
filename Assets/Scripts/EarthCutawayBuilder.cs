using UnityEngine;

public class EarthCutawayBuilder : MonoBehaviour
{
    [Header("Model Settings")]
    public int segments = 48;
    public int rings = 32;

    [Header("Explosion Settings")]
    public float explosionDistance = 0.4f;

    [Header("Layer Materials")]
    public Material crustMaterial;
    public Material mantleMaterial;
    public Material outerCoreMaterial;
    public Material innerCoreMaterial;

    private void Start()
    {
        BuildEarth();
    }

    // ==========================================
    // BUILD THE EARTH MODEL
    // ==========================================

    public void BuildEarth()
    {
        CreateLayer(
            "Crust",
            1.0f,
            0.94f,
            crustMaterial,
            new Vector3(-1.5f * explosionDistance, 0, 0)
        );

        CreateLayer(
            "Mantle",
            0.94f,
            0.55f,
            mantleMaterial,
            new Vector3(-0.5f * explosionDistance, 0, 0)
        );

        CreateLayer(
            "Outer Core",
            0.55f,
            0.30f,
            outerCoreMaterial,
            new Vector3(0.5f * explosionDistance, 0, 0)
        );

        CreateLayer(
            "Inner Core",
            0.30f,
            0f,
            innerCoreMaterial,
            new Vector3(1.5f * explosionDistance, 0, 0)
        );
    }

    // ==========================================
    // CREATE INDIVIDUAL EARTH LAYERS
    // ==========================================

    private void CreateLayer(
        string layerName,
        float outerRadius,
        float innerRadius,
        Material material,
        Vector3 localOffset)
    {
        GameObject layer = new GameObject(layerName);

        layer.transform.SetParent(transform, false);
        layer.transform.localPosition = localOffset;

        MeshFilter meshFilter = layer.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = layer.AddComponent<MeshRenderer>();

        Mesh mesh = GenerateCutawayMesh(
            outerRadius,
            innerRadius
        );

        meshFilter.sharedMesh = mesh;

        if (material != null)
        {
            meshRenderer.sharedMaterial = material;
        }
        else
        {
            Debug.LogWarning(
                layerName + " material has not been assigned."
            );
        }
    }

    // ==========================================
    // BUTTON FUNCTIONS
    // ==========================================

    // Show only Crust
    public void ShowCrust()
    {
        ShowOnlyLayer("Crust");
    }

    // Show only Mantle
    public void ShowMantle()
    {
        ShowOnlyLayer("Mantle");
    }

    // Show only Outer Core
    public void ShowOuterCore()
    {
        ShowOnlyLayer("Outer Core");
    }

    // Show only Inner Core
    public void ShowInnerCore()
    {
        ShowOnlyLayer("Inner Core");
    }

    // Show all four layers
    public void ShowAllLayers()
    {
        SetLayerActive("Crust", true);
        SetLayerActive("Mantle", true);
        SetLayerActive("Outer Core", true);
        SetLayerActive("Inner Core", true);
    }

    // ==========================================
    // LAYER VISIBILITY MANAGEMENT
    // ==========================================

    private void ShowOnlyLayer(string selectedLayer)
    {
        SetLayerActive(
            "Crust",
            selectedLayer == "Crust"
        );

        SetLayerActive(
            "Mantle",
            selectedLayer == "Mantle"
        );

        SetLayerActive(
            "Outer Core",
            selectedLayer == "Outer Core"
        );

        SetLayerActive(
            "Inner Core",
            selectedLayer == "Inner Core"
        );
    }

    private void SetLayerActive(
        string layerName,
        bool isActive)
    {
        Transform layer = transform.Find(layerName);

        if (layer != null)
        {
            layer.gameObject.SetActive(isActive);
        }
        else
        {
            Debug.LogWarning(
                layerName + " was not found in EarthStructure_NewModel."
            );
        }
    }

    // ==========================================
    // GENERATE CUTAWAY MESH
    // ==========================================

    private Mesh GenerateCutawayMesh(
        float outerRadius,
        float innerRadius)
    {
        Mesh mesh = new Mesh();

        int rowSize = segments + 1;

        int surfaceSize = (rings + 1) * rowSize;

        Vector3[] vertices = new Vector3[surfaceSize * 2];

        Vector2[] uvs = new Vector2[surfaceSize * 2];

        int[] triangles = new int[
            rings * segments * 12 + rings * 12
        ];

        int index = 0;

        // Generate outer and inner surfaces
        for (int surface = 0; surface < 2; surface++)
        {
            float radius = surface == 0
                ? outerRadius
                : innerRadius;

            for (int i = 0; i <= rings; i++)
            {
                float theta = Mathf.PI * i / rings;

                for (int j = 0; j <= segments; j++)
                {
                    float phi = -Mathf.PI / 2f
                        + Mathf.PI * j / segments;

                    Vector3 point = new Vector3(
                        radius * Mathf.Sin(theta) * Mathf.Sin(phi),
                        radius * Mathf.Cos(theta),
                        radius * Mathf.Sin(theta) * Mathf.Cos(phi)
                    );

                    int vertexIndex =
                        surface * surfaceSize
                        + i * rowSize + j;

                    vertices[vertexIndex] = point;

                    // Texture coordinates
                    uvs[vertexIndex] = new Vector2(
                        (float)j / segments,
                        (float)i / rings
                    );
                }
            }
        }

        // Generate surface triangles
        for (int i = 0; i < rings; i++)
        {
            for (int j = 0; j < segments; j++)
            {
                int a = i * rowSize + j;
                int b = a + rowSize;
                int c = a + 1;
                int d = b + 1;

                // Outer surface
                triangles[index++] = a;
                triangles[index++] = b;
                triangles[index++] = c;

                triangles[index++] = c;
                triangles[index++] = b;
                triangles[index++] = d;

                // Inner surface
                int offset = surfaceSize;

                triangles[index++] = a + offset;
                triangles[index++] = c + offset;
                triangles[index++] = b + offset;

                triangles[index++] = c + offset;
                triangles[index++] = d + offset;
                triangles[index++] = b + offset;
            }
        }

        // Generate cut edges
        for (int i = 0; i < rings; i++)
        {
            int outerA = i * rowSize;
            int outerB = (i + 1) * rowSize;

            int innerA = outerA + surfaceSize;
            int innerB = outerB + surfaceSize;

            // Left cut edge
            triangles[index++] = outerA;
            triangles[index++] = innerA;
            triangles[index++] = outerB;

            triangles[index++] = innerA;
            triangles[index++] = innerB;
            triangles[index++] = outerB;

            // Right cut edge
            int outerRightA = outerA + segments;
            int outerRightB = outerB + segments;

            int innerRightA = outerRightA + surfaceSize;
            int innerRightB = outerRightB + surfaceSize;

            triangles[index++] = outerRightA;
            triangles[index++] = outerRightB;
            triangles[index++] = innerRightA;

            triangles[index++] = innerRightA;
            triangles[index++] = outerRightB;
            triangles[index++] = innerRightB;
        }

        mesh.vertices = vertices;

        mesh.uv = uvs;

        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        mesh.RecalculateBounds();

        return mesh;
    }
}