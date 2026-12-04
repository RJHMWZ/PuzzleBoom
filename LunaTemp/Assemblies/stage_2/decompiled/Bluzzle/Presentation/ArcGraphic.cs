using System;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class ArcGraphic : MaskableGraphic
	{
		private float value = 1f;

		public float Thickness = 8f;

		public float Value
		{
			get
			{
				return value;
			}
			set
			{
				float v = Mathf.Clamp01(value);
				if (Mathf.Abs(this.value - v) > 0.0001f)
				{
					this.value = v;
					SetVerticesDirty();
				}
			}
		}

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			if (value <= 0f)
			{
				return;
			}
			Rect rect = base.rectTransform.rect;
			float outer = Mathf.Min(rect.width, rect.height) * 0.5f;
			float inner = outer - Thickness;
			int segments = Mathf.Max(1, Mathf.CeilToInt(96f * value));
			for (int i = 0; i <= segments; i++)
			{
				float angle = (90f - 360f * value * (float)i / (float)segments) * (3.14159265f / 180f);
				Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
				UIVertex a = UIVertex.simpleVert;
				a.color = color;
				a.position = rect.center + direction * inner;
				mesh.AddVert(a);
				a.position = rect.center + direction * outer;
				mesh.AddVert(a);
				if (i > 0)
				{
					int j = i * 2;
					mesh.AddTriangle(j - 2, j - 1, j);
					mesh.AddTriangle(j - 1, j + 1, j);
				}
			}
		}
	}
}
