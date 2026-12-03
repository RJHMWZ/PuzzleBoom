using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class GardenCapture
    {
        const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
        const string Folder = "Documentation/Verification/Porcelain";
        static string prefix;
        static bool movies;
        static BluzzleSession game;
        static int frame;
        static string clip;
        [MenuItem("Bluzzle/Porcelain/Capture gameplay")]
        public static void Replay()=>Run(true);
        public static void Run(bool after)
        {
            if (!EditorApplication.isPlaying) throw new InvalidOperationException("Enter Play first");
            game = UnityEngine.Object.FindObjectOfType<BluzzleSession>();
            prefix = after ? "after" : "before";
            movies = after;
            Directory.CreateDirectory(Folder);
            game.StartCoroutine(Guard());
        }
        static IEnumerator Guard()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            int rate = Time.captureFramerate;
            var ints = new Dictionary<string,int?>();
            foreach (var k in new[]{"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.PuzzleCompleted","Bluzzle.FlipCompleted","Bluzzle.ReduceMotion"})
                ints[k] = PlayerPrefs.HasKey(k) ? (int?)PlayerPrefs.GetInt(k) : null;
            bool enabled=game.enabled, reduced=game.ReducedMotion;
            var stack = new Stack<IEnumerator>();
            stack.Push(Capture());
            try
            {
                while(stack.Count>0)
                {
                    var top=stack.Peek();
                    if(!top.MoveNext()){stack.Pop();continue;}
                    if(top.Current is IEnumerator child)stack.Push(child);
                    else yield return top.Current;
                }
                File.WriteAllText(Folder+"/"+prefix+"-capture.txt","PASS: menu, real pointer release on the Mosaic final piece and the Flip mixed stamp.\n");
            }
            finally
            {
                game.Menu();game.SetReducedMotion(reduced);game.enabled=enabled;
                foreach(var p in ints)if(p.Value.HasValue)PlayerPrefs.SetInt(p.Key,p.Value.Value);else PlayerPrefs.DeleteKey(p.Key);
                PlayerPrefs.Save();Time.captureFramerate=rate;
                BluzzleLayoutChecks.SetResolution(size.x,size.y);
            }
        }
        static IEnumerator Capture()
        {
            game.Menu();game.enabled=false;game.SetReducedMotion(false);
            BluzzleLayoutChecks.SetResolution(540,960);Time.captureFramerate=20;
            for(int i=0;i<10;i++)yield return null;
            Shot("menu");
            game.SelectLevel(GameMode.Puzzle,1);
            while(game.AvailablePieces>1)
            {
                int slot,turns;Cell origin;
                if(!LevelFactory.PuzzleHint(game.Puzzle,out slot,out origin,out turns))throw new Exception("Puzzle hint");
                for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);
                game.Place(slot,origin);
            }
            int last,rot;Cell end;
            LevelFactory.PuzzleHint(game.Puzzle,out last,out end,out rot);
            for(int i=0;i<rot;i++)game.Puzzle.Rotate(last);
            game.Relayout();yield return Gesture("puzzle",last,end);
            if(game.ScreenState!=GameScreen.Won)throw new Exception("Puzzle did not finish");
            game.SelectLevel(GameMode.Flip,1);game.Relayout();
            StampMove h;LevelFactory.FlipHint(game.Flip,game.TrayPieces,out h);
            yield return Gesture("flip",h.Slot,h.Origin);
            if(game.Flip.Lit!=4)throw new Exception("Flip mixed stamp mismatch");
        }
        static IEnumerator Gesture(string name,int slot,Cell at)
        {
            clip=name;frame=0;
            Directory.CreateDirectory("Temp/GardenFrames/"+name);
            for(int i=0;i<8;i++)yield return null;
            Shot(name+"-before");
            for(int i=0;i<10;i++){Frame();yield return null;}
            var start=(Vector2)game.Camera.WorldToScreenPoint(game.View.Tray(slot).position);
            Call("BeginPointer",start);var end=game.PointerForPlacement(slot,at);
            for(int i=0;i<22;i++){Call("MovePointer",Vector2.Lerp(start,end,Mathf.SmoothStep(0,1,i/21f)));yield return null;Frame();}
            Shot(name+"-held");
            for(int i=0;i<10;i++){yield return null;Frame();}
            Call("ReleasePointer",end);
            for(int i=0;i<39;i++){yield return null;Frame();}
            Shot(name+"-result");
        }
        static void Call(string name,Vector2 p)=>typeof(BluzzleSession).GetMethod(name,Private).Invoke(game,new object[]{p});
        static void Shot(string name)=>BluzzleLayoutChecks.Capture(game.Camera,"Porcelain/"+prefix+"-"+name);
        static void Frame()
        {
            if(movies)BluzzleLayoutChecks.Capture(game.Camera,"../../Temp/GardenFrames/"+clip+"/"+(frame++).ToString("D4"));
        }
    }
}
