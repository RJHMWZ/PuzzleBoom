using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    /// <summary>Resolution-independent rounded geometry, with no default Button sprites.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SoftGraphic : MaskableGraphic
    {
        public float radius=28;
        public Color bottom=Color.white;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();var rect=rectTransform.rect;float r=Mathf.Min(radius,Mathf.Min(rect.width,rect.height)*.5f);
            Add(mesh,rect.center,color,rect);
            const int segments=8;int count=4*(segments+1);
            for(int corner=0;corner<4;corner++)
            {
                float cx=corner==0||corner==3?rect.xMax-r:rect.xMin+r;
                float cy=corner<2?rect.yMax-r:rect.yMin+r;
                for(int j=0;j<=segments;j++)
                {
                    float a=(corner*90+j*90f/segments)*Mathf.Deg2Rad;
                    Add(mesh,new Vector2(cx+Mathf.Cos(a)*r,cy+Mathf.Sin(a)*r),color,rect);
                }
            }
            for(int i=0;i<count;i++)mesh.AddTriangle(0,i+1,(i+1)%count+1);
        }
        private void Add(VertexHelper mesh,Vector2 p,Color tint,Rect rect)
        {var vertex=UIVertex.simpleVert;vertex.position=p;vertex.color=Color.Lerp(bottom,tint,Mathf.InverseLerp(rect.yMin,rect.yMax,p.y));mesh.AddVert(vertex);}
    }

    public sealed class ButtonFeel : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
    {
        public Motion Motion;
        public void OnPointerDown(PointerEventData e){Scale(.98f);}
        public void OnPointerUp(PointerEventData e){Scale(1);}
        public void OnPointerExit(PointerEventData e){Scale(1);}
        private void Scale(float to)
        {
            if(!Motion)return;Motion.Cancel(transform);var from=transform.localScale;
            Motion.Animate(transform,.15f,t=>transform.localScale=Vector3.LerpUnclamped(from,Vector3.one*to,Motion.Cubic(t)));
        }
    }
}
