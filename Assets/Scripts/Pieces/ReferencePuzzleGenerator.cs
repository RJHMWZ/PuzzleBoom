using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
    public struct ReferenceRandom
    {
        private ulong state;
        public ulong State=>state;
        public ReferenceRandom(ulong seed){state=seed;}
        public static ulong Mix(ulong value)
        {unchecked{value=(value^(value>>30))*0xbf58476d1ce4e5b9UL;value=(value^(value>>27))*0x94d049bb133111ebUL;return value^(value>>31);}}
        public ulong Next(){unchecked{state+=0x9e3779b97f4a7c15UL;return Mix(state);}}
        public int Range(int count)=>count<=0?0:(int)(((Next()>>32)*(uint)count)>>32);
    }

    /// <summary>Portable reconstruction of BluzzlePuzzle::ForNumber / Generate.
    /// Uses the original SplitMix64 sequence, shape rotation cycles, 8x8 mask and unique exact cover filter.</summary>
    public static class ReferencePuzzleGenerator
    {
        private sealed class Option {public int Piece,Variant;public Cell At;public ulong Mask;}
        private static readonly Dictionary<int,PuzzleModel> cache=new Dictionary<int,PuzzleModel>();
        public static PuzzleModel Create(int level,out Cell[] solution)
        {
            level=Math.Max(1,level);
            if(cache.TryGetValue(level,out var cached))
            {solution=Array.Empty<Cell>();return new PuzzleModel(cached.Target,cached.Pieces.Select(p=>p.Copy()).ToArray());}
            ulong seed;unchecked{seed=ReferenceRandom.Mix((ulong)level*7919UL+0x9e3779b97f4a7c26UL);}
            var random=new ReferenceRandom(seed);int count=3+Math.Min(5,(level-1)/3);
            for(int attempt=0;attempt<1000;attempt++)
            {
                var available=new List<int>(ReferenceShapes.PuzzleRoots);var selected=new List<int>();ulong target=0;bool complete=true;
                for(int i=0;i<count;i++)
                {
                    bool placed=false;
                    for(int retry=0;retry<80;retry++)
                    {
                        int rootIndex=random.Range(available.Count),root=available[rootIndex];
                        var rotations=ReferenceShapes.Orientations(root);int variant=rotations[random.Range(rotations.Length)];
                        var shape=ReferenceShapes.Create(variant,0);int x=random.Range(9-shape.Width),y=random.Range(9-shape.Height);
                        ulong mask=Mask(shape,x,y);if((target&mask)!=0)continue;
                        bool connected=target==0||shape.Cells.Any(c=>Touches(target,c.X+x,c.Y+y));
                        if(!connected)continue;
                        target|=mask;selected.Add(root);available.RemoveAt(rootIndex);placed=true;break;
                    }
                    if(!placed){complete=false;break;}
                }
                if(!complete||CountSolutions(target,selected,out solution)!=1)continue;
                for(int i=selected.Count;i>1;i--){int j=random.Range(i);int value=selected[i-1];selected[i-1]=selected[j];selected[j]=value;}
                var trayRandom=new ReferenceRandom(seed^31249UL);var pieces=new Piece[selected.Count];
                for(int i=0;i<pieces.Length;i++){var rotations=ReferenceShapes.Orientations(selected[i]);pieces[i]=ReferenceShapes.Create(rotations[trayRandom.Range(rotations.Length)],i%7);}
                var model=new PuzzleModel(Cells(target),pieces);cache[level]=new PuzzleModel(model.Target,pieces.Select(p=>p.Copy()).ToArray());return model;
            }
            throw new InvalidOperationException("Reference puzzle generation exhausted its 1000 attempts for level "+level);
        }
        private static IEnumerable<Cell> Cells(ulong mask)
        {for(int i=0;i<64;i++)if((mask&(1UL<<i))!=0)yield return new Cell(i%8,i/8);}
        private static bool Touches(ulong mask,int x,int y)
        {return x>0&&(mask&(1UL<<(y*8+x-1)))!=0||x<7&&(mask&(1UL<<(y*8+x+1)))!=0||y>0&&(mask&(1UL<<((y-1)*8+x)))!=0||y<7&&(mask&(1UL<<((y+1)*8+x)))!=0;}
        private static ulong Mask(Piece shape,int x,int y)
        {ulong mask=0;foreach(var cell in shape.Cells)mask|=1UL<<((y+cell.Y)*8+x+cell.X);return mask;}
        private static int CountSolutions(ulong target,List<int> pieces,out Cell[] solution)
        {
            var options=new List<Option>();var byCell=new List<Option>[64];var byPiece=new List<Option>[pieces.Count];
            for(int i=0;i<64;i++)byCell[i]=new List<Option>();
            for(int i=0;i<pieces.Count;i++)
            {
                byPiece[i]=new List<Option>();
                foreach(int variant in ReferenceShapes.Orientations(pieces[i]))
                {
                    var shape=ReferenceShapes.Create(variant,0);
                    for(int y=0;y<=8-shape.Height;y++)for(int x=0;x<=8-shape.Width;x++)
                    {
                        ulong mask=Mask(shape,x,y);if((mask&target)!=mask)continue;
                        var option=new Option{Piece=i,Variant=variant,At=new Cell(x,y),Mask=mask};options.Add(option);byPiece[i].Add(option);
                        foreach(var c in shape.Cells)byCell[(y+c.Y)*8+x+c.X].Add(option);
                    }
                }
            }
            int found=0;var positions=new Cell[pieces.Count];Cell[] first=null;
            void Search(ulong used,int usedPieces)
            {
                if(found>=2)return;
                if(used==target){if(usedPieces==(1<<pieces.Count)-1){found++;if(first==null)first=(Cell[])positions.Clone();}return;}
                List<Option> best=null;int fewest=int.MaxValue;
                void Consider(List<Option> candidates)
                {
                    int legal=0;foreach(var c in candidates)if((usedPieces&(1<<c.Piece))==0&&(used&c.Mask)==0)legal++;
                    if(legal<fewest){fewest=legal;best=candidates;}
                }
                for(int i=0;i<pieces.Count;i++)if((usedPieces&(1<<i))==0)Consider(byPiece[i]);
                for(int i=0;i<64&&fewest>0;i++)if((target&(1UL<<i))!=0&&(used&(1UL<<i))==0)Consider(byCell[i]);
                if(fewest==0||best==null)return;
                foreach(var option in best)
                {
                    if((usedPieces&(1<<option.Piece))!=0||(used&option.Mask)!=0)continue;
                    positions[option.Piece]=option.At;Search(used|option.Mask,usedPieces|(1<<option.Piece));if(found>=2)return;
                }
            }
            Search(0,0);solution=first??Array.Empty<Cell>();return found;
        }
    }
}
