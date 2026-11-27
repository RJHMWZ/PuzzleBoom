using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ArcGraphic : MaskableGraphic
    {
        private float value=1;
        public float Thickness=8;
        public float Value {get=>value;set{float v=Mathf.Clamp01(value);if(Mathf.Abs(this.value-v)>.0001f){this.value=v;SetVerticesDirty();}}}
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();if(value<=0)return;var rect=rectTransform.rect;float outer=Mathf.Min(rect.width,rect.height)*.5f,inner=outer-Thickness;
            int segments=Mathf.Max(1,Mathf.CeilToInt(96*value));
            for(int i=0;i<=segments;i++)
            {
                float angle=(90-360*value*i/segments)*Mathf.Deg2Rad;var direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                var a=UIVertex.simpleVert;a.color=color;a.position=rect.center+direction*inner;mesh.AddVert(a);a.position=rect.center+direction*outer;mesh.AddVert(a);
                if(i>0){int n=i*2;mesh.AddTriangle(n-2,n-1,n);mesh.AddTriangle(n-1,n+1,n);}
            }
        }
    }
}
