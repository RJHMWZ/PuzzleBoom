using System.Collections.Generic;

namespace Bluzzle.Game
{
    public enum RushTarget { Lines, Double, Chain, Cross, Triple }

    public sealed class RushChallenge
    {
        public readonly string Title,Objective;
        public readonly float Seconds;
        public readonly RushTarget Target;
        public readonly int Required;
        public readonly RushOpening[] Openings;

        public RushChallenge(string title,string objective,float seconds,RushTarget target,int required,params RushOpening[] openings)
        {
            Title=title;Objective=objective;Seconds=seconds;Target=target;Required=required;Openings=openings;
        }

        public int Advance(int progress,Placement move)
        {
            switch(Target)
            {
                case RushTarget.Lines:return progress+move.Lines;
                case RushTarget.Double:return move.Lines>=2?1:0;
                case RushTarget.Chain:return move.Lines>0?progress+1:0;
                case RushTarget.Cross:return move.FullRows.Count>0&&move.FullColumns.Count>0?1:0;
                case RushTarget.Triple:return move.Lines>=3?1:0;
                default:return 0;
            }
        }
    }

    public sealed class RushOpening
    {
        public readonly struct Drop
        {
            public readonly string Shape;
            public readonly Cell Origin;
            public Drop(string shape,int x,int y){Shape=shape;Origin=new Cell(x,y);}
        }

        private readonly int[] rows,columns;
        private readonly Drop[] setup;
        private readonly Cell? gold;
        private readonly int paletteOffset;
        public IReadOnlyList<Drop> PlannedDrops=>setup;

        public RushOpening(int paletteOffset,int[] rows,int[] columns,Cell? gold,params Drop[] setup)
        {
            this.paletteOffset=paletteOffset;this.rows=rows;this.columns=columns;this.gold=gold;this.setup=setup;
        }

        public BoardModel Create(out Piece[] hand,float startTime=0)
        {
            var board=new BoardModel(8,10);
            var gaps=new HashSet<Cell>();
            hand=new Piece[3];
            for(int slot=0;slot<setup.Length;slot++)
            {
                var drop=setup[slot];
                var piece=Piece.FromRows(drop.Shape,(paletteOffset+slot+1)%5);
                hand[slot]=piece;
                foreach(var cell in piece.Cells)gaps.Add(cell+drop.Origin);
            }

            int id=1;
            foreach(int y in rows)
                for(int x=0;x<board.Width;x++)Add(x,y,(x/2+y+paletteOffset)%5);
            foreach(int x in columns)
                for(int y=0;y<board.Height;y++)Add(x,y,(x+y/2+paletteOffset+1)%5);
            if(gold.HasValue)board.SetGold(gold.Value,startTime+ReferenceRules.RushGoldLifetime);

            // Spare pieces keep an alternate placement or recovery available.
            if(hand[1]==null)hand[1]=Piece.FromRows("X",(paletteOffset+2)%5);
            if(hand[2]==null)hand[2]=Piece.FromRows("X./XX",(paletteOffset+3)%5);
            return board;

            void Add(int x,int y,int paint)
            {
                var cell=new Cell(x,y);
                if(!gaps.Contains(cell)&&!board[x,y].Occupied)board.RestoreCell(cell,new Tile(paint,id++));
            }
        }
    }

    public static class RushChallenges
    {
        private static RushOpening.Drop At(string shape,int x,int y)=>new RushOpening.Drop(shape,x,y);
        private static readonly int[] None=new int[0];
        private static RushOpening Rows(int color,int[] rows,params RushOpening.Drop[] drops)=>new RushOpening(color,rows,None,null,drops);
        private static RushOpening Cross(int color,int[] rows,int column,params RushOpening.Drop[] drops)=>new RushOpening(color,rows,new[]{column},null,drops);

        private static readonly RushChallenge[] Levels=
        {
            new RushChallenge("LINE SWEEP","CLEAR 2 LINES",70,RushTarget.Lines,2,
                Rows(0,new[]{6,8},At("X",5,6),At("XX",2,8)),
                Rows(2,new[]{5,7},At("XXX",0,5),At("X./XX",5,6))),
            new RushChallenge("DOUBLE CUT","DOUBLE CLEAR",65,RushTarget.Double,1,
                Rows(1,new[]{6,7},At("XX/XX",4,6)),
                Rows(3,new[]{4,5},At("XX./.XX",3,4))),
            new RushChallenge("GOLD CHAIN","CHAIN 2 CLEARS",65,RushTarget.Chain,2,
                new RushOpening(2,new[]{5,7},None,new Cell(1,7),At("XX",2,7),At("XX",5,5)),
                new RushOpening(4,new[]{4,6},None,new Cell(7,6),At("X./XX",0,5),At("XXX",4,4))),
            new RushChallenge("CROSS CUT","CROSS CLEAR",60,RushTarget.Cross,1,
                Cross(3,new[]{6},5,At("X",5,6)),
                Cross(0,new[]{4},2,At("X./XX",2,3))),
            new RushChallenge("FINALE","TRIPLE CLEAR",75,RushTarget.Triple,1,
                Rows(4,new[]{5,6,7},At("X/X/X",5,5)),
                Rows(1,new[]{4,5,6},At("XX./.XX/..X",2,4)),
                Cross(2,new[]{4,5},4,At("XXX/.X.",3,4)))
        };

        public static RushChallenge AtLevel(int level)=>Levels[DemoProgression.Clamp(level)-1];
    }
}
