using System;

namespace Bluzzle.Game
{
    /// <summary>Verified against the supplied APK (SHA256 0017a959…db4919).
    /// Source: DefaultStages, StageAt, StreakMultiplier, RushRules and BluzzleApp constructor.
    /// Raw data and extraction procedure: Documentation/Reference/native-rules.json.</summary>
    public static class ReferenceRules
    {
        public readonly struct Stage
        {
            public readonly int Threshold,Width,Height,StonesPerDeal,RiseInterval,RepeatStep,DealerBias,GoldInterval;
            public Stage(int threshold,int width,int height,int stones,int rise,int repeat,int bias,int gold)
            {Threshold=threshold;Width=width;Height=height;StonesPerDeal=stones;RiseInterval=rise;RepeatStep=repeat;DealerBias=bias;GoldInterval=gold;}
        }
        private static readonly Stage[] stages={
            new Stage(200,6,8,0,0,0,-40,0),new Stage(900,8,10,0,0,0,-15,6),
            new Stage(2300,8,10,34,0,0,0,6),new Stage(4600,8,10,34,12,0,15,5),
            new Stage(7800,10,12,50,10,0,25,5),new Stage(11600,10,12,60,9,4400,35,5)};
        public static Stage At(int number)
        {
            int index=Math.Max(0,number-1);if(index<stages.Length)return stages[index];
            var last=stages[stages.Length-1];int extra=index-stages.Length+1;
            return new Stage(last.Threshold+extra*last.RepeatStep,last.Width,last.Height,
                Math.Min(200,last.StonesPerDeal+10*extra),Math.Max(4,last.RiseInterval-extra),last.RepeatStep,
                Math.Min(80,last.DealerBias+5*extra),last.GoldInterval);
        }
        public static int NumberForScore(int score)
        {int number=1;while(number<100000&&score>=At(number).Threshold)number++;return number;}
        public static float StageProgress(int number,int score)
        {int start=number<=1?0:At(number-1).Threshold;return Math.Max(0,Math.Min(1,(score-start)/(float)Math.Max(1,At(number).Threshold-start)));}
        public static int Multiplier(int streak)
        {
            if(streak<=0)return 0;int a=1,b=2;
            for(int i=1;i<streak;i++){int next=Math.Min(21,a+b);a=b;b=next;}
            return Math.Min(21,a);
        }
        public const int MaxRotations=9,AllClearPoints=300,StreakGraceMoves=2,BondCellPoints=8;
        public const float ClassicGoldLifetime=12,RushGoldLifetime=8,RushLineSeconds=2,RushStreakSeconds=1,RushGoldSeconds=5;
        public readonly struct MoveScore
        {
            public readonly int Points,Streak,Grace,Rotations,Multiplier;public readonly float Seconds;
            public MoveScore(int points,int streak,int grace,int rotations,int multiplier,float seconds)
            {Points=points;Streak=streak;Grace=grace;Rotations=rotations;Multiplier=multiplier;Seconds=seconds;}
        }
        public static MoveScore Evaluate(Placement move,int streak,int grace,bool rush)
        {
            if(move.Lines>0){streak++;grace=StreakGraceMoves;}
            else if(streak>0){if(grace>0)grace--;else streak=0;}
            int multiplier=move.Lines>0?Math.Max(1,Multiplier(streak)):1;
            int points=move.Placed.Count+move.Lines*move.Lines*10*multiplier+move.BondCells*BondCellPoints*multiplier+move.SymmetryPoints;
            int rotations=(move.Lines>1?1:0)+(move.AllClear?2:0)+(move.Gold>0?1:0);
            if(move.AllClear)points+=AllClearPoints;if(move.Gold>0&&!rush)points*=2;
            float seconds=rush?((move.Lines>0?RushLineSeconds*move.Lines+RushStreakSeconds*Math.Max(0,streak-1):0)+(move.Gold>0?RushGoldSeconds:0)):0;
            return new MoveScore(points,streak,grace,rotations,multiplier,seconds);
        }
    }
}
