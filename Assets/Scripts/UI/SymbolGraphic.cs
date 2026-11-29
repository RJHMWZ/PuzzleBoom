using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    public enum Symbol { Play,Pause,Back,Close,Home,Restart,Trophy,Settings,Clock,Music,Sound,Vibrate,Hint,Check,Rotate,Star,Help,ReduceMotion,Forward }
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SymbolGraphic : MaskableGraphic
    {
        public Symbol symbol;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            switch(symbol)
            {
                case Symbol.Play: Polygon(vh,new[]{new Vector2(-.32f,-.45f),new Vector2(.45f,0),new Vector2(-.32f,.45f)});break;
                case Symbol.Pause: Rect(vh,-.32f,-.42f,.22f,.84f);Rect(vh,.1f,-.42f,.22f,.84f);break;
                case Symbol.Close: Line(vh,new Vector2(-.32f,-.32f),new Vector2(.32f,.32f),.12f);Line(vh,new Vector2(-.32f,.32f),new Vector2(.32f,-.32f),.12f);break;
                case Symbol.Back: Line(vh,new Vector2(.2f,-.42f),new Vector2(-.22f,0),.12f);Line(vh,new Vector2(-.22f,0),new Vector2(.2f,.42f),.12f);break;
                case Symbol.Forward: Line(vh,new Vector2(-.2f,-.35f),new Vector2(.16f,0),.1f);Line(vh,new Vector2(.16f,0),new Vector2(-.2f,.35f),.1f);break;
                case Symbol.Home: Polygon(vh,new[]{new Vector2(-.48f,.03f),new Vector2(0,.48f),new Vector2(.48f,.03f)});Rect(vh,-.3f,-.42f,.6f,.5f);break;
                case Symbol.Check: Line(vh,new Vector2(-.4f,0),new Vector2(-.1f,-.3f),.12f);Line(vh,new Vector2(-.1f,-.3f),new Vector2(.42f,.35f),.12f);break;
                case Symbol.Clock: Ring(vh,.43f,.07f,0,360);Line(vh,Vector2.zero,new Vector2(0,.28f),.07f);Line(vh,Vector2.zero,new Vector2(.22f,-.1f),.07f);break;
                case Symbol.Rotate:
                case Symbol.Restart: Ring(vh,.34f,.09f,30,325);Polygon(vh,new[]{new Vector2(-.04f,.23f),new Vector2(.3f,.47f),new Vector2(.34f,.08f)});if(symbol==Symbol.Rotate)Rect(vh,-.12f,-.12f,.24f,.24f);break;
                case Symbol.Trophy:
                    Polygon(vh,new[]{new Vector2(-.29f,.4f),new Vector2(.29f,.4f),new Vector2(.25f,.04f),new Vector2(.12f,-.08f),new Vector2(-.12f,-.08f),new Vector2(-.25f,.04f)});
                    Ring(vh,.17f,.065f,75,285,new Vector2(-.29f,.2f));Ring(vh,.17f,.065f,-105,105,new Vector2(.29f,.2f));
                    Rect(vh,-.06f,-.32f,.12f,.3f);Rect(vh,-.23f,-.43f,.46f,.13f);break;
                case Symbol.Star:
                    int start=vh.currentVertCount;Vertex(vh,Vector2.zero);
                    for(int i=0;i<10;i++){float angle=(90+i*36)*Mathf.Deg2Rad;Vertex(vh,new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(i%2==0?.49f:.21f));}
                    for(int i=0;i<10;i++)vh.AddTriangle(start,start+i+1,start+(i+1)%10+1);break;
                case Symbol.Help:
                    Ring(vh,.18f,.1f,-65,180,new Vector2(0,.2f));Line(vh,new Vector2(.08f,.04f),new Vector2(-.04f,-.12f),.1f);Disc(vh,new Vector2(-.04f,-.34f),.07f);break;
                case Symbol.ReduceMotion:
                    Rect(vh,.05f,-.23f,.3f,.46f);Rect(vh,-.23f,.18f,.2f,.05f);Rect(vh,-.47f,0,.45f,.05f);Rect(vh,-.32f,-.18f,.29f,.05f);break;
                case Symbol.Settings:
                    Ring(vh,.29f,.13f,0,360);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Line(vh,new Vector2(Mathf.Cos(a),Mathf.Sin(a))*.24f,new Vector2(Mathf.Cos(a),Mathf.Sin(a))*.47f,.12f);}break;
                case Symbol.Music: Line(vh,new Vector2(-.16f,-.15f),new Vector2(-.16f,.35f),.08f);Line(vh,new Vector2(.3f,-.08f),new Vector2(.3f,.42f),.08f);Line(vh,new Vector2(-.16f,.35f),new Vector2(.3f,.42f),.1f);Disc(vh,new Vector2(-.26f,-.2f),.15f);Disc(vh,new Vector2(.2f,-.13f),.15f);break;
                case Symbol.Sound: Rect(vh,-.42f,-.16f,.2f,.32f);Polygon(vh,new[]{new Vector2(-.25f,-.16f),new Vector2(.05f,-.4f),new Vector2(.05f,.4f),new Vector2(-.25f,.16f)});Line(vh,new Vector2(.22f,-.3f),new Vector2(.35f,0),.06f);Line(vh,new Vector2(.35f,0),new Vector2(.22f,.3f),.06f);break;
                case Symbol.Vibrate: Rect(vh,-.15f,-.38f,.3f,.76f);for(int s=-1;s<=1;s+=2){Line(vh,new Vector2(.32f*s,-.3f),new Vector2(.44f*s,-.1f),.04f);Line(vh,new Vector2(.44f*s,-.1f),new Vector2(.32f*s,.1f),.04f);Line(vh,new Vector2(.32f*s,.1f),new Vector2(.44f*s,.3f),.04f);}break;
                case Symbol.Hint: Disc(vh,new Vector2(0,.15f),.29f);Rect(vh,-.12f,-.28f,.24f,.25f);Rect(vh,-.1f,-.42f,.2f,.08f);break;
            }
        }
        private void Vertex(VertexHelper vh,Vector2 p){var v=UIVertex.simpleVert;var r=rectTransform.rect;v.position=new Vector3(r.center.x+p.x*r.width,r.center.y+p.y*r.height,0);v.color=color;vh.AddVert(v);}
        private void Polygon(VertexHelper vh,Vector2[] points){int start=vh.currentVertCount;foreach(var p in points)Vertex(vh,p);for(int i=1;i<points.Length-1;i++)vh.AddTriangle(start,start+i,start+i+1);}
        private void Rect(VertexHelper vh,float x,float y,float w,float h)=>Polygon(vh,new[]{new Vector2(x,y),new Vector2(x,y+h),new Vector2(x+w,y+h),new Vector2(x+w,y)});
        private void Line(VertexHelper vh,Vector2 a,Vector2 b,float thickness){var n=new Vector2(-(b-a).y,(b-a).x).normalized*thickness*.5f;Polygon(vh,new[]{a+n,b+n,b-n,a-n});}
        private void Disc(VertexHelper vh,Vector2 center,float radius){var points=new Vector2[24];for(int i=0;i<points.Length;i++){float a=i*Mathf.PI*2/points.Length;points[i]=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;}Polygon(vh,points);}
        private void Ring(VertexHelper vh,float radius,float thickness,float from,float to,Vector2 center=default)
        {for(int i=0;i<64;i++){float a=Mathf.Lerp(from,to,i/64f)*Mathf.Deg2Rad,b=Mathf.Lerp(from,to,(i+1)/64f)*Mathf.Deg2Rad;var p=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var q=new Vector2(Mathf.Cos(b),Mathf.Sin(b));Polygon(vh,new[]{center+p*(radius-thickness*.5f),center+p*(radius+thickness*.5f),center+q*(radius+thickness*.5f),center+q*(radius-thickness*.5f)});}}
    }
}
