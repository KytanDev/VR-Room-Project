using System;
using System.Collections.Generic;
using UnityEngine;

// A lightweight, fixed-topology sculpting mesh. All six sides have editable vertices.
// This deliberately DOES NOT preserve volume or create/cut new topology.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class DeformableMetal : MonoBehaviour
{
    public enum BrushMode { Push, Pull, Smooth }

    [Header("Starting Size (local units)")]
    [Min(0.05f)] public float length = 1.2f;    // X
    [Min(0.05f)] public float thickness = 0.3f; // Y
    [Min(0.05f)] public float width = 0.5f;     // Z

    [Header("Surface Resolution (start low)")]
    [Range(4, 64)] public int xSegments = 32;
    [Range(4, 64)] public int ySegments = 10;
    [Range(4, 64)] public int zSegments = 16;

    [Header("Optional hammer defaults")]
    [Min(0.01f)] public float impactRadius = 0.13f;

    private Mesh runtimeMesh;
    private MeshCollider meshCollider;
    private Vector3[] vertices;
    private Vector3[] originalVertices;
    private int[][] neighbours;

    private readonly List<Vector3> generatedPositions = new List<Vector3>();
    private readonly List<int> generatedTriangles = new List<int>();
    private readonly Dictionary<Vector3Int, int> vertexIndex = new Dictionary<Vector3Int, int>();

    private void Awake()
    {
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        generatedPositions.Clear();
        generatedTriangles.Clear();
        vertexIndex.Clear();

        // The order of the U/V axes sets outward-facing triangle winding.
        // Top (+Y): U=Z, V=X
        AddFace(zSegments, xSegments, (u, v) => new Vector3Int(v, ySegments, u));
        // Bottom (-Y): U=X, V=Z
        AddFace(xSegments, zSegments, (u, v) => new Vector3Int(u, 0, v));
        // Right (+X): U=Y, V=Z
        AddFace(ySegments, zSegments, (u, v) => new Vector3Int(xSegments, u, v));
        // Left (-X): U=Z, V=Y
        AddFace(zSegments, ySegments, (u, v) => new Vector3Int(0, v, u));
        // Front (+Z): U=X, V=Y
        AddFace(xSegments, ySegments, (u, v) => new Vector3Int(u, v, zSegments));
        // Back (-Z): U=Y, V=X
        AddFace(ySegments, xSegments, (u, v) => new Vector3Int(v, u, 0));

        vertices = generatedPositions.ToArray();
        originalVertices = (Vector3[])vertices.Clone();
        BuildNeighbours();

        runtimeMesh = new Mesh { name = "Six-Sided Sculptable Billet" };
        runtimeMesh.MarkDynamic();
        runtimeMesh.vertices = vertices;
        runtimeMesh.triangles = generatedTriangles.ToArray();
        runtimeMesh.RecalculateNormals();
        runtimeMesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = runtimeMesh;
        meshCollider = GetComponent<MeshCollider>();
        meshCollider.convex = false; // Static, detailed mesh for accurate ray hits.
        meshCollider.sharedMesh = runtimeMesh;
    }

    // Every grid location maps to ONE vertex shared by all adjoining faces.
    // This is what prevents the six faces from splitting at the edges.
    private int GetVertex(int x, int y, int z)
    {
        var key = new Vector3Int(x, y, z);
        if (vertexIndex.TryGetValue(key, out int existing))
            return existing;

        Vector3 position = new Vector3(
            ((float)x / xSegments - 0.5f) * length,
            ((float)y / ySegments - 0.5f) * thickness,
            ((float)z / zSegments - 0.5f) * width);

        int index = generatedPositions.Count;
        generatedPositions.Add(position);
        vertexIndex.Add(key, index);
        return index;
    }

    private void AddFace(int uSegments, int vSegments, Func<int, int, Vector3Int> gridPosition)
    {
        int stride = uSegments + 1;
        int[] faceIndices = new int[(uSegments + 1) * (vSegments + 1)];

        for (int v = 0; v <= vSegments; v++)
        {
            for (int u = 0; u <= uSegments; u++)
            {
                Vector3Int p = gridPosition(u, v);
                faceIndices[u + v * stride] = GetVertex(p.x, p.y, p.z);
            }
        }

        for (int v = 0; v < vSegments; v++)
        {
            for (int u = 0; u < uSegments; u++)
            {
                int a = faceIndices[u + v * stride];
                int b = faceIndices[u + 1 + v * stride];
                int c = faceIndices[u + (v + 1) * stride];
                int d = faceIndices[u + 1 + (v + 1) * stride];

                generatedTriangles.Add(a); generatedTriangles.Add(b); generatedTriangles.Add(c);
                generatedTriangles.Add(b); generatedTriangles.Add(d); generatedTriangles.Add(c);
            }
        }
    }

    // Precompute directly connected vertices, so Smooth is cheap at runtime.
    private void BuildNeighbours()
    {
        var sets = new HashSet<int>[vertices.Length];
        for (int i = 0; i < sets.Length; i++) sets[i] = new HashSet<int>();

        for (int t = 0; t < generatedTriangles.Count; t += 3)
        {
            int a = generatedTriangles[t];
            int b = generatedTriangles[t + 1];
            int c = generatedTriangles[t + 2];
            sets[a].Add(b); sets[a].Add(c);
            sets[b].Add(a); sets[b].Add(c);
            sets[c].Add(a); sets[c].Add(b);
        }

        neighbours = new int[sets.Length][];
        for (int i = 0; i < sets.Length; i++)
        {
            neighbours[i] = new int[sets[i].Count];
            sets[i].CopyTo(neighbours[i]);
        }
    }

    // 'amount' is local-units of movement for Push/Pull, or 0..1 blend for Smooth.
    // Pass Time.deltaTime * speed from continuous mouse tools.
    public void ApplyBrush(Vector3 worldPoint, Vector3 worldNormal,
                           float radius, float amount, BrushMode mode)
    {
        if (runtimeMesh == null || radius <= 0f || amount <= 0f) return;

        Vector3 point = transform.InverseTransformPoint(worldPoint);
        Vector3 normal = transform.InverseTransformDirection(worldNormal).normalized;
        if (normal.sqrMagnitude < 0.5f) return;

        Vector3[] snapshot = mode == BrushMode.Smooth ? (Vector3[])vertices.Clone() : vertices;
        Vector3[] surfaceNormals = runtimeMesh.normals;
        bool changed = false;

        for (int i = 0; i < vertices.Length; i++)
        {
            float distance = Vector3.Distance(snapshot[i], point);
            if (distance >= radius) continue;

            // Do not deform the hidden opposite side of a thin workpiece.
            // Edge vertices are shared, so their normals can face diagonally.
            if (Vector3.Dot(surfaceNormals[i], normal) < 0.05f) continue;

            float t = 1f - distance / radius;
            float influence = t * t * (3f - 2f * t); // Smooth falloff.

            if (mode == BrushMode.Smooth)
            {
                int[] connected = neighbours[i];
                if (connected.Length == 0) continue;

                Vector3 average = Vector3.zero;
                for (int n = 0; n < connected.Length; n++)
                    average += snapshot[connected[n]];
                average /= connected.Length;

                vertices[i] = Vector3.Lerp(snapshot[i], average,
                    Mathf.Clamp01(amount * influence));
            }
            else
            {
                float sign = mode == BrushMode.Push ? -1f : 1f;
                vertices[i] += normal * (sign * amount * influence);
            }

            changed = true;
        }

        if (changed) UpdateMesh();
    }

    // Compatible with the original hammer's two-argument method.
    // The three-argument version is preferable because it supplies the actual surface normal.
    public void Deform(Vector3 worldPoint, float force)
    {
        Vector3 approximateNormal = (worldPoint - transform.position).normalized;
        ApplyBrush(worldPoint, approximateNormal, impactRadius, force, BrushMode.Push);
    }

    public void Deform(Vector3 worldPoint, Vector3 worldNormal, float force)
    {
        ApplyBrush(worldPoint, worldNormal, impactRadius, force, BrushMode.Push);
    }

    public void ResetShape()
    {
        if (originalVertices == null) return;
        vertices = (Vector3[])originalVertices.Clone();
        UpdateMesh();
    }

    private void UpdateMesh()
    {
        runtimeMesh.vertices = vertices;
        runtimeMesh.RecalculateNormals();
        runtimeMesh.RecalculateBounds();

        // VR mode uses a BoxCollider physics proxy and disables this detailed
        // non-convex MeshCollider. Don't recook a collider that isn't in use.
        if (meshCollider != null && meshCollider.enabled)
        {
            meshCollider.sharedMesh = null;
            meshCollider.sharedMesh = runtimeMesh;
        }
    }

    private void OnDestroy()
    {
        if (runtimeMesh != null) Destroy(runtimeMesh);
    }
}
