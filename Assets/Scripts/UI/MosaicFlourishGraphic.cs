using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MosaicFlourishGraphic : MaskableGraphic
    {
        private static readonly Color Honey=new Color32(231,168,68,255);
        private static readonly Color Ivory=new Color32(255,246,207,255);
        private static readonly Color[] PetalColors=
        {
            new Color32(255,228,162,255),new Color32(243,171,165,255),
            new Color32(158,194,121,255),new Color32(236,134,109,255),new Color32(160,166,222,255)
        };
        private static readonly Vector2[][] AtlasSpots=
        {
            new[]{new Vector2(.50f,.84f),new Vector2(.11f,.87f),new Vector2(.90f,.87f)},
            new[]{new Vector2(.41f,.87f),new Vector2(.75f,.89f),new Vector2(.18f,.62f),new Vector2(.92f,.85f)},
            new[]{new Vector2(.27f,.59f),new Vector2(.59f,.25f),new Vector2(.80f,.43f)},
            new[]{new Vector2(.34f,.55f),new Vector2(.66f,.90f),new Vector2(.79f,.58f)},
            new[]{new Vector2(.78f,.64f),new Vector2(.59f,.89f),new Vector2(.25f,.88f)}
        };

        public static IReadOnlyList<Vector2> FlowerSpots(int plate)=>AtlasSpots[Theme(plate)];

        private Vector2[] trail;
        private Vector2 origin;
        private float unit,progress;
        private int theme;

        public void Arrange(Vector2[] path,Vector2 flower,float tilePitch,int plate)
        {
            trail=path;
            origin=flower;
            unit=Mathf.Clamp(tilePitch,62,123);
            theme=Theme(plate);
            raycastTarget=false;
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
            if(trail==null||progress<=0||progress>=1)return;

            DrawThread(mesh);
            var crown=origin+Vector2.up*(unit*.58f*Ease(.27f,.53f));
            DrawCrown(mesh,crown);
            DrawDrift(mesh,crown);
        }

        private void DrawThread(VertexHelper mesh)
        {
            float travel=Ease(0,.37f);
            float opacity=Ease(0,.10f)*(1-Ease(.37f,.61f));
            if(opacity<=0)return;
            int segments=Mathf.Max(1,trail.Length-1);
            int dots=Mathf.Clamp(segments*7,12,56);
            for(int i=0;i<=dots;i++)
            {
                float at=i/(float)dots;
                if(at>travel)break;
                float tail=Mathf.InverseLerp(.50f,0,travel-at);
                var point=ThreadPoint(at);
                GardenArtGraphic.Disc(mesh,point,unit*(.013f+.019f*tail),Tint(Honey,opacity*tail*.7f),8);
            }
            var tip=ThreadPoint(travel);
            Spark(mesh,tip,unit*.078f,Tint(Ivory,opacity),Tint(Honey,opacity));
        }

        private Vector2 ThreadPoint(float at)
        {
            if(trail.Length<2||(trail.Length==2&&trail[0]==trail[1]))
            {
                float angle=(1-at)*Mathf.PI*1.65f;
                return origin+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*unit*(1-at)*.48f;
            }
            float across=at*(trail.Length-1);
            int segment=Mathf.Min(trail.Length-2,Mathf.FloorToInt(across));
            float fraction=across-segment;
            var delta=trail[segment+1]-trail[segment];
            var normal=new Vector2(-delta.y,delta.x).normalized;
            return trail[segment]+delta*fraction+normal*(unit*.09f*Mathf.Sin(fraction*Mathf.PI));
        }

        private void DrawCrown(VertexHelper mesh,Vector2 center)
        {
            float lift=Ease(.26f,.52f);
            float opacity=Ease(.25f,.39f)*(1-Ease(.62f,.89f));
            if(opacity<=0)return;
            var baseColor=PetalColors[theme];
            for(int i=1;i<9;i++)
            {
                float step=i/9f;
                var point=Vector2.Lerp(origin,center,step)+Vector2.right*(unit*.15f*Mathf.Sin(step*Mathf.PI)*lift);
                GardenArtGraphic.Disc(mesh,point,unit*.023f*step,Tint(Honey,opacity*step*.65f),10);
            }

            int count=theme==0?8:theme==2?6:5;
            for(int i=0;i<count;i++)
            {
                float delay=i*.012f;
                float opening=Ease(.30f+delay,.53f+delay);
                if(opening<=0)continue;
                float angle=theme==4?Mathf.Lerp(-2.94f,-.19f,i/(count-1f))-.38f*(1-opening)
                    :i*2*Mathf.PI/count+.50f*(1-opening)+.10f;
                float release=Ease(.61f+delay*.7f,.92f+delay*.7f);
                var direction=Axis(angle);
                var axis=Axis(angle+release*(i%2==0?.85f:-.85f));
                float size=unit*(.78f+.12f*Mathf.Sin(i*2.4f))*opening*(1-release*.27f);
                var point=center+direction*(unit*(.10f+.51f*release))+Vector2.up*(unit*.18f*release);
                float width=size*(theme==0||theme==2?.25f:.36f);
                Petal(mesh,point,axis,size,width,Tint(baseColor,.94f*opacity),Tint(Ivory,opacity));
                GardenArtGraphic.Leaf(mesh,point+axis*(size*.44f),Mathf.Atan2(axis.y,axis.x)*Mathf.Rad2Deg,
                    size*.21f,width*.08f,Tint(baseColor,opacity*.68f));
            }
            GardenArtGraphic.Disc(mesh,center,unit*.156f*lift,Tint(Honey,opacity),24);
            GardenArtGraphic.Disc(mesh,center+Vector2.up*(unit*.022f),unit*.116f*lift,Tint(Ivory,opacity*.97f),20);
            for(int i=0;i<6;i++)
                GardenArtGraphic.Disc(mesh,center+Axis(i*1.0472f)*unit*.078f*lift,unit*.012f,Tint(Honey,opacity),8);
        }

        private void DrawDrift(VertexHelper mesh,Vector2 crown)
        {
            for(int i=0;i<16;i++)
            {
                float life=Mathf.InverseLerp(.46f+(i%4)*.037f,1,progress);
                if(life<=0)continue;
                var direction=Axis(i*2.39996f);
                float glide=1-(1-life)*(1-life);
                var distance=unit*(.46f+glide*(.9f+(i%3)*.39f));
                var point=crown+direction*distance+Vector2.up*(unit*life*.47f);
                float opacity=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.20f,life))*(1-SmoothFade(life,.39f,1));
                if(i%3==0)
                    Spark(mesh,point,unit*.065f*(1-life*.42f),Tint(Ivory,opacity),Tint(Honey,opacity));
                else
                {
                    var axis=Axis(i*1.70f+glide*1.9f);
                    float width=unit*(.030f+(i%3)*.010f);
                    Petal(mesh,point,axis,unit*.168f*(1-life*.42f),width,
                        Tint(PetalColors[theme],opacity*.89f),Tint(Ivory,opacity));
                }
            }
        }

        private static void Petal(VertexHelper mesh,Vector2 from,Vector2 axis,float length,float width,Color edge,Color core)
        {
            const int sides=24;
            var normal=new Vector2(-axis.y,axis.x);
            int first=mesh.currentVertCount;
            mesh.AddVert(from+axis*length*.61f,core,Vector2.zero);
            for(int i=0;i<sides;i++)
            {
                float angle=i*2*Mathf.PI/sides;
                float along=.5f-.5f*Mathf.Cos(angle);
                var point=from+axis*(length*along)+normal*(width*Mathf.Sin(angle)*Mathf.Lerp(.36f,1,along));
                mesh.AddVert(point,Color.Lerp(edge,core,along*.57f),Vector2.zero);
                mesh.AddTriangle(first,first+1+i,first+1+(i+1)%sides);
            }
        }

        private static void Spark(VertexHelper mesh,Vector2 point,float size,Color center,Color edge)
        {
            int first=mesh.currentVertCount;
            mesh.AddVert(point,center,Vector2.zero);
            for(int i=0;i<8;i++)
            {
                mesh.AddVert(point+Axis(i*Mathf.PI*.25f)*size*(i%2==0?1:.24f),edge,Vector2.zero);
                mesh.AddTriangle(first,first+1+i,first+1+(i+1)%8);
            }
        }

        private static Vector2 Axis(float angle)=>new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
        private static int Theme(int plate)=>Mathf.Clamp(plate,0,PetalColors.Length-1);
        private float Ease(float from,float to)=>SmoothFade(progress,from,to);
        private static float SmoothFade(float time,float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,time));
        private static Color Tint(Color color,float alpha){color.a*=alpha;return color;}
    }
}
