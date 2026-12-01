using System;
using System.IO;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzleMenuChecks
    {
        private static void Check(bool value,string label){if(!value)throw new Exception("Menu demonstration: "+label);}
        [MenuItem("Bluzzle/Verify menu demonstration")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();game.Menu();
            var showcase=game.GetComponentInChildren<MenuShowcase>();
            int classic=game.BestClassic,rush=game.BestRush;
            string saved=PlayerPrefs.GetString("Bluzzle.DemoRun.Classic","");
            string savedRush=PlayerPrefs.GetString("Bluzzle.DemoRun.Rush","");
            void Advance(float seconds){for(int n=0;n<Mathf.CeilToInt(seconds/.05f);n++)showcase.Tick(.05f);}
            try
            {
                showcase.Begin(game.View,false);Check(showcase.VisibleCount==14,"original arrangement");
                Advance(2.1f);Check(showcase.VisibleCount==16,"first dropped piece");
                Advance(2);Check(showcase.VisibleCount==19,"completed demonstration row");
                Advance(1.7f);Check(showcase.VisibleCount==11,"exactly eight cleared cells");
                Advance(7.4f);Check(showcase.VisibleCount==14,"loop resets to original arrangement");
                int meshes=game.GetComponentsInChildren<MeshFilter>(true).Length;
                Advance(52.4f);
                Check(game.GetComponentsInChildren<MeshFilter>(true).Length==meshes,"repeated loops reuse mesh objects");
                showcase.SetReducedMotion(true);float clock=showcase.Clock;int count=showcase.VisibleCount;
                Advance(4);Check(showcase.Clock==clock&&showcase.VisibleCount==count,"reduced motion freezes demonstration");
                showcase.Stop();Check(!showcase.Running&&showcase.VisibleCount==0,"stop releases all visuals");
                Check(game.BestClassic==classic&&game.BestRush==rush&&PlayerPrefs.GetString("Bluzzle.DemoRun.Classic","")==saved&&PlayerPrefs.GetString("Bluzzle.DemoRun.Rush","")==savedRush,"demonstration leaves scores and saves untouched");
                Directory.CreateDirectory("Documentation/Verification");
                File.WriteAllText("Documentation/Verification/menu-demo-checks.txt","PASS in Unity Play: initial14 tiles, deterministic dropped pieces and eight-cell clear, reset, bounded mesh count across repeated loops, reduced-motion freeze, stop releases visuals, scores/save unchanged.\n");
            }
            finally{game.Menu();}
        }
    }
}
