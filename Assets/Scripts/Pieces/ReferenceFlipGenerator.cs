using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
    public static class ReferenceFlipGenerator
    {
        private sealed class Move {public int Slot;public Cell At;public ulong Mask;}
        private sealed class Level {public int Size,Par;public ulong Lit;public Piece[] Pieces;}
        private static readonly Dictionary<int,Level> cache=new Dictionary<int,Level>();
        private static readonly int[] roots={1,3,9,13,29,17,33,11};
        public static FlipModel Create(int level,out int par,out Piece[] pieces)
        {
            level=Math.Max(1,level);
            if(!cache.TryGetValue(level,out var data))
            {
                data=new Level{Size=level<4?4:level<8?5:level<13?6:level<19?7:8};
                ulong seed;unchecked{seed=(ulong)level*0x9e3779b97f4a7c15UL+61723185169UL;}
                var random=new ReferenceRandom(seed);var chosen=new List<int>();int slots=level<6?1:2;
                while(chosen.Count<slots){int pick=random.Range(roots.Length);if(!chosen.Contains(pick))chosen.Add(pick);}
                data.Pieces=new Piece[slots];
                for(int slot=0;slot<slots;slot++)
                {int id=roots[chosen[slot]],turns=random.Range(4);for(int r=0;r<turns;r++)id=ReferenceShapes.Next[id];data.Pieces[slot]=ReferenceShapes.Create(id,slot==0?3:4);}
                var moves=Moves(data.Size,data.Pieces);int scramble=Math.Max(1,Math.Min(moves.Count/3,2+level/2));
                int minimum=Math.Max(2,2*scramble/3);
                for(int attempt=0;attempt<60;attempt++)
                {
                    ulong lit=0;for(int i=0;i<scramble;i++)lit^=moves[random.Range(moves.Count)].Mask;
                    if(PopCount(lit)<3)continue;
                    if(!TrySolve(moves,lit,data.Size*data.Size,out var solution))continue;
                    data.Lit=lit;data.Par=solution.Weight;if(data.Par>=minimum)break;
                }
                if(data.Lit==0)throw new InvalidOperationException("Reference Flip generation failed for level "+level);
                cache[level]=data;
            }
            par=data.Par;pieces=data.Pieces.Select(p=>p.Copy()).ToArray();
            var cells=new List<Cell>();for(int i=0;i<data.Size*data.Size;i++)if((data.Lit&(1UL<<i))!=0)cells.Add(new Cell(i%data.Size,i/data.Size));
            return new FlipModel(data.Size,data.Size,cells);
        }
        private static List<Move> Moves(int size,Piece[] pieces)
        {
            var moves=new List<Move>();
            for(int slot=0;slot<pieces.Length;slot++)
            {var p=pieces[slot];for(int y=0;y<=size-p.Height;y++)for(int x=0;x<=size-p.Width;x++){ulong mask=0;foreach(var c in p.Cells)mask|=1UL<<((y+c.Y)*size+x+c.X);moves.Add(new Move{Slot=slot,At=new Cell(x,y),Mask=mask});}}
            return moves;
        }
        public static bool Hint(FlipModel board,Piece[] pieces,out StampMove result)
            =>Hint(board,pieces,out result,out _);

        public static bool Hint(FlipModel board,Piece[] pieces,out StampMove result,out int movesRequired)
        {
            var moves=Moves(board.Width,pieces);ulong target=0;for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)if(board[x,y])target|=1UL<<(y*board.Width+x);
            result=default;
            movesRequired=0;
            if(!TrySolve(moves,target,board.Width*board.Height,out var solution))return false;
            movesRequired=solution.Weight;
            var best=int.MaxValue;
            for(int i=0;i<moves.Count;i++)
            {
                if(!solution.Contains(i))continue;
                // Stamps in this solution commute. Prefer the one that leaves the fewest flowers open.
                int remaining=PopCount(target^moves[i].Mask);
                if(remaining>=best)continue;
                best=remaining;
                result=new StampMove(moves[i].At,0,moves[i].Slot);
            }
            return best!=int.MaxValue;
        }
        // A board has at most 64 cells and a level supplies at most two stamps.
        private struct MoveSet
        {
            public ulong Low,High;
            public int Weight=>PopCount(Low)+PopCount(High);
            public bool Contains(int index)=>index<64?(Low&(1UL<<index))!=0:(High&(1UL<<(index-64)))!=0;
            public void Add(int index)
            {
                if(index<64)Low|=1UL<<index;
                else High|=1UL<<(index-64);
            }
            public void Toggle(MoveSet other)
            {
                Low^=other.Low;
                High^=other.High;
            }
        }

        private static int PopCount(ulong value)
        {unchecked{value-=(value>>1)&0x5555555555555555UL;value=(value&0x3333333333333333UL)+((value>>2)&0x3333333333333333UL);return (int)((((value+(value>>4))&0x0f0f0f0f0f0f0f0fUL)*0x0101010101010101UL)>>56);}}

        private static bool TrySolve(List<Move> moves,ulong target,int cells,out MoveSet best)
        {
            best=default;
            int variables=moves.Count;
            if(variables>128)return false;
            var matrix=new MoveSet[cells];
            var rightSide=new bool[cells];
            var pivots=new List<int>();
            for(int row=0;row<cells;row++)
            {
                ulong bit=1UL<<row;
                for(int col=0;col<variables;col++)if((moves[col].Mask&bit)!=0)matrix[row].Add(col);
                rightSide[row]=(target&bit)!=0;
            }
            int rank=0;
            for(int col=0;col<variables&&rank<cells;col++)
            {
                int found=rank;
                while(found<cells&&!matrix[found].Contains(col))found++;
                if(found==cells)continue;

                var rowSwap=matrix[rank];matrix[rank]=matrix[found];matrix[found]=rowSwap;
                bool rhsSwap=rightSide[rank];rightSide[rank]=rightSide[found];rightSide[found]=rhsSwap;
                for(int row=0;row<cells;row++)
                {
                    if(row==rank||!matrix[row].Contains(col))continue;
                    matrix[row].Toggle(matrix[rank]);
                    rightSide[row]^=rightSide[rank];
                }
                pivots.Add(col);rank++;
            }
            for(int row=rank;row<cells;row++)if(rightSide[row])return false;

            var particular=new MoveSet();
            for(int i=0;i<rank;i++)if(rightSide[i])particular.Add(pivots[i]);
            var basis=new List<MoveSet>();
            for(int col=0;col<variables;col++)if(!pivots.Contains(col))
            {
                var vector=new MoveSet();
                vector.Add(col);
                for(int row=0;row<rank;row++)if(matrix[row].Contains(col))vector.Add(pivots[row]);
                basis.Add(vector);
            }
            best=particular;
            int weight=best.Weight;
            if(basis.Count<=20)
            {
                var candidate=particular;
                int previous=0;
                for(int i=1;i<(1<<basis.Count);i++)
                {
                    int gray=i^(i>>1),change=gray^previous,index=0;
                    while((change&(1<<index))==0)index++;
                    candidate.Toggle(basis[index]);
                    int candidateWeight=candidate.Weight;
                    if(candidateWeight<weight){best=candidate;weight=candidateWeight;}
                    previous=gray;
                }
            }
            else
            {
                var random=new ReferenceRandom(1);
                for(int i=0;i<20000;i++)
                {
                    var candidate=particular;
                    for(int j=0;j<basis.Count;j++)if((random.Next()>>40)<8388608)candidate.Toggle(basis[j]);
                    int candidateWeight=candidate.Weight;
                    if(candidateWeight<weight){best=candidate;weight=candidateWeight;}
                }
            }
            return true;
        }
    }
}
