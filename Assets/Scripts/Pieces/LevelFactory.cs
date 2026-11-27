using System;
using System.Collections.Generic;
using System.Linq;
using Bluzzle.Game;

namespace Bluzzle.Game
{
    public readonly struct StampMove
    {public readonly Cell Origin;public readonly int Rotation;public StampMove(Cell origin,int rotation){Origin=origin;Rotation=rotation;}}

    public static class LevelFactory
    {
        public static PuzzleModel Puzzle(int level,out Cell[] solution)
        {
            if(level==1)
            {
                var pieces=new[]{Piece.FromRows("XXXXX",0),Piece.FromRows("X/X/X",1),Piece.FromRows(".X/XX/X.",2)};
                solution=new[]{new Cell(0,0),new Cell(2,1),new Cell(0,1)};
                var target=new List<Cell>();for(int i=0;i<pieces.Length;i++){var at=solution[i];target.AddRange(pieces[i].Cells.Select(c=>c+at));}
                // Start with the orientations observed in the reference tray.
                pieces[0].Rotate();pieces[1].Rotate();pieces[2].Rotate();
                return new PuzzleModel(target,pieces);
            }
            // Subsequent generated levels are deterministic, solvable content; calibrate against reference levels separately.
            var random=new Random(level*7919);var patterns=new[]{"XXX","XX/XX","XX./.XX","X./XX","XXX/.X.","XX/X./X."};
            var chosen=new List<Piece>();var origins=new List<Cell>();var occupied=new HashSet<Cell>();
            for(int i=0;i<Math.Min(5,3+level/8);i++)
            {
                var p=Piece.FromRows(patterns[random.Next(patterns.Length)],i%7);for(int r=0;r<random.Next(4);r++)p.Rotate();
                var options=new List<Cell>();
                for(int y=0;y<5-p.Height+1;y++)for(int x=0;x<6-p.Width+1;x++)
                {
                    var origin=new Cell(x,y);var cells=p.Cells.Select(c=>c+origin).ToArray();
                    if(cells.Any(occupied.Contains))continue;
                    if(occupied.Count==0||cells.Any(c=>occupied.Contains(c+new Cell(1,0))||occupied.Contains(c+new Cell(-1,0))||occupied.Contains(c+new Cell(0,1))||occupied.Contains(c+new Cell(0,-1))))options.Add(origin);
                }
                if(options.Count==0)break;var at=options[random.Next(options.Count)];chosen.Add(p);origins.Add(at);foreach(var c in p.Cells)occupied.Add(c+at);
            }
            solution=origins.ToArray();return new PuzzleModel(occupied,chosen.ToArray());
        }
        public static bool PuzzleHint(PuzzleModel model,out int index,out Cell origin,out int rotation)
        {
            var used=new HashSet<Cell>();foreach(var entry in model.Placed)foreach(var c in model.Pieces[entry.Key].Cells)used.Add(c+entry.Value);
            var remaining=Enumerable.Range(0,model.Pieces.Length).Where(i=>!model.Placed.ContainsKey(i)).OrderByDescending(i=>model.Pieces[i].Cells.Length).ToArray();
            var found=new List<(int index,Cell at,int rotation)>();int budget=200000;
            bool Solve(int depth)
            {
                if(--budget<0)return false;if(depth==remaining.Length)return true;int id=remaining[depth];var p=model.Pieces[id].Copy();
                for(int r=0;r<4;r++)
                {
                    for(int y=0;y<=model.Target.Max(c=>c.Y);y++)for(int x=0;x<=model.Target.Max(c=>c.X);x++)
                    {
                        var at=new Cell(x,y);
                        var cells=p.Cells.Select(c=>c+at).ToArray();if(cells.Any(c=>!model.Target.Contains(c)||used.Contains(c)))continue;
                        foreach(var c in cells)used.Add(c);found.Add((id,at,r));if(Solve(depth+1))return true;
                        found.RemoveAt(found.Count-1);foreach(var c in cells)used.Remove(c);
                    }
                    p.Rotate();
                }
                return false;
            }
            if(Solve(0)&&found.Count>0){index=found[0].index;origin=found[0].at;rotation=found[0].rotation;return true;}
            index=rotation=0;origin=default;return false;
        }
        public static FlipModel Flip(int level,out int par)
        {
            int size=level<8?4:5;var flip=new FlipModel(size,size);var stamp=Piece.FromRows("XXX/.X.",3);
            if(level==1){flip.Stamp(stamp,new Cell(0,1),false);flip.Stamp(stamp,new Cell(0,2),false);par=2;return flip;}
            var random=new Random(level*3571);par=Math.Min(7,2+level/3);
            for(int i=0;i<par;i++){for(int r=0;r<random.Next(4);r++)stamp.Rotate();flip.Stamp(stamp,new Cell(random.Next(size-stamp.Width+1),random.Next(size-stamp.Height+1)),false);}
            if(flip.Lit==0)flip.Stamp(stamp,new Cell(0,0),false);return flip;
        }
        public static bool FlipHint(FlipModel board,Piece stamp,out StampMove result)
        {
            var moves=new List<StampMove>();var masks=new List<ulong>();var p=stamp.Copy();
            for(int r=0;r<4;r++)
            {for(int y=0;y<=board.Height-p.Height;y++)for(int x=0;x<=board.Width-p.Width;x++){ulong mask=0;foreach(var c in p.Cells)mask^=1UL<<((y+c.Y)*board.Width+x+c.X);masks.Add(mask);moves.Add(new StampMove(new Cell(x,y),r));}p.Rotate();}
            ulong target=0;for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)if(board[x,y])target|=1UL<<(y*board.Width+x);
            for(int i=0;i<masks.Count;i++)
            {if(masks[i]==target){result=moves[i];return true;}for(int j=i+1;j<masks.Count;j++)if((masks[i]^masks[j])==target){result=moves[i];return true;}}
            var basis=new ulong[64];var combo=new ulong[64];
            for(int i=0;i<masks.Count&&i<64;i++)
            {ulong value=masks[i],chosen=1UL<<i;for(int b=63;b>=0;b--)if((value&(1UL<<b))!=0){if(basis[b]!=0){value^=basis[b];chosen^=combo[b];}else{basis[b]=value;combo[b]=chosen;break;}}}
            ulong solution=0;
            for(int b=63;b>=0;b--)if((target&(1UL<<b))!=0){if(basis[b]==0){result=default;return false;}target^=basis[b];solution^=combo[b];}
            for(int i=0;i<moves.Count&&i<64;i++)if((solution&(1UL<<i))!=0){result=moves[i];return true;}
            result=default;return false;
        }
    }
}
