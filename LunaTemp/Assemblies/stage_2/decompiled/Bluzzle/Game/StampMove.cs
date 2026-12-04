using System.Runtime.CompilerServices;

namespace Bluzzle.Game
{
	
	public struct StampMove
	{
		public readonly Cell Origin;

		public readonly int Rotation;

		public readonly int Slot;

		public StampMove(Cell origin, int rotation, int slot = 0)
		{
			Origin = origin;
			Rotation = rotation;
			Slot = slot;
		}
	}
}
