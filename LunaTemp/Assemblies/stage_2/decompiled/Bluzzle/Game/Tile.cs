using System.Runtime.CompilerServices;

namespace Bluzzle.Game
{
	
	public struct Tile
	{
		public readonly int Color;

		public readonly int PieceId;

		public readonly int StoneHits;

		public readonly float GoldUntil;

		public bool Occupied => PieceId != 0;

		public bool Stone => StoneHits > 0;

		public Tile(int color, int pieceId, int stoneHits = 0, float goldUntil = 0f)
		{
			Color = color;
			PieceId = pieceId;
			StoneHits = stoneHits;
			GoldUntil = goldUntil;
		}
	}
}
