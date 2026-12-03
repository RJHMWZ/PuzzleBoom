using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Bluzzle.EditorTools
{
    [InitializeOnLoad]
    public static class BluzzleComfortChecks
    {
        private const string Marker="Temp/BluzzleComfortValidate",Pending="Bluzzle.Comfort.Pending";
        private const string Report="Documentation/Verification/comfort-checks.txt";
        static BluzzleComfortChecks(){EditorApplication.update+=Poll;EditorApplication.playModeStateChanged+=OnPlay;}
        private static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Marker))return;
            File.Delete(Marker);Run();
        }
        [MenuItem("Bluzzle/Verify comfortable effects")]
        public static void Run()
        {
            if(EditorApplication.isPlaying){Start();return;}
            SessionState.SetBool(Pending,true);EditorApplication.isPlaying=true;
        }
        private static void OnPlay(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Pending,false))return;
            SessionState.SetBool(Pending,false);EditorApplication.delayCall+=Start;
        }
        private static void Start()
        {
            var game=Object.FindObjectOfType<BluzzleSession>();
            if(!game){Finish("FAIL: no Bluzzle session");return;}
            game.StartCoroutine(Guard(game));
        }
        private static IEnumerator Guard(BluzzleSession game)
        {
            var originalResolution=new Vector2Int(Screen.width,Screen.height);
            int rate=Time.captureFramerate;
            var routine=Verify(game);
            void Restore()
            {
                game.enabled=true;game.Menu();
                PlayerPrefs.Save();
                Time.captureFramerate=rate;
                BluzzleLayoutChecks.SetResolution(originalResolution.x,originalResolution.y);
            }
            while(true)
            {
                bool more;
                try{more=routine.MoveNext();}
                catch(Exception e){Restore();Finish("FAIL: "+e);yield break;}
                if(!more)break;
                yield return routine.Current;
            }
            Restore();
            Finish("PASS: 10 levels; board and camera stable, pooled effects drain, reduced motion disables accents.");
        }
        private static IEnumerator Verify(BluzzleSession game)
        {
            BluzzleDemoChecks.Logic();BluzzleDemoChecks.Play();BluzzlePlayChecks.Run();BluzzlePreviewChecks.Run();
            game.Menu();game.enabled=false;
            var view=game.View;view.BoardRoot.gameObject.SetActive(true);view.Layout(8,10);view.ReducedMotion=false;view.Paused=false;
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
            var effects=game.gameObject.AddComponent<BlockEffects>();effects.Initialize(view,tuning.glowMaterial);
            var fixedPosition=view.BoardRoot.position;var fixedRotation=view.BoardRoot.rotation;var fixedScale=view.BoardRoot.localScale;
            var cameraPosition=game.Camera.transform.position;var cameraRotation=game.Camera.transform.rotation;
            var blocks=new System.Collections.Generic.List<BlockVisual>();
            for(int i=0;i<8;i++){var block=view.Acquire(view.Paint(i%7));block.Transform.localPosition=view.Center(new Cell(i,4));block.Transform.localScale=Vector3.one*view.Pitch;blocks.Add(block);}
            var origins=blocks.ConvertAll(b=>b.Transform.position);
            effects.Clear(blocks,view.Pitch,true,20);
            effects.Burst(Vector3.zero,GameHud.Gold,100);effects.Burst(Vector3.zero,GameHud.Gold,100);
            Check(effects.ActiveAccents<=16,"accent budget");
            Check(typeof(BoardView).GetMethod("Kick")==null,"shake entry removed");
            Check(typeof(GameHud).GetMethod("Flash")==null,"screen flash entry removed");
            int active=effects.ActiveEffects;effects.Paused=true;
            for(int frame=0;frame<12;frame++)yield return null;
            Check(effects.ActiveEffects==active&&blocks[0].Transform.localScale==Vector3.one*view.Pitch,"pause freezes effects");effects.Paused=false;
            for(int frame=0;frame<90;frame++)
            {
                yield return null;
                Check(view.BoardRoot.position==fixedPosition&&view.BoardRoot.rotation==fixedRotation&&view.BoardRoot.localScale==fixedScale,"board stays still");
                Check(game.Camera.transform.position==cameraPosition&&game.Camera.transform.rotation==cameraRotation,"camera stays still");
                for(int i=0;i<blocks.Count;i++)if(blocks[i].Transform.gameObject.activeSelf)Check((blocks[i].Transform.position-origins[i]).sqrMagnitude<.000001f,"clear tile stays over cell");
            }
            yield return new WaitForSeconds(.8f);Check(effects.ActiveEffects==0,"pool drains");
            effects.ReducedMotion=true;effects.Burst(Vector3.zero,GameHud.Gold,100);Check(effects.ActiveAccents==0,"reduced motion accents");
            effects.ResetEffects();UnityEngine.Object.Destroy(effects);
        }
        private static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        private static void Finish(string result)
        {
            Directory.CreateDirectory("Documentation/Verification");File.WriteAllText(Report,result+"\n");
            if(result.StartsWith("PASS"))Debug.Log(result);else Debug.LogError(result);
            EditorApplication.isPlaying=false;
        }
    }
}
