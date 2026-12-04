using System;

namespace Bluzzle.Game
{
    /// <summary>The shared level range for both gardens.</summary>
    public static class DemoProgression
    {
        public const int LevelCount=10;
        public static int Clamp(int level)=>Math.Max(1,Math.Min(LevelCount,level));
    }
}
