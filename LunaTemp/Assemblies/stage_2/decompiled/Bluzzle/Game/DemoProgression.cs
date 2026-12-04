using System;

namespace Bluzzle.Game
{
	public static class DemoProgression
	{
		public const int LevelCount = 10;

		public static int Clamp(int level)
		{
			return Math.Max(1, Math.Min(10, level));
		}
	}
}
