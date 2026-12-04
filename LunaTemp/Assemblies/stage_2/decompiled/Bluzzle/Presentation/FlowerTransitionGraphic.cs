using System;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class FlowerTransitionGraphic : MaskableGraphic
	{
		private const int Segments = 128;

		private Texture backdrop;

		private float opening;

		public override Texture mainTexture => backdrop ? backdrop : Texture2D.whiteTexture;

		public void Configure(Texture texture)
		{
			backdrop = texture;
			color = new Color32(byte.MaxValue, 249, 234, byte.MaxValue);
			SetAllDirty();
		}

		public void SetOpening(float value)
		{
			opening = value;
			SetVerticesDirty();
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			Rect rect = base.rectTransform.rect;
			if (!(opening >= 1f) && !(rect.width <= 0f) && !(rect.height <= 0f))
			{
				float diagonal = rect.size.magnitude * 0.5f;
				float outer = diagonal * 1.6f;
				float radius = outer * opening;
				float fit = rect.width / rect.height / ((float)mainTexture.width / (float)mainTexture.height);
				Vector2 uvScale = new Vector2(Mathf.Min(1f, fit), Mathf.Min(1f, 1f / fit));
				for (int j = 0; j < 128; j++)
				{
					float angle = (float)j * (3.14159265f / 64f);
					Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
					float petal = 0.82f + 0.18f * Mathf.Cos(angle * 6f);
					AddVertex(mesh, rect, rect.center + direction * (radius * petal), uvScale);
					AddVertex(mesh, rect, rect.center + direction * outer, uvScale);
				}
				for (int i = 0; i < 128; i++)
				{
					int current = i * 2;
					int next = (i + 1) % 128 * 2;
					mesh.AddTriangle(current, next, current + 1);
					mesh.AddTriangle(current + 1, next, next + 1);
				}
			}
		}

		private void AddVertex(VertexHelper mesh, Rect rect, Vector2 point, Vector2 scale)
		{
			Vector2 centered = point - rect.center;
			Vector2 uv = new Vector2(centered.x / rect.width, centered.y / rect.height);
			mesh.AddVert(point, color, Vector2.one * 0.5f + Vector2.Scale(uv, scale));
		}
	}
}
