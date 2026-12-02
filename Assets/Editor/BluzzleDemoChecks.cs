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
            int previous=0;
            for(int level=1;level<=5;level++)
            {
                Check(DemoProgression.ScoreGoal(level)>previous,"score goals increase");previous=DemoProgression.ScoreGoal(level);
                Check(DemoProgression.Next(level)==(level==5?1:level+1),"progression and final replay");
                var puzzle=LevelFactory.Puzzle(level,out _);int steps=0;
                while(!puzzle.Solved&&steps++<20)
                {
                    Check(LevelFactory.PuzzleHint(puzzle,out int slot,out var at,out int turns),"Puzzle "+level+" hint");
                    for(int i=0;i<turns;i++)puzzle.Rotate(slot);Check(puzzle.Place(slot,at),"Puzzle "+level+" legal hint");
                }
                Check(puzzle.Solved,"Puzzle "+level+" solved");
                var flip=LevelFactory.Flip(level,out _,out var stamps);steps=0;
                while(flip.Lit>0&&steps++<40)
                {
                    Check(LevelFactory.FlipHint(flip,stamps,out var hint),"Flip "+level+" hint");
                    flip.Stamp(stamps[hint.Slot],hint.Origin);
                }
                Check(flip.Lit==0,"Flip "+level+" solved");
            }
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/demo-logic-checks.txt","PASS: five goal boundaries, final replay, clamped old progress, and solving all five Puzzle and Flip levels.\n");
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
                        var rules=ReferenceRules.At(level);
                        Check(game.Stage==level&&game.Score==0,"round starts clean");
                        Check(game.Board.Width==(mode==GameMode.Rush?8:rules.Width),"round board dimensions");
                        if(mode==GameMode.Rush)Check(game.Remaining>119,"Rush timer retained");
                        game.TrayPieces[0]=Piece.FromRows("X",0);
                        Check(game.Place(0,new Cell(0,0)),"first legal placement");
                        game.Menu();game.StartGame(mode);
                        Check(game.Score==1&&game.Board.Count==1&&game.Level==level,"resume same demo round");
                        typeof(BluzzleSession).GetProperty("Score").SetValue(game,game.ScoreGoal-1);
                        game.TrayPieces[0]=Piece.FromRows("X",1);
                        Check(game.Place(0,new Cell(1,0)),"goal-reaching placement");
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
                File.WriteAllText("Documentation/Verification/demo-play-checks.txt","PASS in Unity Play: 15 rounds across three modes, legal placement, score-goal victory, Puzzle/Flip solutions, resume, final completion and replay, unfinished Next guard.\n");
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
