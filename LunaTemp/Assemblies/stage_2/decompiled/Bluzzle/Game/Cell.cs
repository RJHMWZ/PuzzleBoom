using System;
using System.Runtime.CompilerServices;

namespace Bluzzle.Game
{
	
	public struct Cell : IEquatable<Cell>
	{
		public readonly int X;

		public readonly int Y;

		public Cell(int x, int y)
		{
			X = x;
			Y = y;
		}

		public bool Equals(Cell c)
		{
			return X == c.X && Y == c.Y;
		}

		public override bool Equals(object value)
		{
			return value is Cell c && Equals(c);
		}

		public override int GetHashCode()
		{
			return (X * 397) ^ Y;
		}

		public static Cell operator +(Cell a, Cell b)
		{
			return new Cell(a.X + b.X, a.Y + b.Y);
		}

		public static bool operator ==(Cell a, Cell b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(Cell a, Cell b)
		{
			return !a.Equals(b);
		}
	}
}
