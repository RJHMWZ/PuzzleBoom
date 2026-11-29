using System;
using System.Collections.Generic;

namespace Bluzzle.Game
{
    /// <summary>Reconstruction of DealStaged, Dealer::Pick and the weighted fallback dealer.</summary>
    public static class ReferenceDealer
    {
        public static readonly int[] Families={0,1,1,2,2,3,3,4,4,5,6,7,7,8,8,8,8,9,9,9,9,9,9,9,9,10,10,10,10,11,11,11,11,12,12,12,12};
        private static readonly int[] weights={2,3,3,3,2,3,1,2,3,3,2,3,2};
        private readonly struct Bits : IEquatable<Bits>
        {
            public readonly ulong Lo,Hi;
            public Bits(ulong lo,ulong hi){Lo=lo;Hi=hi;}
            public bool Intersects(Bits b)=>((Lo&b.Lo)|(Hi&b.Hi))!=0;
            public bool Contains(Bits b)=>(Lo&b.Lo)==b.Lo&&(Hi&b.Hi)==b.Hi;
            public Bits Add(Bits b)=>new Bits(Lo|b.Lo,Hi|b.Hi);
            public Bits Remove(Bits b)=>new Bits(Lo&~b.Lo,Hi&~b.Hi);
            public bool Equals(Bits b)=>Lo==b.Lo&&Hi==b.Hi;
            public override bool Equals(object b)=>b is Bits other&&Equals(other);
            public override int GetHashCode()=>Lo.GetHashCode()*397^Hi.GetHashCode();
            public static Bits Cell(int x,int y){int at=y*10+x;return at<64?new Bits(1UL<<at,0):new Bits(0,1UL<<(at-64));}
        }
        private sealed class Tables
        {
            public readonly Bits[][] Shapes=new Bits[37][];
            public readonly Bits[] All,Lines;
            public Tables(int width,int height)
            {
                var all=new List<Bits>();var lines=new List<Bits>();
                for(int i=0;i<37;i++)
                {
                    var p=ReferenceShapes.Create(i,0);var masks=new List<Bits>();
                    for(int y=0;y<=height-p.Height;y++)for(int x=0;x<=width-p.Width;x++)
                    {var mask=new Bits();foreach(var c in p.Cells)mask=mask.Add(Bits.Cell(x+c.X,y+c.Y));masks.Add(mask);}
                    Shapes[i]=masks.ToArray();all.AddRange(masks);
                }
                for(int y=0;y<height;y++){var row=new Bits();for(int x=0;x<width;x++)row=row.Add(Bits.Cell(x,y));lines.Add(row);}
                for(int x=0;x<width;x++){var col=new Bits();for(int y=0;y<height;y++)col=col.Add(Bits.Cell(x,y));lines.Add(col);}
                All=all.ToArray();Lines=lines.ToArray();
            }
            public Bits Place(Bits occupied,Bits shape)
            {var next=occupied.Add(shape);var clear=new Bits();foreach(var line in Lines)if(next.Contains(line))clear=clear.Add(line);return next.Remove(clear);}
            public int Room(Bits occupied){int room=0;foreach(var mask in All)if(!occupied.Intersects(mask))room++;return room;}
            public bool Fits(Bits occupied,int shape){foreach(var mask in Shapes[shape])if(!occupied.Intersects(mask))return true;return false;}
            public int Pick(Bits occupied,int excluded,bool hardest)
            {
                int chosen=-1,best=hardest?int.MaxValue:int.MinValue;
                for(int i=0;i<37;i++)
                {
                    if((excluded&(1<<Families[i]))!=0)continue;int room=-1;
                    foreach(var mask in Shapes[i])
                    {
                        if(occupied.Intersects(mask))continue;
                        room=Math.Max(room,Room(Place(occupied,mask)));
                        if(hardest&&room>=best)break;
                    }
                    if(room<0)continue;
                    if(chosen<0||(hardest?room<best:room>best)){chosen=i;best=room;}
                }
                return chosen;
            }
            public bool Playable(Bits occupied,int[] pieces)
            {
                int budget=200000;var failed=new HashSet<(Bits,int)>();
                bool Search(Bits board,int remaining)
                {
                    if(remaining==0)return true;if(--budget<0)return false;
                    if(failed.Contains((board,remaining)))return false;
                    // An initially blocked stamp can become legal after another stamp clears a line.
                    for(int slot=0;slot<pieces.Length;slot++)if((remaining&(1<<slot))!=0)
                        foreach(var mask in Shapes[pieces[slot]])if(!board.Intersects(mask)&&Search(Place(board,mask),remaining&~(1<<slot)))return true;
                    failed.Add((board,remaining));return false;
                }
                return Search(occupied,(1<<pieces.Length)-1);
            }
        }
        private static readonly Dictionary<int,Tables> tables=new Dictionary<int,Tables>();
        private static Tables For(BoardModel board)
        {int key=board.Width*100+board.Height;if(!tables.TryGetValue(key,out var t)){t=new Tables(board.Width,board.Height);tables.Add(key,t);}return t;}
        private static Bits Occupied(BoardModel board)
        {var bits=new Bits();for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)if(board[x,y].Occupied)bits=bits.Add(Bits.Cell(x,y));return bits;}
        private static int Weighted(ref ReferenceRandom random)
        {
            int value=(int)(random.Next()>>59),family=0;
            while(family<weights.Length-1&&value>=weights[family]){value-=weights[family];family++;}
            int count=0;for(int i=0;i<Families.Length;i++)if(Families[i]==family)count++;
            int pick=random.Range(count);for(int i=0;i<Families.Length;i++)if(Families[i]==family&&pick--==0)return i;
            throw new InvalidOperationException("Missing native shape family");
        }
        public static Piece[] Deal(BoardModel board,int bias,ref ReferenceRandom random)
        {
            var t=For(board);var occupied=Occupied(board);var variants=new int[3];var picks=new Dictionary<(int,bool),int>();
            for(int attempt=0;attempt<6;attempt++)
            {
                int excluded=0;
                for(int slot=0;slot<3;slot++)
                {
                    int chance=random.Range(100),variant=-1;bool hardest=bias>0;
                    if(chance<Math.Abs(bias))
                    {if(!picks.TryGetValue((excluded,hardest),out variant)){variant=t.Pick(occupied,excluded,hardest);picks.Add((excluded,hardest),variant);}}
                    if(variant<0)variant=Weighted(ref random);variants[slot]=variant;excluded|=1<<Families[variant];
                }
                if(!t.Playable(occupied,variants))continue;
                var result=new Piece[3];for(int i=0;i<3;i++)result[i]=ReferenceShapes.Create(variants[i],random.Range(5));return result;
            }
            // Native fallback deals independently, then replaces a random slot if none fits.
            var fallback=new Piece[3];bool fits=false;
            for(int i=0;i<3;i++){variants[i]=Weighted(ref random);fallback[i]=ReferenceShapes.Create(variants[i],random.Range(5));fits|=t.Fits(occupied,variants[i]);}
            if(!fits)
            {
                var fitting=new List<int>();int total=0;
                for(int i=0;i<37;i++)if(t.Fits(occupied,i)){fitting.Add(i);total+=weights[Families[i]];}
                if(fitting.Count>0)
                {int value=random.Range(total),variant=fitting[fitting.Count-1];foreach(int i in fitting){value-=weights[Families[i]];if(value<0){variant=i;break;}}int slot=random.Range(3);fallback[slot]=ReferenceShapes.Create(variant,fallback[slot].Color);}
            }
            return fallback;
        }
        public static Piece[] Revive(BoardModel board,ref ReferenceRandom random)
        {
            var t=For(board);var occupied=Occupied(board);var fitting=new List<int>();int total=0;
            for(int i=0;i<37;i++)if(t.Fits(occupied,i)){fitting.Add(i);total+=weights[Families[i]];}
            if(fitting.Count==0)return null;var tray=new Piece[3];
            for(int slot=0;slot<3;slot++)
            {
                int value=random.Range(total),variant=fitting[fitting.Count-1];
                foreach(int i in fitting){value-=weights[Families[i]];if(value<0){variant=i;break;}}
                tray[slot]=ReferenceShapes.Create(variant,random.Range(5));
            }
            return tray;
        }
    }
}
