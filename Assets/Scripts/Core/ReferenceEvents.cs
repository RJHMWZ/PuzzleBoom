using System.Collections.Generic;

namespace Bluzzle.Game
{
    public static class ReferenceEvents
    {
        public static void DropStones(BoardModel board,int count,ref ReferenceRandom random)
        {
            for(int i=0;i<count;i++)
            {
                var eligible=new List<Cell>();
                for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)
                {
                    if(board[x,y].Occupied)continue;int row=0,col=0;
                    for(int xx=0;xx<board.Width;xx++)if(board[xx,y].Occupied)row++;
                    for(int yy=0;yy<board.Height;yy++)if(board[x,yy].Occupied)col++;
                    if(row<board.Width-1&&col<board.Height-1)eligible.Add(new Cell(x,y));
                }
                if(eligible.Count==0)return;board.AddStone(eligible[random.Range(eligible.Count)],2);
            }
        }
        public static void Rise(BoardModel board,ref ReferenceRandom random)
        {
            board.ShiftUp();var columns=new List<int>();
            for(int x=0;x<board.Width;x++)
            {bool full=true;for(int y=0;y<board.Height-1;y++)full&=board[x,y].Occupied;if(!full)columns.Add(x);}
            var filled=new HashSet<int>();
            for(int i=0;i<board.Width-2&&columns.Count>0;i++)
            {int index=random.Range(columns.Count);filled.Add(columns[index]);columns.RemoveAt(index);}
            for(int x=0;x<board.Width;x++)if(filled.Contains(x))board.FillRisingCell(x,random.Range(5));
        }
        public static bool SpawnGold(BoardModel board,float until,ref ReferenceRandom random)
        {
            var preferred=new List<Cell>();var all=new List<Cell>();
            for(int y=0;y<board.Height;y++)for(int x=0;x<board.Width;x++)
            {var tile=board[x,y];if(!tile.Occupied||tile.Stone)continue;var c=new Cell(x,y);all.Add(c);if(tile.Color!=1)preferred.Add(c);}
            var eligible=preferred.Count>0?preferred:all;if(eligible.Count==0)return false;
            board.SetGold(eligible[random.Range(eligible.Count)],until);return true;
        }
    }
}
