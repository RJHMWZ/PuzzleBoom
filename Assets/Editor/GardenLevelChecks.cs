using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace Bluzzle.EditorTools
{
    public static class GardenLevelChecks
    {
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        const string Folder="Documentation/Verification/Porcelain";
        [MenuItem("Bluzzle/Porcelain/Verify fifteen levels")]
        public static void RunFromMenu()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            Run(UnityEngine.Object.FindObjectOfType<BluzzleSession>());
        }
        public static void Run(BluzzleSession game)=>game.StartCoroutine(Guard(game));
        static IEnumerator Guard(BluzzleSession game)
        {
            var ints=new Dictionary<string,int?>();
            foreach(var k in new[]{"Bluzzle.DemoLevel.Rush","Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.Best.Rush","Bluzzle.ReduceMotion"})
                ints[k]=PlayerPrefs.HasKey(k)?(int?)PlayerPrefs.GetInt(k):null;
            const string rush="Bluzzle.DemoRun.Rush";
            string run=PlayerPrefs.HasKey(rush)?PlayerPrefs.GetString(rush):null;
            bool enabled=game.enabled,reduced=game.ReducedMotion;
            var size=new Vector2Int(Screen.width,Screen.height);
            int rate=Time.captureFramerate;
            var report=new List<string>();
            var scenario=Verify(game,report);
            Exception failure=null;
            try
            {
                while(true)
                {
                    bool more;
                    try{more=scenario.MoveNext();}catch(Exception e){failure=e;break;}
                    if(!more)break;
                    yield return scenario.Current;
                }
            }
            finally
            {
                game.Menu();game.SetReducedMotion(reduced);game.enabled=enabled;
                Time.captureFramerate=rate;BluzzleLayoutChecks.SetResolution(size.x,size.y);
                foreach(var item in ints)if(item.Value.HasValue)PlayerPrefs.SetInt(item.Key,item.Value.Value);else PlayerPrefs.DeleteKey(item.Key);
                if(run!=null)PlayerPrefs.SetString(rush,run);else PlayerPrefs.DeleteKey(rush);
                PlayerPrefs.Save();
                report.Add(failure==null?"PASS • all test preferences restored":"FAIL • "+failure);
                File.WriteAllLines(Folder+"/levels.txt",report);
                if(failure!=null)Debug.LogException(failure);
            }
        }
        static IEnumerator Verify(BluzzleSession game,List<string> report)
        {
            Directory.CreateDirectory("Documentation/Verification/Campaign");
            game.Menu();game.enabled=false;game.SetReducedMotion(false);
            BluzzleLayoutChecks.SetResolution(540,960);Time.captureFramerate=20;
            for(int f=0;f<8;f++)yield return null;
            var hud=game.GetComponentInChildren<GameHud>();
            var overlay=typeof(GameHud).GetField("overlay",Private);
            var page=typeof(GameHud).GetField("page",Private);
            var blockMap=typeof(BoardView).GetField("blocks",Private);
            var props=new MaterialPropertyBlock();
            for(int level=1;level<=5;level++)
            {
                game.SelectLevel(GameMode.Puzzle,level);
                game.Hint();
                Check(game.View.PlacementPreviewCount>0,"Puzzle hint footprint");
                int moves=0;
                while(!game.Puzzle.Solved)
                {
                    Check(++moves<20,"Puzzle solution bound");
                    int slot,turns;Cell at;Check(LevelFactory.PuzzleHint(game.Puzzle,out slot,out at,out turns),"Puzzle solver");
                    for(int i=0;i<turns;i++)Tap(game,slot);
                    if(moves==1)
                    {
                        Drop(game,slot,at);
                        game.Undo();Check(game.Puzzle.Placed.Count==0&&game.View.ActiveBlocks==0,"Undo removes art as well as blocks");
                        game.Restart();
                        Check(game.Puzzle.Placed.Count==0,"Restart resets art");
                        LevelFactory.PuzzleHint(game.Puzzle,out slot,out at,out turns);
                        for(int i=0;i<turns;i++)Tap(game,slot);
                    }
                    Drop(game,slot,at);
                    yield return null;
                }
                Check(game.ScreenState==GameScreen.Won&&overlay.GetValue(hud)==null,"Puzzle completion stays on board");
                yield return new WaitForSecondsRealtime(.65f);
                foreach(var block in ((Dictionary<Cell,BlockVisual>)blockMap.GetValue(game.View)).Values)
                {
                    block.Renderer.GetPropertyBlock(props);
                    Check(props.GetFloat("_PlateIndex")==level-1&&props.GetFloat("_Ink")>.995f,"Puzzle artwork uses correct level grid and full reveal (level "+level+", index "+props.GetFloat("_PlateIndex")+", ink "+props.GetFloat("_Ink")+")");
                    Check(block.Renderer.sharedMaterial.GetTexture("_GardenAtlas")!=null,"Botanical atlas assigned on block material");
                }
                BluzzleLayoutChecks.Capture(game.Camera,"Porcelain/puzzle-"+level);
                string action=level==5?"PLAY AGAIN":"NEXT";
                var finish=(RectTransform)page.GetValue(hud);
                Check(Array.Exists(finish.GetComponentsInChildren<TMP_Text>(),t=>t.text==action),"correct finish action");
                game.NextLevel();Check(game.Level==DemoProgression.Next(level)&&game.View.ActiveBlocks==0,"Next clears solved artwork");
                report.Add("PASS Puzzle "+level+" • "+moves+" legal drags, hint, undo, restart, atlas, finish, next");
            }
            for(int level=1;level<=5;level++)
            {
                game.SelectLevel(GameMode.Flip,level);
                yield return new WaitForSecondsRealtime(.30f);
                BluzzleLayoutChecks.Capture(game.Camera,"Campaign/flip-"+level);
                game.Hint();
                Check(game.View.PlacementPreviewCount>0,"Flip hint footprint");
                int moves=0;
                while(game.Flip.Lit>0)
                {
                    Check(++moves<40,"Flip solution bound");
                    StampMove hint;Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out hint),"Flip solver");
                    int initial=game.Flip.Lit;
                    if(moves==1)
                    {
                        Drop(game,hint.Slot,hint.Origin);
                        if(game.ScreenState==GameScreen.Playing)
                        {
                            Drop(game,hint.Slot,hint.Origin);
                            Check(game.Flip.Lit==initial,"repeating the same stamp reverses its result");
                            game.Undo();
                        }
                        game.Undo();
                        Check(game.Flip.Lit==initial&&game.Flip.Moves==0,"Flip Undo restores visual/model state");
                        game.Restart();
                        LevelFactory.FlipHint(game.Flip,game.TrayPieces,out hint);
                    }
                    var stamp=game.TrayPieces[hint.Slot];int expected=game.Flip.Lit;
                    var root=game.View.Tray(hint.Slot);
                    Call(game,"BeginPointer",(Vector2)game.Camera.WorldToScreenPoint(root.position));
                    Call(game,"MovePointer",game.PointerForPlacement(hint.Slot,hint.Origin));
                    for(int i=0;i<stamp.Cells.Length;i++)
                    {
                        var c=stamp.Cells[i]+hint.Origin;
                        bool lit=game.Flip[c.X,c.Y];expected+=lit?-1:1;
                        root.GetChild(i).GetComponent<MeshRenderer>().GetPropertyBlock(props);
                        var target=GameTuning.SymbolRegion(lit?4:3).center;
                        var uv=props.GetVector("_InlayUV");
                        Check(props.GetFloat("_Ink")>0&&Vector2.Distance(new Vector2(uv.x,uv.y),target)<.001f,"stamp face predicts XOR");
                    }
                    if(moves==1)
                    {
                        Call(game,"MovePointer",game.PointerForPlacement(hint.Slot,new Cell(-10,-10)));
                        foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                        {renderer.GetPropertyBlock(props);Check(props.GetFloat("_Ink")==0,"out of bounds clears stamp face");}
                        Check(game.View.PlacementPreviewCount==0,"out of bounds clears footprint");
                    }
                    Call(game,"ReleasePointer",game.PointerForPlacement(hint.Slot,hint.Origin));
                    Check(game.Flip.Lit==expected,"release matches XOR preview");
                    yield return null;
                }
                Check(game.ScreenState==GameScreen.Won&&overlay.GetValue(hud)==null,"Flip completion stays on the board");
                Check(moves==game.Par,"minimum solution matches the authored par");
                game.NextLevel();
                report.Add("PASS Flip "+level+" • "+moves+" legal drags, correct XOR preview, invalid cleanup, hint, undo and next");
            }
            game.SetReducedMotion(true);game.SelectLevel(GameMode.Puzzle,1);
            while(!game.Puzzle.Solved)
            {
                int slot,turns;Cell at;LevelFactory.PuzzleHint(game.Puzzle,out slot,out at,out turns);
                for(int i=0;i<turns;i++)Tap(game,slot);
                Drop(game,slot,at);
            }
            foreach(var block in ((Dictionary<Cell,BlockVisual>)blockMap.GetValue(game.View)).Values)
            {block.Renderer.GetPropertyBlock(props);Check(props.GetFloat("_Ink")==1,"reduced animation reveals art immediately");}
            game.SetReducedMotion(false);
            report.Add("PASS Reduced Motion • immediate full flower and available controls");

            game.SelectLevel(GameMode.Rush,1);game.enabled=true;
            float initialClock=game.Remaining;
            for(int f=0;f<23;f++)yield return null;
            Check(game.Remaining<initialClock-.5f,"countdown active");
            game.Pause();float paused=game.Remaining;
            for(int f=0;f<10;f++)yield return null;
            Check(game.Remaining==paused,"pause freezes countdown");
            game.Resume();game.enabled=false;
            typeof(BluzzleSession).GetProperty("Remaining").SetValue(game,.02f);
            game.enabled=true;for(int f=0;f<3;f++)yield return null;
            Check(game.ScreenState==GameScreen.Over,"time limit reaches loss");
            report.Add("PASS Rush countdown, pause and timeout");

            game.enabled=false;
            game.SelectLevel(GameMode.Rush,1);
            game.Menu();
            const string savedRush="Bluzzle.DemoRun.Rush";
            string legacy=PlayerPrefs.GetString(savedRush).Replace("\"version\":5","\"version\":4");
            PlayerPrefs.SetString(savedRush,legacy);
            game.StartGame(GameMode.Rush);
            Check(game.LegacyRush&&game.Board.Count>0,"v4 Rush saves retain their score goal");
            game.Restart();
            Check(!game.LegacyRush&&game.RushWave==0,"new round enters the Rush campaign");
            report.Add("PASS Rush prior save compatibility and restart into the new campaign");

            // Spend the full hand with a clear on the final piece, one line short of the goal.
            Drop(game,0,new Cell(0,0));
            Drop(game,2,new Cell(4,0));
            Drop(game,1,game.RushLevel.Openings[0].PlannedDrops[1].Origin);
            Check(game.RushProgress==1&&game.RushWave==0&&game.AvailablePieces==3,"last-piece clear deals a new hand on the same board");
            for(int slot=0;slot<3;slot++)
                Check(game.View.Tray(slot).GetComponentsInChildren<MeshRenderer>().Length==game.TrayPieces[slot].Cells.Length,"fresh hand is fully rendered");
