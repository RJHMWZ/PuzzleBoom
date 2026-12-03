using System.Collections.Generic;
using Bluzzle.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    /// <summary>Transfers the solved footprint first, then reveals the surrounding engraving on paper.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MosaicPrintGraphic : MaskableGraphic
    {
        private Texture2D atlas;
        private readonly HashSet<Vector2Int> silhouette=new HashSet<Vector2Int>();
        private float finish;
        private Vector2Int dimensions;
        private Rect artwork,plateBounds;
        private Color pigment;

        public override Texture mainTexture=>atlas?atlas:Texture2D.whiteTexture;

        public Vector2Int SetPuzzle(GameTuning tuning,int level,PuzzleModel puzzle)
        {
            var min=new Vector2Int(int.MaxValue,int.MaxValue);
            var max=new Vector2Int(int.MinValue,int.MinValue);
            foreach(var cell in puzzle.Target)
            {
                min=Vector2Int.Min(min,new Vector2Int(cell.X,cell.Y));
                max=Vector2Int.Max(max,new Vector2Int(cell.X,cell.Y));
            }
            dimensions=max-min+Vector2Int.one;
            int index=level-1;
            var plate=tuning.plates[index];
            plateBounds=GameTuning.PlateRegion(index);
            Rect region=plateBounds;
            region.size/=Mathf.Max(.01f,plate.scale);
            region.center=plateBounds.center-Vector2.Scale(plate.offsetInCells,new Vector2(region.width/dimensions.x,region.height/dimensions.y));
            artwork=region;
            pigment=plate.tint;
            atlas=tuning.inlayAtlas;
            finish=0;
            silhouette.Clear();
            foreach(var cell in puzzle.Target)
                silhouette.Add(new Vector2Int(cell.X-min.x,max.y-cell.Y));
            raycastTarget=false;
            SetAllDirty();
            return dimensions;
        }

        public void CompletePrint(float progress)
        {
            if(finish==progress)return;
            finish=progress;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(!atlas||silhouette.Count==0)return;
            var rect=rectTransform.rect;
            float unit=Mathf.Min(rect.width/dimensions.x,rect.height/dimensions.y);
            Vector2 size=(Vector2)dimensions*unit;
            Vector2 origin=rect.center-size*.5f;
            var bleed=new Vector2(.5f/atlas.width,.5f/atlas.height);
            var normalized=new Vector2(1f/dimensions.x,1f/dimensions.y);
            for(int y=0;y<dimensions.y;y++)
            for(int x=0;x<dimensions.x;x++)
            {
                bool fromTile=silhouette.Contains(new Vector2Int(x,y));
                if(!fromTile&&finish<=0)continue;
                var cell=new Vector2(x,y);
                var tint=pigment;
                if(!fromTile)tint.a*=finish;
                Vector2 start=Vector2.Scale(cell,normalized);
                Vector2 end=Vector2.Scale(cell+Vector2.one,normalized);
                Vector2 uv0=artwork.min+Vector2.Scale(artwork.size,start);
                Vector2 uv1=artwork.min+Vector2.Scale(artwork.size,end);
                int first=mesh.currentVertCount;
                var low=Vector2.Max(uv0,plateBounds.min+bleed);
                var high=Vector2.Min(uv1,plateBounds.max-bleed);
                if(low.x>=high.x||low.y>=high.y)continue;
                var sizePerUV=new Vector2(unit/(uv1.x-uv0.x),unit/(uv1.y-uv0.y));
                Vector2 a=origin+cell*unit+Vector2.Scale(low-uv0,sizePerUV);
                Vector2 b=origin+(cell+Vector2.one)*unit+Vector2.Scale(high-uv1,sizePerUV);
                mesh.AddVert(a,tint,low);
                mesh.AddVert(new Vector2(a.x,b.y),tint,new Vector2(low.x,high.y));
                mesh.AddVert(b,tint,high);
                mesh.AddVert(new Vector2(b.x,a.y),tint,new Vector2(high.x,low.y));
                mesh.AddTriangle(first,first+1,first+2);
                mesh.AddTriangle(first+2,first+3,first);
            }
        }
    }
}
