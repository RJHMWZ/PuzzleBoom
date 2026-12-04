using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    /// <summary>Lightweight UI meshes that always render in front of the board.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class GardenArtGraphic : MaskableGraphic
    {
        public enum Artwork { Hint, Victory, Retry, Stem, Recovery, Gesture, TrayReturn }
        [SerializeField] private Artwork artwork;
        private Rect[] destinations;
        private Rect tray;
        private float progress=1;
        private Vector2[] stem,shoots;
        private float stemUnit;
        private Vector2 gestureSource,gestureDestination;
        private bool tapGesture,staticGesture;
        private float gestureStarted;
        public bool HasGesture {get;private set;}
        private Rect returnArea;
        private bool returnReady;

        public void SetReturnArea(Rect area)
        {
            returnArea=area;
            SetVerticesDirty();
        }

        public void SetReturnReady(bool ready)
        {
            if(returnReady==ready)return;
            returnReady=ready;
            SetVerticesDirty();
        }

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

        public void ShowGesture(Vector2 source,Vector2 destination,Rect[] cells,bool tap,bool reducedMotion)
        {
            gestureSource=source;
            gestureDestination=destination;
            destinations=cells;
            tapGesture=tap;
            staticGesture=reducedMotion;
            gestureStarted=Time.unscaledTime;
            HasGesture=true;
            SetVerticesDirty();
        }

        public void ClearGesture()
        {
            HasGesture=false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if(artwork==Artwork.Gesture&&HasGesture&&!staticGesture)SetVerticesDirty();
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
            if(artwork==Artwork.TrayReturn)
            {
                DrawReturnArea(mesh);
                return;
            }
            if(artwork==Artwork.Gesture)
            {
                if(HasGesture)DrawGesture(mesh);
                return;
            }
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

        private void DrawGesture(VertexHelper mesh)
        {
            var outline=new Color32(38,72,57,255);
            var honey=new Color32(255,222,136,255);
            var cream=new Color32(255,249,223,255);
            float phase=staticGesture?0:Mathf.Repeat((Time.unscaledTime-gestureStarted)/2.6f,1);
            float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.78f,phase));
            Vector2 lift=Vector2.right*Mathf.Clamp(Vector2.Distance(gestureSource,gestureDestination)*.18f,24,98)
                *(gestureSource.x>20?-1:1);
            Vector2 Along(float t)=>Vector2.Lerp(gestureSource,gestureDestination,t)+lift*(4*t*(1-t));
            if(destinations!=null)
                foreach(var target in destinations)Brackets(mesh,target,false);

            if(tapGesture)
            {
                var arc=gestureSource+new Vector2(-18,29);
                Vector2 ArcPoint(float angle)=>arc+28*new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                for(int i=0;i<10;i++)
                {
                    var a=ArcPoint(.25f+i*.48f);
                    var b=ArcPoint(.25f+(i+1)*.48f);
                    Segment(mesh,a,b,8,outline);
                    Segment(mesh,a,b,4,honey);
                }
                var tip=ArcPoint(5.05f);
                Segment(mesh,tip,tip+new Vector2(-15,5),7,outline);
                Segment(mesh,tip,tip+new Vector2(-15,5),3,honey);
                Segment(mesh,tip,tip+new Vector2(-5,14),7,outline);
                Segment(mesh,tip,tip+new Vector2(-5,14),3,honey);
            }
            else
            {
                int count=Mathf.Clamp(Mathf.RoundToInt(Vector2.Distance(gestureSource,gestureDestination)/28),5,22);
                for(int i=1;i<count;i++)
                {
                    var point=Along(i/(float)count);
                    Disc(mesh,point,5.5f,outline);
                    Disc(mesh,point,3.5f,honey);
                }
                var axis=(gestureDestination-Along(.92f)).normalized;
                var normal=new Vector2(-axis.y,axis.x);
                for(int side=-1;side<=1;side+=2)
                {
                    var end=gestureDestination-axis*18+normal*side*13;
                    Segment(mesh,gestureDestination,end,9,outline);
                    Segment(mesh,gestureDestination,end,4,honey);
                }
            }

            var touch=tapGesture?gestureSource:Along(travel);
            float pulse=Mathf.Sin(phase*Mathf.PI);
            Disc(mesh,touch,18+pulse*5,new Color(.98f,.75f,.36f,.48f));
            Disc(mesh,touch,9,honey);
            if(tapGesture&&!staticGesture)
                touch+=Vector2.down*6*(1-Mathf.Pow(pulse,4));
            var finger=touch+new Vector2(7,-6);
            var palm=touch+new Vector2(29,-36);
            var thumb=touch+new Vector2(9,-30);
            var knuckle=touch+new Vector2(34,-23);
            var wrist=touch+new Vector2(30,-54);
            for(int pass=0;pass<2;pass++)
            {
                float inset=pass*3.5f;
                var tint=pass==0?outline:cream;
                HandStroke(finger,palm,10-inset,tint);
                HandStroke(thumb,palm,9-inset,tint);
                HandStroke(knuckle,palm,14-inset,tint);
                HandStroke(palm,wrist,15-inset,tint);
            }
            Segment(mesh,wrist+new Vector2(-9,-1),wrist+new Vector2(9,-1),3,honey);

            void HandStroke(Vector2 start,Vector2 end,float radius,Color tint)
            {
                Segment(mesh,start,end,radius*2,tint,roundCaps:true);
                Disc(mesh,start,radius,tint);
                Disc(mesh,end,radius,tint);
            }
        }

        internal static void Disc(VertexHelper mesh,Vector2 center,float radius,Color tint,int sides=16)
        {
            int first=mesh.currentVertCount;
            mesh.AddVert(center,tint,Vector2.zero);
            for(int i=0;i<sides;i++)
            {
                float angle=i*2*Mathf.PI/sides;
                mesh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,tint,Vector2.zero);
                mesh.AddTriangle(first,first+1+i,first+1+(i+1)%sides);
            }
        }

        private void DrawReturnArea(VertexHelper mesh)
        {
            var ink=returnReady?new Color32(61,107,76,245):new Color32(102,131,96,150);
            var cream=returnReady?new Color32(255,248,209,250):new Color32(252,245,220,175);
            Brackets(mesh,returnArea,ink,cream);
            var center=new Vector2(returnArea.center.x,returnArea.yMax-23);
            Disc(mesh,center,27,cream,24);
            var tip=center+Vector2.down*7;
            Segment(mesh,center+Vector2.up*12,tip,4,ink);
            Segment(mesh,tip,tip+new Vector2(-7,7),4,ink);
            Segment(mesh,tip,tip+new Vector2(7,7),4,ink);
            var lower=center+Vector2.down*13;
            Segment(mesh,lower+Vector2.left*12,lower+Vector2.right*12,4,ink);
        }

        private static void Brackets(VertexHelper mesh,Rect cell,bool recovery)
        {
            var outline=new Color32(48,66,49,255);
            var ivory=recovery?new Color32(255,200,166,255):new Color32(255,232,157,255);
            Brackets(mesh,cell,outline,ivory);
        }

        private static void Brackets(VertexHelper mesh,Rect cell,Color outline,Color ivory)
        {
            float length=Mathf.Clamp(Mathf.Min(cell.width,cell.height)*.30f,8,26);
            for(int sx=-1;sx<=1;sx+=2)
            for(int sy=-1;sy<=1;sy+=2)
            {
                var corner=cell.center+new Vector2(sx*cell.width*.5f,sy*cell.height*.5f);
                var across=corner-Vector2.right*sx*length;
                var up=corner-Vector2.up*sy*length;
                Segment(mesh,across,corner,8,outline);
                Segment(mesh,corner,up,8,outline);
                Segment(mesh,across,corner,4,ivory);
                Segment(mesh,corner,up,4,ivory);
            }
        }

        private static void Segment(VertexHelper mesh,Vector2 a,Vector2 b,float thickness,Color tint,bool roundCaps=false)
        {
            var axis=(b-a).normalized;
            var normal=new Vector2(-axis.y,axis.x)*(thickness*.5f);
            var cap=roundCaps?Vector2.zero:axis*thickness*.5f;
            int vertex=mesh.currentVertCount;
            mesh.AddVert(a-cap-normal,tint,Vector2.zero);
            mesh.AddVert(a-cap+normal,tint,Vector2.zero);
            mesh.AddVert(b+cap+normal,tint,Vector2.zero);
            mesh.AddVert(b+cap-normal,tint,Vector2.zero);
            mesh.AddTriangle(vertex,vertex+1,vertex+2);
            mesh.AddTriangle(vertex+2,vertex+3,vertex);
        }

        internal static void Leaf(VertexHelper mesh,Vector2 center,float angle,float length,float width,Color tint)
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
