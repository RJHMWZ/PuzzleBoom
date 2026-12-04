using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FlipBloomGraphic : MaskableGraphic
    {
        private static readonly Color StemInk=new Color32(91,122,79,255);
        private static readonly Color LeafInk=new Color32(111,150,94,255);
        private static readonly Color LeafLight=new Color32(169,190,124,255);
        private static readonly Color PetalEdge=new Color32(167,141,99,255);
        private static readonly Color Cream=new Color32(255,248,213,255);
        private static readonly Color Blush=new Color32(243,206,188,255);
        private static readonly Color Honey=new Color32(224,173,78,255);
        private static readonly Color Amber=new Color32(170,125,61,255);

        private readonly struct Stem
        {
            private readonly Vector2 root,first,second;
            public readonly Vector2 Tip;
            public readonly float Start,End,FlowerSize;

            public Stem(Vector2 root,Vector2 first,Vector2 second,Vector2 tip,float start,float end,float flowerSize)
            {
                this.root=root;this.first=first;this.second=second;
                Tip=tip;Start=start;End=end;FlowerSize=flowerSize;
            }

            public Vector2 Point(float t)
            {
                float rest=1-t;
                return root*(rest*rest*rest)+first*(3*rest*rest*t)+second*(3*rest*t*t)+Tip*(t*t*t);
            }
        }

        private static readonly Stem Main=new Stem(new Vector2(.22f,.13f),new Vector2(.24f,.46f),
            new Vector2(.69f,.46f),new Vector2(.70f,.76f),.06f,.65f,.134f);
        private static readonly Stem[] Stems=
        {
            Main,
            new Stem(Main.Point(.40f),new Vector2(.27f,.39f),new Vector2(.21f,.46f),new Vector2(.27f,.59f),.30f,.65f,.121f),
            new Stem(Main.Point(.64f),new Vector2(.63f,.46f),new Vector2(.73f,.42f),new Vector2(.82f,.47f),.44f,.74f,.089f),
            new Stem(Main.Point(.80f),new Vector2(.61f,.63f),new Vector2(.54f,.72f),new Vector2(.47f,.84f),.54f,.81f,.065f),
            new Stem(Main.Point(.27f),new Vector2(.41f,.24f),new Vector2(.50f,.23f),new Vector2(.57f,.27f),.22f,.55f,.066f)
        };

        private Rect board;
        private float unit,progress=1;
        private bool mirrored;

        public void Arrange(Rect area,Vector2 stamp)
        {
            board=area;
            unit=Mathf.Min(area.width,area.height);
            mirrored=stamp.x>area.center.x;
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
            if(unit<=0||progress<=0)return;

            for(int i=0;i<Stems.Length;i++)
            {
                var stem=Stems[i];
                float growth=Mathf.InverseLerp(stem.Start,stem.End,progress);
                if(growth<=0)continue;
                DrawStem(mesh,stem,growth,unit*(i==0?.013f:.009f));

                if(i==0)
                {
                    DrawLeaf(mesh,stem,.19f,-1,.14f);
                    DrawLeaf(mesh,stem,.36f,1,.11f);
                    DrawLeaf(mesh,stem,.55f,-1,.10f);
                    DrawLeaf(mesh,stem,.72f,1,.085f);
                    DrawLeaf(mesh,stem,.84f,-1,.080f);
                }
                else
                {
                    int side=i%2==0?1:-1;
                    DrawLeaf(mesh,stem,.43f,side,.079f);
                    DrawLeaf(mesh,stem,.69f,-side,.066f);
                }
            }

            // Flowers open after the stems reach their tips.
            for(int i=0;i<Stems.Length;i++)
                DrawFlower(mesh,Stems[i],i);
        }

        private Vector2 OnBoard(Vector2 point)
        {
            float x=mirrored?1-point.x:point.x;
            return new Vector2(board.xMin+x*board.width,board.yMin+point.y*board.height);
        }

        private void DrawStem(VertexHelper mesh,Stem stem,float growth,float width)
        {
            const int segments=24;
            int first=mesh.currentVertCount;
            for(int i=0;i<=segments;i++)
            {
                float t=growth*i/segments;
                var point=OnBoard(stem.Point(t));
                var tangent=(OnBoard(stem.Point(t+.002f))-point).normalized;
                var side=new Vector2(-tangent.y,tangent.x)*width*.5f;
                side*=Mathf.Lerp(1,.28f,t)*Mathf.Lerp(1,.40f,i/(float)segments);
                var tint=Color.Lerp(StemInk,LeafInk,t*.48f);
                mesh.AddVert(point-side,tint,Vector2.zero);
                mesh.AddVert(point+side,tint,Vector2.zero);
                if(i==0)continue;
                int vertex=first+i*2;
                mesh.AddTriangle(vertex-2,vertex-1,vertex);
                mesh.AddTriangle(vertex-1,vertex+1,vertex);
            }
        }

        private void DrawLeaf(VertexHelper mesh,Stem stem,float at,int side,float size)
        {
            float arrival=Mathf.Lerp(stem.Start,stem.End,at);
            float growth=Ease(arrival,arrival+.21f);
            if(growth<=0)return;
            var origin=OnBoard(stem.Point(at));
            var tangent=(OnBoard(stem.Point(at+.01f))-origin).normalized;
            var normal=new Vector2(-tangent.y,tangent.x)*(mirrored?-side:side);
            var axis=(tangent*.56f+normal).normalized;
            float length=unit*size*growth;
            float angle=Mathf.Atan2(axis.y,axis.x)*Mathf.Rad2Deg;
            var center=origin+axis*length*.55f;
            GardenArtGraphic.Leaf(mesh,center,angle,length*.56f,length*.245f,Alpha(StemInk,growth));
            GardenArtGraphic.Leaf(mesh,center,angle,length*.50f,length*.194f,Alpha(LeafInk,growth));
            GardenArtGraphic.Leaf(mesh,center+normal*length*.045f,angle,length*.43f,length*.083f,Alpha(LeafLight,growth));
        }

        private void DrawFlower(VertexHelper mesh,Stem stem,int index)
        {
            float opening=Ease(stem.End-.01f,stem.End+.10f);
            if(opening<=0)return;
            var point=OnBoard(stem.Tip);
            float radius=unit*stem.FlowerSize;
            int petalCount=index<2?8:6;
            for(int i=0;i<petalCount;i++)
            {
                float growth=Ease(stem.End-.01f+.008f*i,Mathf.Min(1,stem.End+.15f+.008f*i));
                if(growth<=0)continue;
                float angle=(i+.09f*Mathf.Sin(i*2.1f+index))*2*Mathf.PI/petalCount+index*.48f;
                var axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float length=radius*(.87f+.12f*Mathf.Sin(i*2.8f+index))*growth;
                float width=radius*(.21f+.025f*Mathf.Cos(i*3.1f))*growth;
                var middle=Color.Lerp(Cream,Blush,index%2==0?.17f:.56f);
                var baseTint=Color.Lerp(Honey,middle,.64f);
                var from=point+axis*radius*.13f;
                DrawPetal(mesh,from,axis,length,width,Alpha(PetalEdge,.84f*growth),Alpha(PetalEdge,.84f*growth));
                DrawPetal(mesh,from+axis*length*.023f,axis,length*.94f,width*.91f,Alpha(baseTint,growth),Alpha(middle,growth));
            }

            float core=radius*.23f*opening;
            GardenArtGraphic.Disc(mesh,point,core,Alpha(Amber,opening),20);
            GardenArtGraphic.Disc(mesh,point,core*.86f,Alpha(Honey,opening),20);
            for(int i=0;i<7;i++)
            {
                float angle=i*2.39996f;
                var seed=point+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*core*.26f*Mathf.Sqrt(i);
                GardenArtGraphic.Disc(mesh,seed,core*.103f,Alpha(i%2==0?Cream:Amber,opening),9);
            }
        }

        private static void DrawPetal(VertexHelper mesh,Vector2 from,Vector2 axis,float length,float width,Color baseTint,Color light)
        {
            const int segments=20;
            int first=mesh.currentVertCount;
            var side=new Vector2(-axis.y,axis.x);
            mesh.AddVert(from+axis*length*.61f,Color.Lerp(baseTint,light,.93f),Vector2.zero);
            for(int i=0;i<segments;i++)
            {
                float angle=i*Mathf.PI*2/segments;
                float along=.5f-.5f*Mathf.Cos(angle);
                float across=Mathf.Sin(angle)*Mathf.Lerp(.48f,1,along);
                var point=from+axis*length*along+side*width*across;
                mesh.AddVert(point,Color.Lerp(baseTint,light,along),Vector2.zero);
                mesh.AddTriangle(first,first+1+i,first+1+(i+1)%segments);
            }
        }

        private float Ease(float start,float end)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,progress));
        private static Color Alpha(Color tint,float amount){tint.a*=amount;return tint;}
    }
}
