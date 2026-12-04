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
        private static readonly Dictionary<int,(PuzzleModel Model,Cell[] Solution)> cache=new Dictionary<int,(PuzzleModel,Cell[])>();
        private static readonly int[] campaignPieceCounts={2,3,4,4,5,5,6,6,7,8};
        private static readonly int[] campaignTurns={0,1,2,2,3,4,5,6,7,8};
        public static PuzzleModel Create(int level,out Cell[] solution)
        {
            level=Math.Max(1,level);
            if(cache.TryGetValue(level,out var cached))
            {solution=(Cell[])cached.Solution.Clone();return new PuzzleModel(cached.Model.Target,cached.Model.Pieces.Select(p=>p.Copy()).ToArray());}
            ulong seed;unchecked{seed=ReferenceRandom.Mix((ulong)level*7919UL+0x9e3779b97f4a7c26UL);}
            var random=new ReferenceRandom(seed);
            bool campaign=level<=DemoProgression.LevelCount;
            int count=campaign?campaignPieceCounts[level-1]:3+Math.Min(5,(level-1)/3);
            int requiredTurns=campaign?campaignTurns[level-1]:0;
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
                if(!complete||selected.Sum(root=>ReferenceShapes.Orientations(root).Length-1)<requiredTurns||
                    CountSolutions(target,selected,out var placements)!=1)continue;
                for(int i=placements.Length-1;i>0;i--)
                {
                    int j=random.Range(i+1);
                    var swap=placements[i];
                    placements[i]=placements[j];
                    placements[j]=swap;
                }
                var pieces=BuildTray(placements,selected,requiredTurns,campaign,seed);
                solution=placements.Select(placement=>placement.At).ToArray();
                var model=new PuzzleModel(Cells(target),pieces);
                cache[level]=(new PuzzleModel(model.Target,pieces.Select(p=>p.Copy()).ToArray()),(Cell[])solution.Clone());
                return model;
            }
            throw new InvalidOperationException("Reference puzzle generation exhausted its 1000 attempts for level "+level);
        }

        private static Piece[] BuildTray(Option[] placements,List<int> roots,int requiredTurns,bool campaign,ulong seed)
        {
            var pieces=new Piece[placements.Length];
            var periods=placements.Select(option=>ReferenceShapes.Orientations(option.Variant).Length).ToArray();
            var turns=new int[pieces.Length];
            // Spread the turns across the tray before giving any piece a second turn.
            for(int round=1;round<=3&&requiredTurns>0;round++)
                for(int i=0;i<pieces.Length&&requiredTurns>0;i++)
                    if(periods[i]>round){turns[i]++;requiredTurns--;}

            var random=new ReferenceRandom(seed^31249UL);
            for(int i=0;i<pieces.Length;i++)
            {
                int variant=campaign?placements[i].Variant:roots[placements[i].Piece];
                int offset=campaign?(periods[i]-turns[i])%periods[i]:random.Range(periods[i]);
                for(int rotation=0;rotation<offset;rotation++)variant=ReferenceShapes.Next[variant];
                pieces[i]=ReferenceShapes.Create(variant,i%7);
            }
            return pieces;
        }
        private static IEnumerable<Cell> Cells(ulong mask)
        {for(int i=0;i<64;i++)if((mask&(1UL<<i))!=0)yield return new Cell(i%8,i/8);}
        private static bool Touches(ulong mask,int x,int y)
        {return x>0&&(mask&(1UL<<(y*8+x-1)))!=0||x<7&&(mask&(1UL<<(y*8+x+1)))!=0||y>0&&(mask&(1UL<<((y-1)*8+x)))!=0||y<7&&(mask&(1UL<<((y+1)*8+x)))!=0;}
        private static ulong Mask(Piece shape,int x,int y)
        {ulong mask=0;foreach(var cell in shape.Cells)mask|=1UL<<((y+cell.Y)*8+x+cell.X);return mask;}
        private static int CountSolutions(ulong target,List<int> pieces,out Option[] solution)
        {
            var byCell=new List<Option>[64];var byPiece=new List<Option>[pieces.Count];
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
                        var option=new Option{Piece=i,Variant=variant,At=new Cell(x,y),Mask=mask};byPiece[i].Add(option);
                        foreach(var c in shape.Cells)byCell[(y+c.Y)*8+x+c.X].Add(option);
                    }
                }
            }
            int found=0;var positions=new Option[pieces.Count];Option[] first=null;
            void Search(ulong used,int usedPieces)
            {
                if(found>=2)return;
                if(used==target){if(usedPieces==(1<<pieces.Count)-1){found++;if(first==null)first=(Option[])positions.Clone();}return;}
                List<Option> best=null;int fewest=int.MaxValue;
                for(int i=0;i<pieces.Count;i++)if((usedPieces&(1<<i))==0)Consider(byPiece[i],used,usedPieces,ref best,ref fewest);
                for(int i=0;i<64&&fewest>0;i++)if((target&(1UL<<i))!=0&&(used&(1UL<<i))==0)Consider(byCell[i],used,usedPieces,ref best,ref fewest);
                if(fewest==0||best==null)return;
                foreach(var option in best)
                {
                    if((usedPieces&(1<<option.Piece))!=0||(used&option.Mask)!=0)continue;
                    positions[option.Piece]=option;Search(used|option.Mask,usedPieces|(1<<option.Piece));if(found>=2)return;
                }
            }
            Search(0,0);solution=first??new Option[0];return found;
        }

        private static void Consider(List<Option> candidates,ulong used,int usedPieces,ref List<Option> best,ref int fewest)
        {
            int legal=0;
            foreach(var candidate in candidates)
                if((usedPieces&(1<<candidate.Piece))==0&&(used&candidate.Mask)==0)legal++;
            if(legal<fewest){fewest=legal;best=candidates;}
        }
    }
}
