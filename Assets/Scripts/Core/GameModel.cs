using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly int X, Y;
        public Cell(int x, int y) { X=x; Y=y; }
        public bool Equals(Cell c) => X==c.X && Y==c.Y;
        public override bool Equals(object value) => value is Cell c && Equals(c);
        public override int GetHashCode() => X*397^Y;
        public static Cell operator +(Cell a,Cell b) => new Cell(a.X+b.X,a.Y+b.Y);
        public static bool operator ==(Cell a,Cell b)=>a.Equals(b);
        public static bool operator !=(Cell a,Cell b)=>!a.Equals(b);
    }

    public sealed class Piece
    {
        public Cell[] Cells { get; private set; }
        public int Color { get; }
        // Cells remains an array for the generator API. Scanning it avoids LINQ
        // enumerators while also honoring callers that modify an array entry.
        public int Width {get{int max=Cells[0].X;for(int i=1;i<Cells.Length;i++)max=Math.Max(max,Cells[i].X);return max+1;}}
        public int Height {get{int max=Cells[0].Y;for(int i=1;i<Cells.Length;i++)max=Math.Max(max,Cells[i].Y);return max+1;}}
        public Piece(IEnumerable<Cell> cells,int color)
        {
            var points=cells.Distinct().ToArray();
            if(points.Length==0) throw new ArgumentException("A piece must contain cells");
            int x=points.Min(c=>c.X), y=points.Min(c=>c.Y);
            Cells=points.Select(c=>new Cell(c.X-x,c.Y-y)).ToArray(); Color=color;
        }
        public void Rotate()
        {
            int height=Height;
            var rotated=new Cell[Cells.Length];
            for(int i=0;i<rotated.Length;i++){var c=Cells[i];rotated[i]=new Cell(height-1-c.Y,c.X);}
            Cells=rotated;
        }
        public Piece Copy() => new Piece(Cells,Color);
        public static Piece FromRows(string rows,int color)
        {
            var cells=new List<Cell>(); var lines=rows.Split('/');
            for(int y=0;y<lines.Length;y++) for(int x=0;x<lines[y].Length;x++)
                if(lines[y][x]=='X') cells.Add(new Cell(x,y));
            return new Piece(cells,color);
        }
    }

    public readonly struct Tile
    {
        public readonly int Color, PieceId, StoneHits;
        public readonly float GoldUntil;
        public bool Occupied => PieceId!=0;
        public bool Stone => StoneHits>0;
        public Tile(int color,int pieceId,int stoneHits=0,float goldUntil=0)
        { Color=color; PieceId=pieceId; StoneHits=stoneHits; GoldUntil=goldUntil; }
    }

    public sealed class Placement
    {
        public readonly List<Cell> Placed=new List<Cell>();
        public readonly List<Cell> Cleared=new List<Cell>();
        public readonly List<Cell> Damaged=new List<Cell>();
        public readonly Dictionary<Cell,Tile> Removed=new Dictionary<Cell,Tile>();
        public readonly List<int> FullRows=new List<int>(), FullColumns=new List<int>();
        public int Lines, Groups, Gold, Points, Combo, BondCells,SymmetryPoints;
        public bool AllClear;
    }

    /// <summary>Pure board data. All affected cells are resolved atomically before presentation starts.</summary>
    public sealed class BoardModel
    {
        private Tile[,] tiles;
        private int nextPiece=1;
        private static readonly Cell[] Neighbours={new Cell(-1,0),new Cell(1,0),new Cell(0,-1),new Cell(0,1)};
        public int Width => tiles.GetLength(0);
        public int Height => tiles.GetLength(1);
        public Tile this[int x,int y] => tiles[x,y];
        public int Count { get { int n=0; foreach(var t in tiles) if(t.Occupied)n++; return n; } }
        public BoardModel(int width,int height)
        {
            if(width<1||height<1)throw new ArgumentOutOfRangeException();
            tiles=new Tile[width,height];
        }
        public bool Contains(Cell c) => c.X>=0&&c.Y>=0&&c.X<Width&&c.Y<Height;
        public bool CanPlace(Piece piece,Cell origin)
        {
            if(piece==null)return false;
            foreach(var offset in piece.Cells)
            { var c=origin+offset; if(!Contains(c)||tiles[c.X,c.Y].Occupied)return false; }
            return true;
        }
        public bool Fits(Piece piece,int rotations=0)
        {
            if(piece==null)return false;
            int minX=piece.Cells[0].X,minY=piece.Cells[0].Y,maxX=minX,maxY=minY;
            foreach(var c in piece.Cells){minX=Math.Min(minX,c.X);minY=Math.Min(minY,c.Y);maxX=Math.Max(maxX,c.X);maxY=Math.Max(maxY,c.Y);}
            int pieceWidth=maxX-minX+1,pieceHeight=maxY-minY+1;
            int turns=Math.Min(3,Math.Max(0,rotations))+1;
            // Transform the coordinates during the search, without copying or rotating
            // the piece. This is queried by the dealer for many candidate pieces.
            for(int r=0;r<turns;r++)
            {
                int w=(r&1)==0?pieceWidth:pieceHeight,h=(r&1)==0?pieceHeight:pieceWidth;
                for(int y=0;y<=Height-h;y++)for(int x=0;x<=Width-w;x++)
                {
                    bool fits=true;
                    foreach(var c in piece.Cells)
                    {
                        int px=c.X-minX,py=c.Y-minY,cx=px,cy=py;
                        switch(r)
                        {case 1:cx=pieceHeight-1-py;cy=px;break;
                         case 2:cx=pieceWidth-1-px;cy=pieceHeight-1-py;break;
                         case 3:cx=py;cy=pieceWidth-1-px;break;}
                        if(tiles[x+cx,y+cy].Occupied){fits=false;break;}
                    }
                    if(fits)return true;
                }
            }
            return false;
        }
        public HashSet<Cell> Preview(Piece piece,Cell origin)
        {
            if(!CanPlace(piece,origin))return new HashSet<Cell>();
            foreach(var offset in piece.Cells){var c=offset+origin;tiles[c.X,c.Y]=new Tile(piece.Color,-1);}
            try { return ResolveLines(out _,out _); }
            finally { foreach(var offset in piece.Cells){var c=offset+origin;tiles[c.X,c.Y]=default;} }
        }
        // Preview only completed rows/columns; bonded neighbours are resolved after placement.
        public HashSet<Cell> PreviewLines(Piece piece,Cell origin)
        {
            var cells=new HashSet<Cell>();
            PreviewLines(piece,origin,cells);return cells;
        }
        public void PreviewLines(Piece piece,Cell origin,HashSet<Cell> cells)
        {
            cells.Clear();if(!CanPlace(piece,origin))return;
            foreach(var offset in piece.Cells){var c=origin+offset;tiles[c.X,c.Y]=new Tile(piece.Color,-1);}
            try{CompletedLines(out _,cells);}
            finally{foreach(var offset in piece.Cells){var c=origin+offset;tiles[c.X,c.Y]=default;}}
        }
        private HashSet<Cell> CompletedLines(out int lines,HashSet<Cell> buffer=null,Placement placement=null)
        {
            var clear=buffer??new HashSet<Cell>();lines=0;
            for(int y=0;y<Height;y++)
            {
                bool full=true;for(int x=0;x<Width;x++)if(!tiles[x,y].Occupied){full=false;break;}
                if(full){placement?.FullRows.Add(y);lines++;for(int x=0;x<Width;x++)clear.Add(new Cell(x,y));}
            }
            for(int x=0;x<Width;x++)
            {
                bool full=true;for(int y=0;y<Height;y++)if(!tiles[x,y].Occupied){full=false;break;}
                if(full){placement?.FullColumns.Add(x);lines++;for(int y=0;y<Height;y++)clear.Add(new Cell(x,y));}
            }
            return clear;
        }
        public Placement Place(Piece piece,Cell origin,float time,int previousCombo,int lineValue=10)
        {
            if(!CanPlace(piece,origin))return null;
            var result=new Placement(); int id=nextPiece++;
            foreach(var offset in piece.Cells)
            { var c=origin+offset; tiles[c.X,c.Y]=new Tile(piece.Color,id); result.Placed.Add(c); }
            var cleared=ResolveLines(out int lines,out int groups,out int bondCells,result);
            result.Lines=lines; result.Groups=groups;
            result.BondCells=bondCells;
            result.Combo=lines>0?previousCombo+1:0;
            foreach(var c in cleared)
            {
                var tile=tiles[c.X,c.Y];
                if(tile.Stone&&tile.StoneHits>1)
                { tiles[c.X,c.Y]=new Tile(tile.Color,tile.PieceId,tile.StoneHits-1); result.Damaged.Add(c); continue; }
                result.Cleared.Add(c); result.Removed.Add(c,tile);
                if(tile.GoldUntil>time)result.Gold++;
                tiles[c.X,c.Y]=default;
            }
            result.AllClear=lines>0&&Count==0;
            result.SymmetryPoints=SymmetryPoints();
            result.Points=piece.Cells.Length+lines*lineValue;
            return result;
        }
        private int SymmetryPoints()
        {
            int count=Count;if(count<12)return 0;int matches=0;bool colorMatch=true;
            for(int symmetry=0;symmetry<7;symmetry++)
            {
                if(Width!=Height&&(symmetry==0||symmetry==2||symmetry==5||symmetry==6))continue;
                bool shape=true,colors=true;
                for(int y=0;y<Height&&shape;y++)for(int x=0;x<Width;x++)
                {
                    int nx=x,ny=y;
                    switch(symmetry)
                    {case 0:nx=Width-1-y;ny=x;break;case 1:nx=Width-1-x;ny=Height-1-y;break;case 2:nx=y;ny=Height-1-x;break;case 3:nx=Width-1-x;break;case 4:ny=Height-1-y;break;case 5:nx=y;ny=x;break;case 6:nx=Width-1-y;ny=Height-1-x;break;}
                    var a=tiles[x,y];var b=tiles[nx,ny];if(a.Occupied!=b.Occupied){shape=false;break;}
                    if(a.Occupied&&(a.Color!=b.Color||a.StoneHits!=b.StoneHits))colors=false;
                }
                if(shape){matches++;colorMatch&=colors;}
            }
            return count*matches*2*(colorMatch?2:1);
        }
        private HashSet<Cell> ResolveLines(out int lines,out int groups)
        {return ResolveLines(out lines,out groups,out _);}
        private HashSet<Cell> ResolveLines(out int lines,out int groups,out int bondCells,Placement placement=null)
        {
            var clear=CompletedLines(out lines,placement:placement);groups=bondCells=0;
            if(clear.Count==0)return clear;
            var visited=new HashSet<Cell>(); var extra=new HashSet<Cell>();
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)
            {
                var start=new Cell(x,y); var tile=tiles[x,y];
                if(!tile.Occupied||tile.Stone||!visited.Add(start))continue;
                var queue=new Queue<Cell>();var group=new List<Cell>();var ids=new HashSet<int>(); bool touched=false;
                queue.Enqueue(start);
                while(queue.Count>0)
                {
                    var c=queue.Dequeue(); group.Add(c); ids.Add(tiles[c.X,c.Y].PieceId); touched|=clear.Contains(c);
                    foreach(var d in Neighbours)
                    { var n=c+d; if(Contains(n)&&tiles[n.X,n.Y].Occupied&&!tiles[n.X,n.Y].Stone&&tiles[n.X,n.Y].Color==tile.Color&&visited.Add(n))queue.Enqueue(n); }
                }
                if(touched&&ids.Count>=2){groups++;foreach(var c in group)extra.Add(c);}
            }
            bondCells=extra.Count(c=>!clear.Contains(c));clear.UnionWith(extra);return clear;
        }
        public void SetGold(Cell c,float expires)
        {
            if(!Contains(c)||!tiles[c.X,c.Y].Occupied||tiles[c.X,c.Y].Stone)return;
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)
            {var old=tiles[x,y];if(old.GoldUntil>0)tiles[x,y]=new Tile(old.Color,old.PieceId,old.StoneHits);}
            var t=tiles[c.X,c.Y];tiles[c.X,c.Y]=new Tile(t.Color,t.PieceId,0,expires);
        }
        public void AddStone(Cell c,int hits)
        {
            if(!Contains(c)||tiles[c.X,c.Y].Occupied)return;
            tiles[c.X,c.Y]=new Tile(7,nextPiece++,Math.Max(1,hits));
        }
        public void RestoreCell(Cell c,Tile tile)
        {if(!Contains(c))throw new ArgumentOutOfRangeException();tiles[c.X,c.Y]=tile;nextPiece=Math.Max(nextPiece,tile.PieceId+1);}
        public bool Rise(int gap,int color)
        {
            bool overflow=false;
            for(int x=0;x<Width;x++)if(tiles[x,0].Occupied)overflow=true;
            for(int y=0;y<Height-1;y++)for(int x=0;x<Width;x++)tiles[x,y]=tiles[x,y+1];
            int id=nextPiece++;
            for(int x=0;x<Width;x++)tiles[x,Height-1]=x==gap?default:new Tile(color,id);
            return overflow;
        }
        public void ShiftUp()
        {for(int y=0;y<Height-1;y++)for(int x=0;x<Width;x++)tiles[x,y]=tiles[x,y+1];for(int x=0;x<Width;x++)tiles[x,Height-1]=default;}
        public void FillRisingCell(int x,int color)
        {if(x>=0&&x<Width)tiles[x,Height-1]=new Tile(color,nextPiece++);}
        public void Expand(int width,int height)
        {
            if(width<Width||height<Height)throw new ArgumentException("Board growth cannot discard cells");
            var expanded=new Tile[width,height];int dx=(width-Width)/2,dy=(height-Height)/2;
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)expanded[x+dx,y+dy]=tiles[x,y];
            tiles=expanded;
        }
    }

    public sealed class PuzzleModel
    {
        public readonly HashSet<Cell> Target;
        public readonly Piece[] Pieces;
        private readonly Dictionary<int,Cell> placed=new Dictionary<int,Cell>();
        private readonly struct PlacementChange
        {
            public readonly int Slot;
            public readonly Cell Origin;
            public readonly Piece PreviousPiece;
            public readonly bool SpentMove;
            public PlacementChange(int slot,Cell origin,Piece previousPiece,bool spentMove)
            {Slot=slot;Origin=origin;PreviousPiece=previousPiece;SpentMove=spentMove;}
        }
        private readonly Stack<PlacementChange> history=new Stack<PlacementChange>();
        public IReadOnlyDictionary<int,Cell> Placed => placed;
        public bool Solved => placed.Count==Pieces.Length;
        public PuzzleModel(IEnumerable<Cell> target,Piece[] pieces){Target=new HashSet<Cell>(target);Pieces=pieces;}
        public bool CanPlace(int index,Cell origin)
        {
            foreach(var offset in Pieces[index].Cells)
            {
                var cell=offset+origin;if(!Target.Contains(cell))return false;
                foreach(var entry in placed)
                {
                    if(entry.Key==index)continue;
                    foreach(var occupied in Pieces[entry.Key].Cells)
                        if(occupied+entry.Value==cell)return false;
                }
            }
            return true;
        }
        public bool Place(int index,Cell origin)
        {if(!CanPlace(index,origin))return false;Remember(index,true);placed[index]=origin;return true;}
        public void TakeBack(int index){if(placed.ContainsKey(index)){Remember(index,false);placed.Remove(index);}}
        public void Rotate(int index){if(!placed.ContainsKey(index))Pieces[index].Rotate();}
        public bool Undo()=>Undo(out _);
        public bool Undo(out bool spentMove)
        {
            spentMove=false;
            if(history.Count==0)return false;
            var previous=history.Pop();
            spentMove=previous.SpentMove;
            if(previous.PreviousPiece==null)placed.Remove(previous.Slot);
            else
            {
                placed[previous.Slot]=previous.Origin;
                Pieces[previous.Slot]=previous.PreviousPiece;
            }
            return true;
        }
        private void Remember(int slot,bool spentMove)
        {
            bool wasPlaced=placed.TryGetValue(slot,out var origin);
            history.Push(new PlacementChange(slot,origin,wasPlaced?Pieces[slot].Copy():null,spentMove));
        }
    }

    public sealed class FlipModel
    {
        private bool[,] lit;
        private readonly Stack<bool[,]> history=new Stack<bool[,]>();
        public int Width=>lit.GetLength(0);public int Height=>lit.GetLength(1);
        public int Moves {get;private set;}
        public int Lit {get{int n=0;foreach(bool b in lit)if(b)n++;return n;}}
        public bool this[int x,int y]=>lit[x,y];
        public FlipModel(int width,int height,IEnumerable<Cell> initial=null){lit=new bool[width,height];if(initial!=null)foreach(var c in initial)lit[c.X,c.Y]=true;}
        public bool CanStamp(Piece stamp,Cell origin)
        {
            foreach(var c in stamp.Cells)
                if(c.X+origin.X<0||c.Y+origin.Y<0||c.X+origin.X>=Width||c.Y+origin.Y>=Height)return false;
            return true;
        }
        public bool Stamp(Piece stamp,Cell origin,bool record=true)
        {
            if(!CanStamp(stamp,origin))return false;
            if(record){history.Push((bool[,])lit.Clone());Moves++;}
            foreach(var c in stamp.Cells){var n=c+origin;lit[n.X,n.Y]=!lit[n.X,n.Y];}return true;
        }
        public bool Undo(){if(history.Count==0)return false;lit=history.Pop();Moves--;return true;}
    }
}
