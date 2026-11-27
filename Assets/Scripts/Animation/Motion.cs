using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Presentation
{
    public sealed class Motion : MonoBehaviour
    {
        private sealed class Track { public UnityEngine.Object Owner;public float Age,Duration,Delay;public Action<float> Sample;public Action Done; }
        private readonly List<Track> tracks=new List<Track>();
        public void Animate(UnityEngine.Object owner,float seconds,Action<float> sample,Action done=null,float delay=0)
        {tracks.Add(new Track{Owner=owner,Duration=Mathf.Max(.001f,seconds),Sample=sample,Done=done,Delay=delay});}
        public void Cancel(UnityEngine.Object owner){tracks.RemoveAll(t=>t.Owner==owner);}
        private void Update()
        {
            for(int i=tracks.Count-1;i>=0;i--)
            {
                var t=tracks[i];if(!t.Owner){tracks.RemoveAt(i);continue;}
                t.Age+=Time.unscaledDeltaTime;if(t.Age<t.Delay)continue;
                float p=Mathf.Clamp01((t.Age-t.Delay)/t.Duration);t.Sample(p);
                if(p<1)continue;
                tracks.RemoveAt(i);t.Done?.Invoke();
            }
        }
        private void OnDisable(){tracks.Clear();}
        public static float Cubic(float t)=>1-Mathf.Pow(1-t,3);
        public static float Back(float t){float u=t-1;return 1+2.70158f*u*u*u+1.70158f*u*u;}
        public static float Spring(float t)=>1-Mathf.Exp(-8*t)*Mathf.Cos(12*t);
    }
}
