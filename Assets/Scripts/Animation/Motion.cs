using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Presentation
{
    public sealed class Motion : MonoBehaviour
    {
        private sealed class Track { public UnityEngine.Object Owner;public float Age,Duration,Delay;public Action<float> Sample;public Action Done;public bool Active=true,UseScaledTime; }
        private readonly List<Track> tracks=new List<Track>();
        private readonly List<Track> frameTracks=new List<Track>();
        public bool GameplayPaused {get;set;}
        public void Animate(UnityEngine.Object owner,float seconds,Action<float> sample,Action done=null,float delay=0,bool useScaledTime=false)
        {tracks.Add(new Track{Owner=owner,Duration=Mathf.Max(.001f,seconds),Sample=sample,Done=done,Delay=delay,UseScaledTime=useScaledTime});}
        public void Cancel(UnityEngine.Object owner){foreach(var t in tracks)if(t.Owner==owner)t.Active=false;}
        private void Update()
        {
            // Callbacks may cancel tracks, return pooled objects, or schedule another animation.
            // Work from a stable snapshot so they cannot invalidate the current frame's indices.
            frameTracks.Clear();frameTracks.AddRange(tracks);
            foreach(var t in frameTracks)
            {
                if(!t.Active)continue;if(!t.Owner){t.Active=false;continue;}
                if(t.UseScaledTime&&GameplayPaused)continue;
                t.Age+=t.UseScaledTime?Time.deltaTime:Time.unscaledDeltaTime;if(t.Age<t.Delay)continue;
                float p=Mathf.Clamp01((t.Age-t.Delay)/t.Duration);
                try
                {
                    t.Sample(p);if(!t.Active||p<1)continue;
                    t.Active=false;t.Done?.Invoke();
                }
                catch(Exception error){t.Active=false;Debug.LogException(error,this);}
            }
            tracks.RemoveAll(t=>!t.Active);
        }
        private void OnDisable(){foreach(var t in tracks)t.Active=false;tracks.Clear();}
        public static float Cubic(float t)=>1-Mathf.Pow(1-t,3);
        public static float Back(float t){float u=t-1;return 1+2.70158f*u*u*u+1.70158f*u*u;}
        public static float Spring(float t)=>1-Mathf.Exp(-8*t)*Mathf.Cos(12*t);
    }
}
