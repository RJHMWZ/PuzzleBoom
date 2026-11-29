using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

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
                    var solution=Solve(moves,lit,data.Size*data.Size);if(solution.Sign<0)continue;
                    data.Lit=lit;data.Par=Weight(solution);if(data.Par>=minimum)break;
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
        {
            var moves=Moves(board.Width,pieces);ulong target=0;for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)if(board[x,y])target|=1UL<<(y*board.Width+x);
            var solution=Solve(moves,target,board.Width*board.Height);
            if(solution.Sign>=0)for(int i=0;i<moves.Count;i++)if(Bit(solution,i)){result=new StampMove(moves[i].At,0,moves[i].Slot);return true;}
            result=default;return false;
        }
        private static bool Bit(BigInteger value,int index)=>(value&(BigInteger.One<<index))!=0;
        private static int PopCount(ulong value)
        {unchecked{value-=(value>>1)&0x5555555555555555UL;value=(value&0x3333333333333333UL)+((value>>2)&0x3333333333333333UL);return (int)((((value+(value>>4))&0x0f0f0f0f0f0f0f0fUL)*0x0101010101010101UL)>>56);}}
        private static int Weight(BigInteger value)=>PopCount((ulong)(value&ulong.MaxValue))+PopCount((ulong)((value>>64)&ulong.MaxValue));
        private static BigInteger Solve(List<Move> moves,ulong target,int cells)
        {
            int variables=moves.Count;var matrix=new BigInteger[cells];var pivots=new List<int>();
            for(int row=0;row<cells;row++)
            {for(int col=0;col<variables;col++)if((moves[col].Mask&(1UL<<row))!=0)matrix[row]|=BigInteger.One<<col;if((target&(1UL<<row))!=0)matrix[row]|=BigInteger.One<<variables;}
            int rank=0;
            for(int col=0;col<variables&&rank<cells;col++)
            {
                int found=rank;while(found<cells&&!Bit(matrix[found],col))found++;if(found==cells)continue;
                var temp=matrix[rank];matrix[rank]=matrix[found];matrix[found]=temp;
                for(int row=0;row<cells;row++)if(row!=rank&&Bit(matrix[row],col))matrix[row]^=matrix[rank];
                pivots.Add(col);rank++;
            }
            var variableMask=(BigInteger.One<<variables)-1;
            for(int row=rank;row<cells;row++)if((matrix[row]&variableMask)==0&&Bit(matrix[row],variables))return -1;
            BigInteger particular=0;for(int i=0;i<rank;i++)if(Bit(matrix[i],variables))particular|=BigInteger.One<<pivots[i];
            var basis=new List<BigInteger>();
            for(int col=0;col<variables;col++)if(!pivots.Contains(col))
            {BigInteger vector=BigInteger.One<<col;for(int row=0;row<rank;row++)if(Bit(matrix[row],col))vector|=BigInteger.One<<pivots[row];basis.Add(vector);}
            ulong particularLow=(ulong)(particular&ulong.MaxValue),particularHigh=(ulong)((particular>>64)&ulong.MaxValue);
            ulong bestLow=particularLow,bestHigh=particularHigh;int weight=PopCount(bestLow)+PopCount(bestHigh);
            var low=basis.Select(b=>(ulong)(b&ulong.MaxValue)).ToArray();var high=basis.Select(b=>(ulong)((b>>64)&ulong.MaxValue)).ToArray();
            if(basis.Count<=20)
            {
                ulong candidateLow=particularLow,candidateHigh=particularHigh;int previous=0;
                for(int i=1;i<(1<<basis.Count);i++)
                {int gray=i^(i>>1),change=gray^previous,index=0;while((change&(1<<index))==0)index++;candidateLow^=low[index];candidateHigh^=high[index];int w=PopCount(candidateLow)+PopCount(candidateHigh);if(w<weight){bestLow=candidateLow;bestHigh=candidateHigh;weight=w;}previous=gray;}
            }
            else
            {
                var random=new ReferenceRandom(1);
                for(int i=0;i<20000;i++)
                {ulong candidateLow=particularLow,candidateHigh=particularHigh;for(int j=0;j<basis.Count;j++)if((random.Next()>>40)<8388608){candidateLow^=low[j];candidateHigh^=high[j];}int w=PopCount(candidateLow)+PopCount(candidateHigh);if(w<weight){bestLow=candidateLow;bestHigh=candidateHigh;weight=w;}}
            }
            return ((BigInteger)bestHigh<<64)|bestLow;
        }
    }
}
