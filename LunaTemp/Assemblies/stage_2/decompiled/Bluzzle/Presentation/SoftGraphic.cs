using System;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class SoftGraphic : MaskableGraphic
	{
		public float radius = 28f;

		public Color bottom = Color.white;

		protected override void OnPopulateMesh(VertexHelper mesh)
		{
			mesh.Clear();
			Rect rect = base.rectTransform.rect;
			float r = Mathf.Min(radius, Mathf.Min(rect.width, rect.height) * 0.5f);
			Add(mesh, rect.center, color, rect);
			int count = 36;
			for (int corner = 0; corner < 4; corner++)
			{
				float cx = ((corner == 0 || corner == 3) ? (rect.xMax - r) : (rect.xMin + r));
				float cy = ((corner < 2) ? (rect.yMax - r) : (rect.yMin + r));
				for (int j = 0; j <= 8; j++)
				{
					float a = ((float)(corner * 90) + (float)j * 90f / 8f) * (3.14159265f / 180f);
					Add(mesh, new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r), color, rect);
				}
			}
			for (int i = 0; i < count; i++)
			{
				mesh.AddTriangle(0, i + 1, (i + 1) % count + 1);
			}
		}

		private void Add(VertexHelper mesh, Vector2 p, Color tint, Rect rect)
		{
			UIVertex vertex = UIVertex.simpleVert;
			vertex.position = p;
			vertex.color = Color.Lerp(bottom, tint, Mathf.InverseLerp(rect.yMin, rect.yMax, p.y));
			mesh.AddVert(vertex);
		}
	}
}
