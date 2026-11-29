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
        public static FlipModel Flip(int level,out int par)=>ReferenceFlipGenerator.Create(level,out par,out _);
        public static FlipModel Flip(int level,out int par,out Piece[] pieces)=>ReferenceFlipGenerator.Create(level,out par,out pieces);
        public static bool FlipHint(FlipModel board,Piece stamp,out StampMove result)=>ReferenceFlipGenerator.Hint(board,new[]{stamp},out result);
        public static bool FlipHint(FlipModel board,Piece[] stamps,out StampMove result)=>ReferenceFlipGenerator.Hint(board,stamps,out result);
    }
}
