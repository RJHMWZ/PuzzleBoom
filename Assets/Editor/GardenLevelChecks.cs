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
                game.SelectLevel(GameMode.Flip,level);game.Hint();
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

            for(int level=1;level<=5;level++)
            {
                int attempts=0,moves=0;game.enabled=false;
                do
                {
                    game.SelectLevel(GameMode.Rush,level);moves=0;attempts++;
                    while(game.ScreenState==GameScreen.Playing&&moves<150)
                    {
                        FindMove(game,out int slot,out Cell cell,out int turns);
                        if(slot<0)break;
                        for(int i=0;i<turns;i++)Tap(game,slot);
                        Drop(game,slot,cell);moves++;
                        if(moves==2)
                        {
                            int score=game.Score,count=game.Board.Count;
                            game.Menu();game.StartGame(GameMode.Rush);
                            Check(game.Score==score&&game.Board.Count==count,"Rush resumes score and board");
                        }
                        yield return null;
                    }
                } while(game.ScreenState!=GameScreen.Won&&attempts<9);
                Check(game.ScreenState==GameScreen.Won,"Rush "+level+" reaches actual score goal");
                var finalScore=(TMP_Text)typeof(GameHud).GetField("score",Private).GetValue(hud);
                Check(overlay.GetValue(hud)==null&&finalScore.text.Length>0,"Rush result keeps the board and final score readable");
                report.Add("PASS Rush "+level+" • "+game.Score+"/"+game.ScoreGoal+", "+moves+" drags on normal dealt pieces, "+attempts+" attempt(s)");
                game.NextLevel();Check(game.Level==DemoProgression.Next(level),"Rush Next");
            }
        }
        static void FindMove(BluzzleSession game,out int slot,out Cell target,out int rotations)
        {
            var board=game.Board;
            int w=board.Width,h=board.Height;
            var occupied=new bool[w*h];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)occupied[y*w+x]=board[x,y].Occupied;
            var rows=new int[h];var columns=new int[w];
            float best=float.NegativeInfinity;
            slot=-1;rotations=0;target=default;
            float preference=game.AvailablePieces==1?1.1f:1;
            for(int i=0;i<game.TrayPieces.Length;i++)
            {
                var current=game.TrayPieces[i];if(current==null)continue;
                var piece=current.Copy();
                for(int turn=0;turn<=Math.Min(game.Rotations,3);turn++,piece.Rotate())
                {
                    for(int y=0;y<=h-piece.Height;y++)for(int x=0;x<=w-piece.Width;x++)
                    {
                        var at=new Cell(x,y);
                        if(!board.CanPlace(piece,at))continue;
                        foreach(var c in piece.Cells)occupied[(y+c.Y)*w+x+c.X]=true;
                        Array.Clear(rows,0,h);Array.Clear(columns,0,w);
                        for(int j=0;j<h;j++)for(int k=0;k<w;k++)if(occupied[j*w+k]){rows[j]++;columns[k]++;}
                        int lines=0;foreach(int n in rows)if(n==w)lines++;foreach(int n in columns)if(n==h)lines++;
                        float value=lines*lines*90-turn*22+piece.Cells.Length*2;
                        for(int j=0;j<h;j++)if(rows[j]<w)value+=rows[j]*rows[j]*preference*.36f;
                        for(int k=0;k<w;k++)if(columns[k]<h)value+=columns[k]*columns[k]*.25f;
                        for(int j=0;j<h;j++)for(int k=0;k<w;k++)
                        {
                            if(occupied[j*w+k]||rows[j]==w||columns[k]==h)continue;
                            int wall=(k==0||occupied[j*w+k-1]?1:0)+(k==w-1||occupied[j*w+k+1]?1:0)
                                +(j==0||occupied[(j-1)*w+k]?1:0)+(j==h-1||occupied[(j+1)*w+k]?1:0);
                            if(wall==4)value-=35;
                            else if(wall==3)value-=8;
                        }
                        foreach(var c in piece.Cells)occupied[(y+c.Y)*w+x+c.X]=false;
                        value-=(x+y)*.05f;
                        if(value>best){best=value;slot=i;target=at;rotations=turn;}
                    }
                }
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
