using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GridlinesDrawer : MonoBehaviour
{
    [SerializeField] private Material lineMaterial;
    [SerializeField] private Grid grid;
    private const float OffsetX = 1f, OffsetY = 1f;

    private Camera cam;
    private Mesh mesh;
    private float lastOrthographicSize, lastAspect;

    void Awake()
    {
        cam = Camera.main;

        mesh = new Mesh
        {
            name = "Gridlines Mesh"
        };
        mesh.MarkDynamic();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshRenderer>().sharedMaterial = lineMaterial;
    }

    void Start() => RebuildMesh();

    void LateUpdate()
    {
        if (cam == null || grid == null || !cam.orthographic) return;

        bool layoutChanged =
        !Mathf.Approximately(cam.orthographicSize, lastOrthographicSize) ||
        !Mathf.Approximately(cam.aspect, lastAspect);

        if (layoutChanged || mesh.vertexCount == 0)
            RebuildMesh();

        // La malla se genera relativa a la cámara, así que al mover la cámara
        // solo desplazamos este objeto; no volvemos a crear vértices.
        transform.position = new Vector3(
            cam.transform.position.x,
            cam.transform.position.y,
            transform.position.z);
    }

    private void RebuildMesh()
    {
        float cellWidth = grid.cellSize.x + grid.cellGap.x;
        float cellHeight = grid.cellSize.y + grid.cellGap.y;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float left = Mathf.Floor((-halfWidth - OffsetX) / cellWidth)
                     * cellWidth + OffsetX;
        float right = halfWidth + cellWidth;

        float bottom = Mathf.Floor((-halfHeight - OffsetY) / cellHeight)
                       * cellHeight + OffsetY;
        float top = halfHeight + cellHeight;

        

        int verticalCount = Mathf.CeilToInt((right - left) / cellWidth) + 1;
        int horizontalCount = Mathf.CeilToInt((top - bottom) / cellHeight) + 1;

        Vector3[] vertices = new Vector3[(verticalCount + horizontalCount) * 4];
        int[] triangles = new int[(verticalCount + horizontalCount) * 6];
        int vertexIndex = 0, triangleIndex = 0;
        // Líneas verticales, con grosor igual al gap horizontal.
        for (int i = 0; i < verticalCount; i++)
        {
            float x = left + i * cellWidth;
            AddQuad(vertices, triangles, ref vertexIndex, ref triangleIndex, new(x, bottom, 0f), new(x + grid.cellGap.x, top, 0f), transform.InverseTransformPoint);
        }
        // Líneas horizontales, con grosor igual al gap vertical.
        for (int i = 0; i < horizontalCount; i++)
        {
            float y = bottom + i * cellHeight;
            AddQuad(vertices, triangles, ref vertexIndex, ref triangleIndex, new(left, y, 0f), new(right, y + grid.cellGap.y, 0f), transform.InverseTransformPoint);
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        lastOrthographicSize = cam.orthographicSize;
        lastAspect = cam.aspect;
    }

    private static void AddQuad(Vector3[] vertices, int[] triangles, ref int vertexIndex, ref int triangleIndex, Vector3 min, Vector3 max, System.Func<Vector3, Vector3> toLocal)
    {
        vertices[vertexIndex] = toLocal(new Vector3(min.x, min.y, min.z));
        vertices[vertexIndex + 1] = toLocal(new Vector3(min.x, max.y, max.z));
        vertices[vertexIndex + 2] = toLocal(new Vector3(max.x, max.y, max.z));
        vertices[vertexIndex + 3] = toLocal(new Vector3(max.x, min.y, min.z));

        triangles[triangleIndex] = vertexIndex;
        triangles[triangleIndex + 1] = vertexIndex + 1;
        triangles[triangleIndex + 2] = vertexIndex + 2;

        triangles[triangleIndex + 3] = vertexIndex;
        triangles[triangleIndex + 4] = vertexIndex + 2;
        triangles[triangleIndex + 5] = vertexIndex + 3;

        vertexIndex += 4;
        triangleIndex += 6;
    }
}