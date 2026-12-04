namespace Bluzzle.Game
{
	public struct ReferenceRandom
	{
		private ulong state;

		public ulong State => state;

		public ReferenceRandom(ulong seed)
		{
			state = seed;
		}

		public static ulong Mix(ulong value)
		{
			value = (value ^ (value >> 30)) * 13787848793156543929uL;
			value = (value ^ (value >> 27)) * 10723151780598845931uL;
			return value ^ (value >> 31);
		}

		public ulong Next()
		{
			state += 11400714819323198485uL;
			return Mix(state);
		}

		public int Range(int count)
		{
			return (int)((count > 0) ? ((Next() >> 32) * (uint)count >> 32) : 0);
		}
	}
}
