using System.Collections.Generic;

namespace Bluzzle.Game
{
	public sealed class FlipModel
	{
		private bool[,] lit;

		private readonly Stack<bool[,]> history = new Stack<bool[,]>();

		public int Width => lit.GetLength(0);

		public int Height => lit.GetLength(1);

		public int Moves { get; private set; }

		public int Lit
		{
			get
			{
				int i = 0;
				bool[,] array = lit;
				int upperBound = array.GetUpperBound(0);
				int upperBound2 = array.GetUpperBound(1);
				for (int j = array.GetLowerBound(0); j <= upperBound; j++)
				{
					for (int k = array.GetLowerBound(1); k <= upperBound2; k++)
					{
						if (array[j, k])
						{
							i++;
						}
					}
				}
				return i;
			}
		}

		public bool this[int x, int y] => lit[x, y];

		public FlipModel(int width, int height, IEnumerable<Cell> initial = null)
		{
			lit = new bool[width, height];
			if (initial == null)
			{
				return;
			}
			foreach (Cell c in initial)
			{
				lit[c.X, c.Y] = true;
			}
		}

		public bool CanStamp(Piece stamp, Cell origin)
		{
			Cell[] cells = stamp.Cells;
			for (int i = 0; i < cells.Length; i++)
			{
				Cell c = cells[i];
				if (c.X + origin.X < 0 || c.Y + origin.Y < 0 || c.X + origin.X >= Width || c.Y + origin.Y >= Height)
				{
					return false;
				}
			}
			return true;
		}

		public bool Stamp(Piece stamp, Cell origin, bool record = true)
		{
			if (!CanStamp(stamp, origin))
			{
				return false;
			}
			if (record)
			{
				history.Push((bool[,])lit.Clone());
				Moves++;
			}
			Cell[] cells = stamp.Cells;
			foreach (Cell c in cells)
			{
				Cell i = c + origin;
				lit[i.X, i.Y] = !lit[i.X, i.Y];
			}
			return true;
		}

		public bool Undo()
		{
			if (history.Count == 0)
			{
				return false;
			}
			lit = history.Pop();
			Moves--;
			return true;
		}
	}
}
