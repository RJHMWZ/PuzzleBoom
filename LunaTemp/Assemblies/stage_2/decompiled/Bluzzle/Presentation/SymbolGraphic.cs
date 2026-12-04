using System;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class SymbolGraphic : MaskableGraphic
	{
		public Symbol symbol;

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			switch (symbol)
			{
			case Symbol.Play:
				Polygon(vh, new Vector2[3]
				{
					new Vector2(-0.32f, -0.45f),
					new Vector2(0.45f, 0f),
					new Vector2(-0.32f, 0.45f)
				});
				break;
			case Symbol.PuzzleFit:
				PuzzleFit(vh);
				break;
			case Symbol.Pause:
				Rect(vh, -0.32f, -0.42f, 0.22f, 0.84f);
				Rect(vh, 0.1f, -0.42f, 0.22f, 0.84f);
				break;
			case Symbol.Close:
				Line(vh, new Vector2(-0.32f, -0.32f), new Vector2(0.32f, 0.32f), 0.12f);
				Line(vh, new Vector2(-0.32f, 0.32f), new Vector2(0.32f, -0.32f), 0.12f);
				break;
			case Symbol.Back:
				RoundedLine(vh, new Vector2(0.2f, -0.42f), new Vector2(-0.22f, 0f), 0.12f);
				RoundedLine(vh, new Vector2(-0.22f, 0f), new Vector2(0.2f, 0.42f), 0.12f);
				break;
			case Symbol.Forward:
				Line(vh, new Vector2(-0.2f, -0.35f), new Vector2(0.16f, 0f), 0.1f);
				Line(vh, new Vector2(0.16f, 0f), new Vector2(-0.2f, 0.35f), 0.1f);
				break;
			case Symbol.Home:
				Polygon(vh, new Vector2[3]
				{
					new Vector2(-0.48f, 0.03f),
					new Vector2(0f, 0.48f),
					new Vector2(0.48f, 0.03f)
				});
				Rect(vh, -0.3f, -0.42f, 0.6f, 0.5f);
				break;
			case Symbol.Check:
				Line(vh, new Vector2(-0.4f, 0f), new Vector2(-0.1f, -0.3f), 0.12f);
				Line(vh, new Vector2(-0.1f, -0.3f), new Vector2(0.42f, 0.35f), 0.12f);
				break;
			case Symbol.Clock:
				Ring(vh, 0.43f, 0.07f, 0f, 360f);
				RoundedLine(vh, Vector2.zero, new Vector2(0f, 0.28f), 0.07f);
				RoundedLine(vh, Vector2.zero, new Vector2(0.22f, -0.1f), 0.07f);
				break;
			case Symbol.Undo:
				Ring(vh, 0.3f, 0.1f, -35f, 215f, new Vector2(0.04f, -0.02f));
				Polygon(vh, new Vector2[3]
				{
					new Vector2(-0.43f, 0.09f),
					new Vector2(-0.07f, 0.12f),
					new Vector2(-0.3f, -0.2f)
				});
				break;
			case Symbol.Restart:
			case Symbol.Rotate:
				Ring(vh, 0.34f, 0.09f, 30f, 325f);
				Polygon(vh, new Vector2[3]
				{
					new Vector2(-0.04f, 0.23f),
					new Vector2(0.3f, 0.47f),
					new Vector2(0.34f, 0.08f)
				});
				if (symbol == Symbol.Rotate)
				{
					Rect(vh, -0.12f, -0.12f, 0.24f, 0.24f);
				}
				break;
			case Symbol.Trophy:
				Polygon(vh, new Vector2[6]
				{
					new Vector2(-0.29f, 0.4f),
					new Vector2(0.29f, 0.4f),
					new Vector2(0.25f, 0.04f),
					new Vector2(0.12f, -0.08f),
					new Vector2(-0.12f, -0.08f),
					new Vector2(-0.25f, 0.04f)
				});
				Ring(vh, 0.17f, 0.065f, 75f, 285f, new Vector2(-0.29f, 0.2f));
				Ring(vh, 0.17f, 0.065f, -105f, 105f, new Vector2(0.29f, 0.2f));
				Rect(vh, -0.06f, -0.32f, 0.12f, 0.3f);
				Rect(vh, -0.23f, -0.43f, 0.46f, 0.13f);
				break;
			case Symbol.Star:
			{
				int start = vh.currentVertCount;
				Vertex(vh, Vector2.zero);
				for (int j = 0; j < 10; j++)
				{
					float angle = (float)(90 + j * 36) * (3.14159265f / 180f);
					Vertex(vh, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ((j % 2 == 0) ? 0.49f : 0.21f));
				}
				for (int k = 0; k < 10; k++)
				{
					vh.AddTriangle(start, start + k + 1, start + (k + 1) % 10 + 1);
				}
				break;
			}
			case Symbol.Help:
				Ring(vh, 0.18f, 0.1f, -65f, 180f, new Vector2(0f, 0.2f));
				Line(vh, new Vector2(0.08f, 0.04f), new Vector2(-0.04f, -0.12f), 0.1f);
				Disc(vh, new Vector2(-0.04f, -0.34f), 0.07f);
				break;
			case Symbol.ReduceMotion:
				Rect(vh, 0.05f, -0.23f, 0.3f, 0.46f);
				Rect(vh, -0.23f, 0.18f, 0.2f, 0.05f);
				Rect(vh, -0.47f, 0f, 0.45f, 0.05f);
				Rect(vh, -0.32f, -0.18f, 0.29f, 0.05f);
				break;
			case Symbol.Settings:
			{
				Ring(vh, 0.29f, 0.13f, 0f, 360f);
				for (int i = 0; i < 6; i++)
				{
					float a = (float)i * 3.14159265f / 3f;
					RoundedLine(vh, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.24f, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.43f, 0.14f);
				}
				break;
			}
			case Symbol.Music:
				Line(vh, new Vector2(-0.16f, -0.15f), new Vector2(-0.16f, 0.35f), 0.08f);
				Line(vh, new Vector2(0.3f, -0.08f), new Vector2(0.3f, 0.42f), 0.08f);
				Line(vh, new Vector2(-0.16f, 0.35f), new Vector2(0.3f, 0.42f), 0.1f);
				Disc(vh, new Vector2(-0.26f, -0.2f), 0.15f);
				Disc(vh, new Vector2(0.2f, -0.13f), 0.15f);
				break;
			case Symbol.Sound:
				Rect(vh, -0.42f, -0.16f, 0.2f, 0.32f);
				Polygon(vh, new Vector2[4]
				{
					new Vector2(-0.25f, -0.16f),
					new Vector2(0.05f, -0.4f),
					new Vector2(0.05f, 0.4f),
					new Vector2(-0.25f, 0.16f)
				});
				Line(vh, new Vector2(0.22f, -0.3f), new Vector2(0.35f, 0f), 0.06f);
				Line(vh, new Vector2(0.35f, 0f), new Vector2(0.22f, 0.3f), 0.06f);
				break;
			case Symbol.Vibrate:
			{
				Rect(vh, -0.15f, -0.38f, 0.3f, 0.76f);
				for (int s = -1; s <= 1; s += 2)
				{
					Line(vh, new Vector2(0.32f * (float)s, -0.3f), new Vector2(0.44f * (float)s, -0.1f), 0.04f);
					Line(vh, new Vector2(0.44f * (float)s, -0.1f), new Vector2(0.32f * (float)s, 0.1f), 0.04f);
					Line(vh, new Vector2(0.32f * (float)s, 0.1f), new Vector2(0.44f * (float)s, 0.3f), 0.04f);
				}
				break;
			}
			case Symbol.Hint:
				Disc(vh, new Vector2(0f, 0.15f), 0.29f);
				Rect(vh, -0.12f, -0.28f, 0.24f, 0.25f);
				Rect(vh, -0.1f, -0.42f, 0.2f, 0.08f);
				break;
			}
		}

		private void PuzzleFit(VertexHelper vh)
		{
			Rect(vh, -0.47f, -0.42f, 0.34f, 0.34f);
			Rect(vh, -0.47f, -0.025f, 0.34f, 0.34f);
			Rect(vh, -0.075f, -0.025f, 0.34f, 0.34f);
			Line(vh, new Vector2(-0.07f, -0.39f), new Vector2(0.25f, -0.39f), 0.042f);
			Line(vh, new Vector2(0.25f, -0.4f), new Vector2(0.25f, -0.12f), 0.042f);
			Polygon(vh, new Vector2[4]
			{
				new Vector2(0.08f, -0.18f),
				new Vector2(0.32f, 0.02f),
				new Vector2(0.51f, -0.21f),
				new Vector2(0.27f, -0.4f)
			});
		}

		private void Vertex(VertexHelper vh, Vector2 p)
		{
			UIVertex v = UIVertex.simpleVert;
			Rect r = base.rectTransform.rect;
			v.position = new Vector3(r.center.x + p.x * r.width, r.center.y + p.y * r.height, 0f);
			v.color = color;
			vh.AddVert(v);
		}

		private void Polygon(VertexHelper vh, Vector2[] points)
		{
			int start = vh.currentVertCount;
			foreach (Vector2 p in points)
			{
				Vertex(vh, p);
			}
			for (int i = 1; i < points.Length - 1; i++)
			{
				vh.AddTriangle(start, start + i, start + i + 1);
			}
		}

		private void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
		{
			int start = vh.currentVertCount;
			Vertex(vh, a);
			Vertex(vh, b);
			Vertex(vh, c);
			Vertex(vh, d);
			vh.AddTriangle(start, start + 1, start + 2);
			vh.AddTriangle(start, start + 2, start + 3);
		}

		private void Rect(VertexHelper vh, float x, float y, float w, float h)
		{
			Quad(vh, new Vector2(x, y), new Vector2(x, y + h), new Vector2(x + w, y + h), new Vector2(x + w, y));
		}

		private void Line(VertexHelper vh, Vector2 a, Vector2 b, float thickness)
		{
			Vector2 i = new Vector2(0f - (b - a).y, (b - a).x).normalized * thickness * 0.5f;
			Quad(vh, a + i, b + i, b - i, a - i);
		}

		private void RoundedLine(VertexHelper vh, Vector2 a, Vector2 b, float thickness)
		{
			Line(vh, a, b, thickness);
			Disc(vh, a, thickness * 0.5f);
			Disc(vh, b, thickness * 0.5f);
		}

		private void Disc(VertexHelper vh, Vector2 center, float radius)
		{
			int start = vh.currentVertCount;
			for (int j = 0; j < 24; j++)
			{
				float a = (float)j * 3.14159265f * 2f / 24f;
				Vertex(vh, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
			}
			for (int i = 1; i < 23; i++)
			{
				vh.AddTriangle(start, start + i, start + i + 1);
			}
		}

		private void Ring(VertexHelper vh, float radius, float thickness, float from, float to, Vector2 center = default(Vector2))
		{
			for (int i = 0; i < 64; i++)
			{
				float a = Mathf.Lerp(from, to, (float)i / 64f) * (3.14159265f / 180f);
				float b = Mathf.Lerp(from, to, (float)(i + 1) / 64f) * (3.14159265f / 180f);
				Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
				Vector2 q = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
				Quad(vh, center + p * (radius - thickness * 0.5f), center + p * (radius + thickness * 0.5f), center + q * (radius + thickness * 0.5f), center + q * (radius - thickness * 0.5f));
			}
		}
	}
}
