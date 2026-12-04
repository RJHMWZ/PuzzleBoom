using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
    public static class PuzzleSolver
    {
        private sealed class Option {public int Piece,Rotation;public Cell At;public ulong Mask;}
        public static bool TryHint(PuzzleModel model,out int index,out Cell origin,out int rotation,bool preferReady=false)
            =>TryHint(model,0,out index,out origin,out rotation,preferReady);

        public static bool TryRecovery(PuzzleModel model,out int index)
            =>TryRecovery(model,out index,out _);

        public static bool TryRecovery(PuzzleModel model,out int index,out int placementsRequired)
        {
            var placed=model.Placed.Keys.OrderBy(slot=>slot).ToArray();
            // Keep as many fitted pieces as possible. Some traps require moving two pieces.
            for(int count=1;count<=placed.Length;count++)
            {
                if(FindRelease(0,count,0,out int release))
                {
                    index=placed.First(slot=>(release&(1<<slot))!=0);
                    placementsRequired=model.Pieces.Length-placed.Length+count;
                    return true;
                }
            }
            index=-1;
            placementsRequired=0;
            return false;

            bool FindRelease(int start,int count,int mask,out int result)
            {
                if(count==0)
                {
                    result=mask;
                    return TryHint(model,mask,out _,out _,out _);
                }
                for(int i=start;i<=placed.Length-count;i++)
                    if(FindRelease(i+1,count-1,mask|(1<<placed[i]),out result))return true;
                result=0;
                return false;
            }
        }

        private static bool TryHint(PuzzleModel model,int release,out int index,out Cell origin,out int rotation,bool preferReady=false)
        {
            index=rotation=0;origin=default;ulong target=0,occupied=0;int assigned=0;
            foreach(var c in model.Target)target|=1UL<<(c.Y*8+c.X);
            foreach(var e in model.Placed){if((release&(1<<e.Key))!=0)continue;assigned|=1<<e.Key;foreach(var c in model.Pieces[e.Key].Cells)occupied|=1UL<<((c.Y+e.Value.Y)*8+c.X+e.Value.X);}
            var byPiece=new List<Option>[model.Pieces.Length];var byCell=new List<Option>[64];
            for(int i=0;i<64;i++)byCell[i]=new List<Option>();
            for(int i=0;i<model.Pieces.Length;i++)
            {
                byPiece[i]=new List<Option>();if((assigned&(1<<i))!=0)continue;
                var p=model.Pieces[i].Copy();var seen=new HashSet<string>();
                for(int r=0;r<4;r++,p.Rotate())
                {
                    string key=string.Join(",",p.Cells.Select(c=>c.Y*8+c.X).OrderBy(c=>c));if(!seen.Add(key))continue;
                    for(int y=0;y<=8-p.Height;y++)for(int x=0;x<=8-p.Width;x++)
                    {
                        ulong mask=0;foreach(var c in p.Cells)mask|=1UL<<((c.Y+y)*8+c.X+x);
                        if((mask&target)!=mask||(mask&occupied)!=0)continue;
                        var option=new Option{Piece=i,Rotation=r,At=new Cell(x,y),Mask=mask};byPiece[i].Add(option);
                        foreach(var c in p.Cells)byCell[(c.Y+y)*8+c.X+x].Add(option);
                    }
                }
            }
            var path=new List<Option>();int budget=200000;
            bool Search(ulong used,int placed)
            {
                if(--budget<0)return false;if(used==target)return placed==(1<<model.Pieces.Length)-1;
                List<Option> best=null;int fewest=int.MaxValue;
                for(int i=0;i<byPiece.Length&&fewest>0;i++)if((placed&(1<<i))==0)Consider(byPiece[i],used,placed,ref best,ref fewest);
                for(int i=0;i<64&&fewest>0;i++)if((target&(1UL<<i))!=0&&(used&(1UL<<i))==0)Consider(byCell[i],used,placed,ref best,ref fewest);
                if(fewest==0||best==null)return false;
                foreach(var option in best)
                {
                    if((placed&(1<<option.Piece))!=0||(used&option.Mask)!=0)continue;
                    path.Add(option);if(Search(used|option.Mask,placed|(1<<option.Piece)))return true;path.RemoveAt(path.Count-1);
                }
                return false;
            }
            if(!Search(occupied,assigned)||path.Count==0)return false;
            var next=preferReady?path.Find(option=>option.Rotation==0)??path[0]:path[0];
            index=next.Piece;origin=next.At;rotation=next.Rotation;return true;
        }

        private static void Consider(List<Option> candidates,ulong used,int placed,ref List<Option> best,ref int fewest)
        {
            int count=0;
            foreach(var candidate in candidates)
                if((placed&(1<<candidate.Piece))==0&&(used&candidate.Mask)==0)count++;
            if(count<fewest){fewest=count;best=candidates;}
        }
    }
}
