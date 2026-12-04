using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public sealed class PuzzleModel
	{
		private sealed class Snapshot
		{
			public Dictionary<int, Cell> Placed;

			public Piece[] Pieces;

			public bool SpentMove;
		}

		public readonly HashSet<Cell> Target;

		public readonly Piece[] Pieces;

		private readonly Dictionary<int, Cell> placed = new Dictionary<int, Cell>();

		private readonly Stack<Snapshot> history = new Stack<Snapshot>();

		public IReadOnlyDictionary<int, Cell> Placed => placed;

		public bool Solved => placed.Count == Pieces.Length;

		public PuzzleModel(IEnumerable<Cell> target, Piece[] pieces)
		{
			Target = new HashSet<Cell>(target);
			Pieces = pieces;
		}

		public bool CanPlace(int index, Cell origin)
		{
			Cell[] cells = Pieces[index].Cells;
			foreach (Cell offset in cells)
			{
				Cell cell = offset + origin;
				if (!Target.Contains(cell))
				{
					return false;
				}
				foreach (KeyValuePair<int, Cell> entry in placed)
				{
					if (entry.Key == index)
					{
						continue;
					}
					Cell[] cells2 = Pieces[entry.Key].Cells;
					foreach (Cell occupied in cells2)
					{
						if (occupied + entry.Value == cell)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		public bool Place(int index, Cell origin)
		{
			if (!CanPlace(index, origin))
			{
				return false;
			}
			Remember(true);
			placed[index] = origin;
			return true;
		}

		public void TakeBack(int index)
		{
			if (placed.ContainsKey(index))
			{
				Remember();
				placed.Remove(index);
			}
		}

		public void Rotate(int index)
		{
			if (!placed.ContainsKey(index))
			{
				Remember();
				Pieces[index].Rotate();
			}
		}

		public bool Undo()
		{
			bool spentMove;
			return Undo(out spentMove);
		}

		public bool Undo(out bool spentMove)
		{
			spentMove = false;
			if (history.Count == 0)
			{
				return false;
			}
			Snapshot previous = history.Pop();
			spentMove = previous.SpentMove;
			placed.Clear();
			foreach (KeyValuePair<int, Cell> entry in previous.Placed)
			{
				placed.Add(entry.Key, entry.Value);
			}
			for (int i = 0; i < Pieces.Length; i++)
			{
				Pieces[i] = previous.Pieces[i];
			}
			return true;
		}

		private void Remember(bool spentMove = false)
		{
			history.Push(new Snapshot
			{
				Placed = new Dictionary<int, Cell>(placed),
				Pieces = Pieces.Select((Piece p) => p.Copy()).ToArray(),
				SpentMove = spentMove
			});
		}
	}
}
