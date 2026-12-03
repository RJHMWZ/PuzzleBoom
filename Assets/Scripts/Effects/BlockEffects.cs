using System.Collections.Generic;
using Bluzzle.Art;
using UnityEngine;
using UnityEngine.Rendering;

namespace Bluzzle.Presentation
{
    /// <summary>Local tile feedback with a shared shard mesh and a pooled renderer per cleared tile.</summary>
    public sealed class BlockEffects : MonoBehaviour
    {
        private enum Kind { Accent, Fold, Shatter }
        private sealed class Particle
        {
            public BlockVisual Block;
            public Vector3 Origin,Scale;
            public float Age,Life,Delay,Travel,Impact;
            public Kind Type;
            public bool Gold,Fractured;
        }

        private const int MaxSparks=16;
        private readonly List<Particle> particles=new List<Particle>();
        private readonly Stack<Particle> pool=new Stack<Particle>();
        private BoardView board;
        private Mesh shardMesh;
        private int sparks;

        public bool ReducedMotion;
        public bool Paused;
        public int ActiveAccents=>sparks;
        public int ActiveEffects=>particles.Count;

        public void Initialize(BoardView view,Material glow){board=view;}

        private void Add(BlockVisual block,float life,Kind type,bool gold=false,float delay=0,float travel=0,float impact=0)
        {
            var effect=pool.Count>0?pool.Pop():new Particle();
            effect.Block=block;
            effect.Origin=block.Transform.position;
            effect.Scale=block.Transform.localScale;
            effect.Age=0;
            effect.Life=life;
            effect.Delay=delay;
            effect.Travel=travel;
            effect.Impact=impact;
            effect.Type=type;
            effect.Gold=gold;
            effect.Fractured=false;
            particles.Add(effect);
        }

        public void Clear(List<BlockVisual> blocks,float pitch,bool gold,int combo)
        {
            foreach(var block in blocks)
            {
                block.Transform.SetParent(transform,true);
                Add(block,ReducedMotion?.22f:.38f,Kind.Fold,gold);
            }

            if(blocks.Count>0)
                Burst(blocks[blocks.Count/2].Transform.position,blocks[0].Color,gold?5:3,pitch,gold);
        }

        public void Shatter(List<BlockVisual> blocks,int lines=1)
        {
            if(ReducedMotion)
            {
                foreach(var block in blocks)board.Release(block);
                return;
            }

            if(blocks.Count==0)return;
            if(!shardMesh)shardMesh=CeramicShards.Create(board.BlockSize);
            float impact=lines>=3?1.26f:lines==2?1.11f:.94f;
            foreach(var block in blocks)
            {
                block.Transform.SetParent(transform,true);
                Add(block,.35f,Kind.Shatter,delay:block.ClearDelay,impact:impact);
            }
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
                block.Renderer.shadowCastingMode=ShadowCastingMode.Off;
                Add(block,Random.Range(.55f,.75f),Kind.Accent,gold,travel:Random.Range(.18f,.32f)*pitch);
                sparks++;
            }
        }

        private void Update()
        {
            if(Paused)return;
            for(int i=particles.Count-1;i>=0;i--)
            {
                var effect=particles[i];
                if(ReducedMotion&&effect.Type!=Kind.Fold){ReleaseAt(i);continue;}
                effect.Age+=Time.deltaTime;
                if(effect.Age<effect.Delay)continue;
                float t=(effect.Age-effect.Delay)/effect.Life;
                if(t>=1){ReleaseAt(i);continue;}

                var block=effect.Block;
                if(effect.Type==Kind.Shatter)
                {
                    if(!effect.Fractured)
                    {
                        effect.Fractured=true;
                        block.ClearLinePreview(default);
                        block.Renderer.shadowCastingMode=ShadowCastingMode.Off;
                        block.Filter.sharedMesh=shardMesh;
                        block.Transform.Rotate(0,block.FractureTurns*90,0);
                    }
                    block.Surface.Shatter(Mathf.Max(.001f,t),effect.Impact);
                    continue;
                }

                float ease=t*t*(3-2*t);
                block.Transform.localScale=effect.Scale*(1-ease);
                if(effect.Type==Kind.Fold)
                {
                    block.Look(flash:ReducedMotion?0:.07f*Mathf.Sin(t*Mathf.PI),
                        emission:effect.Gold&&!ReducedMotion?.04f*(1-t):0);
                }
                else
                {
                    block.Transform.position=effect.Origin+Vector3.up*(effect.Travel*ease);
                    block.Look(emission:.04f*(1-t));
                }
            }
        }

        private void ReleaseAt(int index)
        {
            var effect=particles[index];
            board.Release(effect.Block);
            if(effect.Type==Kind.Accent)sparks--;
            pool.Push(effect);
            particles.RemoveAt(index);
        }

        public void ResetEffects(){for(int i=particles.Count-1;i>=0;i--)ReleaseAt(i);}
        private void OnDisable(){if(board)ResetEffects();}
        private void OnDestroy(){if(shardMesh)Destroy(shardMesh);}
    }
}
