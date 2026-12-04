using System;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	[RequireComponent(typeof(CanvasRenderer))]
	public sealed class GardenArtGraphic : MaskableGraphic
	{
		public enum Artwork
		{
			Hint,
			Victory,
			Retry,
			Stem,
			Recovery,
			Gesture,
			TrayReturn
		}

		[SerializeField]
		private Artwork artwork;

		private Rect[] destinations;

		private Rect tray;

		private float progress = 1f;

		private Vector2[] stem;

		private Vector2[] shoots;

		private float stemUnit;

		private Vector2 gestureSource;

		private Vector2 gestureDestination;

		private bool tapGesture;

		private bool staticGesture;

		private float gestureStarted;

		private Rect returnArea;

		private bool returnReady;

		public bool HasGesture { get; private set; }

		public void SetReturnArea(Rect area)
		{
			returnArea = area;
			SetVerticesDirty();
		}

		public void SetReturnReady(bool ready)
		{
			if (returnReady != ready)
			{
				returnReady = ready;
				SetVerticesDirty();
			}
		}

		public void Configure(Artwork kind)
		{
			artwork = kind;
			raycastTarget = false;
			SetVerticesDirty();
		}

		public void ShowHint(Rect[] cells, Rect source)
		{
			destinations = cells;
			tray = source;
			SetVerticesDirty();
		}

		public void HideSource()
		{
			if (tray.width != 0f)
			{
				tray = default(Rect);
				SetVerticesDirty();
			}
		}

		public void ShowGesture(Vector2 source, Vector2 destination, Rect[] cells, bool tap, bool reducedMotion)
		{
			gestureSource = source;
			gestureDestination = destination;
			destinations = cells;
			tapGesture = tap;
			staticGesture = reducedMotion;
			gestureStarted = Time.unscaledTime;
			HasGesture = true;
			SetVerticesDirty();
		}

		public void ClearGesture()
		{
			HasGesture = false;
			base.gameObject.SetActive(false);
		}

		private void Update()
		{
			if (artwork == Artwork.Gesture && HasGesture && !staticGesture)
			{
				SetVerticesDirty();
			}
		}

		public void ShowStem(Vector2[] points, Vector2[] branches, float unit)
		{
			stem = points;
			shoots = branches;
			stemUnit = unit;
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
			if (artwork == Artwork.TrayReturn)
			{
				DrawReturnArea(mesh);
				return;
			}
			if (artwork == Artwork.Gesture)
			{
				if (HasGesture)
				{
					DrawGesture(mesh);
				}
				return;
			}
			if (artwork == Artwork.Hint || artwork == Artwork.Recovery)
			{
				if (destinations != null)
				{
					bool recovery = artwork == Artwork.Recovery;
					Rect[] array = destinations;
					foreach (Rect cell in array)
					{
						Brackets(mesh, cell, recovery);
					}
					if (tray.width > 0f)
					{
						Brackets(mesh, tray, false);
					}
				}
				return;
			}
			float unit = Mathf.Min(base.rectTransform.rect.width, base.rectTransform.rect.height);
			if (artwork == Artwork.Stem)
			{
				if (stem == null)
				{
					return;
				}
				Color32 vine = new Color32(69, 115, 80, byte.MaxValue);
				for (int i = 1; i < stem.Length; i++)
				{
					float growth = Mathf.Clamp01(progress * (float)(stem.Length - 1) - (float)(i - 1));
					if (growth <= 0f)
					{
						break;
					}
					Vector2 start = stem[i - 1];
					Vector2 end = stem[i];
					Vector2 previous = stem[Mathf.Max(0, i - 2)];
					Vector2 next = stem[Mathf.Min(stem.Length - 1, i + 1)];
					Vector2 firstHandle = start + (end - previous) / 6f;
					Vector2 secondHandle = end - (next - start) / 6f;
					Vector2 last = start;
					for (int step = 1; step <= 8; step++)
					{
						float t = growth * (float)step / 8f;
						Vector2 from = Vector2.Lerp(start, firstHandle, t);
						Vector2 mid = Vector2.Lerp(firstHandle, secondHandle, t);
						Vector2 to = Vector2.Lerp(secondHandle, end, t);
						Vector2 point2 = Vector2.Lerp(Vector2.Lerp(from, mid, t), Vector2.Lerp(mid, to, t), t);
						Segment(mesh, last, point2, stemUnit * 0.048f, vine);
						last = point2;
					}
				}
				float leaf = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 1f, progress));
				if (leaf > 0f)
				{
					for (int k = 0; k < shoots.Length; k += 2)
					{
						Vector2 start2 = shoots[k];
						Vector2 delta = (shoots[k + 1] - start2) * leaf;
						Vector2 tip2 = start2 + delta * 0.86f;
						float angle2 = Mathf.Atan2(delta.y, delta.x) * 57.29578f;
						Segment(mesh, start2, tip2, stemUnit * 0.03f, vine);
						Leaf(mesh, tip2, angle2, stemUnit * 0.24f * leaf, stemUnit * 0.103f * leaf, new Color32(118, 153, 94, byte.MaxValue));
					}
				}
				return;
			}
			if (artwork == Artwork.Retry)
			{
				Vector2 basePoint = new Vector2(0f, (0f - unit) * 0.33f);
				Vector2 shoulder = new Vector2((0f - unit) * 0.06f, (0f - unit) * 0.04f);
				Vector2 tip = new Vector2(unit * (0.04f + 0.16f * progress), unit * (0.32f - 0.16f * progress));
				Segment(mesh, basePoint, shoulder, unit * 0.033f, new Color32(83, 111, 83, byte.MaxValue));
				Segment(mesh, shoulder, tip, unit * 0.031f, new Color32(83, 111, 83, byte.MaxValue));
				Leaf(mesh, shoulder + new Vector2((0f - unit) * 0.16f, unit * 0.06f), 144f, unit * 0.24f, unit * 0.078f, new Color32(128, 155, 114, byte.MaxValue));
				Leaf(mesh, tip, Mathf.Lerp(90f, 24f, progress), unit * 0.22f, unit * 0.115f, new Color32(184, 110, 97, byte.MaxValue));
				Leaf(mesh, tip + new Vector2(unit * 0.057f, (0f - unit) * 0.025f), Mathf.Lerp(64f, -16f, progress), unit * 0.18f, unit * 0.081f, new Color32(232, 156, 132, byte.MaxValue));
				return;
			}
			for (int side = -1; side <= 1; side += 2)
			{
				for (int j = 0; j < 3; j++)
				{
					float spread = Mathf.SmoothStep(0.15f, 1f, progress);
					Vector2 point = new Vector2((float)side * (base.rectTransform.rect.width * 0.39f + (float)j * unit * 0.085f), unit * (-0.18f + (float)j * 0.105f) * spread);
					float angle = ((side == 1) ? (30 + j * 28) : (150 - j * 28));
					Color pigment = ((j == 1) ? new Color32(200, 145, 70, byte.MaxValue) : new Color32(106, 142, 99, byte.MaxValue));
					Leaf(mesh, point, angle, unit * 0.16f * spread, unit * 0.059f * spread, pigment);
				}
			}
		}

		private void DrawGesture(VertexHelper mesh)
		{
			Color32 outline = new Color32(38, 72, 57, byte.MaxValue);
			Color32 honey = new Color32(byte.MaxValue, 222, 136, byte.MaxValue);
			Color32 cream = new Color32(byte.MaxValue, 249, 223, byte.MaxValue);
			float phase = (staticGesture ? 0f : Mathf.Repeat((Time.unscaledTime - gestureStarted) / 2.6f, 1f));
			float travel = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.19f, 0.78f, phase));
			Vector2 lift = Vector2.right * Mathf.Clamp(Vector2.Distance(gestureSource, gestureDestination) * 0.18f, 24f, 98f) * ((!(gestureSource.x > 20f)) ? 1 : (-1));
			if (destinations != null)
			{
				Rect[] array = destinations;
				foreach (Rect target in array)
				{
					Brackets(mesh, target, false);
				}
			}
			Vector2 arc;
			if (tapGesture)
			{
				arc = gestureSource + new Vector2(-18f, 29f);
				for (int j = 0; j < 10; j++)
				{
					Vector2 a = ArcPoint(0.25f + (float)j * 0.48f);
					Vector2 b = ArcPoint(0.25f + (float)(j + 1) * 0.48f);
					Segment(mesh, a, b, 8f, outline);
					Segment(mesh, a, b, 4f, honey);
				}
				Vector2 tip = ArcPoint(5.05f);
				Segment(mesh, tip, tip + new Vector2(-15f, 5f), 7f, outline);
				Segment(mesh, tip, tip + new Vector2(-15f, 5f), 3f, honey);
				Segment(mesh, tip, tip + new Vector2(-5f, 14f), 7f, outline);
				Segment(mesh, tip, tip + new Vector2(-5f, 14f), 3f, honey);
			}
			else
			{
				int count = Mathf.Clamp(Mathf.RoundToInt(Vector2.Distance(gestureSource, gestureDestination) / 28f), 5, 22);
				for (int i = 1; i < count; i++)
				{
					Vector2 point = Along((float)i / (float)count);
					Disc(mesh, point, 5.5f, outline);
					Disc(mesh, point, 3.5f, honey);
				}
				Vector2 axis = (gestureDestination - Along(0.92f)).normalized;
				Vector2 normal = new Vector2(0f - axis.y, axis.x);
				for (int side = -1; side <= 1; side += 2)
				{
					Vector2 end2 = gestureDestination - axis * 18f + normal * side * 13f;
					Segment(mesh, gestureDestination, end2, 9f, outline);
					Segment(mesh, gestureDestination, end2, 4f, honey);
				}
			}
			Vector2 touch = (tapGesture ? gestureSource : Along(travel));
			float pulse = Mathf.Sin(phase * 3.14159265f);
			Disc(mesh, touch, 18f + pulse * 5f, new Color(0.98f, 0.75f, 0.36f, 0.48f));
			Disc(mesh, touch, 9f, honey);
			if (tapGesture && !staticGesture)
			{
				touch += Vector2.down * 6f * (1f - Mathf.Pow(pulse, 4f));
			}
			Vector2 finger = touch + new Vector2(7f, -6f);
			Vector2 palm = touch + new Vector2(29f, -36f);
			Vector2 thumb = touch + new Vector2(9f, -30f);
			Vector2 knuckle = touch + new Vector2(34f, -23f);
			Vector2 wrist = touch + new Vector2(30f, -54f);
			for (int pass = 0; pass < 2; pass++)
			{
				float inset = (float)pass * 3.5f;
				Color32 tint2 = ((pass == 0) ? outline : cream);
				HandStroke(finger, palm, 10f - inset, tint2);
				HandStroke(thumb, palm, 9f - inset, tint2);
				HandStroke(knuckle, palm, 14f - inset, tint2);
				HandStroke(palm, wrist, 15f - inset, tint2);
			}
			Segment(mesh, wrist + new Vector2(-9f, -1f), wrist + new Vector2(9f, -1f), 3f, honey);
			Vector2 Along(float t)
			{
				return Vector2.Lerp(gestureSource, gestureDestination, t) + lift * (4f * t * (1f - t));
			}
			Vector2 ArcPoint(float angle)
			{
				return arc + 28f * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
			}
			void HandStroke(Vector2 start, Vector2 end, float radius, Color tint)
			{
				Segment(mesh, start, end, radius * 2f, tint, true);
				Disc(mesh, start, radius, tint);
				Disc(mesh, end, radius, tint);
			}
		}

		internal static void Disc(VertexHelper mesh, Vector2 center, float radius, Color tint, int sides = 16)
		{
			int first = mesh.currentVertCount;
			mesh.AddVert(center, tint, Vector2.zero);
			for (int i = 0; i < sides; i++)
			{
				float angle = (float)(i * 2) * 3.14159265f / (float)sides;
				mesh.AddVert(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, tint, Vector2.zero);
				mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % sides);
			}
		}

		private void DrawReturnArea(VertexHelper mesh)
		{
			Color32 ink = (returnReady ? new Color32(61, 107, 76, 245) : new Color32(102, 131, 96, 150));
			Color32 cream = (returnReady ? new Color32(byte.MaxValue, 248, 209, 250) : new Color32(252, 245, 220, 175));
			Brackets(mesh, returnArea, ink, cream);
			Vector2 center = new Vector2(returnArea.center.x, returnArea.yMax - 23f);
			Disc(mesh, center, 27f, cream, 24);
			Vector2 tip = center + Vector2.down * 7f;
			Segment(mesh, center + Vector2.up * 12f, tip, 4f, ink);
			Segment(mesh, tip, tip + new Vector2(-7f, 7f), 4f, ink);
			Segment(mesh, tip, tip + new Vector2(7f, 7f), 4f, ink);
			Vector2 lower = center + Vector2.down * 13f;
			Segment(mesh, lower + Vector2.left * 12f, lower + Vector2.right * 12f, 4f, ink);
		}

		private static void Brackets(VertexHelper mesh, Rect cell, bool recovery)
		{
			Color32 outline = new Color32(48, 66, 49, byte.MaxValue);
			Color32 ivory = (recovery ? new Color32(byte.MaxValue, 200, 166, byte.MaxValue) : new Color32(byte.MaxValue, 232, 157, byte.MaxValue));
			Brackets(mesh, cell, outline, ivory);
		}

		private static void Brackets(VertexHelper mesh, Rect cell, Color outline, Color ivory)
		{
			float length = Mathf.Clamp(Mathf.Min(cell.width, cell.height) * 0.3f, 8f, 26f);
			for (int sx = -1; sx <= 1; sx += 2)
			{
				for (int sy = -1; sy <= 1; sy += 2)
				{
					Vector2 corner = cell.center + new Vector2((float)sx * cell.width * 0.5f, (float)sy * cell.height * 0.5f);
					Vector2 across = corner - Vector2.right * sx * length;
					Vector2 up = corner - Vector2.up * sy * length;
					Segment(mesh, across, corner, 8f, outline);
					Segment(mesh, corner, up, 8f, outline);
					Segment(mesh, across, corner, 4f, ivory);
					Segment(mesh, corner, up, 4f, ivory);
				}
			}
		}

		private static void Segment(VertexHelper mesh, Vector2 a, Vector2 b, float thickness, Color tint, bool roundCaps = false)
		{
			Vector2 axis = (b - a).normalized;
			Vector2 normal = new Vector2(0f - axis.y, axis.x) * (thickness * 0.5f);
			Vector2 cap = (roundCaps ? Vector2.zero : (axis * thickness * 0.5f));
			int vertex = mesh.currentVertCount;
			mesh.AddVert(a - cap - normal, tint, Vector2.zero);
			mesh.AddVert(a - cap + normal, tint, Vector2.zero);
			mesh.AddVert(b + cap + normal, tint, Vector2.zero);
			mesh.AddVert(b + cap - normal, tint, Vector2.zero);
			mesh.AddTriangle(vertex, vertex + 1, vertex + 2);
			mesh.AddTriangle(vertex + 2, vertex + 3, vertex);
		}

		internal static void Leaf(VertexHelper mesh, Vector2 center, float angle, float length, float width, Color tint)
		{
			float radians = angle * (3.14159265f / 180f);
			Vector2 axis = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
			Vector2 normal = new Vector2(0f - axis.y, axis.x);
			int first = mesh.currentVertCount;
			mesh.AddVert(center, tint, Vector2.zero);
			for (int i = 0; i < 16; i++)
			{
				float theta = (float)(i * 2) * 3.14159265f / 16f;
				float curve = Mathf.Cos(theta);
				Vector2 p = center + axis * (curve * length) + normal * (Mathf.Sin(theta) * (1f - 0.48f * Mathf.Abs(curve)) * width);
				mesh.AddVert(p, tint, Vector2.zero);
				mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % 16);
			}
		}
	}
}
