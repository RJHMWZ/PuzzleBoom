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
            const string rushLevel="Bluzzle.DemoLevel.Rush",bestRush="Bluzzle.Best.Rush",savedRush="Bluzzle.DemoRun.Rush";
            int? level=PlayerPrefs.HasKey(rushLevel)?PlayerPrefs.GetInt(rushLevel):(int?)null;
            int? best=PlayerPrefs.HasKey(bestRush)?PlayerPrefs.GetInt(bestRush):(int?)null;
            string run=PlayerPrefs.HasKey(savedRush)?PlayerPrefs.GetString(savedRush):null;
            var routine=Verify(game);
            void Restore()
            {
                game.enabled=true;game.Menu();
                if(level.HasValue)PlayerPrefs.SetInt(rushLevel,level.Value);else PlayerPrefs.DeleteKey(rushLevel);
                if(best.HasValue)PlayerPrefs.SetInt(bestRush,best.Value);else PlayerPrefs.DeleteKey(bestRush);
                if(run!=null)PlayerPrefs.SetString(savedRush,run);else PlayerPrefs.DeleteKey(savedRush);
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
            Finish("PASS: 15 levels; line-only crack preview, 9 Rush tiles shatter with the same four-fragment mesh, bonded neighbour clears, gold adds 5 seconds plus 1 rotation, non-target tile survives, reduced motion bypasses shatter, camera and board stable, pool restores the solid mesh.");
        }
        private static IEnumerator Verify(BluzzleSession game)
        {
            BluzzleDemoChecks.Logic();BluzzleDemoChecks.Play();BluzzlePlayChecks.Run();BluzzlePreviewChecks.Run();
            game.Menu();game.enabled=false;
            var view=game.View;view.BoardRoot.gameObject.SetActive(true);view.Layout(8,10);view.ReducedMotion=false;view.Paused=false;
            var effects=game.GetComponent<BlockEffects>();effects.ReducedMotion=false;effects.Paused=false;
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
            effects.ResetEffects();effects.ReducedMotion=false;
            BluzzleLayoutChecks.SetResolution(540,960);
            for(int f=0;f<8;f++)yield return null;
            Time.captureFramerate=30;
            game.SelectLevel(GameMode.Rush,1);
            for(int y=0;y<game.Board.Height;y++)for(int x=0;x<game.Board.Width;x++)game.Board.RestoreCell(new Cell(x,y),default);
            var landing=new Cell(7,4);
            for(int x=0;x<7;x++)game.Board.RestoreCell(new Cell(x,4),new Tile(x%5,50+x));
            var neighbour=new Cell(2,5);var survivor=new Cell(1,7);
            game.Board.RestoreCell(neighbour,new Tile(2,81));
            game.Board.RestoreCell(survivor,new Tile(3,82));
            game.Board.SetGold(new Cell(2,4),ReferenceRules.RushGoldLifetime);
            game.TrayPieces[0]=Piece.FromRows("X",3);
            game.Relayout();
            for(int f=0;f<8;f++)yield return null;

            const BindingFlags member=BindingFlags.Instance|BindingFlags.NonPublic;
            var sessionType=typeof(BluzzleSession);
            void Pointer(string method,Vector2 at)=>sessionType.GetMethod(method,member).Invoke(game,new object[]{at});
            sessionType.GetMethod("UpdateGold",member).Invoke(game,null);
            var ring=(LineRenderer)sessionType.GetField("goldenRing",member).GetValue(game);
            Check(ring.positionCount>0,"active gold shows countdown");
            Directory.CreateDirectory("Documentation/Verification/RushShatter");
            Directory.CreateDirectory("Temp/BluzzleShatterFrames");
            int captureIndex=0;
            void Record()=>BluzzleLayoutChecks.Capture(game.Camera,"../../Temp/BluzzleShatterFrames/"+(captureIndex++).ToString("D3"));
            for(int f=0;f<8;f++){yield return null;Record();}
            var start=(Vector2)game.Camera.WorldToScreenPoint(view.Tray(0).position);
            Pointer("BeginPointer",start);
            var end=game.PointerForPlacement(0,landing);
            for(int f=0;f<21;f++)
            {
                Pointer("MovePointer",Vector2.Lerp(start,end,Mathf.SmoothStep(0,1,f/20f)));
                yield return null;
                Record();
            }
            Check(view.PreviewLineCount==8,"only the completed row shows cracks");
            BluzzleLayoutChecks.Capture(game.Camera,"RushShatter/preview");
            for(int f=0;f<13;f++){yield return null;Record();}
            float seconds=game.Remaining;int rotations=game.Rotations;
            Pointer("ReleasePointer",end);
            Check(!game.Board[neighbour.X,neighbour.Y].Occupied&&game.Board[survivor.X,survivor.Y].Occupied,"bond follows row without clearing neighbours of other colours");
            Check(game.Remaining==seconds+ReferenceRules.RushLineSeconds+ReferenceRules.RushGoldSeconds,"gold awards 5 extra seconds");
            Check(game.Rotations==rotations+1&&ring.positionCount==0,"gold awards one rotation and retires countdown");
            Check(effects.ActiveEffects==9,"one render effect per removed tile");
            for(int f=0;f<32;f++)
            {
                yield return null;Record();
                if(f==5)
                {
                    int count=0;
                    var props=new MaterialPropertyBlock();
                    foreach(var mesh in game.GetComponentsInChildren<MeshFilter>())
                    {
                        if(mesh.sharedMesh.name!="Four glazed ceramic fragments")continue;
                        Check(mesh.sharedMesh.vertexCount==240,"4 closed bevelled shards share one mesh");
                        mesh.GetComponent<Renderer>().GetPropertyBlock(props);
                        Check(props.GetVector("_ShatterMotion").x>0,"vertex breakup is active");
                        count++;
                    }
                    Check(count==9,"every cleared tile displays its four shards");
                    BluzzleLayoutChecks.Capture(game.Camera,"RushShatter/fragments");
                }
            }
            Check(!ShaderUtil.ShaderHasError(Shader.Find("Bluzzle/Block")),"block shader compiles");
            Check(effects.ActiveEffects==0,"shards return to the pool");
            var reused=view.Acquire(Color.white);
            Check(reused.Filter.sharedMesh.name!="Four glazed ceramic fragments","pool restores original solid block mesh");
            view.Release(reused);
            effects.ReducedMotion=true;
            effects.Shatter(new System.Collections.Generic.List<BlockVisual>{view.Acquire(Color.white)});
            Check(effects.ActiveEffects==0,"reduced motion removes tiles instantly");
            effects.ReducedMotion=game.ReducedMotion;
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
