using System.Collections.Generic;

namespace Bluzzle.Game
{
	public sealed class Placement
	{
		public readonly List<Cell> Placed = new List<Cell>();

		public readonly List<Cell> Cleared = new List<Cell>();

		public readonly List<Cell> Damaged = new List<Cell>();

		public readonly Dictionary<Cell, Tile> Removed = new Dictionary<Cell, Tile>();

		public readonly List<int> FullRows = new List<int>();

		public readonly List<int> FullColumns = new List<int>();

		public int Lines;

		public int Groups;

		public int Gold;

		public int Points;

		public int Combo;

		public int BondCells;

		public int SymmetryPoints;

		public bool AllClear;
	}
}
