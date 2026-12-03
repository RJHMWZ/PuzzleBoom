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
namespace Bluzzle.EditorTools
{
    public static class GardenLevelChecks
    {
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        const string Folder="Documentation/Verification/Porcelain";
        [MenuItem("Bluzzle/Porcelain/Verify ten levels")]
        public static void RunFromMenu()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            Run(UnityEngine.Object.FindObjectOfType<BluzzleSession>());
        }
        public static void Run(BluzzleSession game)=>game.StartCoroutine(Guard(game));
        static IEnumerator Guard(BluzzleSession game)
        {
            var ints=new Dictionary<string,int?>();
            foreach(var k in new[]{"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.PuzzleCompleted","Bluzzle.FlipCompleted","Bluzzle.ReduceMotion",BluzzleSession.UndoNoticeKey})
                ints[k]=PlayerPrefs.HasKey(k)?(int?)PlayerPrefs.GetInt(k):null;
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
                PlayerPrefs.Save();
                report.Add(failure==null?"PASS • all test preferences restored":"FAIL • "+failure);
                File.WriteAllLines(Folder+"/levels.txt",report);
                if(failure!=null)Debug.LogException(failure);
            }
        }
        static IEnumerator Verify(BluzzleSession game,List<string> report)
        {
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
                yield return new WaitForSecondsRealtime(.82f);
                foreach(var block in ((Dictionary<Cell,BlockVisual>)blockMap.GetValue(game.View)).Values)
                {
                    block.Renderer.GetPropertyBlock(props);
                    Check(props.GetFloat("_PlateIndex")==level-1&&props.GetFloat("_Ink")>.995f,"Puzzle artwork uses correct level grid and full reveal (level "+level+", index "+props.GetFloat("_PlateIndex")+", ink "+props.GetFloat("_Ink")+")");
                    Check(block.Renderer.sharedMaterial.GetTexture("_GardenAtlas")!=null,"Botanical atlas assigned on block material");
                }
                BluzzleLayoutChecks.Capture(game.Camera,"Porcelain/puzzle-"+level);
                string action=level==5?"LEVELS":"NEXT";
                var finish=(RectTransform)page.GetValue(hud);
                Check(Array.Exists(finish.GetComponentsInChildren<TMP_Text>(),t=>t.text==GameText.Display(action)),"correct finish action");
                game.NextLevel();Check((level==5?game.ScreenState==GameScreen.Panel:game.Level==level+1)&&game.View.ActiveBlocks==0,"Next clears solved artwork");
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
