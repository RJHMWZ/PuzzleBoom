using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    /// <summary>Lightweight UI meshes that always render in front of the board.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class GardenArtGraphic : MaskableGraphic
    {
        public enum Artwork { Hint, Victory, Retry, Stem, Recovery }
        [SerializeField] private Artwork artwork;
        private Rect[] destinations;
        private Rect tray;
        private float progress=1;
        private Vector2[] stem,shoots;
        private float stemUnit;

        public void Configure(Artwork kind)
        {
            artwork=kind;
            raycastTarget=false;
            SetVerticesDirty();
        }

        public void ShowHint(Rect[] cells,Rect source)
        {
            destinations=cells;
            tray=source;
            SetVerticesDirty();
        }

        public void HideSource()
        {
            if(tray.width==0)return;
            tray=default;
            SetVerticesDirty();
        }

        public void ShowStem(Vector2[] points,Vector2[] branches,float unit)
        {
            stem=points;
            shoots=branches;
            stemUnit=unit;
            SetVerticesDirty();
        }

        public void Reveal(float value)
        {
            progress=value;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(artwork==Artwork.Hint||artwork==Artwork.Recovery)
            {
                if(destinations==null)return;
                bool recovery=artwork==Artwork.Recovery;
                foreach(var cell in destinations)Brackets(mesh,cell,recovery);
                if(tray.width>0)Brackets(mesh,tray,false);
                return;
            }

            float unit=Mathf.Min(rectTransform.rect.width,rectTransform.rect.height);
            if(artwork==Artwork.Stem)
            {
                if(stem==null)return;
                var vine=new Color32(69,115,80,255);
                for(int i=1;i<stem.Length;i++)
                {
                    float growth=Mathf.Clamp01(progress*(stem.Length-1)-(i-1));
                    if(growth<=0)break;
                    var start=stem[i-1];
                    var end=stem[i];
                    var previous=stem[Mathf.Max(0,i-2)];
                    var next=stem[Mathf.Min(stem.Length-1,i+1)];
                    var firstHandle=start+(end-previous)/6;
                    var secondHandle=end-(next-start)/6;
                    var last=start;
                    for(int step=1;step<=8;step++)
                    {
                        float t=growth*step/8f;
                        var from=Vector2.Lerp(start,firstHandle,t);
                        var mid=Vector2.Lerp(firstHandle,secondHandle,t);
                        var to=Vector2.Lerp(secondHandle,end,t);
                        var point=Vector2.Lerp(Vector2.Lerp(from,mid,t),Vector2.Lerp(mid,to,t),t);
                        Segment(mesh,last,point,stemUnit*.048f,vine);
                        last=point;
                    }
                }
                float leaf=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,1,progress));
                if(leaf>0)
                    for(int i=0;i<shoots.Length;i+=2)
                    {
                        var start=shoots[i];
                        var delta=(shoots[i+1]-start)*leaf;
                        var tip=start+delta*.86f;
                        float angle=Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg;
                        Segment(mesh,start,tip,stemUnit*.03f,vine);
                        Leaf(mesh,tip,angle,stemUnit*.24f*leaf,stemUnit*.103f*leaf,new Color32(118,153,94,255));
                    }
                return;
            }

            if(artwork==Artwork.Retry)
            {
                var basePoint=new Vector2(0,-unit*.33f);
                var shoulder=new Vector2(-unit*.06f,-unit*.04f);
                var tip=new Vector2(unit*(.04f+.16f*progress),unit*(.32f-.16f*progress));
                Segment(mesh,basePoint,shoulder,unit*.033f,new Color32(83,111,83,255));
                Segment(mesh,shoulder,tip,unit*.031f,new Color32(83,111,83,255));
                Leaf(mesh,shoulder+new Vector2(-unit*.16f,unit*.06f),144,unit*.24f,unit*.078f,new Color32(128,155,114,255));
                Leaf(mesh,tip,Mathf.Lerp(90,24,progress),unit*.22f,unit*.115f,new Color32(184,110,97,255));
                Leaf(mesh,tip+new Vector2(unit*.057f,-unit*.025f),Mathf.Lerp(64,-16,progress),unit*.18f,unit*.081f,new Color32(232,156,132,255));
                return;
            }

            // Two sprigs sit beside the label, with one gentle unfolding motion.
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<3;i++)
            {
                float spread=Mathf.SmoothStep(.15f,1,progress);
                var point=new Vector2(side*(rectTransform.rect.width*.39f+i*unit*.085f),unit*(-.18f+i*.105f)*spread);
                float angle=side==1?30+i*28:150-i*28;
                Color pigment=i==1?new Color32(200,145,70,255):new Color32(106,142,99,255);
                Leaf(mesh,point,angle,unit*.16f*spread,unit*.059f*spread,pigment);
            }
        }

        private static void Brackets(VertexHelper mesh,Rect cell,bool recovery)
        {
            float length=Mathf.Clamp(Mathf.Min(cell.width,cell.height)*.30f,8,26);
            for(int sx=-1;sx<=1;sx+=2)
            for(int sy=-1;sy<=1;sy+=2)
            {
                var corner=cell.center+new Vector2(sx*cell.width*.5f,sy*cell.height*.5f);
                var across=corner-Vector2.right*sx*length;
                var up=corner-Vector2.up*sy*length;
                var outline=new Color32(48,66,49,255);
                var ivory=recovery?new Color32(255,200,166,255):new Color32(255,232,157,255);
                Segment(mesh,across,corner,8,outline);
                Segment(mesh,corner,up,8,outline);
                Segment(mesh,across,corner,4,ivory);
                Segment(mesh,corner,up,4,ivory);
            }
        }

        private static void Segment(VertexHelper mesh,Vector2 a,Vector2 b,float thickness,Color tint)
        {
            var axis=(b-a).normalized;
            var normal=new Vector2(-axis.y,axis.x)*(thickness*.5f);
            var cap=axis*thickness*.5f;
            int vertex=mesh.currentVertCount;
            mesh.AddVert(a-cap-normal,tint,Vector2.zero);
            mesh.AddVert(a-cap+normal,tint,Vector2.zero);
            mesh.AddVert(b+cap+normal,tint,Vector2.zero);
            mesh.AddVert(b+cap-normal,tint,Vector2.zero);
            mesh.AddTriangle(vertex,vertex+1,vertex+2);
            mesh.AddTriangle(vertex+2,vertex+3,vertex);
        }

        private static void Leaf(VertexHelper mesh,Vector2 center,float angle,float length,float width,Color tint)
        {
            float radians=angle*Mathf.Deg2Rad;
            var axis=new Vector2(Mathf.Cos(radians),Mathf.Sin(radians));
            var normal=new Vector2(-axis.y,axis.x);
            int first=mesh.currentVertCount;
            mesh.AddVert(center,tint,Vector2.zero);
            const int segments=16;
            for(int i=0;i<segments;i++)
            {
                float theta=i*2*Mathf.PI/segments;
                float curve=Mathf.Cos(theta);
                var p=center+axis*(curve*length)+normal*(Mathf.Sin(theta)*(1-.48f*Mathf.Abs(curve))*width);
                mesh.AddVert(p,tint,Vector2.zero);
                mesh.AddTriangle(first,first+1+i,first+1+(i+1)%segments);
            }
        }
    }
}
