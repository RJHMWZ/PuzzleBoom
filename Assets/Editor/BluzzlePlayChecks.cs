using System;
using System.Collections.Generic;
using System.IO;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzlePlayChecks
    {
        private static BluzzleSession Game
        {get{if(!EditorApplication.isPlaying)throw new InvalidOperationException("Preview requires Play mode");return UnityEngine.Object.FindObjectOfType<BluzzleSession>();}}
        private static void Check(bool value,string message){if(!value)throw new Exception("Play check: "+message);}
        [MenuItem("Bluzzle/Verify playable modes")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||!Game)throw new InvalidOperationException("Open Bluzzle and enter Play");
            var game=Game;var saves=new Dictionary<string,string>();
            foreach(var key in new[]{"Bluzzle.Run.Classic","Bluzzle.Run.Rush","Bluzzle.Best.Classic","Bluzzle.Best.Rush","Bluzzle.Stage","Bluzzle.PuzzleLevel","Bluzzle.FlipLevel"})
                saves[key]=PlayerPrefs.HasKey(key)?(key.Contains("Run.")?PlayerPrefs.GetString(key):PlayerPrefs.GetInt(key).ToString()):null;
            try
            {
                PlayerPrefs.SetInt("Bluzzle.PuzzleLevel",1);PlayerPrefs.SetInt("Bluzzle.FlipLevel",1);
                game.StartGame(GameMode.Classic);game.Restart();
                Check(game.Place(1,new Cell(0,5)),"single placement");Check(game.Score==1,"single score");
                Check(!game.Place(0,new Cell(0,5)),"overlap rejected");
                Check(game.Place(0,new Cell(0,6)),"bar placement");Check(game.Place(2,new Cell(4,6)),"row completion");
                Check(game.Score==17&&game.Board.Count==1,"observed score and remaining cells");
                Check(game.TrayPieces.Length==3&&game.AvailablePieces==3,"tray refilled");
                game.Pause();Check(game.ScreenState==GameScreen.Paused,"pause");game.Resume();Check(game.ScreenState==GameScreen.Playing,"resume");
                game.Menu();game.StartGame(GameMode.Classic);Check(game.Score==17&&game.Board.Count==1,"resume saved run");
                game.StartGame(GameMode.Rush);game.Restart();Check(game.Board.Width==8&&game.Board.Height==10&&game.Remaining>119,"rush dimensions and timer");
                game.StartGame(GameMode.Puzzle);int steps=0;
                while(!game.Puzzle.Solved&&steps++<10)
                {
                    Check(LevelFactory.PuzzleHint(game.Puzzle,out int slot,out var origin,out int rotations),"puzzle hint");
                    for(int i=0;i<rotations;i++)game.Puzzle.Rotate(slot);
                    Check(game.Place(slot,origin),"puzzle placement");
                }
                Check(game.ScreenState==GameScreen.Won,"puzzle victory");
                game.StartGame(GameMode.Flip);steps=0;
                while(game.Flip.Lit>0&&steps++<20)
                {
                    Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces[0],out var hint),"flip hint");for(int i=0;i<hint.Rotation;i++)game.TrayPieces[0].Rotate();
                    Check(game.Place(0,hint.Origin),"flip stamp");
                }
                Check(game.ScreenState==GameScreen.Won&&game.Flip.Moves==2,"reference flip solved in par 2");
                game.Menu();game.Settings();game.Tutorial(0);game.ClosePanel();game.Menu();game.Scores();game.ClosePanel();
                Directory.CreateDirectory("Documentation/Verification");File.WriteAllText("Documentation/Verification/playable-checks.txt","PASS in actual Unity Play: legal/illegal placement, observed score 17, row removal without residual occupancy, tray refill, pause/resume, saved-run restore, Rush 8x10/120s, Puzzle solved, Flip solved in par 2, settings/tutorial/scores navigation.\n");
                Debug.Log("Bluzzle playable checks passed");
            }
            finally
            {
                game.Menu();foreach(var entry in saves){if(entry.Value==null)PlayerPrefs.DeleteKey(entry.Key);else if(entry.Key.Contains("Run."))PlayerPrefs.SetString(entry.Key,entry.Value);else PlayerPrefs.SetInt(entry.Key,int.Parse(entry.Value));}
                game.Menu();
            }
        }
        [MenuItem("Bluzzle/Preview/Menu")]public static void Menu(){Game.Menu();}
        [MenuItem("Bluzzle/Preview/Classic")]public static void Classic(){Game.StartGame(GameMode.Classic);}
        [MenuItem("Bluzzle/Preview/Rush")]public static void Rush(){Game.StartGame(GameMode.Rush);}
        [MenuItem("Bluzzle/Preview/Puzzles")]public static void Puzzle(){Game.StartGame(GameMode.Puzzle);}
        [MenuItem("Bluzzle/Preview/Flip")]public static void Flip(){Game.StartGame(GameMode.Flip);}
        [MenuItem("Bluzzle/Preview/Pause")]public static void Pause(){Game.Pause();}
        [MenuItem("Bluzzle/Preview/Settings")]public static void Settings(){Game.Settings();}
    }
}
