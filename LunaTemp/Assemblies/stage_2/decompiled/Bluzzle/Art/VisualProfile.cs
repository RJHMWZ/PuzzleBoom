using UnityEngine;

namespace Bluzzle.Art
{
	[CreateAssetMenu(menuName = "Bluzzle/Visual profile")]
	public sealed class VisualProfile : ScriptableObject
	{
		[Header("Sunny garden presentation")]
		public Vector2Int boardSize = new Vector2Int(8, 10);

		[Range(10f, 40f)]
		public float cameraTilt = 21f;

		public float referenceWidth = 8.4f;

		public float referenceAspect = 0.5625f;

		public Vector3 blockSize = new Vector3(0.9f, 0.9f, 0.9f);

		[Range(0.01f, 0.15f)]
		public float bevel = 0.1f;

		[Range(1f, 4f)]
		public int bevelSegments = 1;

		public Color top = new Color32(byte.MaxValue, 249, 233, byte.MaxValue);

		public Color bottom = new Color32(246, 244, 220, byte.MaxValue);

		public Color glow = new Color32(byte.MaxValue, 252, 241, byte.MaxValue);

		public Color board = new Color32(220, 230, 208, byte.MaxValue);

		public Color frame = new Color32(174, 197, 156, byte.MaxValue);

		public Color[] palette = new Color[7]
		{
			new Color32(231, 119, 103, byte.MaxValue),
			new Color32(242, 190, 71, byte.MaxValue),
			new Color32(104, 172, 129, byte.MaxValue),
			new Color32(99, 157, 199, byte.MaxValue),
			new Color32(170, 139, 192, byte.MaxValue),
			new Color32(228, 157, 95, byte.MaxValue),
			new Color32(80, 164, 160, byte.MaxValue)
		};

		[Range(0f, 1f)]
		public float gloss = 0.12f;

		[Range(0f, 1f)]
		public float rim = 0.06f;

		[Range(0f, 1f)]
		public float ambient = 0.82f;

		public Vector2 glossBand = new Vector2(0.13f, 0.16f);

		public Vector2 poolRadii = new Vector2(4.75f, 6.75f);
	}
}
