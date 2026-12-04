using System.Collections.Generic;

namespace Bluzzle.Game
{
	public static class ReferenceShapes
	{
		public static readonly int[] PuzzleRoots = new int[14]
		{
			1, 3, 5, 7, 9, 10, 11, 13, 17, 21,
			25, 29, 33, 35
		};

		public static readonly int[] Next = new int[37]
		{
			0, 2, 1, 4, 3, 6, 5, 8, 7, 9,
			10, 12, 11, 14, 15, 16, 13, 18, 19, 20,
			17, 22, 23, 24, 21, 26, 27, 28, 25, 30,
			31, 32, 29, 34, 33, 36, 35
		};

		private static readonly Cell[][] cells = new Cell[37][]
		{
			new Cell[1]
			{
				new Cell(0, 0)
			},
			new Cell[2]
			{
				new Cell(0, 0),
				new Cell(1, 0)
			},
			new Cell[2]
			{
				new Cell(0, 0),
				new Cell(0, 1)
			},
			new Cell[3]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0)
			},
			new Cell[3]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(0, 2)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(3, 0)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(0, 2),
				new Cell(0, 3)
			},
			new Cell[5]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(3, 0),
				new Cell(4, 0)
			},
			new Cell[5]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(0, 2),
				new Cell(0, 3),
				new Cell(0, 4)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1)
			},
			new Cell[9]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(2, 1),
				new Cell(0, 2),
				new Cell(1, 2),
				new Cell(2, 2)
			},
			new Cell[6]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(2, 1)
			},
			new Cell[6]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(0, 2),
				new Cell(1, 2)
			},
			new Cell[3]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(0, 1)
			},
			new Cell[3]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(1, 1)
			},
			new Cell[3]
			{
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1)
			},
			new Cell[3]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(1, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(2, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(0, 2)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(2, 1)
			},
			new Cell[4]
			{
				new Cell(1, 0),
				new Cell(1, 1),
				new Cell(0, 2),
				new Cell(1, 2)
			},
			new Cell[4]
			{
				new Cell(2, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(2, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(0, 2),
				new Cell(1, 2)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(0, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(1, 1),
				new Cell(1, 2)
			},
			new Cell[5]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(0, 2),
				new Cell(1, 2),
				new Cell(2, 2)
			},
			new Cell[5]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(0, 1),
				new Cell(0, 2)
			},
			new Cell[5]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(2, 1),
				new Cell(2, 2)
			},
			new Cell[5]
			{
				new Cell(2, 0),
				new Cell(2, 1),
				new Cell(0, 2),
				new Cell(1, 2),
				new Cell(2, 2)
			},
			new Cell[4]
			{
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(2, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(0, 2)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(1, 1)
			},
			new Cell[4]
			{
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(1, 2)
			},
			new Cell[4]
			{
				new Cell(1, 0),
				new Cell(2, 0),
				new Cell(0, 1),
				new Cell(1, 1)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(1, 2)
			},
			new Cell[4]
			{
				new Cell(0, 0),
				new Cell(1, 0),
				new Cell(1, 1),
				new Cell(2, 1)
			},
			new Cell[4]
			{
				new Cell(1, 0),
				new Cell(0, 1),
				new Cell(1, 1),
				new Cell(0, 2)
			}
		};

		public static Piece Create(int index, int color)
		{
			return new Piece(cells[index], color);
		}

		public static int[] Orientations(int index)
		{
			List<int> result = new List<int>();
			int next = index;
			do
			{
				result.Add(next);
				next = Next[next];
			}
			while (next != index);
			return result.ToArray();
		}
	}
}
