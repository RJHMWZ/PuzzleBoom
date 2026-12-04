using Bluzzle.Art;
using UnityEngine;

namespace Bluzzle.Presentation
{
	public sealed class BlockVisual
	{
		public readonly Transform Transform;

		public readonly BlockSurface Surface;

		public readonly MeshRenderer Renderer;

		public Color Color;

		public float Gloss;

		public float Rim;

		internal int FractureTurns;

		internal float ClearDelay;

		public readonly MeshFilter Filter;

		private bool gold;

		private float goldEmission;

		private float flash;

		private float dim;

		private float emission;

		private float previewDim;

		private float previewFlash;

		private Vector4 glint;

		private Vector4 clearPreview;

		public BlockVisual(GameObject node)
		{
			Transform = node.transform;
			Surface = node.GetComponent<BlockSurface>();
			Renderer = node.GetComponent<MeshRenderer>();
			Filter = node.GetComponent<MeshFilter>();
		}

		public void Look(float flash = 0f, float dim = 0f, float emission = 0f, Vector4 sweep = default(Vector4))
		{
			this.flash = flash;
			this.dim = dim;
			this.emission = emission;
			glint = sweep;
			Apply();
		}

		public void ResetLook()
		{
			Surface.ClearInlay();
			Surface.Shatter(0f);
			Surface.Accent(0f);
			FractureTurns = 0;
			ClearDelay = 0f;
			gold = false;
			goldEmission = (flash = (dim = (emission = (previewDim = (previewFlash = 0f)))));
			glint = (clearPreview = default(Vector4));
			Apply();
		}

		public void Preview(float dim = 0f, float flash = 0f)
		{
			previewDim = dim;
			previewFlash = flash;
			Apply();
		}

		public void ClearLinePreview(Vector4 value)
		{
			clearPreview = value;
			Apply();
		}

		public void Sweep(Vector4 value)
		{
			glint = value;
			Apply();
		}

		public void Gold(bool active, float phase)
		{
			gold = active;
			goldEmission = (active ? 0.1f : 0f);
			Apply();
		}

		private void Apply()
		{
			if ((bool)Transform)
			{
				float glow = Mathf.Max(emission, goldEmission);
				Surface.SetLook(gold ? Color.Lerp(Color, new Color(1f, 0.94f, 0.63f), 0.7f) : Color, Gloss, Rim, glint, Mathf.Max(flash, previewFlash), Mathf.Max(dim, previewDim), glow, (glow > 0f) ? new Color(1f, 0.55f, 0.06f) : default(Color), clearPreview);
			}
		}
	}
}
