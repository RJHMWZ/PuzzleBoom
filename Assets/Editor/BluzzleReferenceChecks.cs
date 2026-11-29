using System;
using System.IO;
using System.Linq;
using Bluzzle.Game;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzleReferenceChecks
    {
        [Serializable] private sealed class Fixtures {public Fixture[] levels;}
        [Serializable] private sealed class Fixture {public int level;public int[] target,pieces;}
        [Serializable] private sealed class FlipFixtures {public FlipFixture[] levels;}
        [Serializable] private sealed class FlipFixture {public int level,size,par;public int[] lit,pieces;}
        [Serializable] private sealed class CoreFixtures {public CoreFixture[] cases;}
        [Serializable] private sealed class DealerFixtures {public DealerFixture[] cases;}
        [Serializable] private sealed class DealerFixture {public string seed,state;public bool revive;public int stage,width,height;public int[] cells,pieces,colors;}
        [Serializable] private sealed class EventFixtures {public EventFixture[] cases;}
        [Serializable] private sealed class EventTile {public int x,y,value;}
        [Serializable] private sealed class EventFixture {public string @event,seed,state;public int width,height;public EventTile[] before,after;public int[] gold;}
        [Serializable] private sealed class CoreTile {public int x,y,color,id,stone;}
        [Serializable] private sealed class CoreFixture {public string name;public bool rush;public float seconds;public int width,height,x,y,color,combo,grace,points,nextCombo,nextGrace,rotations,stage;public CoreTile[] tiles;public int[] gold;}
        private static string Key(Piece p)=>string.Join(",",p.Cells.Select(c=>c.Y*8+c.X).OrderBy(c=>c));
        [MenuItem("Bluzzle/Verify APK reference rules")]
        public static void Run()
        {
            var fixtures=JsonUtility.FromJson<Fixtures>(File.ReadAllText("Documentation/Reference/puzzle-fixtures.json"));
            foreach(var f in fixtures.levels)
            {
                var puzzle=LevelFactory.Puzzle(f.level,out _);
                if(!puzzle.Target.Select(c=>c.Y*8+c.X).OrderBy(c=>c).SequenceEqual(f.target))throw new Exception("APK target differs at puzzle "+f.level);
                if(puzzle.Pieces.Length!=f.pieces.Length)throw new Exception("APK piece count differs at puzzle "+f.level);
                for(int i=0;i<f.pieces.Length;i++)if(Key(puzzle.Pieces[i])!=Key(ReferenceShapes.Create(f.pieces[i],0)))throw new Exception("APK tray differs at puzzle "+f.level+", slot "+i);
            }
            var flips=JsonUtility.FromJson<FlipFixtures>(File.ReadAllText("Documentation/Reference/flip-fixtures.json"));
            foreach(var f in flips.levels)
            {
                var flip=LevelFactory.Flip(f.level,out int par,out var pieces);var lit=new System.Collections.Generic.List<int>();
                for(int y=0;y<flip.Height;y++)for(int x=0;x<flip.Width;x++)if(flip[x,y])lit.Add(y*8+x);
                if(flip.Width!=f.size||par!=f.par||!lit.SequenceEqual(f.lit))throw new Exception("APK Flip target/par differs at level "+f.level+" (par "+par+", expected "+f.par+")");
                for(int i=0;i<f.pieces.Length;i++)if(Key(pieces[i])!=Key(ReferenceShapes.Create(f.pieces[i],0)))throw new Exception("APK Flip tray differs at level "+f.level);
            }
            var core=JsonUtility.FromJson<CoreFixtures>(File.ReadAllText("Documentation/Reference/core-fixtures.json"));
            foreach(var f in core.cases)
            {
                var board=new BoardModel(f.width,f.height);foreach(var t in f.tiles)board.RestoreCell(new Cell(t.x,t.y),new Tile(t.color,t.id,t.stone));
                if(f.gold.Length==2)board.SetGold(new Cell(f.gold[0],f.gold[1]),12);
                var move=board.Place(Piece.FromRows("X",f.color),new Cell(f.x,f.y),0,f.combo);
                var score=ReferenceRules.Evaluate(move,f.combo,f.grace,f.rush);int points=score.Points,stage=1,rotations=3+score.Rotations;
                while(!f.rush&&points>=ReferenceRules.At(stage).Threshold){stage++;points+=stage*50;rotations++;}
                if(points!=f.points||stage!=f.stage||rotations!=f.rotations||score.Streak!=f.nextCombo||score.Grace!=f.nextGrace||Math.Abs(score.Seconds-f.seconds)>.001f)
                    throw new Exception("APK core differs: "+f.name+", points "+points+" (expected "+f.points+")");
            }
            int[] expected={1,2,3,5,8,13,21,21};
            var events=JsonUtility.FromJson<EventFixtures>(File.ReadAllText("Documentation/Reference/event-fixtures.json"));
            foreach(var f in events.cases)
            {
                var board=new BoardModel(f.width,f.height);foreach(var c in f.before)board.RestoreCell(new Cell(c.x,c.y),new Tile(c.value-1,1));
                var random=new ReferenceRandom(ulong.Parse(f.seed));
                if(f.@event=="stones")ReferenceEvents.DropStones(board,3,ref random);else if(f.@event=="rise")ReferenceEvents.Rise(board,ref random);else ReferenceEvents.SpawnGold(board,12,ref random);
                for(int y=0;y<f.height;y++)for(int x=0;x<f.width;x++)
                {
                    var tile=board[x,y];int value=!tile.Occupied?0:tile.Stone?8:tile.Color+1;var expectedTile=f.after.FirstOrDefault(c=>c.x==x&&c.y==y);
                    if(value!=(expectedTile==null?0:expectedTile.value))throw new Exception("APK event differs: "+f.@event+", seed "+f.seed+", cell "+x+","+y);
                    if((tile.GoldUntil>0)!=(f.gold.Length==2&&f.gold[0]==x&&f.gold[1]==y))throw new Exception("APK golden coordinate differs");
                }
                if(random.State!=ulong.Parse(f.state))throw new Exception("APK event RNG differs: "+f.@event+", seed "+f.seed);
            }
            var dealers=JsonUtility.FromJson<DealerFixtures>(File.ReadAllText("Documentation/Reference/dealer-fixtures.json"));
            foreach(var f in dealers.cases)
            {
                var board=new BoardModel(f.width,f.height);foreach(int c in f.cells)board.RestoreCell(new Cell(c%10,c/10),new Tile(0,1));
                var random=new ReferenceRandom(ulong.Parse(f.seed));var tray=f.revive?ReferenceDealer.Revive(board,ref random):ReferenceDealer.Deal(board,ReferenceRules.At(f.stage).DealerBias,ref random);
                for(int i=0;i<3;i++)if(Key(tray[i])!=Key(ReferenceShapes.Create(f.pieces[i],0))||tray[i].Color!=f.colors[i])throw new Exception("APK dealer differs: stage "+f.stage+", seed "+f.seed+", slot "+i);
                if(random.State!=ulong.Parse(f.state))throw new Exception("APK dealer RNG state differs: stage "+f.stage+", seed "+f.seed);
            }
            for(int i=0;i<expected.Length;i++)if(ReferenceRules.Multiplier(i+1)!=expected[i])throw new Exception("APK streak multiplier differs");
            if(ReferenceRules.NumberForScore(199)!=1||ReferenceRules.NumberForScore(200)!=2||ReferenceRules.NumberForScore(900)!=3||ReferenceRules.At(7).Threshold!=16000)throw new Exception("APK stage thresholds differ");
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/apk-reference-checks.txt","PASS: "+fixtures.levels.Length+" native-generated puzzle fixtures (targets, ordered pieces, initial orientations), "+flips.levels.Length+" Flip fixtures (dimensions, lit cells, stamps, par), "+core.cases.Length+" native Classic/Rush scoring fixtures, "+dealers.cases.Length+" native dealer fixtures (shapes, colors, RNG continuation), "+events.cases.Length+" board event fixtures (stones, rise, gold, RNG continuation), Fibonacci streak multipliers, native stage thresholds.\nLevels: "+string.Join(", ",fixtures.levels.Select(f=>f.level))+"\n");
            Debug.Log("Bluzzle APK reference checks passed");
        }
    }
}
