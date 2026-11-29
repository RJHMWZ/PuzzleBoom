using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzleSessionReferenceChecks
    {
        [Serializable] private sealed class Replay {public string seed;public Snapshot initial;public Move[] moves;}
        [Serializable] private sealed class Move {public int slot,x,y;public Snapshot after;}
        [Serializable] private sealed class Snapshot
        {public int width,height,score,stage,rotations,combo,grace,rise,goldCountdown;public string state,board;public int[] pieces,colors,gold;}
        private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        private static string Key(Piece p)=>string.Join(",",p.Cells.Select(c=>c.Y*8+c.X).OrderBy(c=>c));
        private static void Verify(BluzzleSession game,Snapshot expected,int step)
        {
            void Check(bool value,string name){if(!value)throw new Exception("Native session differs at move "+step+": "+name);}
            Check(game.Score==expected.score,"score "+game.Score+" expected "+expected.score);
            Check(game.Stage==expected.stage&&game.Rotations==expected.rotations,"stage/rotations");
            Check(game.Board.Width==expected.width&&game.Board.Height==expected.height,"board dimensions");
            foreach(var pair in new[]{("combo",expected.combo),("comboGrace",expected.grace),("riseCountdown",expected.rise),("goldCountdown",expected.goldCountdown)})
                Check((int)typeof(BluzzleSession).GetField(pair.Item1,Private).GetValue(game)==pair.Item2,pair.Item1);
            var random=(ReferenceRandom)typeof(BluzzleSession).GetField("random",Private).GetValue(game);Check(random.State.ToString()==expected.state,"RNG continuation");
            for(int i=0;i<3;i++)
            {
                var p=game.TrayPieces[i];Check((p==null)==(expected.pieces[i]<0),"tray availability");
                if(p!=null)Check(p.Color==expected.colors[i]&&Key(p)==Key(ReferenceShapes.Create(expected.pieces[i],0)),"tray slot "+i);
            }
            for(int y=0;y<game.Board.Height;y++)for(int x=0;x<game.Board.Width;x++)
            {
                var tile=game.Board[x,y];int value=!tile.Occupied?0:tile.Stone?10-tile.StoneHits:tile.Color+1;
                Check(value==expected.board[y*expected.width+x]-'0',"tile "+x+","+y);
                Check((tile.GoldUntil>0)==(expected.gold.Length==2&&expected.gold[0]==x&&expected.gold[1]==y),"gold "+x+","+y);
            }
        }
        [MenuItem("Bluzzle/Verify native full-session replay")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();game.Menu();
            var run=JsonUtility.FromJson<Replay>(File.ReadAllText("Documentation/Reference/session-fixture.json"));
            string key="Bluzzle.Run.Classic";bool hadRun=PlayerPrefs.HasKey(key);string saved=PlayerPrefs.GetString(key,"");
            var savedInts=new Dictionary<string,int?>();foreach(var k in new[]{"Bluzzle.Best.Classic","Bluzzle.Stage"})savedInts[k]=PlayerPrefs.HasKey(k)?PlayerPrefs.GetInt(k):(int?)null;
            try
            {
                game.NewClassicGame();for(int i=0;i<3;i++)game.TrayPieces[i]=ReferenceShapes.Create(run.initial.pieces[i],run.initial.colors[i]);
                typeof(BluzzleSession).GetField("random",Private).SetValue(game,new ReferenceRandom(ulong.Parse(run.initial.state)));Verify(game,run.initial,0);
                for(int i=0;i<run.moves.Length;i++)
                {
                    var move=run.moves[i];if(!game.Place(move.slot,new Cell(move.x,move.y)))throw new Exception("Replay move rejected at "+(i+1));Verify(game,move.after,i+1);
                    if(i==59){game.Menu();game.StartGame(GameMode.Classic);Verify(game,move.after,i+1);}
                }
                File.WriteAllText("Documentation/Verification/native-session-checks.txt","PASS: "+run.moves.Length+" consecutive native Classic moves, including save/resume after move 60. Compared every board cell, score, stage, rotations, tray shape/color, combo/grace, rise/gold countdown and RNG state after every move.\nFinal stage="+game.Stage+", score="+game.Score+".\n");
                Debug.Log("Bluzzle native full-session replay passed");
            }
            finally
            {
                game.Menu();if(hadRun)PlayerPrefs.SetString(key,saved);else PlayerPrefs.DeleteKey(key);
                foreach(var entry in savedInts){if(entry.Value.HasValue)PlayerPrefs.SetInt(entry.Key,entry.Value.Value);else PlayerPrefs.DeleteKey(entry.Key);}PlayerPrefs.Save();game.Menu();
            }
        }
    }
}
