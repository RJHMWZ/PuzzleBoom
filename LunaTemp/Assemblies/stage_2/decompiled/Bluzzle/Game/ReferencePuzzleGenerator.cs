using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public static class ReferencePuzzleGenerator
	{
		private sealed class Option
		{
			public int Piece;

			public int Variant;

			public Cell At;

			public ulong Mask;
		}

		private static readonly Dictionary<int, (PuzzleModel Model, Cell[] Solution)> cache = new Dictionary<int, (PuzzleModel, Cell[])>();

		private static readonly int[] campaignPieceCounts = new int[10] { 2, 3, 4, 4, 5, 5, 6, 6, 7, 8 };

		private static readonly int[] campaignTurns = new int[10] { 0, 1, 2, 2, 3, 4, 5, 6, 7, 8 };

		public static PuzzleModel Create(int level, out Cell[] solution)
		{
			level = Math.Max(1, level);
			if (cache.TryGetValue(level, out var cached))
			{
				solution = (Cell[])cached.Item2.Clone();
				return new PuzzleModel(cached.Item1.Target, cached.Item1.Pieces.Select((Piece p) => p.Copy()).ToArray());
			}
			ulong seed = ReferenceRandom.Mix((ulong)((long)level * 7919L + -7046029254386353114L));
			ReferenceRandom random = new ReferenceRandom(seed);
			bool campaign = level <= 10;
			int count = (campaign ? campaignPieceCounts[level - 1] : (3 + Math.Min(5, (level - 1) / 3)));
			int requiredTurns = (campaign ? campaignTurns[level - 1] : 0);
			for (int attempt = 0; attempt < 1000; attempt++)
			{
				List<int> available = new List<int>(ReferenceShapes.PuzzleRoots);
				List<int> selected = new List<int>();
				ulong target = 0uL;
				bool complete = true;
				for (int j = 0; j < count; j++)
				{
					bool placed = false;
					for (int retry = 0; retry < 80; retry++)
					{
						int rootIndex = random.Range(available.Count);
						int root2 = available[rootIndex];
						int[] rotations = ReferenceShapes.Orientations(root2);
						int variant = rotations[random.Range(rotations.Length)];
						Piece shape = ReferenceShapes.Create(variant, 0);
						int x = random.Range(9 - shape.Width);
						int y = random.Range(9 - shape.Height);
						ulong mask = Mask(shape, x, y);
						if ((target & mask) == 0 && (target == 0L || shape.Cells.Any((Cell c) => Touches(target, c.X + x, c.Y + y))))
						{
							target |= mask;
							selected.Add(root2);
							available.RemoveAt(rootIndex);
							placed = true;
							break;
						}
					}
					if (!placed)
					{
						complete = false;
						break;
					}
				}
				if (complete && selected.Sum((int root) => ReferenceShapes.Orientations(root).Length - 1) >= requiredTurns && CountSolutions(target, selected, out var placements) == 1)
				{
					for (int i = placements.Length - 1; i > 0; i--)
					{
						int k = random.Range(i + 1);
						Option swap = placements[i];
						placements[i] = placements[k];
						placements[k] = swap;
					}
					Piece[] pieces = BuildTray(placements, selected, requiredTurns, campaign, seed);
					solution = placements.Select((Option placement) => placement.At).ToArray();
					PuzzleModel model = new PuzzleModel(Cells(target), pieces);
					cache[level] = (new PuzzleModel(model.Target, pieces.Select((Piece p) => p.Copy()).ToArray()), (Cell[])solution.Clone());
					return model;
				}
			}
			throw new InvalidOperationException("Reference puzzle generation exhausted its 1000 attempts for level " + level);
		}

		private static Piece[] BuildTray(Option[] placements, List<int> roots, int requiredTurns, bool campaign, ulong seed)
		{
			Piece[] pieces = new Piece[placements.Length];
			int[] periods = placements.Select((Option option) => ReferenceShapes.Orientations(option.Variant).Length).ToArray();
			int[] turns = new int[pieces.Length];
			for (int round = 1; round <= 3; round++)
			{
				if (requiredTurns <= 0)
				{
					break;
				}
				for (int j = 0; j < pieces.Length; j++)
				{
					if (requiredTurns <= 0)
					{
						break;
					}
					if (periods[j] > round)
					{
						turns[j]++;
						requiredTurns--;
					}
				}
			}
			ReferenceRandom random = new ReferenceRandom(seed ^ 0x7A11);
			for (int i = 0; i < pieces.Length; i++)
			{
				int variant = (campaign ? placements[i].Variant : roots[placements[i].Piece]);
				int offset = (campaign ? ((periods[i] - turns[i]) % periods[i]) : random.Range(periods[i]));
				for (int rotation = 0; rotation < offset; rotation++)
				{
					variant = ReferenceShapes.Next[variant];
				}
				pieces[i] = ReferenceShapes.Create(variant, i % 7);
			}
			return pieces;
		}

		private static IEnumerable<Cell> Cells(ulong mask)
		{
			for (int i = 0; i < 64; i++)
			{
				if ((mask & (ulong)(1L << i)) != 0)
				{
					yield return new Cell(i % 8, i / 8);
				}
			}
		}

		private static bool Touches(ulong mask, int x, int y)
		{
			return (x > 0 && (mask & (ulong)(1L << y * 8 + x - 1)) != 0L) || (x < 7 && (mask & (ulong)(1L << y * 8 + x + 1)) != 0L) || (y > 0 && (mask & (ulong)(1L << (y - 1) * 8 + x)) != 0L) || (y < 7 && (mask & (ulong)(1L << (y + 1) * 8 + x)) != 0);
		}

		private static ulong Mask(Piece shape, int x, int y)
		{
			ulong mask = 0uL;
			Cell[] cells = shape.Cells;
			for (int i = 0; i < cells.Length; i++)
			{
				Cell cell = cells[i];
				mask |= (ulong)(1L << (y + cell.Y) * 8 + x + cell.X);
			}
			return mask;
		}

		private static int CountSolutions(ulong target, List<int> pieces, out Option[] solution)
		{
			List<Option>[] byCell = new List<Option>[64];
			List<Option>[] byPiece = new List<Option>[pieces.Count];
			for (int j = 0; j < 64; j++)
			{
				byCell[j] = new List<Option>();
			}
			for (int i = 0; i < pieces.Count; i++)
			{
				byPiece[i] = new List<Option>();
				int[] array = ReferenceShapes.Orientations(pieces[i]);
				foreach (int variant in array)
				{
					Piece shape = ReferenceShapes.Create(variant, 0);
					for (int y = 0; y <= 8 - shape.Height; y++)
					{
						for (int x = 0; x <= 8 - shape.Width; x++)
						{
							ulong mask = Mask(shape, x, y);
							if ((mask & target) == mask)
							{
								Option option = new Option
								{
									Piece = i,
									Variant = variant,
									At = new Cell(x, y),
									Mask = mask
								};
								byPiece[i].Add(option);
								Cell[] cells = shape.Cells;
								for (int l = 0; l < cells.Length; l++)
								{
									Cell c = cells[l];
									byCell[(y + c.Y) * 8 + x + c.X].Add(option);
								}
							}
						}
					}
				}
			}
			int found = 0;
			Option[] positions = new Option[pieces.Count];
			Option[] first = null;
			Search(0uL, 0);
			solution = first ?? new Option[0];
			return found;
			void Search(ulong used, int usedPieces)
			{
				if (found < 2)
				{
					if (used == target)
					{
						if (usedPieces == (1 << pieces.Count) - 1)
						{
							found++;
							if (first == null)
							{
								first = (Option[])positions.Clone();
							}
						}
					}
					else
					{
						List<Option> best = null;
						int fewest = int.MaxValue;
						for (int m = 0; m < pieces.Count; m++)
						{
							if ((usedPieces & (1 << m)) == 0)
							{
								Consider(byPiece[m], used, usedPieces, ref best, ref fewest);
							}
						}
						for (int n = 0; n < 64; n++)
						{
							if (fewest <= 0)
							{
								break;
							}
							if ((target & (ulong)(1L << n)) != 0L && (used & (ulong)(1L << n)) == 0)
							{
								Consider(byCell[n], used, usedPieces, ref best, ref fewest);
							}
						}
						if (fewest != 0 && best != null)
						{
							foreach (Option option2 in best)
							{
								if ((usedPieces & (1 << option2.Piece)) == 0 && (used & option2.Mask) == 0)
								{
									positions[option2.Piece] = option2;
									Search(used | option2.Mask, usedPieces | (1 << option2.Piece));
									if (found >= 2)
									{
										break;
									}
								}
							}
						}
					}
				}
			}
		}

		private static void Consider(List<Option> candidates, ulong used, int usedPieces, ref List<Option> best, ref int fewest)
		{
			int legal = 0;
			foreach (Option candidate in candidates)
			{
				if ((usedPieces & (1 << candidate.Piece)) == 0 && (used & candidate.Mask) == 0)
				{
					legal++;
				}
			}
			if (legal < fewest)
			{
				fewest = legal;
				best = candidates;
			}
		}
	}
}
