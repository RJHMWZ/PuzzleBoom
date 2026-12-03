using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>Four chamfered ceramic shards in one mesh. UV1 contains the pivot of each shard.</summary>
    public static class CeramicShards
    {
        public static Mesh Create(Vector3 size)
        {
            // Cut endpoints and the offset junction match the preview in BluzzleBlock.shader.
            const float edge=.45f;
            Vector2 sw=new Vector2(-edge,-edge), se=new Vector2(edge,-edge);
            Vector2 ne=new Vector2(edge,edge), nw=new Vector2(-edge,edge);
            Vector2 west=new Vector2(-edge,-.14f), south=new Vector2(-.18f,-edge);
            Vector2 east=new Vector2(edge,.10f), north=new Vector2(.105f,edge);
            Vector2 junction=new Vector2(-.055f,.035f);

            var vertices=new List<Vector3>();
            var normals=new List<Vector3>();
            var colors=new List<Color32>();
            var pivots=new List<Vector3>();
            var shapeScale=new Vector2(size.x/.9f,size.z/.9f);
            AddShard(sw,south,junction,west);
            AddShard(south,se,east,junction);
            AddShard(junction,east,ne,north);
            AddShard(west,junction,north,nw);
            var mesh=new Mesh{name="Four glazed ceramic fragments"};
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetUVs(1,pivots);
            var triangles=new int[vertices.Count];
            for(int i=0;i<triangles.Length;i++)triangles[i]=i;
            mesh.SetTriangles(triangles,0);
            var bounds=mesh.bounds;
            bounds.Expand(new Vector3(.9f,.7f,.9f));
            mesh.bounds=bounds;
            mesh.UploadMeshData(true);
            return mesh;

            void AddShard(Vector2 a,Vector2 b,Vector2 c,Vector2 d)
            {
                var points=new[]{a,b,c,d};
                var middle=Vector2.Scale((a+b+c+d)*.25f,shapeScale);
                var pivot=new Vector3(middle.x,size.y*.54f,middle.y);
                var face=new Vector3[4];
                var shoulder=new Vector3[4];
                var foot=new Vector3[4];
                for(int i=0;i<4;i++)
                {
                    var point=Vector2.Scale(points[i],shapeScale);
                    var outer=Vector2.Lerp(point,middle,.05f);
                    var inner=Vector2.Lerp(outer,middle,.15f);
                    face[i]=new Vector3(inner.x,size.y,inner.y);
                    shoulder[i]=new Vector3(outer.x,size.y*.92f,outer.y);
                    foot[i]=new Vector3(inner.x,size.y*.12f,inner.y);
                }
                Quad(face[0],face[1],face[2],face[3],Vector3.up,255);
                Quad(foot[0],foot[1],foot[2],foot[3],Vector3.down,159);
                for(int i=0;i<4;i++)
                {
                    int j=(i+1)%4;
                    var outward=(shoulder[i]+shoulder[j])*.5f-pivot;
                    outward.y=0;
                    Quad(shoulder[i],shoulder[j],face[j],face[i],outward,225);
                    Quad(foot[i],foot[j],shoulder[j],shoulder[i],outward,182);
                }

                void Quad(Vector3 p,Vector3 q,Vector3 r,Vector3 s,Vector3 outward,byte tone)
                {
                    Triangle(p,q,r,outward,tone);
                    Triangle(p,r,s,outward,tone);
                }
                void Triangle(Vector3 p,Vector3 q,Vector3 r,Vector3 outward,byte tone)
                {
                    var n=Vector3.Cross(q-p,r-p);
                    if(Vector3.Dot(n,outward)<0)
                    {
                        var swap=q;q=r;r=swap;
                        n=-n;
                    }
                    vertices.Add(p);vertices.Add(q);vertices.Add(r);
                    n.Normalize();
                    for(int i=0;i<3;i++)
                    {
                        normals.Add(n);
                        colors.Add(new Color32(tone,tone,tone,255));
                        pivots.Add(pivot);
                    }
                }
            }
        }
    }
}
