using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Presentation
{
    public sealed class BlockEffects : MonoBehaviour
    {
        private sealed class Particle
        {
            public BlockVisual Block;public Vector3 Origin,Velocity,Spin;public Quaternion Rotation;public float Age,Life,Size,Delay;public bool Clear,Gold;
        }
        private readonly List<Particle> particles=new List<Particle>();
        private readonly Stack<Particle> particlePool=new Stack<Particle>();
        private const int MaxSparks=72;
        private int sparks;
        private readonly Vector3[] ringPositions=new Vector3[48];
        private static readonly Vector3[] RingDirections=CreateRingDirections();
        private static Vector3[] CreateRingDirections()
        {
            var result=new Vector3[48];
            for(int i=0;i<result.Length;i++){float a=i*Mathf.PI*2/result.Length;result[i]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));}
            return result;
        }
        private Particle NewParticle(BlockVisual block)
        {
            var p=particlePool.Count>0?particlePool.Pop():new Particle();
            p.Block=block;p.Origin=block.Transform.position;p.Rotation=block.Transform.rotation;
            p.Age=p.Delay=0;p.Clear=p.Gold=false;particles.Add(p);return p;
        }
        private BoardView board;
        private Material glowMaterial;
        private sealed class Pulse {public LineRenderer Line;public float Age;public Color Color;public Vector3 Center;}
        private readonly List<Pulse> pulses=new List<Pulse>();
        private readonly Stack<LineRenderer> rings=new Stack<LineRenderer>();
        public bool ReducedMotion;
        public bool Paused;
        public void Initialize(BoardView view,Material glow){board=view;glowMaterial=glow;}
        public void Clear(List<BlockVisual> blocks,float pitch,bool gold,int combo)
        {
            for(int i=0;i<blocks.Count;i++)
            {
                var b=blocks[i];b.Transform.SetParent(transform,true);
                var p=NewParticle(b);p.Velocity=new Vector3(Random.Range(-1.2f,1.2f),Random.Range(1.8f,3f),Random.Range(-.5f,.5f))*pitch;
                p.Spin=Random.onUnitSphere*Random.Range(120,360);p.Life=ReducedMotion?.24f:.58f;p.Size=pitch;p.Delay=ReducedMotion?0:i*.012f;p.Clear=true;p.Gold=gold;
                Burst(b.Transform.position,b.Color,gold?10:4+Mathf.Min(combo,4),pitch,gold);
            }
            if(!ReducedMotion)board.Kick(.5f+combo*.15f);
            if(blocks.Count>0&&!ReducedMotion)PulseAt(blocks[blocks.Count/2].Transform.position,gold?new Color(1,.7f,.2f):blocks[0].Color);
        }
        private void PulseAt(Vector3 at,Color color)
        {
            if(!glowMaterial||pulses.Count>=6)return;LineRenderer line;
            if(rings.Count>0)line=rings.Pop();else{line=new GameObject("Clear light ring",typeof(LineRenderer)).GetComponent<LineRenderer>();line.transform.SetParent(transform,false);line.sharedMaterial=glowMaterial;line.loop=true;line.positionCount=48;line.useWorldSpace=true;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
            line.gameObject.SetActive(true);pulses.Add(new Pulse{Line=line,Color=color,Center=new Vector3(at.x,.1f,at.z)});
        }
        public void Burst(Vector3 position,Color color,int count,float pitch=1,bool gold=false)
        {
            count=Mathf.Min(ReducedMotion?Mathf.Min(2,count):count,MaxSparks-sparks);
            for(int i=0;i<count;i++)
            {
                var b=board.Acquire(gold?new Color(1,.8f,.25f):color,transform);float size=Random.Range(.045f,.13f)*pitch;
                b.Transform.position=position;b.Transform.localScale=Vector3.one*size;
                b.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                var p=NewParticle(b);p.Velocity=new Vector3(Random.Range(-2,2),Random.Range(1,4),Random.Range(-2,2))*pitch;
                p.Spin=Random.onUnitSphere*360;p.Rotation=Random.rotation;p.Life=Random.Range(.35f,.75f);p.Size=size;p.Gold=gold;sparks++;
            }
        }
        private void Update()
        {
            if(Paused)return;
            for(int i=pulses.Count-1;i>=0;i--)
            {
                var pulse=pulses[i];pulse.Age+=Time.deltaTime;float t=pulse.Age/.42f;
                if(t>=1){pulse.Line.gameObject.SetActive(false);rings.Push(pulse.Line);pulses.RemoveAt(i);continue;}
                float radius=.1f+Motion.Cubic(t)*2.8f;pulse.Line.startWidth=pulse.Line.endWidth=.035f*(1-t);var color=pulse.Color;color.a=(1-t)*.5f;pulse.Line.startColor=pulse.Line.endColor=color;
                for(int n=0;n<48;n++)ringPositions[n]=pulse.Center+RingDirections[n]*radius;
                pulse.Line.SetPositions(ringPositions);
            }
            for(int i=particles.Count-1;i>=0;i--)
            {
                var p=particles[i];p.Age+=Time.deltaTime;if(p.Age<p.Delay)continue;float age=p.Age-p.Delay,t=Mathf.Clamp01(age/p.Life);
                if(t>=1){board.Release(p.Block);if(!p.Clear)sparks--;particlePool.Push(p);particles.RemoveAt(i);continue;}
                if(p.Clear&&t<.18f){p.Block.Look(flash:Mathf.Sin(t/.18f*Mathf.PI)*.9f);continue;}
                p.Block.Transform.position=ReducedMotion?p.Origin:p.Origin+p.Velocity*age+Vector3.down*(age*age*5);
                p.Block.Transform.rotation=p.Rotation*Quaternion.Euler(p.Spin*age);
                float scale=p.Clear?1-Mathf.Pow(t,2):Mathf.Sin(Mathf.PI*t)*.8f;
                p.Block.Transform.localScale=Vector3.one*(p.Size*scale);p.Block.Look(emission:p.Gold ? .6f:0);
            }
        }
        public void ResetEffects(){foreach(var p in particles){board.Release(p.Block);particlePool.Push(p);}particles.Clear();sparks=0;foreach(var p in pulses){p.Line.gameObject.SetActive(false);rings.Push(p.Line);}pulses.Clear();}
        private void OnDisable(){if(board)ResetEffects();}
    }
}
