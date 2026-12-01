using System.Collections.Generic;
using Bluzzle.Game;
using UnityEngine;

namespace Bluzzle.Presentation
{
    /// <summary>A bounded visual-only attract loop. Never touches game rules, audio, scores or saves.</summary>
    public sealed class MenuShowcase : MonoBehaviour
    {
        private sealed class Tile
        {
            public BlockVisual Visual;public Cell Cell;public float Age;public bool Dropping,Clearing;
        }
        private static readonly int[,] Opening={
            {7,0,3},{7,1,3},{7,2,1},{7,3,1},{2,3,0},{3,3,4},
            {1,5,4},{2,5,4},{3,5,4},{0,6,2},{0,7,2},{5,6,4},{4,7,4},{5,7,4}};
        private readonly List<Tile> tiles=new List<Tile>(32);
        private readonly Stack<Tile> pool=new Stack<Tile>(32);
        private BoardView view;
        private float clock,accumulator;
        private int step;
        private bool running,reduced;
        public int VisibleCount=>tiles.Count;
        public float Clock=>clock;
        public bool Running=>running;
        public void Begin(BoardView board,bool reducedMotion)
        {
            Stop();view=board;running=true;reduced=reducedMotion;clock=accumulator=0;step=0;
            OpeningArrangement();
            var session=GetComponentInParent<BluzzleSession>();if(session&&session.Presentation)session.Presentation.Apply("Menu blocks",transform);
        }
        private void OpeningArrangement()
        {
            for(int i=0;i<Opening.GetLength(0);i++)Add(new Cell(Opening[i,0],Opening[i,1]),Opening[i,2],false);
        }
        private void Add(Cell cell,int paint,bool drop)
        {
            var tile=pool.Count>0?pool.Pop():new Tile();tile.Cell=cell;tile.Age=0;tile.Dropping=drop;tile.Clearing=false;
            tile.Visual=view.Acquire(view.Paint(paint),transform);tiles.Add(tile);Apply(tile);
        }
        private void ReleaseAt(int index)
        {var tile=tiles[index];view.Release(tile.Visual);tile.Visual=null;pool.Push(tile);tiles.RemoveAt(index);}
        public void Stop()
        {
            for(int i=tiles.Count-1;i>=0;i--)ReleaseAt(i);
            running=false;clock=accumulator=0;step=0;
        }
        public void SetReducedMotion(bool value)
        {
            reduced=value;
            if(!value)return;
            for(int i=tiles.Count-1;i>=0;i--)
            {var tile=tiles[i];if(tile.Clearing){ReleaseAt(i);continue;}tile.Dropping=false;Apply(tile);}
        }
        public void Tick(float delta)
        {
            if(!running||reduced)return;
            // Update at most once per frame, at 30 Hz; a stalled frame cannot queue a catch-up storm.
            accumulator+=Mathf.Clamp(delta,0,.1f);if(accumulator<1f/30)return;
            float dt=accumulator;accumulator=0;clock+=dt;
            if(step==0&&clock>=2){Add(new Cell(4,5),4,true);Add(new Cell(5,5),4,true);step++;}
            else if(step==1&&clock>=4){Add(new Cell(0,5),4,true);Add(new Cell(6,5),4,true);Add(new Cell(7,5),4,true);step++;}
            else if(step==2&&clock>=5.2f)
            {foreach(var tile in tiles)if(tile.Cell.Y==5){tile.Clearing=true;tile.Age=0;}step++;}
            else if(step==3&&clock>=7){Add(new Cell(1,2),6,true);Add(new Cell(1,3),6,true);step++;}
            else if(step==4&&clock>=9){Add(new Cell(3,1),3,true);Add(new Cell(4,1),3,true);Add(new Cell(5,1),3,true);step++;}
            else if(step==5&&clock>=13)
            {for(int i=tiles.Count-1;i>=0;i--)ReleaseAt(i);OpeningArrangement();clock=0;step=0;}
            for(int i=tiles.Count-1;i>=0;i--)
            {
                var tile=tiles[i];if(!tile.Dropping&&!tile.Clearing)continue;tile.Age+=dt;
                if(tile.Clearing&&tile.Age>=.42f){ReleaseAt(i);continue;}
                Apply(tile);if(tile.Dropping&&tile.Age>=.5f)tile.Dropping=false;
            }
        }
        private void Apply(Tile tile)
        {
            float scale=view.Pitch,flash=0;var position=view.Center(tile.Cell);
            if(tile.Dropping)
            {float t=Mathf.Clamp01(tile.Age/.5f);position+=Vector3.up*((1-Motion.Cubic(t))*1.6f);scale*=Mathf.Lerp(.88f,1,t);}
            if(tile.Clearing)
            {float t=Mathf.Clamp01(tile.Age/.42f);flash=Mathf.Sin(t*Mathf.PI)*.25f;scale*=1-t*t;}
            tile.Visual.Transform.localPosition=position;tile.Visual.Transform.localScale=Vector3.one*scale;
            tile.Visual.Look(dim:.5f,flash:flash);
        }
        private void OnDisable(){Stop();}
    }
}
