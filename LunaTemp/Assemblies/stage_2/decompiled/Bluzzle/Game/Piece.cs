using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public sealed class Piece
	{
		public Cell[] Cells { get; private set; }

		public int Color { get; }

		public int Width
		{
			get
			{
				int max = Cells[0].X;
				for (int i = 1; i < Cells.Length; i++)
				{
					max = Math.Max(max, Cells[i].X);
				}
				return max + 1;
			}
		}

		public int Height
		{
			get
			{
				int max = Cells[0].Y;
				for (int i = 1; i < Cells.Length; i++)
				{
					max = Math.Max(max, Cells[i].Y);
				}
				return max + 1;
			}
		}

		public Piece(IEnumerable<Cell> cells, int color)
		{
			Cell[] points = cells.Distinct().ToArray();
			if (points.Length == 0)
			{
				throw new ArgumentException("A piece must contain cells");
			}
			int x = points.Min((Cell c) => c.X);
			int y = points.Min((Cell c) => c.Y);
			Cells = points.Select((Cell c) => new Cell(c.X - x, c.Y - y)).ToArray();
			Color = color;
		}

		public void Rotate()
		{
			int height = Height;
			Cell[] rotated = new Cell[Cells.Length];
			for (int i = 0; i < rotated.Length; i++)
			{
				Cell c = Cells[i];
				rotated[i] = new Cell(height - 1 - c.Y, c.X);
			}
			Cells = rotated;
		}

		public Piece Copy()
		{
			return new Piece(Cells, Color);
		}

		public static Piece FromRows(string rows, int color)
		{
			List<Cell> cells = new List<Cell>();
			string[] lines = rows.Split('/');
			for (int y = 0; y < lines.Length; y++)
			{
				for (int x = 0; x < lines[y].Length; x++)
				{
					if (lines[y][x] == 'X')
					{
						cells.Add(new Cell(x, y));
					}
				}
			}
			return new Piece(cells, color);
		}
	}
}
