using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Presentation
{
    /// <summary>Local, bounded feedback. Never moves the board or camera.</summary>
    public sealed class BlockEffects : MonoBehaviour
    {
        private sealed class Particle
        {
            public BlockVisual Block;
            public Vector3 Origin,Scale;
            public float Age,Life,Delay,Travel;
            public bool Clear,Gold;
        }
        private const int MaxSparks=16;
        private readonly List<Particle> particles=new List<Particle>();
        private readonly Stack<Particle> pool=new Stack<Particle>();
        private BoardView board;
        private int sparks;
        public bool ReducedMotion;
        public bool Paused;
        public int ActiveAccents=>sparks;
        public int ActiveEffects=>particles.Count;
        public void Initialize(BoardView view,Material glow){board=view;}
        private Particle Add(BlockVisual block,float life,bool clear,bool gold,float delay=0,float travel=0)
        {
            var p=pool.Count>0?pool.Pop():new Particle();
            p.Block=block;p.Origin=block.Transform.position;p.Scale=block.Transform.localScale;
            p.Age=0;p.Life=life;p.Delay=delay;p.Travel=travel;p.Clear=clear;p.Gold=gold;
            particles.Add(p);return p;
        }
        public void Clear(List<BlockVisual> blocks,float pitch,bool gold,int combo)
        {
            // Each tile stays over its own cell and softly contracts; no flying debris.
            for(int i=0;i<blocks.Count;i++)
            {
                var block=blocks[i];block.Transform.SetParent(transform,true);
                Add(block,ReducedMotion?.22f:.38f,true,gold,ReducedMotion?0:block.VeinDelay);
            }
            // One small accent for the whole clear, rather than a burst per tile.
            if(blocks.Count>0)Burst(blocks[blocks.Count/2].Transform.position,blocks[0].Color,gold?5:3,pitch,gold);
        }
        public void Burst(Vector3 position,Color color,int count,float pitch=1,bool gold=false)
        {
            if(ReducedMotion)return;
            count=Mathf.Min(Mathf.Clamp(count,0,8),MaxSparks-sparks);
            for(int i=0;i<count;i++)
            {
                var block=board.Acquire(Color.Lerp(color,new Color(1,.92f,.7f),.18f),transform);
                block.Transform.position=position+new Vector3(Random.Range(-.22f,.22f),.08f,Random.Range(-.14f,.14f))*pitch;
                block.Transform.localScale=Vector3.one*(Random.Range(.035f,.065f)*pitch);
                block.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                Add(block,Random.Range(.55f,.75f),false,gold,travel:Random.Range(.18f,.32f)*pitch);sparks++;
            }
        }
        private void Update()
        {
            if(Paused)return;
            for(int i=particles.Count-1;i>=0;i--)
            {
                var p=particles[i];
                if(ReducedMotion&&!p.Clear){ReleaseAt(i);continue;}
                p.Age+=Time.deltaTime;if(p.Age<p.Delay)continue;
                float t=Mathf.Clamp01((p.Age-p.Delay)/p.Life);
                if(t>=1){ReleaseAt(i);continue;}
                float ease=t*t*(3-2*t);
                if(p.Clear)
                {
                    if(p.Block.VeinDirection!=0&&!ReducedMotion)
                        p.Block.ClearLinePreview(new Vector4(p.Block.VeinDirection,Mathf.Sin(t*Mathf.PI),0,1));
                    p.Block.Transform.position=p.Origin;
                    p.Block.Transform.localScale=p.Scale*(1-ease);
                    p.Block.Look(flash:ReducedMotion?0:.07f*Mathf.Sin(t*Mathf.PI),emission:p.Gold&&!ReducedMotion?.04f*(1-t):0);
                }
                else
                {
                    p.Block.Transform.position=p.Origin+Vector3.up*(p.Travel*ease);
                    p.Block.Transform.localScale=p.Scale*(1-ease);
                    p.Block.Look(emission:.04f*(1-t));
                }
            }
        }
        private void ReleaseAt(int index)
        {var p=particles[index];board.Release(p.Block);if(!p.Clear)sparks--;pool.Push(p);particles.RemoveAt(index);}
        public void ResetEffects(){for(int i=particles.Count-1;i>=0;i--)ReleaseAt(i);}
        private void OnDisable(){if(board)ResetEffects();}
    }
}
