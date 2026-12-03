using System;

namespace Bluzzle.Game
{
    /// <summary>Five short rounds for each mode in the presentation build.</summary>
    public static class DemoProgression
    {
        public const int LevelCount=5;
        public static int Clamp(int level)=>Math.Max(1,Math.Min(LevelCount,level));
    }
}
