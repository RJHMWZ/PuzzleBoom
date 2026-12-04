using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class FlipBloomGraphic : MaskableGraphic
	{
		
		private struct Stem
		{
			private readonly Vector2 root;

			private readonly Vector2 first;

			private readonly Vector2 second;

			public readonly Vector2 Tip;

			public readonly float Start;

			public readonly float End;

			public readonly float FlowerSize;

			public Stem(Vector2 root, Vector2 first, Vector2 second, Vector2 tip, float start, float end, float flowerSize)
			{
				this.root = root;
				this.first = first;
				this.second = second;
				Tip = tip;
				Start = start;
				End = end;
				FlowerSize = flowerSize;
			}

			public Vector2 Point(float t)
			{
				float rest = 1f - t;
				return root * (rest * rest * rest) + first * (3f * rest * rest * t) + second * (3f * rest * t * t) + Tip * (t * t * t);
			}
		}

		private static readonly Color StemInk = new Color32(91, 122, 79, byte.MaxValue);

		private static readonly Color LeafInk = new Color32(111, 150, 94, byte.MaxValue);

		private static readonly Color LeafLight = new Color32(169, 190, 124, byte.MaxValue);

		private static readonly Color PetalEdge = new Color32(167, 141, 99, byte.MaxValue);

		private static readonly Color Cream = new Color32(byte.MaxValue, 248, 213, byte.MaxValue);

		private static readonly Color Blush = new Color32(243, 206, 188, byte.MaxValue);

		private static readonly Color Honey = new Color32(224, 173, 78, byte.MaxValue);

		private static readonly Color Amber = new Color32(170, 125, 61, byte.MaxValue);

		private static readonly Stem Main = new Stem(new Vector2(0.22f, 0.13f), new Vector2(0.24f, 0.46f), new Vector2(0.69f, 0.46f), new Vector2(0.7f, 0.76f), 0.06f, 0.65f, 0.134f);

		private static readonly Stem[] Stems = new Stem[5]
		{
			Main,
			new Stem(Main.Point(0.4f), new Vector2(0.27f, 0.39f), new Vector2(0.21f, 0.46f), new Vector2(0.27f, 0.59f), 0.3f, 0.65f, 0.121f),
			new Stem(Main.Point(0.64f), new Vector2(0.63f, 0.46f), new Vector2(0.73f, 0.42f), new Vector2(0.82f, 0.47f), 0.44f, 0.74f, 0.089f),
			new Stem(Main.Point(0.8f), new Vector2(0.61f, 0.63f), new Vector2(0.54f, 0.72f), new Vector2(0.47f, 0.84f), 0.54f, 0.81f, 0.065f),
			new Stem(Main.Point(0.27f), new Vector2(0.41f, 0.24f), new Vector2(0.5f, 0.23f), new Vector2(0.57f, 0.27f), 0.22f, 0.55f, 0.066f)
		};

		private Rect board;

		private float unit;

		private float progress = 1f;

		private bool mirrored;

		public void Arrange(Rect area, Vector2 stamp)
		{
			board = area;
			unit = Mathf.Min(area.width, area.height);
			mirrored = stamp.x > area.center.x;
			SetVerticesDirty();
		}

		public void Reveal(float value)
		{
			progress = value;
			SetVerticesDirty();
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			if (unit <= 0f || progress <= 0f)
			{
				return;
			}
			for (int i = 0; i < Stems.Length; i++)
			{
				Stem stem = Stems[i];
				float growth = Mathf.InverseLerp(stem.Start, stem.End, progress);
				if (!(growth <= 0f))
				{
					DrawStem(mesh, stem, growth, unit * ((i == 0) ? 0.013f : 0.009f));
					if (i == 0)
					{
						DrawLeaf(mesh, stem, 0.19f, -1, 0.14f);
						DrawLeaf(mesh, stem, 0.36f, 1, 0.11f);
						DrawLeaf(mesh, stem, 0.55f, -1, 0.1f);
						DrawLeaf(mesh, stem, 0.72f, 1, 0.085f);
						DrawLeaf(mesh, stem, 0.84f, -1, 0.08f);
					}
					else
					{
						int side = ((i % 2 == 0) ? 1 : (-1));
						DrawLeaf(mesh, stem, 0.43f, side, 0.079f);
						DrawLeaf(mesh, stem, 0.69f, -side, 0.066f);
					}
				}
			}
			for (int j = 0; j < Stems.Length; j++)
			{
				DrawFlower(mesh, Stems[j], j);
			}
		}

		private Vector2 OnBoard(Vector2 point)
		{
			float x = (mirrored ? (1f - point.x) : point.x);
			return new Vector2(board.xMin + x * board.width, board.yMin + point.y * board.height);
		}

		private void DrawStem(VertexHelper mesh, Stem stem, float growth, float width)
		{
			int first = mesh.currentVertCount;
			for (int i = 0; i <= 24; i++)
			{
				float t = growth * (float)i / 24f;
				Vector2 point = OnBoard(stem.Point(t));
				Vector2 tangent = (OnBoard(stem.Point(t + 0.002f)) - point).normalized;
				Vector2 side = new Vector2(0f - tangent.y, tangent.x) * width * 0.5f;
				side *= Mathf.Lerp(1f, 0.28f, t) * Mathf.Lerp(1f, 0.4f, (float)i / 24f);
				Color tint = Color.Lerp(StemInk, LeafInk, t * 0.48f);
				mesh.AddVert(point - side, tint, Vector2.zero);
				mesh.AddVert(point + side, tint, Vector2.zero);
				if (i != 0)
				{
					int vertex = first + i * 2;
					mesh.AddTriangle(vertex - 2, vertex - 1, vertex);
					mesh.AddTriangle(vertex - 1, vertex + 1, vertex);
				}
			}
		}

		private void DrawLeaf(VertexHelper mesh, Stem stem, float at, int side, float size)
		{
			float arrival = Mathf.Lerp(stem.Start, stem.End, at);
			float growth = Ease(arrival, arrival + 0.21f);
			if (!(growth <= 0f))
			{
				Vector2 origin = OnBoard(stem.Point(at));
				Vector2 tangent = (OnBoard(stem.Point(at + 0.01f)) - origin).normalized;
				Vector2 normal = new Vector2(0f - tangent.y, tangent.x) * (mirrored ? (-side) : side);
				Vector2 axis = (tangent * 0.56f + normal).normalized;
				float length = unit * size * growth;
				float angle = Mathf.Atan2(axis.y, axis.x) * 57.29578f;
				Vector2 center = origin + axis * length * 0.55f;
				GardenArtGraphic.Leaf(mesh, center, angle, length * 0.56f, length * 0.245f, Alpha(StemInk, growth));
				GardenArtGraphic.Leaf(mesh, center, angle, length * 0.5f, length * 0.194f, Alpha(LeafInk, growth));
				GardenArtGraphic.Leaf(mesh, center + normal * length * 0.045f, angle, length * 0.43f, length * 0.083f, Alpha(LeafLight, growth));
			}
		}

		private void DrawFlower(VertexHelper mesh, Stem stem, int index)
		{
			float opening = Ease(stem.End - 0.01f, stem.End + 0.1f);
			if (opening <= 0f)
			{
				return;
			}
			Vector2 point = OnBoard(stem.Tip);
			float radius = unit * stem.FlowerSize;
			int petalCount = ((index < 2) ? 8 : 6);
			for (int j = 0; j < petalCount; j++)
			{
				float growth = Ease(stem.End - 0.01f + 0.008f * (float)j, Mathf.Min(1f, stem.End + 0.15f + 0.008f * (float)j));
				if (!(growth <= 0f))
				{
					float angle = ((float)j + 0.09f * Mathf.Sin((float)j * 2.1f + (float)index)) * 2f * 3.14159265f / (float)petalCount + (float)index * 0.48f;
					Vector2 axis = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
					float length = radius * (0.87f + 0.12f * Mathf.Sin((float)j * 2.8f + (float)index)) * growth;
					float width = radius * (0.21f + 0.025f * Mathf.Cos((float)j * 3.1f)) * growth;
					Color middle = Color.Lerp(Cream, Blush, (index % 2 == 0) ? 0.17f : 0.56f);
					Color baseTint = Color.Lerp(Honey, middle, 0.64f);
					Vector2 from = point + axis * radius * 0.13f;
					DrawPetal(mesh, from, axis, length, width, Alpha(PetalEdge, 0.84f * growth), Alpha(PetalEdge, 0.84f * growth));
					DrawPetal(mesh, from + axis * length * 0.023f, axis, length * 0.94f, width * 0.91f, Alpha(baseTint, growth), Alpha(middle, growth));
				}
			}
			float core = radius * 0.23f * opening;
			GardenArtGraphic.Disc(mesh, point, core, Alpha(Amber, opening), 20);
			GardenArtGraphic.Disc(mesh, point, core * 0.86f, Alpha(Honey, opening), 20);
			for (int i = 0; i < 7; i++)
			{
				float angle2 = (float)i * 2.39996f;
				Vector2 seed = point + new Vector2(Mathf.Cos(angle2), Mathf.Sin(angle2)) * core * 0.26f * Mathf.Sqrt(i);
				GardenArtGraphic.Disc(mesh, seed, core * 0.103f, Alpha((i % 2 == 0) ? Cream : Amber, opening), 9);
			}
		}

		private static void DrawPetal(VertexHelper mesh, Vector2 from, Vector2 axis, float length, float width, Color baseTint, Color light)
		{
			int first = mesh.currentVertCount;
			Vector2 side = new Vector2(0f - axis.y, axis.x);
			mesh.AddVert(from + axis * length * 0.61f, Color.Lerp(baseTint, light, 0.93f), Vector2.zero);
			for (int i = 0; i < 20; i++)
			{
				float angle = (float)i * 3.14159265f * 2f / 20f;
				float along = 0.5f - 0.5f * Mathf.Cos(angle);
				float across = Mathf.Sin(angle) * Mathf.Lerp(0.48f, 1f, along);
				Vector2 point = from + axis * length * along + side * width * across;
				mesh.AddVert(point, Color.Lerp(baseTint, light, along), Vector2.zero);
				mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % 20);
			}
		}

		private float Ease(float start, float end)
		{
			return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, progress));
		}

		private static Color Alpha(Color tint, float amount)
		{
			tint.a *= amount;
			return tint;
		}
	}
}
