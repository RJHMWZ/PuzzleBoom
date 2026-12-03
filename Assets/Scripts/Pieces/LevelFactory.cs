using System;
using System.Collections.Generic;
using System.Linq;
using Bluzzle.Game;

namespace Bluzzle.Game
{
    public readonly struct StampMove
    {public readonly Cell Origin;public readonly int Rotation,Slot;public StampMove(Cell origin,int rotation,int slot=0){Origin=origin;Rotation=rotation;Slot=slot;}}

    public static class LevelFactory
    {
        public static PuzzleModel Puzzle(int level,out Cell[] solution)
        {
            return ReferencePuzzleGenerator.Create(level,out solution);
        }
        public static bool PuzzleHint(PuzzleModel model,out int index,out Cell origin,out int rotation)=>PuzzleSolver.TryHint(model,out index,out origin,out rotation);
        public static FlipModel Flip(int level,out int par)=>Flip(level,out par,out _);

        public static FlipModel Flip(int level,out int par,out Piece[] pieces)
        {
            if(level>DemoProgression.LevelCount)return ReferenceFlipGenerator.Create(level,out par,out pieces);
            switch(level)
            {
                case 2:
                    par=3;pieces=new[]{Piece.FromRows("XXX/.X.",3)};
                    return FlipBoard("..XXX/...X./XXX../X.X../.X...");
                case 3:
                    par=5;pieces=new[]{Piece.FromRows("XX/X.",3),Piece.FromRows("XXX",4)};
                    return FlipBoard(".X.XX/.X.../X.X../X.X../.X...");
                case 4:
                    par=7;pieces=new[]{Piece.FromRows(".X./XXX",3),Piece.FromRows("XX/.X/.X",4)};
                    return FlipBoard("..XX../.X..../XX..XX/..XX.X/.XX.X./..X...");
                case 5:
                    par=9;pieces=new[]{Piece.FromRows("XX./.XX",3),Piece.FromRows("X../XXX",4)};
                    return FlipBoard(".X..X../XX.XXXX/.X...../....XX./..XX..X/..XXX../..XXX..");
                default: return ReferenceFlipGenerator.Create(1,out par,out pieces);
            }
        }

        private static FlipModel FlipBoard(string painting)
        {
            var rows=painting.Split('/');
            var cells=new List<Cell>();
            for(int y=0;y<rows.Length;y++)
                for(int x=0;x<rows[y].Length;x++)
                    if(rows[y][x]=='X')cells.Add(new Cell(x,y));
            return new FlipModel(rows[0].Length,rows.Length,cells);
        }
        public static bool FlipHint(FlipModel board,Piece stamp,out StampMove result)=>ReferenceFlipGenerator.Hint(board,new[]{stamp},out result);
        public static bool FlipHint(FlipModel board,Piece[] stamps,out StampMove result)=>ReferenceFlipGenerator.Hint(board,stamps,out result);
    }
}
