using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>A box with six flat faces, twelve planar chamfers and eight corner cuts; Y is height.</summary>
    public static class BeveledBlockMesh
    {
        // Retain bevelSegments for existing callers. Planar chamfers need no subdivisions.
        public static Mesh Create(Vector3 size, float radius, int bevelSegments = 2)
        {
            if (!(size.x > 0 && size.y > 0 && size.z > 0) ||
                float.IsInfinity(size.x) || float.IsInfinity(size.y) || float.IsInfinity(size.z) ||
                float.IsNaN(radius) || float.IsInfinity(radius))
                throw new System.ArgumentOutOfRangeException(nameof(size), "Mesh dimensions and bevel must be finite; dimensions must be positive.");
            var half = size * .5f;
            radius = Mathf.Clamp(radius, .001f, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * .99f);
            var inner = half - Vector3.one * radius;
            var vertices = new List<Vector3>(132);
            var normals = new List<Vector3>(132);
            var colors = new List<Color>(132);

            void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
            {
                var cross = Vector3.Cross(b-a,c-a);
                if (!(cross.sqrMagnitude > 0))
                    throw new System.InvalidOperationException("Beveled block contains a degenerate triangle.");
                if (Vector3.Dot(cross,outward) < 0) { var swap=b; b=c; c=swap; cross=-cross; }
                // Thin tile bevels are below Vector3.normalized's epsilon.
                var normal = cross / Mathf.Sqrt(cross.sqrMagnitude);
                float paint = Mathf.Lerp(.67f,1,Mathf.Clamp01(normal.y));
                var lift = Vector3.up * half.y;
                vertices.Add(a+lift); vertices.Add(b+lift); vertices.Add(c+lift);
                for (int i=0;i<3;i++) { normals.Add(normal); colors.Add(new Color(paint,paint,paint,1)); }
            }
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
            { Triangle(a,b,c,outward); Triangle(a,c,d,outward); }

            for (int axis=0;axis<3;axis++)
            for (int sign=-1;sign<=1;sign+=2)
            {
                int u=(axis+1)%3,v=(axis+2)%3;
                var a=Vector3.zero; a[axis]=sign*half[axis]; a[u]=-inner[u]; a[v]=-inner[v];
                var b=a; b[u]=inner[u]; var c=b; c[v]=inner[v]; var d=a; d[v]=inner[v];
                var outward=Vector3.zero; outward[axis]=sign;
                Quad(a,b,c,d,outward);
            }
            for (int axis=0;axis<3;axis++)
            for (int su=-1;su<=1;su+=2)
            for (int sv=-1;sv<=1;sv+=2)
            {
                int u=(axis+1)%3,v=(axis+2)%3;
                var a=Vector3.zero; a[axis]=-inner[axis]; a[u]=su*half[u]; a[v]=sv*inner[v];
                var b=a; b[axis]=inner[axis];
                var c=b; c[u]=su*inner[u]; c[v]=sv*half[v];
                var d=c; d[axis]=-inner[axis];
                var outward=Vector3.zero; outward[u]=su; outward[v]=sv;
                Quad(a,b,c,d,outward);
            }
            for (int sx=-1;sx<=1;sx+=2)
            for (int sy=-1;sy<=1;sy+=2)
            for (int sz=-1;sz<=1;sz+=2)
            {
                var a=new Vector3(sx*half.x,sy*inner.y,sz*inner.z);
                var b=new Vector3(sx*inner.x,sy*half.y,sz*inner.z);
                var c=new Vector3(sx*inner.x,sy*inner.y,sz*half.z);
                Triangle(a,b,c,new Vector3(sx,sy,sz));
            }
            var mesh = new Mesh { name = "Bluzzle planar chamfer" };
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetColors(colors);
            var indices=new int[vertices.Count]; for(int i=0;i<indices.Length;i++)indices[i]=i;
            mesh.SetTriangles(indices,0); mesh.RecalculateBounds();
            return mesh;
        }
    }
}