#if ENABLE_INPUT_SYSTEM
            var touch=InputSystem.AddDevice<Touchscreen>();
            try
            {
                var point=TrayPoint(game,1);
                game.enabled=true;
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=701,position=point,phase=UnityEngine.InputSystem.TouchPhase.Began});
                yield return null;
                Check((int)typeof(BluzzleSession).GetField("selected",Private).GetValue(game)==1,"fresh hand accepts the first touch during shatter");
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=701,position=point,phase=UnityEngine.InputSystem.TouchPhase.Canceled});
                yield return null;
            }
            finally{InputSystem.RemoveDevice(touch);game.enabled=false;}
#endif
            int refillScore=game.Score,refillCount=game.Board.Count,refillProgress=game.RushProgress;
            Array.Clear(game.TrayPieces,0,game.TrayPieces.Length);
            game.Menu();game.StartGame(GameMode.Rush);
            Check(game.AvailablePieces==3&&game.Score==refillScore&&game.Board.Count==refillCount&&game.RushProgress==refillProgress,
                "empty-hand save recovers without replacing the board");
            report.Add("PASS Rush refills after a scoring drop, accepts immediate interaction, and recovers an empty saved hand.");

            for(int level=1;level<=5;level++)
            {
                game.SelectLevel(GameMode.Rush,level);
                var stage=game.RushLevel;
                int moves=0;
                for(int wave=0;wave<stage.Openings.Length;wave++)
                {
                    var opening=stage.Openings[wave];
                    Check(game.RushWave==wave&&game.RushProgress==0&&game.Board.Count>0,"new rush board is prefilled");
                    yield return new WaitForSecondsRealtime(.32f);
                    BluzzleLayoutChecks.Capture(game.Camera,"Campaign/rush-"+level+"-board-"+(wave+1));
                    for(int i=0;i<opening.PlannedDrops.Count;i++)
                    {
                        int before=game.Score;
                        Drop(game,i,opening.PlannedDrops[i].Origin);
                        Check(game.Score>before,"authored drop scores");
                        Check(typeof(GameHud).GetField("floating",Private).GetValue(hud)==null,"Rush never emits floating reward text");
                        moves++;
                        yield return null;
                    }
                    Check(game.RushProgress>=stage.Required,"wave goal reached");
                    if(wave==0)
                    {
                        int score=game.Score,progress=game.RushProgress,boardCount=game.Board.Count;
                        game.Menu();game.StartGame(GameMode.Rush);
                        Check(game.Score==score&&game.RushWave==wave&&game.RushProgress==progress&&game.Board.Count==boardCount,"resume a completed wave before its transition");
                    }

                    game.enabled=true;
                    yield return new WaitForSecondsRealtime(.63f);
                    game.enabled=false;
                    Check(wave+1==stage.Openings.Length?game.ScreenState==GameScreen.Won:game.RushWave==wave+1,"live timed wave transition");
                }
                Check(game.ScreenState==GameScreen.Won,"Rush "+level+" finished all setups");
                var finalScore=(TMP_Text)typeof(GameHud).GetField("score",Private).GetValue(hud);
                Check(overlay.GetValue(hud)==null&&finalScore.text.EndsWith(" PTS"),"Rush result keeps the board and final score readable");
                report.Add("PASS Rush "+level+" "+stage.Title+" • "+stage.Openings.Length+" waves, "+moves+" scoring drags, "+game.Score+" points");
                game.NextLevel();Check(game.Level==DemoProgression.Next(level),"Rush Next");
            }
        }
        static Vector2 TrayPoint(BluzzleSession g,int slot)=>g.Camera.WorldToScreenPoint(g.View.Tray(slot).position);
        static void Tap(BluzzleSession g,int slot)
        {
            var p=TrayPoint(g,slot);Call(g,"BeginPointer",p);Call(g,"ReleasePointer",p);
        }
        static void Drop(BluzzleSession g,int slot,Cell at)
        {
            Call(g,"BeginPointer",TrayPoint(g,slot));
            Check((int)typeof(BluzzleSession).GetField("selected",Private).GetValue(g)==slot,"press selects visible piece");
            var p=g.PointerForPlacement(slot,at);
            Call(g,"MovePointer",p);
            Check(g.View.PlacementPreviewCount==g.TrayPieces[slot].Cells.Length,"valid drag fits all cells");
            Call(g,"ReleasePointer",p);
        }
        static void Call(BluzzleSession g,string name,Vector2 p)=>typeof(BluzzleSession).GetMethod(name,Private).Invoke(g,new object[]{p});
        static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    }
}
