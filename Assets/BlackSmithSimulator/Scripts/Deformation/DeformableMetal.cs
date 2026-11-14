using System.Collections.Generic;
using UnityEngine;

// A procedural metal billet that can be permanently dented by impacts.
// This first prototype deforms only the TOP surface. It does not conserve volume.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DeformableMetal : MonoBehaviour
{
    [Header("Billet Dimensions (local units)")]
    [Min(0.01f)] public float length = 1.2f;      
    [Min(0.01f)] public float width = 0.5f;       
    [Min(0.01f)] public float thickness = 0.2f;   

    [Header("Mesh Resolution")]
    public int xSegments = 96;      // Number of cells along X.
    public int zSegments = 48;      // Number of cells along Z.

    [Header("Deformation")]
    [Min(0.001f)] public float impactRadius = 0.15f; // Radius of affected area in XZ plane.
    [Min(0f)] public float deformationStrength = 0.04f;
    [Min(0.001f)] public float minimumThickness = 0.025f;

    private Mesh mesh;                             
    private MeshCollider metalCollider;            
    private Vector3[] vertices;                    
    private int topVertexCount;                    // First N vertices belong to the top surface.

    private void Start()
    {
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        mesh = new Mesh { name = "Deformable Billet" };
        mesh.MarkDynamic(); // Hint to Unity that the vertices will change frequently.

        List<Vector3> positions = new List<Vector3>();
        List<int> triangles = new List<int>();

        // Each X-column contains (zSegments + 1) vertices, including both endpoints.
        int row = zSegments + 1;
        topVertexCount = (xSegments + 1) * row;

        // Create TWO matching vertex grids: top first, then bottom.
        // Using the same X/Z coordinates lets us join their borders with side faces.
        for (int layer = 0; layer < 2; layer++)
        {
            float y = layer == 0 ? thickness * 0.5f : -thickness * 0.5f;
            for (int x = 0; x <= xSegments; x++)
            {
                for (int z = 0; z <= zSegments; z++)
                {
                    // Normalize grid coordinates into 0..1, shift to -0.5..0.5,
                    // then scale to the requested physical dimensions.
                    float px = ((float)x / xSegments - 0.5f) * length;
                    float pz = ((float)z / zSegments - 0.5f) * width;
                    positions.Add(new Vector3(px, y, pz));
                }
            }
        }

        // Turn each rectangular grid cell into two triangles.
        // Triangle winding determines which direction the face points.
        for (int x = 0; x < xSegments; x++)
        {
            for (int z = 0; z < zSegments; z++)
            {
                int a = x * row + z;
                int b = (x + 1) * row + z;
                int c = a + 1;
                int d = b + 1;

                AddQuad(triangles, a, c, b, d); // Top faces point upward.

                int bottom = topVertexCount;
                AddQuad(triangles, bottom + a, bottom + b,
                    bottom + c, bottom + d); // Bottom faces point downward.
            }
        }

        // Join the two grids around the perimeter to make a closed billet.
        // X-boundary strips (near and far Z edges).
        for (int x = 0; x < xSegments; x++)
        {
            int a = x * row;
            int b = (x + 1) * row;
            AddQuad(triangles, a, b, a + topVertexCount, b + topVertexCount);

            a += zSegments;
            b += zSegments;
            AddQuad(triangles, b, a, b + topVertexCount, a + topVertexCount);
        }

        // Z-boundary strips (left and right X edges).
        for (int z = 0; z < zSegments; z++)
        {
            int a = z;
            int b = z + 1;
            AddQuad(triangles, b, a, b + topVertexCount, a + topVertexCount);

            a = xSegments * row + z;
            b = a + 1;
            AddQuad(triangles, a, b, a + topVertexCount, b + topVertexCount);
        }

        vertices = positions.ToArray();
        mesh.vertices = vertices;
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals(); // Lighting reacts to the surface shape.
        mesh.RecalculateBounds();  // Rendering bounds cover the geometry.

        GetComponent<MeshFilter>().sharedMesh = mesh;
        metalCollider = GetComponent<MeshCollider>();
        if (metalCollider == null)
            metalCollider = gameObject.AddComponent<MeshCollider>();

        // The billet stays static (no Rigidbody), so a non-convex mesh collider is fine.
        metalCollider.convex = false;
        metalCollider.sharedMesh = mesh;
    }

    // A quad is rendered as TWO triangles, each represented by three vertex indices.
    private static void AddQuad(List<int> triangles, int a, int b, int c, int d)
    {
        triangles.Add(a); triangles.Add(b); triangles.Add(c);
        triangles.Add(b); triangles.Add(d); triangles.Add(c);
    }

    // Called by the hammer. worldPoint is the collision position in world space;
    public void Deform(Vector3 worldPoint, float force)
    {
        if (mesh == null || force <= 0f) return;

        // Vertex positions are stored relative to this object, so convert the hit
        // from WORLD coordinates into the billet's LOCAL coordinate system.
        Vector3 localPoint = transform.InverseTransformPoint(worldPoint);
        float bottomY = -thickness * 0.5f;
        float lowestAllowedY = bottomY + Mathf.Min(minimumThickness, thickness);
        bool changed = false;

        // Only change the top grid. Bottom vertices stay fixed against the anvil.
        for (int i = 0; i < topVertexCount; i++)
        {
            Vector3 vertex = vertices[i];

            // IMPORTANT: the billet's top lies in the XZ plane. Using XY here
            // makes all Z positions at a given X deform together: a long ridge! (Ask how I know)
            float distance = Vector2.Distance(
                new Vector2(vertex.x, vertex.z),
                new Vector2(localPoint.x, localPoint.z));

            if (distance >= impactRadius) continue;

            // Smooth radial falloff: 1 at the impact center, 0 at the radius edge.
            // Squaring makes the edge softer and concentrates deformation centrally.
            float falloff = 1f - distance / impactRadius;
            falloff *= falloff;

            float displacement = deformationStrength * force * falloff;

            // Move DOWN, but do not let the top pass through the bottom surface.
            float newY = Mathf.Max(lowestAllowedY, vertex.y - displacement);
            if (Mathf.Approximately(newY, vertex.y)) continue;

            vertex.y = newY;
            vertices[i] = vertex;
            changed = true;
        }

        if (!changed) return;

        // Upload edited vertices to the render mesh and update lighting/bounds.
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // Refresh collision geometry so the next hit contacts the new surface.
        // This is not performance friendly, gonna need to find a different way to do this less frequently to optimize for VR
        metalCollider.sharedMesh = null;
        metalCollider.sharedMesh = mesh;
    }

    private void OnDestroy()
    {
        // We own this runtime mesh, so clean it up when the object is destroyed.
        if (mesh != null) Destroy(mesh);
    }
}
