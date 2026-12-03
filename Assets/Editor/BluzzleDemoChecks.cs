using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzleDemoChecks
    {
        private static void Check(bool ok,string message)
        {if(!ok)throw new InvalidOperationException("Demo check: "+message);}
        [MenuItem("Bluzzle/Verify five-level demo logic")]
        public static void Logic()
        {
            Check(Enum.GetValues(typeof(GameMode)).Length==2,"exactly two playable modes");
            Check(DemoProgression.Clamp(-20)==1&&DemoProgression.Clamp(99)==5,"old progress stays within five levels");
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
            Check(tuning&&tuning.font,"presentation font exists");
            foreach(string copy in GameText.ChineseCopy)
                foreach(char glyph in copy)
                    if(glyph>127)Check(tuning.font.HasCharacter(glyph,searchFallbacks:true),"missing Chinese glyph U+"+((int)glyph).ToString("X4"));
            int previousPar=0;
            for(int level=1;level<=5;level++)
            {
                var puzzle=LevelFactory.Puzzle(level,out _);int steps=0;
                while(!puzzle.Solved&&steps++<20)
                {
                    Check(LevelFactory.PuzzleHint(puzzle,out int slot,out var at,out int turns),"Puzzle "+level+" hint");
                    for(int i=0;i<turns;i++)puzzle.Rotate(slot);Check(puzzle.Place(slot,at),"Puzzle "+level+" legal hint");
                }
                Check(puzzle.Solved,"Puzzle "+level+" solved");
                var flip=LevelFactory.Flip(level,out int par,out var stamps);steps=0;
                Check(par>previousPar,"Flip par increases");previousPar=par;
                while(flip.Lit>0&&steps++<40)
                {
                    Check(LevelFactory.FlipHint(flip,stamps,out var hint),"Flip "+level+" hint");
                    flip.Stamp(stamps[hint.Slot],hint.Origin);
                }
                Check(flip.Lit==0&&steps==par,"Flip "+level+" solved at target par");
            }
            var trap=LevelFactory.Puzzle(1,out _);
            Check(trap.Place(1,new Cell(1,4))&&!LevelFactory.PuzzleHint(trap,out _,out _,out _),"Mosaic legal first drop can block the solution");
            Check(PuzzleSolver.TryRecovery(trap,out int recovery)&&recovery==1&&trap.Placed.Count==1,"recovery identifies the blocking piece without changing the board");
            trap.TakeBack(recovery);
            Check(LevelFactory.PuzzleHint(trap,out _,out _,out _),"lifting the marked piece restores a path");
            Check(trap.Undo(out bool spent)&&!spent&&trap.Placed.Count==1,"undoing a lift does not refund a move");
            Check(trap.Undo(out spent)&&spent&&trap.Placed.Count==0,"undoing a paid drop identifies a spent move");
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/demo-logic-checks.txt","PASS: five Mosaic and five Flip levels; increasing Flip par; clamped progress.\n");
            Debug.Log("Five-level demo logic checks passed");
        }
        [MenuItem("Bluzzle/Verify five-level demo in Play")]
        public static void Play()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play mode first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();Check(game,"session exists");
            game.Menu();
            var ints=new Dictionary<string,int?>();
            foreach(string key in new[]{"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.PuzzleCompleted","Bluzzle.FlipCompleted"})
                ints[key]=PlayerPrefs.HasKey(key)?(int?)PlayerPrefs.GetInt(key):null;
            try
            {
                var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
                for(int level=1;level<=5;level++)
                {
                    game.SelectLevel(mode,level);Check(game.Level==level,"selected level");
                    game.NextLevel();Check(game.Level==level,"cannot skip an unfinished round");
                    var limits=tuning.LimitsFor(mode,level);
                    Check(game.Remaining==limits.seconds&&game.MovesRemaining==limits.moves,"level attempt starts at its full budget");
                    Check(!game.Place(0,new Cell(-10,-10))&&game.MovesRemaining==limits.moves,"invalid drop leaves the budget intact");
                    int steps=0;
                    if(mode==GameMode.Puzzle)
                    {
                        while(!game.Puzzle.Solved&&steps++<20)
                        {
                            Check(LevelFactory.PuzzleHint(game.Puzzle,out int slot,out var at,out int turns),"runtime Puzzle hint");
                            for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);
                            Check(game.Place(slot,at),"runtime Puzzle placement");
                        }
                    }
                    else
                    {
                        while(game.Flip.Lit>0&&steps++<40)
                        {Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var hint),"runtime Flip hint");Check(game.Place(hint.Slot,hint.Origin),"runtime Flip stamp");}
                    }
                    Check(game.ScreenState==GameScreen.Won,"mode "+mode+" level "+level+" victory");
                    Check(game.DemoComplete==(level==5),"final completion state");
                    Check(game.MovesRemaining==limits.moves-steps,"winning drops spend one move each");
                    Check(game.IsCompleted(mode,level),"won level recorded");
                    game.NextLevel();
                    Check(level==5?game.Level==5&&game.ScreenState==GameScreen.Panel:
                        game.Level==level+1&&game.ScreenState==GameScreen.Playing,"next round or campaign picker");
                }
                Directory.CreateDirectory("Documentation/Verification");
                File.WriteAllText("Documentation/Verification/demo-play-checks.txt","PASS in Unity Play: 10 rounds across two modes, legal placement, Puzzle/Flip solutions, per-level move limits, final completion and level picker, unfinished Next guard.\n");
                game.Menu();Canvas.ForceUpdateCanvases();
                var hud=game.GetComponentInChildren<GameHud>();
                typeof(GameHud).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                var page=(RectTransform)typeof(GameHud).GetField("page",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
                Check(page.localScale==Vector3.one&&page.rect.width>800,"preview Canvas cannot shrink runtime page");
                game.StartGame(GameMode.Flip);game.Pause();Canvas.ForceUpdateCanvases();
                typeof(GameHud).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                var overlay=(RectTransform)typeof(GameHud).GetField("overlay",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
                Check(overlay.localScale==Vector3.one&&overlay.rect.width>800,"preview Canvas cannot shrink modal overlay");
                Debug.Log("Five-level demo Play checks passed");
            }
            finally
            {
                game.Menu();
                foreach(var pair in ints)if(pair.Value.HasValue)PlayerPrefs.SetInt(pair.Key,pair.Value.Value);else PlayerPrefs.DeleteKey(pair.Key);
                game.Menu();PlayerPrefs.Save();
            }
        }
    }
}
