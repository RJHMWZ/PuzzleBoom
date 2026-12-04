using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Bluzzle.Game
{
	public sealed class PuzzleModel
	{
		
		private struct PlacementChange
		{
			public readonly int Slot;

			public readonly Cell Origin;

			public readonly Piece PreviousPiece;

			public readonly bool SpentMove;

			public PlacementChange(int slot, Cell origin, Piece previousPiece, bool spentMove)
			{
				Slot = slot;
				Origin = origin;
				PreviousPiece = previousPiece;
				SpentMove = spentMove;
			}
		}

		public readonly HashSet<Cell> Target;

		public readonly Piece[] Pieces;

		private readonly Dictionary<int, Cell> placed = new Dictionary<int, Cell>();

		private readonly Stack<PlacementChange> history = new Stack<PlacementChange>();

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
			Remember(index, true);
			placed[index] = origin;
			return true;
		}

		public void TakeBack(int index)
		{
			if (placed.ContainsKey(index))
			{
				Remember(index, false);
				placed.Remove(index);
			}
		}

		public void Rotate(int index)
		{
			if (!placed.ContainsKey(index))
			{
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
			PlacementChange previous = history.Pop();
			spentMove = previous.SpentMove;
			if (previous.PreviousPiece == null)
			{
				placed.Remove(previous.Slot);
			}
			else
			{
				placed[previous.Slot] = previous.Origin;
				Pieces[previous.Slot] = previous.PreviousPiece;
			}
			return true;
		}

		private void Remember(int slot, bool spentMove)
		{
			Cell origin;
			bool wasPlaced = placed.TryGetValue(slot, out origin);
			history.Push(new PlacementChange(slot, origin, wasPlaced ? Pieces[slot].Copy() : null, spentMove));
		}
	}
}
