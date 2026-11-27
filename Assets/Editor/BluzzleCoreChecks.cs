using System;
using System.Linq;
using System.IO;
using Bluzzle.Game;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzleCoreChecks
    {
        private static void Check(bool condition,string message){if(!condition)throw new Exception("Core check: "+message);}
        [MenuItem("Bluzzle/Verify game logic")]
        public static void Run()
        {
            var board=new BoardModel(3,3);var one=Piece.FromRows("X",0);
            Check(!board.CanPlace(one,new Cell(-1,0)),"negative coordinate rejected");
            Check(!board.CanPlace(one,new Cell(3,0)),"outside coordinate rejected");
            board.Place(one,new Cell(1,0),0,0);board.Place(one,new Cell(0,1),0,0);
            board.Place(one,new Cell(2,1),0,0);board.Place(one,new Cell(1,2),0,0);
            Check(!board.CanPlace(one,new Cell(1,0)),"occupied cells rejected");
            int before=board.Count;var preview=board.Preview(one,new Cell(1,1));
            Check(preview.Count==5&&board.Count==before&&!board[1,1].Occupied,"preview preserves board");
            var cross=board.Place(one,new Cell(1,1),0,0);
            Check(cross.Lines==2&&cross.Cleared.Count==5&&board.Count==0,"cross clears once with no residual cells");
            Check(cross.AllClear&&cross.Combo==1,"all clear and combo");
            var group=new BoardModel(4,4);
            group.Place(Piece.FromRows("X/X/X",0),new Cell(0,0),0,0);
            group.Place(Piece.FromRows("XX",0),new Cell(1,1),0,0);
            var bonded=group.Place(Piece.FromRows("X",1),new Cell(3,1),0,0);
            Check(bonded.Cleared.Count==6&&bonded.Groups==1&&group.Count==0,"bonded pieces clear beyond the full line");
            var isolated=new BoardModel(4,4);
            isolated.Place(Piece.FromRows("X./XX",0),new Cell(0,0),0,0);
            isolated.Place(Piece.FromRows("X",1),new Cell(2,1),0,0);
            isolated.Place(Piece.FromRows("X",2),new Cell(3,1),0,0);
            Check(isolated.Count==1&&isolated[0,0].Occupied,"a single piece is not a bonded group");
            var piece=Piece.FromRows("X./XX",2);string initial=string.Join(";",piece.Cells.Select(c=>$"{c.X},{c.Y}").OrderBy(s=>s));
            for(int r=0;r<4;r++)piece.Rotate();
            Check(initial==string.Join(";",piece.Cells.Select(c=>$"{c.X},{c.Y}").OrderBy(s=>s)),"four rotations restore shape");
            var narrow=new BoardModel(1,3);var bar=Piece.FromRows("XXX",0);
            Check(!narrow.Fits(bar,0)&&narrow.Fits(bar,1),"rotation-aware fit respects available charges");
            var gold=new BoardModel(2,2);gold.Place(one,new Cell(0,0),0,0);gold.SetGold(new Cell(0,0),10);
            Check(gold.Place(Piece.FromRows("X",1),new Cell(1,0),5,0).Gold==1,"live golden block detected");
            var expired=new BoardModel(2,2);expired.Place(one,new Cell(0,0),0,0);expired.SetGold(new Cell(0,0),1);
            Check(expired.Place(Piece.FromRows("X",1),new Cell(1,0),5,0).Gold==0,"expired gold gives no reward");
            var flip=new FlipModel(4,4);var stamp=Piece.FromRows("XXX/.X.",3);
            flip.Stamp(stamp,new Cell(0,1));flip.Stamp(stamp,new Cell(0,1));
            Check(flip.Lit==0&&flip.Moves==2,"flip is XOR and reversible");Check(flip.Undo()&&flip.Lit==4,"flip undo restores tiles");
            var puzzle=new PuzzleModel(new[]{new Cell(0,0),new Cell(1,0)},new[]{one.Copy(),one.Copy()});
            Check(puzzle.Place(0,new Cell(0,0))&&!puzzle.CanPlace(1,new Cell(0,0)),"puzzle overlap rejected");
            Check(puzzle.Place(1,new Cell(1,0))&&puzzle.Solved,"puzzle solved");Check(puzzle.Undo()&&!puzzle.Solved,"puzzle undo");
            var growth=new BoardModel(2,2);growth.Place(one,new Cell(0,1),0,0);growth.Expand(4,3);
            Check(growth[1,2].Occupied&&growth.Count==1,"board growth preserves cells");
            Check(!growth.Rise(1,2)&&growth[1,1].Occupied,"rising row shifts toward top");
            for(int level=1;level<=20;level++)
            {
                var levelPuzzle=LevelFactory.Puzzle(level,out _);int steps=0;
                while(!levelPuzzle.Solved&&steps++<10)
                {
                    Check(LevelFactory.PuzzleHint(levelPuzzle,out int slot,out var at,out int turns),"puzzle level "+level+" solvable");
                    for(int i=0;i<turns;i++)levelPuzzle.Rotate(slot);Check(levelPuzzle.Place(slot,at),"puzzle hint legal");
                }
                Check(levelPuzzle.Solved,"puzzle completed");
                var levelFlip=LevelFactory.Flip(level,out _);var t=Piece.FromRows("XXX/.X.",3);steps=0;
                while(levelFlip.Lit>0&&steps++<80)
                {Check(LevelFactory.FlipHint(levelFlip,t,out var hint),"flip solution exists");for(int i=0;i<hint.Rotation;i++)t.Rotate();levelFlip.Stamp(t,hint.Origin);}
                Check(levelFlip.Lit==0,"flip level "+level+" solved");
            }
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/core-checks.txt","PASS: bounds, occupancy, atomic preview, crossing lines, bonded groups, single-piece isolation, rotation, rotation budget, live/expired gold, flip XOR/undo, puzzle overlap/undo, board growth/rising rows.\n");
            Debug.Log("Bluzzle core checks passed");
        }
    }
}
