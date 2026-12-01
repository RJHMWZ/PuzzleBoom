using System;
using System.Collections;
using System.IO;
using System.Linq;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    /// <summary>Batch entry point: compilation, reference rules, demo flow, pooling and portrait captures.</summary>
    [InitializeOnLoad]
    public static class BluzzleDemoValidation
    {
        private const string Pending="Bluzzle.DemoValidation.Pending";
        private static System.Collections.Generic.Dictionary<string,string> savedPrefs;
        private static readonly string[] IntPrefs={"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.DemoLevel.Classic","Bluzzle.DemoLevel.Rush","Bluzzle.Best.Classic","Bluzzle.Best.Rush","Bluzzle.ReduceMotion"};
        private static void SavePreferences()
        {
            savedPrefs=new System.Collections.Generic.Dictionary<string,string>();
            foreach(var key in IntPrefs)savedPrefs[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetInt(key).ToString():null;
            foreach(var mode in new[]{"Classic","Rush"}){var key="Bluzzle.DemoRun."+mode;savedPrefs[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetString(key):null;}
        }
        private static void RestorePreferences()
        {
            if(savedPrefs==null)return;
            foreach(var entry in savedPrefs)
            {if(entry.Value==null)PlayerPrefs.DeleteKey(entry.Key);else if(entry.Key.Contains("DemoRun."))PlayerPrefs.SetString(entry.Key,entry.Value);else PlayerPrefs.SetInt(entry.Key,int.Parse(entry.Value));}
            savedPrefs=null;PlayerPrefs.Save();
        }
        static BluzzleDemoValidation(){EditorApplication.playModeStateChanged+=OnPlay;EditorApplication.update+=Poll;}
        private static void Poll()
        {
            const string command="Temp/BluzzleDemoValidate";
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(command))return;
            File.Delete(command);Run();
        }
        public static void Run()
        {
            try
            {
                Directory.CreateDirectory("Documentation/Verification");
                BluzzleReferenceChecks.Run();BluzzleDemoChecks.Logic();BluzzleHotpathChecks.Run();
                BluzzleVisualCalibration.RebuildMeshes();
                EditorSceneManager.OpenScene(BluzzleGameBuilder.Scene);
                SessionState.SetBool(Pending,true);EditorApplication.isPlaying=true;
            }
            catch(Exception e){Fail(e);}
        }
        private static void OnPlay(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Pending,false))return;
            SessionState.SetBool(Pending,false);
            EditorApplication.delayCall+=()=>
            {
                try
                {
                    var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();
                    if(!game)throw new Exception("Game session did not start");
                    game.StartCoroutine(Verify(game));
                }
                catch(Exception e){Fail(e);}
            };
        }
        private static IEnumerator Verify(BluzzleSession game)
        {
            yield return null;
            SavePreferences();
            try
            {
                BluzzleDemoChecks.Play();BluzzlePlayChecks.Run();
                BluzzlePresentationChecks.Run();BluzzleMenuChecks.Run();
                // Warm both maximum demo board layouts, then demand stable surface object identities.
                var view=game.View;
                view.Layout(8,10);view.Layout(6,8);
                int surfaces=game.GetComponentsInChildren<MeshFilter>(true).Length;
                for(int i=0;i<20;i++){view.Layout(8,10);view.Layout(6,8);}
                if(game.GetComponentsInChildren<MeshFilter>(true).Length!=surfaces)
                    throw new Exception("Board layouts created extra mesh objects after warmup");
                var flip=new FlipModel(4,4);var one=Piece.FromRows("X",0);
                view.Layout(4,4);flip.Stamp(one,new Cell(0,0));view.Flip(flip);
                var visuals=(System.Collections.Generic.Dictionary<Cell,BlockVisual>)typeof(BoardView).GetField("blocks",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(view);
                var retained=visuals[new Cell(0,0)];
                flip.Stamp(one,new Cell(1,0));view.Flip(flip);
                if(!ReferenceEquals(retained,visuals[new Cell(0,0)]))throw new Exception("Flip rebuilt an unchanged cell");
                var effects=game.GetComponent<BlockEffects>();effects.ResetEffects();
                effects.Burst(Vector3.zero,Color.white,500);
                var particles=(System.Collections.ICollection)typeof(BlockEffects).GetField("particles",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(effects);
                if(particles.Count!=72)throw new Exception("Spark budget was not enforced");
                effects.ResetEffects();
                File.WriteAllText("Documentation/Verification/demo-pooling-checks.txt","PASS in Unity Play: 40 warmed board rebuilds keep mesh object count stable; unchanged Flip cell retains visual; burst of 500 limited to 72 sparks; effects reset.\n");
            }
            catch(Exception e){Fail(e);yield break;}
            var dragRoutine=(IEnumerator)typeof(BluzzlePlayChecks).GetMethod("RepeatedDrags",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{game});
            while(true)
            {
                bool more;
                try{more=dragRoutine.MoveNext();}
                catch(Exception e){Fail(e);yield break;}
                if(!more)break;yield return dragRoutine.Current;
            }
            foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
            {
                game.SelectLevel(mode,1);
                yield return new WaitForSeconds(.6f);
                try{Capture(game.Camera,"demo-"+mode.ToString().ToLowerInvariant());}
                catch(Exception e){Fail(e);yield break;}
            }
            game.Menu();yield return new WaitForSeconds(.6f);
            Capture(game.Camera,"demo-menu");
            yield return new WaitForSeconds(2f);
            Capture(game.Camera,"demo-menu-drop");
            yield return new WaitForSeconds(3f);
            Capture(game.Camera,"demo-menu-clear");
            game.ShowLevels(GameMode.Classic);yield return new WaitForSeconds(.3f);
            Capture(game.Camera,"demo-levels");
            game.SelectLevel(GameMode.Puzzle,5);
            while(!game.Puzzle.Solved)
            {
                if(!LevelFactory.PuzzleHint(game.Puzzle,out int slot,out var at,out int turns)){Fail(new Exception("Final-level capture could not solve Puzzle"));yield break;}
                for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);game.Place(slot,at);
            }
            yield return new WaitForSeconds(.6f);Capture(game.Camera,"demo-complete");game.Menu();
            try
            {
                RestorePreferences();
                File.WriteAllText("Documentation/Verification/demo-validation.txt","PASS: Unity "+Application.unityVersion+"; APK reference rules, five-level logic, 20 runtime rounds, pooling, incremental presentation, menu loop, repeated drags; four mode, menu animation, level chooser and completion captures. Preferences restored.\n");
                Debug.Log("Demo validation complete");
                if(Application.isBatchMode)EditorApplication.Exit(0);else EditorApplication.isPlaying=false;
            }
            catch(Exception e){Fail(e);}
        }
        private static void Capture(Camera camera,string name)
        {
            var old=camera.targetTexture;var active=RenderTexture.active;float aspect=camera.aspect;
            var rt=RenderTexture.GetTemporary(900,1600,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            Texture2D texture=null;
            try
            {
                camera.targetTexture=rt;camera.aspect=900f/1600;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                texture=new Texture2D(900,1600,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,900,1600),0,0);texture.Apply();
                File.WriteAllBytes("Documentation/Verification/"+name+".png",texture.EncodeToPNG());
            }
            finally{camera.targetTexture=old;camera.aspect=aspect;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);if(texture)UnityEngine.Object.Destroy(texture);}
        }
        private static void Fail(Exception error)
        {
            SessionState.SetBool(Pending,false);Debug.LogException(error);
            RestorePreferences();
            Directory.CreateDirectory("Documentation/Verification");File.WriteAllText("Documentation/Verification/demo-validation.txt",error.ToString());
            if(Application.isBatchMode)EditorApplication.Exit(1);else EditorApplication.isPlaying=false;
        }
    }
}
