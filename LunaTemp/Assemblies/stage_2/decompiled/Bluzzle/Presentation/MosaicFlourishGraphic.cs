using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class MosaicFlourishGraphic : MaskableGraphic
	{
		private static readonly Color Honey = new Color32(231, 168, 68, byte.MaxValue);

		private static readonly Color Ivory = new Color32(byte.MaxValue, 246, 207, byte.MaxValue);

		private static readonly Color[] PetalColors = new Color[5]
		{
			new Color32(byte.MaxValue, 228, 162, byte.MaxValue),
			new Color32(243, 171, 165, byte.MaxValue),
			new Color32(158, 194, 121, byte.MaxValue),
			new Color32(236, 134, 109, byte.MaxValue),
			new Color32(160, 166, 222, byte.MaxValue)
		};

		private static readonly Vector2[][] AtlasSpots = new Vector2[5][]
		{
			new Vector2[3]
			{
				new Vector2(0.5f, 0.84f),
				new Vector2(0.11f, 0.87f),
				new Vector2(0.9f, 0.87f)
			},
			new Vector2[4]
			{
				new Vector2(0.41f, 0.87f),
				new Vector2(0.75f, 0.89f),
				new Vector2(0.18f, 0.62f),
				new Vector2(0.92f, 0.85f)
			},
			new Vector2[3]
			{
				new Vector2(0.27f, 0.59f),
				new Vector2(0.59f, 0.25f),
				new Vector2(0.8f, 0.43f)
			},
			new Vector2[3]
			{
				new Vector2(0.34f, 0.55f),
				new Vector2(0.66f, 0.9f),
				new Vector2(0.79f, 0.58f)
			},
			new Vector2[3]
			{
				new Vector2(0.78f, 0.64f),
				new Vector2(0.59f, 0.89f),
				new Vector2(0.25f, 0.88f)
			}
		};

		private Vector2[] trail;

		private Vector2 origin;

		private float unit;

		private float progress;

		private int theme;

		public static IReadOnlyList<Vector2> FlowerSpots(int plate)
		{
			return AtlasSpots[Theme(plate)];
		}

		public void Arrange(Vector2[] path, Vector2 flower, float tilePitch, int plate)
		{
			trail = path;
			origin = flower;
			unit = Mathf.Clamp(tilePitch, 62f, 123f);
			theme = Theme(plate);
			raycastTarget = false;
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
			if (trail != null && !(progress <= 0f) && !(progress >= 1f))
			{
				DrawThread(mesh);
				Vector2 crown = origin + Vector2.up * (unit * 0.58f * Ease(0.27f, 0.53f));
				DrawCrown(mesh, crown);
				DrawDrift(mesh, crown);
			}
		}

		private void DrawThread(VertexHelper mesh)
		{
			float travel = Ease(0f, 0.37f);
			float opacity = Ease(0f, 0.1f) * (1f - Ease(0.37f, 0.61f));
			if (opacity <= 0f)
			{
				return;
			}
			int segments = Mathf.Max(1, trail.Length - 1);
			int dots = Mathf.Clamp(segments * 7, 12, 56);
			for (int i = 0; i <= dots; i++)
			{
				float at = (float)i / (float)dots;
				if (at > travel)
				{
					break;
				}
				float tail = Mathf.InverseLerp(0.5f, 0f, travel - at);
				Vector2 point = ThreadPoint(at);
				GardenArtGraphic.Disc(mesh, point, unit * (0.013f + 0.019f * tail), Tint(Honey, opacity * tail * 0.7f), 8);
			}
			Vector2 tip = ThreadPoint(travel);
			Spark(mesh, tip, unit * 0.078f, Tint(Ivory, opacity), Tint(Honey, opacity));
		}

		private Vector2 ThreadPoint(float at)
		{
			if (trail.Length < 2 || (trail.Length == 2 && trail[0] == trail[1]))
			{
				float angle = (1f - at) * 3.14159265f * 1.65f;
				return origin + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * unit * (1f - at) * 0.48f;
			}
			float across = at * (float)(trail.Length - 1);
			int segment = Mathf.Min(trail.Length - 2, Mathf.FloorToInt(across));
			float fraction = across - (float)segment;
			Vector2 delta = trail[segment + 1] - trail[segment];
			Vector2 normal = new Vector2(0f - delta.y, delta.x).normalized;
			return trail[segment] + delta * fraction + normal * (unit * 0.09f * Mathf.Sin(fraction * 3.14159265f));
		}

		private void DrawCrown(VertexHelper mesh, Vector2 center)
		{
			float lift = Ease(0.26f, 0.52f);
			float opacity = Ease(0.25f, 0.39f) * (1f - Ease(0.62f, 0.89f));
			if (opacity <= 0f)
			{
				return;
			}
			Color baseColor = PetalColors[theme];
			for (int k = 1; k < 9; k++)
			{
				float step = (float)k / 9f;
				Vector2 point = Vector2.Lerp(origin, center, step) + Vector2.right * (unit * 0.15f * Mathf.Sin(step * 3.14159265f) * lift);
				GardenArtGraphic.Disc(mesh, point, unit * 0.023f * step, Tint(Honey, opacity * step * 0.65f), 10);
			}
			int count = ((theme == 0) ? 8 : ((theme == 2) ? 6 : 5));
			for (int j = 0; j < count; j++)
			{
				float delay = (float)j * 0.012f;
				float opening = Ease(0.3f + delay, 0.53f + delay);
				if (!(opening <= 0f))
				{
					float angle = ((theme == 4) ? (Mathf.Lerp(-2.94f, -0.19f, (float)j / ((float)count - 1f)) - 0.38f * (1f - opening)) : ((float)(j * 2) * 3.14159265f / (float)count + 0.5f * (1f - opening) + 0.1f));
					float release = Ease(0.61f + delay * 0.7f, 0.92f + delay * 0.7f);
					Vector2 direction = Axis(angle);
					Vector2 axis = Axis(angle + release * ((j % 2 == 0) ? 0.85f : (-0.85f)));
					float size = unit * (0.78f + 0.12f * Mathf.Sin((float)j * 2.4f)) * opening * (1f - release * 0.27f);
					Vector2 point2 = center + direction * (unit * (0.1f + 0.51f * release)) + Vector2.up * (unit * 0.18f * release);
					float width = size * ((theme == 0 || theme == 2) ? 0.25f : 0.36f);
					Petal(mesh, point2, axis, size, width, Tint(baseColor, 0.94f * opacity), Tint(Ivory, opacity));
					GardenArtGraphic.Leaf(mesh, point2 + axis * (size * 0.44f), Mathf.Atan2(axis.y, axis.x) * 57.29578f, size * 0.21f, width * 0.08f, Tint(baseColor, opacity * 0.68f));
				}
			}
			GardenArtGraphic.Disc(mesh, center, unit * 0.156f * lift, Tint(Honey, opacity), 24);
			GardenArtGraphic.Disc(mesh, center + Vector2.up * (unit * 0.022f), unit * 0.116f * lift, Tint(Ivory, opacity * 0.97f), 20);
			for (int i = 0; i < 6; i++)
			{
				GardenArtGraphic.Disc(mesh, center + Axis((float)i * 1.0472f) * unit * 0.078f * lift, unit * 0.012f, Tint(Honey, opacity), 8);
			}
		}

		private void DrawDrift(VertexHelper mesh, Vector2 crown)
		{
			for (int i = 0; i < 16; i++)
			{
				float life = Mathf.InverseLerp(0.46f + (float)(i % 4) * 0.037f, 1f, progress);
				if (!(life <= 0f))
				{
					Vector2 direction = Axis((float)i * 2.39996f);
					float glide = 1f - (1f - life) * (1f - life);
					float distance = unit * (0.46f + glide * (0.9f + (float)(i % 3) * 0.39f));
					Vector2 point = crown + direction * distance + Vector2.up * (unit * life * 0.47f);
					float opacity = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.2f, life)) * (1f - SmoothFade(life, 0.39f, 1f));
					if (i % 3 == 0)
					{
						Spark(mesh, point, unit * 0.065f * (1f - life * 0.42f), Tint(Ivory, opacity), Tint(Honey, opacity));
						continue;
					}
					Vector2 axis = Axis((float)i * 1.7f + glide * 1.9f);
					float width = unit * (0.03f + (float)(i % 3) * 0.01f);
					Petal(mesh, point, axis, unit * 0.168f * (1f - life * 0.42f), width, Tint(PetalColors[theme], opacity * 0.89f), Tint(Ivory, opacity));
				}
			}
		}

		private static void Petal(VertexHelper mesh, Vector2 from, Vector2 axis, float length, float width, Color edge, Color core)
		{
			Vector2 normal = new Vector2(0f - axis.y, axis.x);
			int first = mesh.currentVertCount;
			mesh.AddVert(from + axis * length * 0.61f, core, Vector2.zero);
			for (int i = 0; i < 24; i++)
			{
				float angle = (float)(i * 2) * 3.14159265f / 24f;
				float along = 0.5f - 0.5f * Mathf.Cos(angle);
				Vector2 point = from + axis * (length * along) + normal * (width * Mathf.Sin(angle) * Mathf.Lerp(0.36f, 1f, along));
				mesh.AddVert(point, Color.Lerp(edge, core, along * 0.57f), Vector2.zero);
				mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % 24);
			}
		}

		private static void Spark(VertexHelper mesh, Vector2 point, float size, Color center, Color edge)
		{
			int first = mesh.currentVertCount;
			mesh.AddVert(point, center, Vector2.zero);
			for (int i = 0; i < 8; i++)
			{
				mesh.AddVert(point + Axis((float)i * 3.14159265f * 0.25f) * size * ((i % 2 == 0) ? 1f : 0.24f), edge, Vector2.zero);
				mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % 8);
			}
		}

		private static Vector2 Axis(float angle)
		{
			return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
		}

		private static int Theme(int plate)
		{
			return Mathf.Clamp(plate, 0, PetalColors.Length - 1);
		}

		private float Ease(float from, float to)
		{
			return SmoothFade(progress, from, to);
		}

		private static float SmoothFade(float time, float from, float to)
		{
			return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, time));
		}

		private static Color Tint(Color color, float alpha)
		{
			color.a *= alpha;
			return color;
		}
	}
}
