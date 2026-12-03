using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FlowerTransitionGraphic : MaskableGraphic
    {
        private const int Segments=128;
        private Texture backdrop;
        private float opening;

        public override Texture mainTexture=>backdrop?backdrop:Texture2D.whiteTexture;

        public void Configure(Texture texture)
        {
            backdrop=texture;
            color=new Color32(255,249,234,255);
            SetAllDirty();
        }

        public void SetOpening(float value)
        {
            opening=value;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect=rectTransform.rect;
            if(opening>=1||rect.width<=0||rect.height<=0)return;

            float diagonal=rect.size.magnitude*.5f;
            float outer=diagonal*1.6f;
            float radius=outer*opening;
            float fit=(rect.width/rect.height)/(mainTexture.width/(float)mainTexture.height);
            var uvScale=new Vector2(Mathf.Min(1,fit),Mathf.Min(1,1/fit));
            for(int i=0;i<Segments;i++)
            {
                float angle=i*(Mathf.PI*2/Segments);
                var direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float petal=.82f+.18f*Mathf.Cos(angle*6);
                AddVertex(mesh,rect,rect.center+direction*(radius*petal),uvScale);
                AddVertex(mesh,rect,rect.center+direction*outer,uvScale);
            }
            for(int i=0;i<Segments;i++)
            {
                int current=i*2;
                int next=((i+1)%Segments)*2;
                mesh.AddTriangle(current,next,current+1);
                mesh.AddTriangle(current+1,next,next+1);
            }
        }

        private void AddVertex(VertexHelper mesh,Rect rect,Vector2 point,Vector2 scale)
        {
            var centered=point-rect.center;
            var uv=new Vector2(centered.x/rect.width,centered.y/rect.height);
            mesh.AddVert(point,color,Vector2.one*.5f+Vector2.Scale(uv,scale));
        }
    }
}
