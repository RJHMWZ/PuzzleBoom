using System;
using System.Collections.Generic;
using System.Collections;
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
            var game=Game;game.Menu();var saves=new Dictionary<string,string>();
            foreach(var key in new[]{"Bluzzle.DemoRun.Classic","Bluzzle.DemoRun.Rush","Bluzzle.DemoLevel.Classic","Bluzzle.DemoLevel.Rush","Bluzzle.Best.Classic","Bluzzle.Best.Rush","Bluzzle.Stage","Bluzzle.PuzzleLevel","Bluzzle.FlipLevel"})
                saves[key]=PlayerPrefs.HasKey(key)?(key.Contains("Run.")?PlayerPrefs.GetString(key):PlayerPrefs.GetInt(key).ToString()):null;
            try
            {
                PlayerPrefs.SetInt("Bluzzle.PuzzleLevel",1);PlayerPrefs.SetInt("Bluzzle.FlipLevel",1);
                game.SelectLevel(GameMode.Classic,1);
                // Replay the observed opening explicitly; production now uses the native weighted dealer.
                game.TrayPieces[0]=Piece.FromRows("XXXX",4);game.TrayPieces[1]=Piece.FromRows("X",0);game.TrayPieces[2]=Piece.FromRows("XX",1);
                Check(game.Place(1,new Cell(0,5)),"single placement");Check(game.Score==1,"single score");
                Check(!game.Place(0,new Cell(0,5)),"overlap rejected");
                Check(game.Place(0,new Cell(0,6)),"bar placement");Check(game.Place(2,new Cell(4,6)),"row completion");
                Check(game.Score==17&&game.Board.Count==1,"observed score and remaining cells");
                Check(game.TrayPieces.Length==3&&game.AvailablePieces==3,"tray refilled");
                game.Pause();Check(game.ScreenState==GameScreen.Paused,"pause");game.Resume();Check(game.ScreenState==GameScreen.Playing,"resume");
                game.Menu();game.StartGame(GameMode.Classic);Check(game.Score==17&&game.Board.Count==1,"resume saved run");
                game.SelectLevel(GameMode.Rush,1);Check(game.Board.Width==8&&game.Board.Height==10&&game.Remaining>119,"rush dimensions and timer");
                typeof(BluzzleSession).GetProperty("Remaining").SetValue(game,0f);
                typeof(BluzzleSession).GetMethod("Finish",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(game,new object[]{false});
                Check(game.CanRevive,"first revive offered");game.Revive();Check(game.ScreenState==GameScreen.Playing&&game.Remaining==20&&game.AvailablePieces==3,"Rush revive restores 20 seconds and fitting tray");
                typeof(BluzzleSession).GetMethod("Finish",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(game,new object[]{false});Check(!game.CanRevive,"second revive rejected");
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
                    Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var hint),"flip hint");
                    Check(game.Place(hint.Slot,hint.Origin),"flip stamp");
                }
                Check(game.ScreenState==GameScreen.Won&&game.Flip.Moves==2,"reference flip solved in par 2");
                game.Menu();game.Settings();game.Tutorial(0);game.ClosePanel();game.Menu();game.Scores();game.ClosePanel();
                Directory.CreateDirectory("Documentation/Verification");File.WriteAllText("Documentation/Verification/playable-checks.txt","PASS in actual Unity Play: legal/illegal placement, observed score 17, row removal without residual occupancy, tray refill, pause/resume, saved-run restore, Rush 8x10/120s, one-time revive (fitting tray, Rush 20s), Puzzle solved, Flip solved in par 2, settings/tutorial/scores navigation.\n");
                Debug.Log("Bluzzle playable checks passed");
            }
            finally
            {
                game.Menu();foreach(var entry in saves){if(entry.Value==null)PlayerPrefs.DeleteKey(entry.Key);else if(entry.Key.Contains("Run."))PlayerPrefs.SetString(entry.Key,entry.Value);else PlayerPrefs.SetInt(entry.Key,int.Parse(entry.Value));}
                game.Menu();
            }
        }
        [MenuItem("Bluzzle/Verify repeated Flip drags")]
        public static void CheckRepeatedDrags(){Game.StartCoroutine(RepeatedDrags(Game));}
        private static IEnumerator RepeatedDrags(BluzzleSession game)
        {
            game.Menu();
            const string key="Bluzzle.FlipLevel";bool had=PlayerPrefs.HasKey(key);int saved=PlayerPrefs.GetInt(key,1);
            string path="Documentation/Verification/repeated-drag-checks.txt";File.WriteAllText(path,"RUNNING\n");
            try
            {
                game.Menu();PlayerPrefs.SetInt(key,1);game.StartGame(GameMode.Flip);yield return null;
                var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                for(int step=0;step<2;step++)
                {
                    Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var hint),"repeated drag hint");
                    var piece=game.TrayPieces[hint.Slot];var root=game.View.Tray(hint.Slot);
                    Vector2 press=game.Camera.WorldToScreenPoint(root.position);
                    Vector2 drop=(Vector2)game.Camera.WorldToScreenPoint(game.View.PieceCenter(piece,hint.Origin)+Vector3.up*.048f)-Vector2.up*(165*Screen.width/900f);
                    typeof(BluzzleSession).GetMethod("BeginPointer",flags).Invoke(game,new object[]{press});
                    typeof(BluzzleSession).GetMethod("MovePointer",flags).Invoke(game,new object[]{drop});
                    typeof(BluzzleSession).GetMethod("ReleasePointer",flags).Invoke(game,new object[]{drop});
                    yield return new WaitForSeconds(.35f);
                    Check(Vector3.Distance(root.localPosition,game.View.SlotCenter(hint.Slot,game.TrayPieces.Length))<.01f,"stamp returned to reusable tray");
                    Check(Mathf.Abs(root.localScale.x-game.View.TrayScale)<.01f,"stamp returned to tray size");
                }
                Check(game.ScreenState==GameScreen.Won&&game.Flip.Moves==2,"two successive drags solve Flip");
                File.WriteAllText(path,"PASS in Unity Play across real frames: repeated Begin/Move/Release gestures, reusable stamp returns to tray position/scale after each placement, level 1 solved in two drags.\n");
                Debug.Log("Bluzzle repeated Flip drag checks passed");
            }
            finally{game.Menu();if(had)PlayerPrefs.SetInt(key,saved);else PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();game.Menu();}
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
