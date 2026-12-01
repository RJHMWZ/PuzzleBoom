using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bluzzle.Game;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    /// <summary>Compare optimized queries against the previous allocating algorithms.</summary>
    public static class BluzzleHotpathChecks
    {
        private static void Check(bool ok,string message)
        {if(!ok)throw new InvalidOperationException("Hotpath check: "+message);}
        private static bool ReferenceFits(BoardModel board,Piece piece,int rotations)
        {
            if(piece==null)return false;
            var candidate=piece.Copy();
            for(int r=0;r<Math.Min(4,Math.Max(0,rotations)+1);r++)
            {
                for(int y=0;y<=board.Height-candidate.Height;y++)
                for(int x=0;x<=board.Width-candidate.Width;x++)
                    if(board.CanPlace(candidate,new Cell(x,y)))return true;
                candidate.Rotate();
            }
            return false;
        }
        private static bool ReferencePuzzle(PuzzleModel model,int index,Cell origin)
        {
            var used=new HashSet<Cell>();
            foreach(var entry in model.Placed)
                if(entry.Key!=index)foreach(var c in model.Pieces[entry.Key].Cells)used.Add(c+entry.Value);
            return model.Pieces[index].Cells.All(c=>model.Target.Contains(c+origin)&&!used.Contains(c+origin));
        }
        private static string TileKey(BoardModel board)
        {
            var cells=new List<string>();
            for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)
            {var t=board[x,y];cells.Add(t.Color+":"+t.PieceId+":"+t.StoneHits+":"+t.GoldUntil);}
            return string.Join(",",cells);
        }
        private static BoardModel Fixture(int width,int height,int pattern)
        {
            var board=new BoardModel(width,height);
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
                if(pattern==1||(pattern==2&&(x+y)%2==0)||(pattern==3&&(x*17+y*13)%7<3))
                    board.RestoreCell(new Cell(x,y),new Tile((x+y)%7,1+x+y*width,
                        pattern==3&&(x+y)%5==0?2:0,pattern==3&&(x+y)%7==0?10:0));
            return board;
        }
        [MenuItem("Bluzzle/Verify allocation-free placement queries")]
        public static void Run()
        {
            int fitCases=0,puzzleCases=0,previewCases=0;
            int[,] sizes={{1,3},{3,1},{3,4},{6,8},{8,10}};
            for(int shape=0;shape<ReferenceShapes.Next.Length;shape++)
            {
                var piece=ReferenceShapes.Create(shape,shape%7);
                var original=(Cell[])piece.Cells.Clone();
                for(int rotation=0;rotation<4;rotation++)
                {
                    Check(piece.Width==piece.Cells.Max(c=>c.X)+1&&piece.Height==piece.Cells.Max(c=>c.Y)+1,"piece bounds after rotation");
                    var expected=piece.Cells.Select(c=>new Cell(piece.Height-1-c.Y,c.X)).ToArray();
                    piece.Rotate();Check(expected.SequenceEqual(piece.Cells),"rotation coordinates");
                }
                Check(original.SequenceEqual(piece.Cells),"four rotations restore original order and cells");
                var cells=piece.Cells;
                for(int size=0;size<sizes.GetLength(0);size++)for(int pattern=0;pattern<4;pattern++)
                {
                    var board=Fixture(sizes[size,0],sizes[size,1],pattern);
                    string before=TileKey(board);
                    foreach(int budget in new[]{-3,0,1,2,3,6})
                    {
                        Check(board.Fits(piece,budget)==ReferenceFits(board,piece,budget),"fit differs at shape "+shape+", budget "+budget);
                        fitCases++;
                    }
                    Check(ReferenceEquals(cells,piece.Cells)&&original.SequenceEqual(piece.Cells),"fit mutated tray piece");
                    Check(before==TileKey(board),"fit changed board");
                    // Preview must preserve live gold/stone metadata, as well as occupancy.
                    if(board.Width==6&&pattern==3)
                    {
                        for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)
                        {
                            var at=new Cell(x,y);var preview=board.Preview(piece,at);
                            Check(before==TileKey(board),"preview changed metadata");
                            if(!board.CanPlace(piece,at)){Check(preview.Count==0,"invalid preview nonempty");continue;}
                            var copy=Fixture(6,8,3);var move=copy.Place(piece,at,0,0);
                            var affected=new HashSet<Cell>(move.Cleared);affected.UnionWith(move.Damaged);
                            Check(preview.SetEquals(affected),"preview differs from placement");previewCases++;
                        }
                    }
                }
            }
            var shifted=Piece.FromRows("X",0);shifted.Cells[0]=new Cell(-2,3);
            Check(new BoardModel(1,1).Fits(shifted)==ReferenceFits(new BoardModel(1,1),shifted,0),"mutable array remains supported");
            for(int level=1;level<=DemoProgression.LevelCount;level++)
            {
                var model=LevelFactory.Puzzle(level,out _);int moves=0;
                while(!model.Solved&&moves++<20)
                {
                    for(int index=0;index<model.Pieces.Length;index++)
                    for(int y=-1;y<=8;y++)for(int x=-1;x<=8;x++)
                    {var at=new Cell(x,y);Check(model.CanPlace(index,at)==ReferencePuzzle(model,index,at),"puzzle target/overlap differs");puzzleCases++;}
                    Check(LevelFactory.PuzzleHint(model,out int slot,out var origin,out int turns),"fixture puzzle has solution");
                    for(int i=0;i<turns;i++)model.Rotate(slot);Check(model.Place(slot,origin),"hint placement");
                }
                Check(model.Solved,"fixture solved");Check(model.Undo(),"fixture undo");
                for(int index=0;index<model.Pieces.Length;index++)
                {Check(model.CanPlace(index,new Cell(0,0))==ReferencePuzzle(model,index,new Cell(0,0)),"undo occupancy");puzzleCases++;}
            }
            var blocked=Fixture(8,10,1);var stamp=Piece.FromRows("XXX/.X.",0);
            var puzzle=new PuzzleModel(new[]{new Cell(0,0),new Cell(1,0),new Cell(0,1)},new[]{Piece.FromRows("XX",0),Piece.FromRows("X",1)});
            puzzle.Place(0,new Cell(0,0));
            var flip=new FlipModel(4,4);
            for(int i=0;i<100;i++){blocked.Fits(stamp,3);puzzle.CanPlace(1,new Cell(1,0));flip.CanStamp(stamp,new Cell(0,0));}
            long calibrationStart=GC.GetAllocatedBytesForCurrentThread();
            var calibration=new byte[4096];GC.KeepAlive(calibration);
            long calibrationBytes=GC.GetAllocatedBytesForCurrentThread()-calibrationStart;
            long start=GC.GetAllocatedBytesForCurrentThread();int hits=0;
            for(int i=0;i<1000;i++){if(blocked.Fits(stamp,3))hits++;if(puzzle.CanPlace(1,new Cell(1,0)))hits++;if(flip.CanStamp(stamp,new Cell(0,0)))hits++;}
            long optimizedBytes=GC.GetAllocatedBytesForCurrentThread()-start;
            Check(hits==1000,"query loop executed");
            start=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<1000;i++){ReferenceFits(blocked,stamp,3);ReferencePuzzle(puzzle,1,new Cell(1,0));}
            long referenceBytes=GC.GetAllocatedBytesForCurrentThread()-start;
            // Some Unity Mono runtimes expose this API but return zero for every call.
            // Demand both a known allocation and an allocating control before trusting zero.
            bool counterAvailable=calibrationBytes>=4096&&referenceBytes>0;
            if(counterAvailable)Check(optimizedBytes==0,"placement queries allocated "+optimizedBytes+" bytes");
            string allocationReport=counterAvailable
                ? "1000 warmed Fits+Puzzle.CanPlace+Flip.CanStamp loops: optimized managed bytes="+optimizedBytes+"; previous Fits+Puzzle queries="+referenceBytes+"; known allocation calibration="+calibrationBytes+" bytes."
                : "Allocation measurement unavailable: runtime counter calibration="+calibrationBytes+" bytes for a known 4096-byte allocation, allocating control="+referenceBytes+" bytes. No measured zero-allocation claim is made.";
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/hotpath-checks.txt",
                "PASS: "+fitCases+" fit comparisons, "+puzzleCases+" Puzzle target/overlap comparisons, "+previewCases+" atomic previews; rotations and original array preserved.\n"+
                allocationReport+" Unity "+Application.unityVersion+".\n");
            Debug.Log(counterAvailable?"Placement query regression and calibrated allocation checks passed":"Placement query regression checks passed; allocation counter unavailable in this runtime");
        }
    }
}
