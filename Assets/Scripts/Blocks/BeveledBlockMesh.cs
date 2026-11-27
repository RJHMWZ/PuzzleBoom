using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>Six planar faces joined by real rounded bevel geometry; Y is height.</summary>
    public static class BeveledBlockMesh
    {
        public static Mesh Create(Vector3 size, float radius, int bevelSegments = 2)
        {
            if (!(size.x > 0 && size.y > 0 && size.z > 0) ||
                float.IsInfinity(size.x) || float.IsInfinity(size.y) || float.IsInfinity(size.z))
                throw new System.ArgumentOutOfRangeException(nameof(size), "Mesh dimensions must be finite and positive.");
            var half = size * .5f;
            radius = Mathf.Clamp(radius, .001f, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * .99f);
            bevelSegments = Mathf.Clamp(bevelSegments, 1, 4);
            var inner = half - Vector3.one * radius;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                var us = Coordinates(half[u], inner[u], bevelSegments);
                var vs = Coordinates(half[v], inner[v], bevelSegments);
                int first = vertices.Count;
                foreach (float y in vs)
                foreach (float x in us)
                {
                    var p = Vector3.zero;
                    p[axis] = half[axis] * sign;
                    p[u] = x;
                    p[v] = y;
                    var core = new Vector3(Mathf.Clamp(p.x, -inner.x, inner.x),
                        Mathf.Clamp(p.y, -inner.y, inner.y), Mathf.Clamp(p.z, -inner.z, inner.z));
                    var n = (p - core).normalized;
                    vertices.Add(core + n * radius + Vector3.up * half.y);
                }
                for (int y = 0; y < vs.Count - 1; y++)
                for (int x = 0; x < us.Count - 1; x++)
                {
                    int a = first + y * us.Count + x, b = a + 1, c = a + us.Count, d = c + 1;
                    if (sign > 0) { triangles.Add(a); triangles.Add(b); triangles.Add(c); triangles.Add(b); triangles.Add(d); triangles.Add(c); }
                    else { triangles.Add(a); triangles.Add(c); triangles.Add(b); triangles.Add(b); triangles.Add(c); triangles.Add(d); }
                }
            }
            // The reference has painted, planar chamfers rather than sphere-like shading.
            var faceVertices = new List<Vector3>();
            var faceNormals = new List<Vector3>();
            var faceColors = new List<Color>();
            for (int i = 0; i < triangles.Count; i += 3)
            {
                var a = vertices[triangles[i]];
                var b = vertices[triangles[i+1]];
                var c = vertices[triangles[i+2]];
                var cross = Vector3.Cross(b-a,c-a);
                // Vector3.normalized returns zero below Unity's epsilon. Thin tile bevels
                // have valid triangles smaller than that threshold, so normalize explicitly.
                if (!(cross.sqrMagnitude > 0))
                    throw new System.InvalidOperationException("Beveled block contains a degenerate triangle.");
                var normal = cross / Mathf.Sqrt(cross.sqrMagnitude);
                float paint = Mathf.Lerp(.67f,1,Mathf.Clamp01(normal.y));
                for (int j = 0; j < 3; j++)
                {
                    faceVertices.Add(vertices[triangles[i+j]]);
                    faceNormals.Add(normal);
                    faceColors.Add(new Color(paint,paint,paint,1));
                }
            }
            var mesh = new Mesh { name = "Bluzzle rounded bevel" };
            mesh.SetVertices(faceVertices);
            mesh.SetNormals(faceNormals);
            mesh.SetColors(faceColors);
            var faceIndices = new int[faceVertices.Count];
            for (int i = 0; i < faceIndices.Length; i++) faceIndices[i] = i;
            mesh.SetTriangles(faceIndices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static List<float> Coordinates(float half, float inner, int segments)
        {
            var values = new List<float>();
            for (int i = 0; i <= segments; i++) values.Add(Mathf.Lerp(-half, -inner, i / (float)segments));
            for (int i = 0; i <= segments; i++) values.Add(Mathf.Lerp(inner, half, i / (float)segments));
            return values;
        }
    }
}
