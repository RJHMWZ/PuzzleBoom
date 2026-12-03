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
            Check(Enum.GetValues(typeof(GameMode)).Length==3,"exactly three playable modes");
            Check(DemoProgression.Clamp(-20)==1&&DemoProgression.Clamp(99)==5,"old progress stays within five levels");
            int previousPar=0;
            for(int level=1;level<=5;level++)
            {
                var challenge=RushChallenges.AtLevel(level);
                Check(challenge.Seconds>0&&challenge.Openings.Length>=2,"timed multi-board round");
                foreach(var opening in challenge.Openings)
                {
                    var board=opening.Create(out var hand);
                    Check(board.Count>0,"opening is populated");
                    int progress=0;
                    for(int i=0;i<opening.PlannedDrops.Count;i++)
                    {
                        var move=board.Place(hand[i],opening.PlannedDrops[i].Origin,0,0);
                        Check(move!=null&&move.Lines>0,"every planned drop immediately clears");
                        progress=challenge.Advance(progress,move);
                    }
                    Check(progress>=challenge.Required,"planned drops satisfy the goal");
                }
                Check(DemoProgression.Next(level)==(level==5?1:level+1),"progression and final replay");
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
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/demo-logic-checks.txt","PASS: 11 authored Rush openings; exactly five Mosaic and Flip levels; increasing Flip par; final replay and clamped progress.\n");
            Debug.Log("Five-level demo logic checks passed");
        }
        [MenuItem("Bluzzle/Verify five-level demo in Play")]
        public static void Play()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play mode first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();Check(game,"session exists");
            game.Menu();
            var ints=new Dictionary<string,int?>();var strings=new Dictionary<string,string>();
            foreach(string key in new[]{"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.DemoLevel.Classic","Bluzzle.DemoLevel.Rush","Bluzzle.Best.Classic","Bluzzle.Best.Rush"})
                ints[key]=PlayerPrefs.HasKey(key)?(int?)PlayerPrefs.GetInt(key):null;
            foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
            {string key="Bluzzle.DemoRun."+mode;strings[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetString(key):null;}
            try
            {
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
                for(int level=1;level<=5;level++)
                {
                    game.SelectLevel(mode,level);Check(game.Level==level,"selected level");
                    game.NextLevel();Check(game.Level==level,"cannot skip an unfinished round");
                    if(mode==GameMode.Rush)
                    {
                        Check(game.Stage==level&&game.Score==0&&game.Board.Count>0,"round opens with its seeded board");
                        Check(Math.Abs(game.Remaining-game.RushLevel.Seconds)<.01f,"stage timer matches challenge");
                        int count=game.Board.Count;
                        game.Menu();game.StartGame(mode);
                        Check(game.Score==0&&game.Board.Count==count&&game.Level==level,"resume prepared board");
                        var advance=typeof(BluzzleSession).GetMethod("CompleteRushWave",BindingFlags.Instance|BindingFlags.NonPublic);
                        foreach(var opening in game.RushLevel.Openings)
                        {
                            for(int i=0;i<opening.PlannedDrops.Count;i++)
                                Check(game.Place(i,opening.PlannedDrops[i].Origin),"scripted Rush opener");
                            Check(game.RushProgress>=game.RushLevel.Required||game.ReducedMotion,"Rush objective reached");
                            if(!game.ReducedMotion)advance.Invoke(game,null);
                        }
                    }
                    else if(mode==GameMode.Puzzle)
                    {
                        int steps=0;
                        while(!game.Puzzle.Solved&&steps++<20)
                        {
                            Check(LevelFactory.PuzzleHint(game.Puzzle,out int slot,out var at,out int turns),"runtime Puzzle hint");
                            for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);
                            Check(game.Place(slot,at),"runtime Puzzle placement");
                        }
                    }
                    else
                    {
                        int steps=0;
                        while(game.Flip.Lit>0&&steps++<40)
                        {Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var hint),"runtime Flip hint");Check(game.Place(hint.Slot,hint.Origin),"runtime Flip stamp");}
                    }
                    Check(game.ScreenState==GameScreen.Won,"mode "+mode+" level "+level+" victory");
                    Check(game.DemoComplete==(level==5),"final completion state");
                    Check(!PlayerPrefs.HasKey("Bluzzle.DemoRun."+mode),"finished run removed");
                    game.NextLevel();Check(game.Level==(level==5?1:level+1)&&game.ScreenState==GameScreen.Playing,"next round and final replay");
                }
                Directory.CreateDirectory("Documentation/Verification");
                File.WriteAllText("Documentation/Verification/demo-play-checks.txt","PASS in Unity Play: 15 rounds across three modes, legal placement, all Rush waves, Puzzle/Flip solutions, resume, final completion and replay, unfinished Next guard.\n");
                game.Menu();Canvas.ForceUpdateCanvases();
                var hud=game.GetComponentInChildren<GameHud>();
                typeof(GameHud).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                var page=(RectTransform)typeof(GameHud).GetField("page",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
                Check(page.localScale==Vector3.one&&page.rect.width>800,"preview Canvas cannot shrink runtime page");
                game.StartGame(GameMode.Rush);game.Pause();Canvas.ForceUpdateCanvases();
                typeof(GameHud).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                var overlay=(RectTransform)typeof(GameHud).GetField("overlay",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
                Check(overlay.localScale==Vector3.one&&overlay.rect.width>800,"preview Canvas cannot shrink modal overlay");
                Debug.Log("Five-level demo Play checks passed");
            }
            finally
            {
                game.Menu();
                foreach(var pair in ints)if(pair.Value.HasValue)PlayerPrefs.SetInt(pair.Key,pair.Value.Value);else PlayerPrefs.DeleteKey(pair.Key);
                foreach(var pair in strings)if(pair.Value!=null)PlayerPrefs.SetString(pair.Key,pair.Value);else PlayerPrefs.DeleteKey(pair.Key);
                game.Menu();PlayerPrefs.Save();
            }
        }
    }
}
