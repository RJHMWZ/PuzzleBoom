using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public static class LevelFactory
	{
		public static PuzzleModel Puzzle(int level, out Cell[] solution)
		{
			if (level == 1)
			{
				solution = new Cell[2]
				{
					new Cell(2, 3),
					new Cell(3, 4)
				};
				Piece corner = Piece.FromRows("XX/X.", 0);
				IEnumerable<Cell> target = corner.Cells.Select((Cell cell) => cell + new Cell(2, 3)).Concat(new Cell[3]
				{
					new Cell(3, 4),
					new Cell(4, 4),
					new Cell(5, 4)
				});
				return new PuzzleModel(target, new Piece[2]
				{
					corner,
					Piece.FromRows("X/X/X", 1)
				});
			}
			return ReferencePuzzleGenerator.Create(level, out solution);
		}

		public static bool PuzzleHint(PuzzleModel model, out int index, out Cell origin, out int rotation)
		{
			return PuzzleSolver.TryHint(model, out index, out origin, out rotation);
		}

		public static FlipModel Flip(int level, out int par)
		{
			Piece[] pieces;
			return Flip(level, out par, out pieces);
		}

		public static FlipModel Flip(int level, out int par, out Piece[] pieces)
		{
			if (level > 10)
			{
				return ReferenceFlipGenerator.Create(level, out par, out pieces);
			}
			switch (level)
			{
			case 1:
				par = 1;
				pieces = new Piece[1] { Piece.FromRows("XXX/.X.", 3) };
				return FlipBoard("..../XXX./.X../....");
			case 2:
				par = 2;
				pieces = new Piece[1] { Piece.FromRows("XXX/.X.", 3) };
				return FlipBoard(".XXX/..X./XXX./.X..");
			case 3:
				par = 2;
				pieces = new Piece[1] { Piece.FromRows("XX/X.", 3) };
				return FlipBoard("..XX/.X../.X../....");
			case 4:
				par = 3;
				pieces = new Piece[1] { Piece.FromRows(".X./XXX", 3) };
				return FlipBoard("..X../.XXX./..X../..XX./XXX..");
			case 5:
				par = 3;
				pieces = new Piece[1] { Piece.FromRows("XX./.XX", 3) };
				return FlipBoard("XX.../X.X../X.X../.XX../.....");
			case 6:
				par = 4;
				pieces = new Piece[2]
				{
					Piece.FromRows("XX/X.", 3),
					Piece.FromRows("XXX", 4)
				};
				return FlipBoard(".XX../.X.../X.X../X.XX./.....");
			case 7:
				par = 4;
				pieces = new Piece[2]
				{
					Piece.FromRows("XXX/.X.", 3),
					Piece.FromRows("XX/.X", 4)
				};
				return FlipBoard("...../XXX../X..../X..X./.X.X.");
			case 8:
				par = 5;
				pieces = new Piece[2]
				{
					Piece.FromRows(".X./XXX", 3),
					Piece.FromRows("XX./.XX", 4)
				};
				return FlipBoard("..X.../X.X.X./.XXX.X/....XX/....X./...XXX");
			case 9:
				par = 5;
				pieces = new Piece[2]
				{
					Piece.FromRows("X../XXX", 3),
					Piece.FromRows("XX/.X/.X", 4)
				};
				return FlipBoard(".XX.../.XX.../X..X../XX..../..X.../XXX...");
			case 10:
				par = 6;
				pieces = new Piece[2]
				{
					Piece.FromRows("XXX/.X.", 3),
					Piece.FromRows("XX/.X/.X", 4)
				};
				return FlipBoard("...XX./...X.X/.XX.X./XX..X./.XXX../...X..");
			default:
				return ReferenceFlipGenerator.Create(level, out par, out pieces);
			}
		}

		private static FlipModel FlipBoard(string painting)
		{
			string[] rows = painting.Split('/');
			List<Cell> cells = new List<Cell>();
			for (int y = 0; y < rows.Length; y++)
			{
				for (int x = 0; x < rows[y].Length; x++)
				{
					if (rows[y][x] == 'X')
					{
						cells.Add(new Cell(x, y));
					}
				}
			}
			return new FlipModel(rows[0].Length, rows.Length, cells);
		}

		public static bool FlipHint(FlipModel board, Piece stamp, out StampMove result)
		{
			return ReferenceFlipGenerator.Hint(board, new Piece[1] { stamp }, out result);
		}

		public static bool FlipHint(FlipModel board, Piece[] stamps, out StampMove result)
		{
			return ReferenceFlipGenerator.Hint(board, stamps, out result);
		}

		public static bool FlipHint(FlipModel board, Piece[] stamps, out StampMove result, out int movesRequired)
		{
			return ReferenceFlipGenerator.Hint(board, stamps, out result, out movesRequired);
		}
	}
}
