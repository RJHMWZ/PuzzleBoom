using System;
using System.Collections.Generic;
using System.Linq;

namespace Bluzzle.Game
{
	public sealed class BoardModel
	{
		private Tile[,] tiles;

		private int nextPiece = 1;

		private static readonly Cell[] Neighbours = new Cell[4]
		{
			new Cell(-1, 0),
			new Cell(1, 0),
			new Cell(0, -1),
			new Cell(0, 1)
		};

		public int Width => tiles.GetLength(0);

		public int Height => tiles.GetLength(1);

		public Tile this[int x, int y] => tiles[x, y];

		public int Count
		{
			get
			{
				int i = 0;
				Tile[,] array = tiles;
				int upperBound = array.GetUpperBound(0);
				int upperBound2 = array.GetUpperBound(1);
				for (int j = array.GetLowerBound(0); j <= upperBound; j++)
				{
					for (int k = array.GetLowerBound(1); k <= upperBound2; k++)
					{
						Tile t = array[j, k];
						if (t.Occupied)
						{
							i++;
						}
					}
				}
				return i;
			}
		}

		public BoardModel(int width, int height)
		{
			if (width < 1 || height < 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			tiles = new Tile[width, height];
		}

		public bool Contains(Cell c)
		{
			return c.X >= 0 && c.Y >= 0 && c.X < Width && c.Y < Height;
		}

		public bool CanPlace(Piece piece, Cell origin)
		{
			if (piece == null)
			{
				return false;
			}
			Cell[] cells = piece.Cells;
			foreach (Cell offset in cells)
			{
				Cell c = origin + offset;
				if (!Contains(c) || tiles[c.X, c.Y].Occupied)
				{
					return false;
				}
			}
			return true;
		}

		public bool Fits(Piece piece, int rotations = 0)
		{
			if (piece == null)
			{
				return false;
			}
			int minX = piece.Cells[0].X;
			int minY = piece.Cells[0].Y;
			int maxX = minX;
			int maxY = minY;
			Cell[] cells = piece.Cells;
			for (int i = 0; i < cells.Length; i++)
			{
				Cell c = cells[i];
				minX = Math.Min(minX, c.X);
				minY = Math.Min(minY, c.Y);
				maxX = Math.Max(maxX, c.X);
				maxY = Math.Max(maxY, c.Y);
			}
			int pieceWidth = maxX - minX + 1;
			int pieceHeight = maxY - minY + 1;
			int turns = Math.Min(3, Math.Max(0, rotations)) + 1;
			for (int r = 0; r < turns; r++)
			{
				int w = (((r & 1) == 0) ? pieceWidth : pieceHeight);
				int h = (((r & 1) == 0) ? pieceHeight : pieceWidth);
				for (int y = 0; y <= Height - h; y++)
				{
					for (int x = 0; x <= Width - w; x++)
					{
						bool fits = true;
						Cell[] cells2 = piece.Cells;
						for (int j = 0; j < cells2.Length; j++)
						{
							Cell c2 = cells2[j];
							int px = c2.X - minX;
							int py = c2.Y - minY;
							int cx = px;
							int cy = py;
							switch (r)
							{
							case 1:
								cx = pieceHeight - 1 - py;
								cy = px;
								break;
							case 2:
								cx = pieceWidth - 1 - px;
								cy = pieceHeight - 1 - py;
								break;
							case 3:
								cx = py;
								cy = pieceWidth - 1 - px;
								break;
							}
							if (tiles[x + cx, y + cy].Occupied)
							{
								fits = false;
								break;
							}
						}
						if (fits)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public HashSet<Cell> Preview(Piece piece, Cell origin)
		{
			if (!CanPlace(piece, origin))
			{
				return new HashSet<Cell>();
			}
			Cell[] cells = piece.Cells;
			foreach (Cell offset in cells)
			{
				Cell c = offset + origin;
				tiles[c.X, c.Y] = new Tile(piece.Color, -1);
			}
			try
			{
				int lines;
				int groups;
				return ResolveLines(out lines, out groups);
			}
			finally
			{
				Cell[] cells2 = piece.Cells;
				foreach (Cell offset2 in cells2)
				{
					Cell c2 = offset2 + origin;
					tiles[c2.X, c2.Y] = default(Tile);
				}
			}
		}

		public HashSet<Cell> PreviewLines(Piece piece, Cell origin)
		{
			HashSet<Cell> cells = new HashSet<Cell>();
			PreviewLines(piece, origin, cells);
			return cells;
		}

		public void PreviewLines(Piece piece, Cell origin, HashSet<Cell> cells)
		{
			cells.Clear();
			if (!CanPlace(piece, origin))
			{
				return;
			}
			Cell[] cells2 = piece.Cells;
			foreach (Cell offset in cells2)
			{
				Cell c = origin + offset;
				tiles[c.X, c.Y] = new Tile(piece.Color, -1);
			}
			try
			{
				CompletedLines(out var _, cells);
			}
			finally
			{
				Cell[] cells3 = piece.Cells;
				foreach (Cell offset2 in cells3)
				{
					Cell c2 = origin + offset2;
					tiles[c2.X, c2.Y] = default(Tile);
				}
			}
		}

		private HashSet<Cell> CompletedLines(out int lines, HashSet<Cell> buffer = null, Placement placement = null)
		{
			HashSet<Cell> clear = buffer ?? new HashSet<Cell>();
			lines = 0;
			for (int y3 = 0; y3 < Height; y3++)
			{
				bool full = true;
				for (int x2 = 0; x2 < Width; x2++)
				{
					if (!tiles[x2, y3].Occupied)
					{
						full = false;
						break;
					}
				}
				if (full)
				{
					placement?.FullRows.Add(y3);
					lines++;
					for (int x = 0; x < Width; x++)
					{
						clear.Add(new Cell(x, y3));
					}
				}
			}
			for (int x3 = 0; x3 < Width; x3++)
			{
				bool full2 = true;
				for (int y2 = 0; y2 < Height; y2++)
				{
					if (!tiles[x3, y2].Occupied)
					{
						full2 = false;
						break;
					}
				}
				if (full2)
				{
					placement?.FullColumns.Add(x3);
					lines++;
					for (int y = 0; y < Height; y++)
					{
						clear.Add(new Cell(x3, y));
					}
				}
			}
			return clear;
		}

		public Placement Place(Piece piece, Cell origin, float time, int previousCombo, int lineValue = 10)
		{
			if (!CanPlace(piece, origin))
			{
				return null;
			}
			Placement result = new Placement();
			int id = nextPiece++;
			Cell[] cells = piece.Cells;
			foreach (Cell offset in cells)
			{
				Cell c = origin + offset;
				tiles[c.X, c.Y] = new Tile(piece.Color, id);
				result.Placed.Add(c);
			}
			int lines;
			int groups;
			int bondCells;
			HashSet<Cell> cleared = ResolveLines(out lines, out groups, out bondCells, result);
			result.Lines = lines;
			result.Groups = groups;
			result.BondCells = bondCells;
			result.Combo = ((lines > 0) ? (previousCombo + 1) : 0);
			foreach (Cell c2 in cleared)
			{
				Tile tile = tiles[c2.X, c2.Y];
				if (tile.Stone && tile.StoneHits > 1)
				{
					tiles[c2.X, c2.Y] = new Tile(tile.Color, tile.PieceId, tile.StoneHits - 1);
					result.Damaged.Add(c2);
					continue;
				}
				result.Cleared.Add(c2);
				result.Removed.Add(c2, tile);
				if (tile.GoldUntil > time)
				{
					result.Gold++;
				}
				tiles[c2.X, c2.Y] = default(Tile);
			}
			result.AllClear = lines > 0 && Count == 0;
			result.SymmetryPoints = SymmetryPoints();
			result.Points = piece.Cells.Length + lines * lineValue;
			return result;
		}

		private int SymmetryPoints()
		{
			int count = Count;
			if (count < 12)
			{
				return 0;
			}
			int matches = 0;
			bool colorMatch = true;
			for (int symmetry = 0; symmetry < 7; symmetry++)
			{
				if (Width != Height && (symmetry == 0 || symmetry == 2 || symmetry == 5 || symmetry == 6))
				{
					continue;
				}
				bool shape = true;
				bool colors = true;
				for (int y = 0; y < Height && shape; y++)
				{
					for (int x = 0; x < Width; x++)
					{
						int nx = x;
						int ny = y;
						switch (symmetry)
						{
						case 0:
							nx = Width - 1 - y;
							ny = x;
							break;
						case 1:
							nx = Width - 1 - x;
							ny = Height - 1 - y;
							break;
						case 2:
							nx = y;
							ny = Height - 1 - x;
							break;
						case 3:
							nx = Width - 1 - x;
							break;
						case 4:
							ny = Height - 1 - y;
							break;
						case 5:
							nx = y;
							ny = x;
							break;
						case 6:
							nx = Width - 1 - y;
							ny = Height - 1 - x;
							break;
						}
						Tile a = tiles[x, y];
						Tile b = tiles[nx, ny];
						if (a.Occupied != b.Occupied)
						{
							shape = false;
							break;
						}
						if (a.Occupied && (a.Color != b.Color || a.StoneHits != b.StoneHits))
						{
							colors = false;
						}
					}
				}
				if (shape)
				{
					matches++;
					colorMatch = colorMatch && colors;
				}
			}
			return count * matches * 2 * ((!colorMatch) ? 1 : 2);
		}

		private HashSet<Cell> ResolveLines(out int lines, out int groups)
		{
			int bondCells;
			return ResolveLines(out lines, out groups, out bondCells);
		}

		private HashSet<Cell> ResolveLines(out int lines, out int groups, out int bondCells, Placement placement = null)
		{
			HashSet<Cell> clear = CompletedLines(out lines, null, placement);
			groups = (bondCells = 0);
			if (clear.Count == 0)
			{
				return clear;
			}
			HashSet<Cell> visited = new HashSet<Cell>();
			HashSet<Cell> extra = new HashSet<Cell>();
			for (int y = 0; y < Height; y++)
			{
				for (int x = 0; x < Width; x++)
				{
					Cell start = new Cell(x, y);
					Tile tile = tiles[x, y];
					if (!tile.Occupied || tile.Stone || !visited.Add(start))
					{
						continue;
					}
					Queue<Cell> queue = new Queue<Cell>();
					List<Cell> group = new List<Cell>();
					HashSet<int> ids = new HashSet<int>();
					bool touched = false;
					queue.Enqueue(start);
					while (queue.Count > 0)
					{
						Cell c2 = queue.Dequeue();
						group.Add(c2);
						ids.Add(tiles[c2.X, c2.Y].PieceId);
						touched |= clear.Contains(c2);
						Cell[] neighbours = Neighbours;
						foreach (Cell d in neighbours)
						{
							Cell i = c2 + d;
							if (Contains(i) && tiles[i.X, i.Y].Occupied && !tiles[i.X, i.Y].Stone && tiles[i.X, i.Y].Color == tile.Color && visited.Add(i))
							{
								queue.Enqueue(i);
							}
						}
					}
					if (!touched || ids.Count < 2)
					{
						continue;
					}
					groups++;
					foreach (Cell c3 in group)
					{
						extra.Add(c3);
					}
				}
			}
			bondCells = extra.Count((Cell c) => !clear.Contains(c));
			clear.UnionWith(extra);
			return clear;
		}

		public void SetGold(Cell c, float expires)
		{
			if (!Contains(c) || !tiles[c.X, c.Y].Occupied || tiles[c.X, c.Y].Stone)
			{
				return;
			}
			for (int y = 0; y < Height; y++)
			{
				for (int x = 0; x < Width; x++)
				{
					Tile old = tiles[x, y];
					if (old.GoldUntil > 0f)
					{
						tiles[x, y] = new Tile(old.Color, old.PieceId, old.StoneHits);
					}
				}
			}
			Tile t = tiles[c.X, c.Y];
			tiles[c.X, c.Y] = new Tile(t.Color, t.PieceId, 0, expires);
		}

		public void AddStone(Cell c, int hits)
		{
			if (Contains(c) && !tiles[c.X, c.Y].Occupied)
			{
				tiles[c.X, c.Y] = new Tile(7, nextPiece++, Math.Max(1, hits));
			}
		}

		public void RestoreCell(Cell c, Tile tile)
		{
			if (!Contains(c))
			{
				throw new ArgumentOutOfRangeException();
			}
			tiles[c.X, c.Y] = tile;
			nextPiece = Math.Max(nextPiece, tile.PieceId + 1);
		}

		public bool Rise(int gap, int color)
		{
			bool overflow = false;
			for (int x = 0; x < Width; x++)
			{
				if (tiles[x, 0].Occupied)
				{
					overflow = true;
				}
			}
			for (int y = 0; y < Height - 1; y++)
			{
				for (int x2 = 0; x2 < Width; x2++)
				{
					tiles[x2, y] = tiles[x2, y + 1];
				}
			}
			int id = nextPiece++;
			for (int x3 = 0; x3 < Width; x3++)
			{
				tiles[x3, Height - 1] = ((x3 == gap) ? default(Tile) : new Tile(color, id));
			}
			return overflow;
		}

		public void ShiftUp()
		{
			for (int y = 0; y < Height - 1; y++)
			{
				for (int x = 0; x < Width; x++)
				{
					tiles[x, y] = tiles[x, y + 1];
				}
			}
			for (int x2 = 0; x2 < Width; x2++)
			{
				tiles[x2, Height - 1] = default(Tile);
			}
		}

		public void FillRisingCell(int x, int color)
		{
			if (x >= 0 && x < Width)
			{
				tiles[x, Height - 1] = new Tile(color, nextPiece++);
			}
		}

		public void Expand(int width, int height)
		{
			if (width < Width || height < Height)
			{
				throw new ArgumentException("Board growth cannot discard cells");
			}
			Tile[,] expanded = new Tile[width, height];
			int dx = (width - Width) / 2;
			int dy = (height - Height) / 2;
			for (int y = 0; y < Height; y++)
			{
				for (int x = 0; x < Width; x++)
				{
					expanded[x + dx, y + dy] = tiles[x, y];
				}
			}
			tiles = expanded;
		}
	}
}
