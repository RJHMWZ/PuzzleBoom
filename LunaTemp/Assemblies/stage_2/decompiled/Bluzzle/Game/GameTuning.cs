using System;
using Bluzzle.Art;
using Bluzzle.Presentation;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Bluzzle.Game
{
	[CreateAssetMenu(menuName = "Bluzzle/Game tuning")]
	public sealed class GameTuning : ScriptableObject
	{
		[Serializable]
		public sealed class Plate
		{
			public string title;

			public Vector2 offsetInCells;

			[Range(0.7f, 1.3f)]
			public float scale = 1f;

			[ColorUsage(false)]
			public Color tint = Color.white;

			public Vector4 TransferUV(int index, Vector2 localCenter, Vector2Int size)
			{
				Rect region = PlateRegion(index);
				Vector2 extent = new Vector2(region.width / (float)size.x, region.height / (float)size.y) / Mathf.Max(0.01f, scale);
				Vector2 center = region.center + Vector2.Scale(localCenter - offsetInCells, extent);
				return new Vector4(center.x, center.y, extent.x, extent.y);
			}
		}

		[Serializable]
		public struct RoundLimits
		{
			[Min(1f)]
			public int seconds;

			[Min(1f)]
			public int moves;

			public RoundLimits(int seconds, int moves)
			{
				this.seconds = seconds;
				this.moves = moves;
			}
		}

		public VisualProfile visuals;

		public Mesh blockMesh;

		public Mesh tileMesh;

		public Mesh frameMesh;

		public Mesh floorMesh;

		public Material blockMaterial;

		public Material backgroundMaterial;

		public Material glowMaterial;

		public TMP_FontAsset font;

		public AudioClip[] music;

		public AudioClip[] sounds;

		[Header("Porcelain garden • artwork")]
		public Texture2D inlayAtlas;

		public Plate[] plates = new Plate[5]
		{
			new Plate
			{
				title = "Daisy"
			},
			new Plate
			{
				title = "Apple blossom"
			},
			new Plate
			{
				title = "Olive"
			},
			new Plate
			{
				title = "Poppy"
			},
			new Plate
			{
				title = "Bluebells"
			}
		};

		public Color puzzleClay = new Color32(235, 224, 199, byte.MaxValue);

		public Color puzzleGuideTint = new Color32(116, 134, 120, byte.MaxValue);

		[Range(0f, 0.4f)]
		public float puzzleGuideInk = 0.27f;

		[Range(0.2f, 0.85f)]
		public float unfinishedInk = 0.58f;

		[Range(0.1f, 0.8f)]
		public float revealSeconds = 0.55f;

		[Range(0.5f, 1f)]
		public float predictionInk = 0.98f;

		[Header("Tile feedback")]
		[Range(0f, 1f)]
		public float rushAfterglow = 0.88f;

		[Range(0.18f, 0.42f)]
		public float flipTurnSeconds = 0.29f;

		[Range(0f, 0.3f)]
		public float mosaicGlaze = 0.21f;

		[Header("Round finish")]
		[Range(0.6f, 2f)]
		public float flipBloomSeconds = 1.55f;

		[FormerlySerializedAs("mosaicPrintSeconds")]
		[Range(0.35f, 2f)]
		public float mosaicBloomSeconds = 1.65f;

		[Range(0.2f, 0.8f)]
		public float failureWiltSeconds = 0.48f;

		private static readonly RoundLimits[] DefaultFlipLimits = new RoundLimits[10]
		{
			new RoundLimits(45, 3),
			new RoundLimits(90, 4),
			new RoundLimits(95, 4),
			new RoundLimits(105, 5),
			new RoundLimits(110, 5),
			new RoundLimits(120, 6),
			new RoundLimits(125, 6),
			new RoundLimits(135, 7),
			new RoundLimits(145, 7),
			new RoundLimits(150, 8)
		};

		private static readonly RoundLimits[] DefaultMosaicLimits = new RoundLimits[10]
		{
			new RoundLimits(65, 7),
			new RoundLimits(70, 7),
			new RoundLimits(75, 8),
			new RoundLimits(90, 9),
			new RoundLimits(100, 10),
			new RoundLimits(105, 10),
			new RoundLimits(115, 11),
			new RoundLimits(120, 11),
			new RoundLimits(130, 12),
			new RoundLimits(145, 13)
		};

		[Header("Attempt limits by level")]
		[SerializeField]
		[Tooltip("Flip levels 1 to 10. Level 1 is untimed. Moves are capped at one or two above par.")]
		private RoundLimits[] flipLimits = (RoundLimits[])DefaultFlipLimits.Clone();

		[SerializeField]
		[Tooltip("Mosaic levels 1 to 10. Level 1 is untimed.")]
		private RoundLimits[] mosaicLimits = (RoundLimits[])DefaultMosaicLimits.Clone();

		public static Rect PlateRegion(int index)
		{
			return new Rect((float)(index % 2) * 0.5f, (float)(2 - index / 2) / 3f, 0.5f, 1f / 3f);
		}

		public int PlateIndex(int level)
		{
			return (plates != null && plates.Length != 0) ? ((level - 1) % Mathf.Min(plates.Length, 5)) : (-1);
		}

		public static Rect SymbolRegion(int index)
		{
			return new Rect(0.5f + (float)(index % 3) / 6f, (float)(1 - index / 3) / 6f, 1f / 6f, 1f / 6f);
		}

		public RoundLimits LimitsFor(GameMode mode, int level, int par = 0)
		{
			bool flip = mode == GameMode.Flip;
			RoundLimits[] levels = (flip ? flipLimits : mosaicLimits);
			int index = DemoProgression.Clamp(level) - 1;
			RoundLimits limits = ((levels != null && index < levels.Length && levels[index].seconds > 0 && levels[index].moves > 0) ? levels[index] : (flip ? DefaultFlipLimits : DefaultMosaicLimits)[index]);
			if (flip && par > 0)
			{
				limits.moves = Mathf.Clamp(limits.moves, par + 1, par + 2);
			}
			return limits;
		}
	}
}
