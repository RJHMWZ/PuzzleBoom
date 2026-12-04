using System;
using UnityEngine;

namespace Bluzzle.Presentation
{
    public sealed class GameAudio : MonoBehaviour
    {
        private AudioClip[] tracks, clips;
        private AudioSource current,next;
#if !UNITY_LUNA
        private AudioLowPassFilter currentFilter,nextFilter;
#endif
        private AudioSource[] voices;
        private int voice;
        private float fade=1,fadeSeconds=1;
        public bool MusicEnabled {get;private set;}
        public bool SoundEnabled {get;private set;}
        public bool Vibration {get;private set;}
        private bool paused;
        private string playing;
        public void Initialize(AudioClip[] music,AudioClip[] sounds)
        {
            tracks=music;clips=sounds;
            MusicEnabled=PlayerPrefs.GetInt("Bluzzle.Music",1)!=0;
            SoundEnabled=PlayerPrefs.GetInt("Bluzzle.Sound",1)!=0;
            Vibration=PlayerPrefs.GetInt("Bluzzle.Vibration",1)!=0;
            current=MakeSource("Music A");next=MakeSource("Music B");
            current.loop=next.loop=true;
#if !UNITY_LUNA
            currentFilter=current.gameObject.AddComponent<AudioLowPassFilter>();
            nextFilter=next.gameObject.AddComponent<AudioLowPassFilter>();
#endif
            voices=new AudioSource[12];for(int i=0;i<voices.Length;i++)voices[i]=MakeSource("SFX "+i);
        }
        private AudioSource MakeSource(string title)
        {
            var node=new GameObject(title);
            node.transform.SetParent(transform,false);
            var source=node.AddComponent<AudioSource>();
            source.playOnAwake=false;
#if !UNITY_LUNA
            source.spatialBlend=0;
#endif
            return source;
        }
        private AudioClip Find(AudioClip[] source,string name)=>Array.Find(source,c=>c&&c.name==name);
        public void Music(string name,bool loop=true,float seconds=.6f)
        {
            if(playing==name)return;var clip=Find(tracks,name);if(!clip)return;
            playing=name;
            var swap=current;current=next;next=swap;
#if !UNITY_LUNA
            var filter=currentFilter;currentFilter=nextFilter;nextFilter=filter;
#endif
            next.Stop();next.clip=clip;next.loop=loop;next.volume=0;next.Play();fade=0;fadeSeconds=Mathf.Max(.05f,seconds);
        }
        public void Sfx(string name,float pitch=1,float volume=1)
        {
            if(!Application.isPlaying||!SoundEnabled||voices==null)return;var clip=Find(clips,name);if(!clip)return;
            var source=voices[voice++%voices.Length];source.Stop();source.clip=clip;source.pitch=pitch;source.volume=volume;source.Play();
        }
        public void SetMusic(bool value){MusicEnabled=value;PlayerPrefs.SetInt("Bluzzle.Music",value?1:0);}
        public void SetSound(bool value){SoundEnabled=value;PlayerPrefs.SetInt("Bluzzle.Sound",value?1:0);}
        public void SetVibration(bool value){Vibration=value;PlayerPrefs.SetInt("Bluzzle.Vibration",value?1:0);}
        public void SetPaused(bool value){paused=value;}
        public void Haptic()
        {
            if(!Vibration)return;
#if UNITY_ANDROID && !UNITY_EDITOR && !UNITY_LUNA
            using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
            using(var vibrator=activity.Call<AndroidJavaObject>("getSystemService","vibrator"))
            using(var version=new AndroidJavaClass("android.os.Build$VERSION"))
            {
                if(version.GetStatic<int>("SDK_INT")>=26)
                {using(var effectClass=new AndroidJavaClass("android.os.VibrationEffect"))using(var effect=effectClass.CallStatic<AndroidJavaObject>("createOneShot",14L,70))vibrator.Call("vibrate",effect);}
                else vibrator.Call("vibrate",14L);
            }
#endif
        }
        private void Update()
        {
            if(!current)return;
            fade=Mathf.Min(1,fade+Time.unscaledDeltaTime/fadeSeconds);
            float volume=MusicEnabled?(paused ? .12f:.28f):0;
            current.volume=(1-fade)*volume;next.volume=fade*volume;
#if !UNITY_LUNA
            currentFilter.cutoffFrequency=nextFilter.cutoffFrequency=paused?3500:22000;
#endif
            if(fade>=1&&current.isPlaying)current.Stop();
        }
        private void OnApplicationPause(bool value){if(value)PlayerPrefs.Save();}
    }
}
