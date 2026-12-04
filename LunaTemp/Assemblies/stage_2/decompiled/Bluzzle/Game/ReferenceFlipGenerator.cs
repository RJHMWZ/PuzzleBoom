using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public static class ReferenceFlipGenerator
	{
		private sealed class Move
		{
			public int Slot;

			public Cell At;

			public ulong Mask;
		}

		private sealed class Level
		{
			public int Size;

			public int Par;

			public ulong Lit;

			public Piece[] Pieces;
		}

		private struct MoveSet
		{
			public ulong Low;

			public ulong High;

			public int Weight => PopCount(Low) + PopCount(High);

			public bool Contains(int index)
			{
				return (index < 64) ? ((Low & (ulong)(1L << index)) != 0) : ((High & (ulong)(1L << index - 64)) != 0);
			}

			public void Add(int index)
			{
				if (index < 64)
				{
					Low |= (ulong)(1L << index);
				}
				else
				{
					High |= (ulong)(1L << index - 64);
				}
			}

			public void Toggle(MoveSet other)
			{
				Low ^= other.Low;
				High ^= other.High;
			}
		}

		private static readonly Dictionary<int, Level> cache = new Dictionary<int, Level>();

		private static readonly int[] roots = new int[8] { 1, 3, 9, 13, 29, 17, 33, 11 };

		public static FlipModel Create(int level, out int par, out Piece[] pieces)
		{
			level = Math.Max(1, level);
			if (!cache.TryGetValue(level, out var data))
			{
				data = new Level
				{
					Size = ((level < 4) ? 4 : ((level < 8) ? 5 : ((level < 13) ? 6 : ((level < 19) ? 7 : 8))))
				};
				ulong seed = (ulong)(level * -7046029254386353131L + 61723185169L);
				ReferenceRandom random = new ReferenceRandom(seed);
				List<int> chosen = new List<int>();
				int slots = ((level < 6) ? 1 : 2);
				while (chosen.Count < slots)
				{
					int pick = random.Range(roots.Length);
					if (!chosen.Contains(pick))
					{
						chosen.Add(pick);
					}
				}
				data.Pieces = new Piece[slots];
				for (int slot = 0; slot < slots; slot++)
				{
					int id = roots[chosen[slot]];
					int turns = random.Range(4);
					for (int r = 0; r < turns; r++)
					{
						id = ReferenceShapes.Next[id];
					}
					data.Pieces[slot] = ReferenceShapes.Create(id, (slot == 0) ? 3 : 4);
				}
				List<Move> moves = Moves(data.Size, data.Pieces);
				int scramble = Math.Max(1, Math.Min(moves.Count / 3, 2 + level / 2));
				int minimum = Math.Max(2, 2 * scramble / 3);
				for (int attempt = 0; attempt < 60; attempt++)
				{
					ulong lit = 0uL;
					for (int j = 0; j < scramble; j++)
					{
						lit ^= moves[random.Range(moves.Count)].Mask;
					}
					if (PopCount(lit) >= 3 && TrySolve(moves, lit, data.Size * data.Size, out var solution))
					{
						data.Lit = lit;
						data.Par = solution.Weight;
						if (data.Par >= minimum)
						{
							break;
						}
					}
				}
				if (data.Lit == 0)
				{
					throw new InvalidOperationException("Reference Flip generation failed for level " + level);
				}
				cache[level] = data;
			}
			par = data.Par;
			pieces = data.Pieces.Select((Piece p) => p.Copy()).ToArray();
			List<Cell> cells = new List<Cell>();
			for (int i = 0; i < data.Size * data.Size; i++)
			{
				if ((data.Lit & (ulong)(1L << i)) != 0)
				{
					cells.Add(new Cell(i % data.Size, i / data.Size));
				}
			}
			return new FlipModel(data.Size, data.Size, cells);
		}

		private static List<Move> Moves(int size, Piece[] pieces)
		{
			List<Move> moves = new List<Move>();
			for (int slot = 0; slot < pieces.Length; slot++)
			{
				Piece p = pieces[slot];
				for (int y = 0; y <= size - p.Height; y++)
				{
					for (int x = 0; x <= size - p.Width; x++)
					{
						ulong mask = 0uL;
						Cell[] cells = p.Cells;
						for (int i = 0; i < cells.Length; i++)
						{
							Cell c = cells[i];
							mask |= (ulong)(1L << (y + c.Y) * size + x + c.X);
						}
						moves.Add(new Move
						{
							Slot = slot,
							At = new Cell(x, y),
							Mask = mask
						});
					}
				}
			}
			return moves;
		}

		public static bool Hint(FlipModel board, Piece[] pieces, out StampMove result)
		{
			int movesRequired;
			return Hint(board, pieces, out result, out movesRequired);
		}

		public static bool Hint(FlipModel board, Piece[] pieces, out StampMove result, out int movesRequired)
		{
			List<Move> moves = Moves(board.Width, pieces);
			ulong target = 0uL;
			for (int y = 0; y < board.Height; y++)
			{
				for (int x = 0; x < board.Width; x++)
				{
					if (board[x, y])
					{
						target |= (ulong)(1L << y * board.Width + x);
					}
				}
			}
			result = default(StampMove);
			movesRequired = 0;
			if (!TrySolve(moves, target, board.Width * board.Height, out var solution))
			{
				return false;
			}
			movesRequired = solution.Weight;
			int best = int.MaxValue;
			for (int i = 0; i < moves.Count; i++)
			{
				if (solution.Contains(i))
				{
					int remaining = PopCount(target ^ moves[i].Mask);
					if (remaining < best)
					{
						best = remaining;
						result = new StampMove(moves[i].At, 0, moves[i].Slot);
					}
				}
			}
			return best != int.MaxValue;
		}

		private static int PopCount(ulong value)
		{
			value -= (value >> 1) & 0x5555555555555555L;
			value = (value & 0x3333333333333333L) + ((value >> 2) & 0x3333333333333333L);
			return (int)(((value + (value >> 4)) & 0xF0F0F0F0F0F0F0FL) * 72340172838076673L >> 56);
		}

		private static bool TrySolve(List<Move> moves, ulong target, int cells, out MoveSet best)
		{
			best = default(MoveSet);
			int variables = moves.Count;
			if (variables > 128)
			{
				return false;
			}
			MoveSet[] matrix = new MoveSet[cells];
			bool[] rightSide = new bool[cells];
			List<int> pivots = new List<int>();
			for (int row4 = 0; row4 < cells; row4++)
			{
				ulong bit = (ulong)(1L << row4);
				for (int col = 0; col < variables; col++)
				{
					if ((moves[col].Mask & bit) != 0)
					{
						matrix[row4].Add(col);
					}
				}
				rightSide[row4] = (target & bit) != 0;
			}
			int rank = 0;
			for (int col3 = 0; col3 < variables; col3++)
			{
				if (rank >= cells)
				{
					break;
				}
				int found;
				for (found = rank; found < cells && !matrix[found].Contains(col3); found++)
				{
				}
				if (found == cells)
				{
					continue;
				}
				MoveSet rowSwap = matrix[rank];
				matrix[rank] = matrix[found];
				matrix[found] = rowSwap;
				bool rhsSwap = rightSide[rank];
				rightSide[rank] = rightSide[found];
				rightSide[found] = rhsSwap;
				for (int row3 = 0; row3 < cells; row3++)
				{
					if (row3 != rank && matrix[row3].Contains(col3))
					{
						matrix[row3].Toggle(matrix[rank]);
						rightSide[row3] ^= rightSide[rank];
					}
				}
				pivots.Add(col3);
				rank++;
			}
			for (int row2 = rank; row2 < cells; row2++)
			{
				if (rightSide[row2])
				{
					return false;
				}
			}
			MoveSet particular = default(MoveSet);
			for (int k = 0; k < rank; k++)
			{
				if (rightSide[k])
				{
					particular.Add(pivots[k]);
				}
			}
			List<MoveSet> basis = new List<MoveSet>();
			for (int col2 = 0; col2 < variables; col2++)
			{
				if (pivots.Contains(col2))
				{
					continue;
				}
				MoveSet vector = default(MoveSet);
				vector.Add(col2);
				for (int row = 0; row < rank; row++)
				{
					if (matrix[row].Contains(col2))
					{
						vector.Add(pivots[row]);
					}
				}
				basis.Add(vector);
			}
			best = particular;
			int weight = best.Weight;
			if (basis.Count <= 20)
			{
				MoveSet candidate2 = particular;
				int previous = 0;
				for (int j = 1; j < 1 << basis.Count; j++)
				{
					int gray = j ^ (j >> 1);
					int change = gray ^ previous;
					int index;
					for (index = 0; (change & (1 << index)) == 0; index++)
					{
					}
					candidate2.Toggle(basis[index]);
					int candidateWeight2 = candidate2.Weight;
					if (candidateWeight2 < weight)
					{
						best = candidate2;
						weight = candidateWeight2;
					}
					previous = gray;
				}
			}
			else
			{
				ReferenceRandom random = new ReferenceRandom(1uL);
				for (int i = 0; i < 20000; i++)
				{
					MoveSet candidate = particular;
					for (int l = 0; l < basis.Count; l++)
					{
						if (random.Next() >> 40 < 8388608)
						{
							candidate.Toggle(basis[l]);
						}
					}
					int candidateWeight = candidate.Weight;
					if (candidateWeight < weight)
					{
						best = candidate;
						weight = candidateWeight;
					}
				}
			}
			return true;
		}
	}
}
