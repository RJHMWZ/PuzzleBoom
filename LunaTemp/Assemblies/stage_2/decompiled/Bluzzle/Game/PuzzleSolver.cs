using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public static class PuzzleSolver
	{
		private sealed class Option
		{
			public int Piece;

			public int Rotation;

			public Cell At;

			public ulong Mask;
		}

		public static bool TryHint(PuzzleModel model, out int index, out Cell origin, out int rotation, bool preferReady = false)
		{
			return TryHint(model, 0, out index, out origin, out rotation, preferReady);
		}

		public static bool TryRecovery(PuzzleModel model, out int index)
		{
			int placementsRequired;
			return TryRecovery(model, out index, out placementsRequired);
		}

		public static bool TryRecovery(PuzzleModel model, out int index, out int placementsRequired)
		{
			int[] placed = model.Placed.Keys.OrderBy((int slot) => slot).ToArray();
			for (int count2 = 1; count2 <= placed.Length; count2++)
			{
				if (FindRelease(0, count2, 0, out var release))
				{
					index = placed.First((int slot) => (release & (1 << slot)) != 0);
					placementsRequired = model.Pieces.Length - placed.Length + count2;
					return true;
				}
			}
			index = -1;
			placementsRequired = 0;
			return false;
			bool FindRelease(int start, int count, int mask, out int result)
			{
				if (count == 0)
				{
					result = mask;
					int index2;
					Cell origin;
					int rotation;
					return TryHint(model, mask, out index2, out origin, out rotation);
				}
				for (int i = start; i <= placed.Length - count; i++)
				{
					if (FindRelease(i + 1, count - 1, mask | (1 << placed[i]), out result))
					{
						return true;
					}
				}
				result = 0;
				return false;
			}
		}

		private static bool TryHint(PuzzleModel model, int release, out int index, out Cell origin, out int rotation, bool preferReady = false)
		{
			index = (rotation = 0);
			origin = default(Cell);
			ulong target = 0uL;
			ulong occupied = 0uL;
			int assigned = 0;
			foreach (Cell c4 in model.Target)
			{
				target |= (ulong)(1L << c4.Y * 8 + c4.X);
			}
			foreach (KeyValuePair<int, Cell> e in model.Placed)
			{
				if ((release & (1 << e.Key)) == 0)
				{
					assigned |= 1 << e.Key;
					Cell[] cells = model.Pieces[e.Key].Cells;
					for (int k = 0; k < cells.Length; k++)
					{
						Cell c5 = cells[k];
						occupied |= (ulong)(1L << (c5.Y + e.Value.Y) * 8 + c5.X + e.Value.X);
					}
				}
			}
			List<Option>[] byPiece = new List<Option>[model.Pieces.Length];
			List<Option>[] byCell = new List<Option>[64];
			for (int j = 0; j < 64; j++)
			{
				byCell[j] = new List<Option>();
			}
			for (int i = 0; i < model.Pieces.Length; i++)
			{
				byPiece[i] = new List<Option>();
				if ((assigned & (1 << i)) != 0)
				{
					continue;
				}
				Piece p = model.Pieces[i].Copy();
				HashSet<string> seen = new HashSet<string>();
				int r = 0;
				while (r < 4)
				{
					string key = string.Join(",", from c in p.Cells
						select c.Y * 8 + c.X into c
						orderby c
						select c);
					if (seen.Add(key))
					{
						for (int y = 0; y <= 8 - p.Height; y++)
						{
							for (int x = 0; x <= 8 - p.Width; x++)
							{
								ulong mask = 0uL;
								Cell[] cells2 = p.Cells;
								for (int l = 0; l < cells2.Length; l++)
								{
									Cell c2 = cells2[l];
									mask |= (ulong)(1L << (c2.Y + y) * 8 + c2.X + x);
								}
								if ((mask & target) == mask && (mask & occupied) == 0)
								{
									Option option2 = new Option
									{
										Piece = i,
										Rotation = r,
										At = new Cell(x, y),
										Mask = mask
									};
									byPiece[i].Add(option2);
									Cell[] cells3 = p.Cells;
									for (int m = 0; m < cells3.Length; m++)
									{
										Cell c3 = cells3[m];
										byCell[(c3.Y + y) * 8 + c3.X + x].Add(option2);
									}
								}
							}
						}
					}
					r++;
					p.Rotate();
				}
			}
			List<Option> path = new List<Option>();
			int budget = 200000;
			if (!Search(occupied, assigned) || path.Count == 0)
			{
				return false;
			}
			Option next = (preferReady ? (path.Find((Option option) => option.Rotation == 0) ?? path[0]) : path[0]);
			index = next.Piece;
			origin = next.At;
			rotation = next.Rotation;
			return true;
			bool Search(ulong used, int placed)
			{
				if (--budget < 0)
				{
					return false;
				}
				if (used == target)
				{
					return placed == (1 << model.Pieces.Length) - 1;
				}
				List<Option> best = null;
				int fewest = int.MaxValue;
				for (int n = 0; n < byPiece.Length; n++)
				{
					if (fewest <= 0)
					{
						break;
					}
					if ((placed & (1 << n)) == 0)
					{
						Consider(byPiece[n], used, placed, ref best, ref fewest);
					}
				}
				for (int i2 = 0; i2 < 64; i2++)
				{
					if (fewest <= 0)
					{
						break;
					}
					if ((target & (ulong)(1L << i2)) != 0L && (used & (ulong)(1L << i2)) == 0)
					{
						Consider(byCell[i2], used, placed, ref best, ref fewest);
					}
				}
				if (fewest == 0 || best == null)
				{
					return false;
				}
				foreach (Option option3 in best)
				{
					if ((placed & (1 << option3.Piece)) == 0 && (used & option3.Mask) == 0)
					{
						path.Add(option3);
						if (Search(used | option3.Mask, placed | (1 << option3.Piece)))
						{
							return true;
						}
						path.RemoveAt(path.Count - 1);
					}
				}
				return false;
			}
		}

		private static void Consider(List<Option> candidates, ulong used, int placed, ref List<Option> best, ref int fewest)
		{
			int count = 0;
			foreach (Option candidate in candidates)
			{
				if ((placed & (1 << candidate.Piece)) == 0 && (used & candidate.Mask) == 0)
				{
					count++;
				}
			}
			if (count < fewest)
			{
				fewest = count;
				best = candidates;
			}
		}
	}
}
