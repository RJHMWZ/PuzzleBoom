using UnityEngine;

namespace Bluzzle.Art
{
	[ExecuteAlways]
	[RequireComponent(typeof(MeshRenderer))]
	public sealed class BlockSurface : MonoBehaviour
	{
		private static readonly int ActionAccent = Shader.PropertyToID("_ActionAccent");

		private Vector4 actionAccent;

		private static readonly int ShatterMotion = Shader.PropertyToID("_ShatterMotion");

		private Vector4 shatterMotion;

		private static readonly int ClearPreview = Shader.PropertyToID("_ClearPreview");

		private static readonly int Tint = Shader.PropertyToID("_Tint");

		private static readonly int Gloss = Shader.PropertyToID("_Gloss");

		private static readonly int Rim = Shader.PropertyToID("_Rim");

		private static readonly int Glint = Shader.PropertyToID("_Glint");

		private static readonly int Flash = Shader.PropertyToID("_Flash");

		private static readonly int Dim = Shader.PropertyToID("_Dim");

		private static readonly int Emission = Shader.PropertyToID("_Emission");

		private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

		[SerializeField]
		private Color paint = Color.white;

		[SerializeField]
		private float gloss = 0.5f;

		[SerializeField]
		private float rim = 0.5f;

		[SerializeField]
		private float dim;

		[SerializeField]
		private float emission;

		[SerializeField]
		private Color glowColor;

		[SerializeField]
		[HideInInspector]
		private Vector4 authoredPreview;

		[Tooltip("Use this block's Inspector appearance in the running game.")]
		public bool OverrideLook;

		[SerializeField]
		[HideInInspector]
		private Vector4 inlayUV;

		[SerializeField]
		[HideInInspector]
		private float inlayOpacity;

		[SerializeField]
		[HideInInspector]
		private int plateIndex = -1;

		private static readonly int PlateIndex = Shader.PropertyToID("_PlateIndex");

		[SerializeField]
		[HideInInspector]
		private Color inlayTint = Color.white;

		private static readonly int InlayUV = Shader.PropertyToID("_InlayUV");

		private static readonly int Ink = Shader.PropertyToID("_Ink");

		private static readonly int InlayTint = Shader.PropertyToID("_InlayTint");

		private MeshRenderer target;

		private MaterialPropertyBlock properties;

		private Color lastPaint;

		private Color lastEmissionColor;

		private Vector4 lastSweep;

		private Vector4 lastClearPreview;

		private float lastGloss;

		private float lastRim;

		private float lastFlash;

		private float lastDim;

		private float lastEmission;

		private bool applied;

		public void Accent(float strength, float progress = 0f, SurfaceAccent kind = SurfaceAccent.AmberRing)
		{
			Vector4 value = ((strength > 0f) ? new Vector4(strength, progress, (float)kind, 0f) : Vector4.zero);
			if (!(actionAccent == value))
			{
				actionAccent = value;
				if (properties == null)
				{
					ApplySerializedLook();
				}
				properties.SetVector(ActionAccent, value);
				target.SetPropertyBlock(properties);
			}
		}

		public void Shatter(float progress, float intensity = 0f)
		{
			Vector4 state = new Vector4(progress, intensity, 0f, 0f);
			if (!(shatterMotion == state))
			{
				if (properties == null)
				{
					ApplySerializedLook();
				}
				shatterMotion = state;
				properties.SetVector(ShatterMotion, state);
				target.SetPropertyBlock(properties);
			}
		}

		public void Inlay(Vector4 uv, float opacity, Color tint, int plate = -1)
		{
			if (!(inlayUV == uv) || inlayOpacity != opacity || !(inlayTint == tint) || plateIndex != plate)
			{
				inlayUV = uv;
				inlayOpacity = opacity;
				inlayTint = tint;
				plateIndex = plate;
				if (properties == null)
				{
					ApplySerializedLook();
				}
				properties.SetFloat(PlateIndex, plateIndex);
				properties.SetVector(InlayUV, uv);
				properties.SetFloat(Ink, opacity);
				properties.SetColor(InlayTint, tint);
				target.SetPropertyBlock(properties);
			}
		}

		public void ClearInlay()
		{
			Inlay(default(Vector4), 0f, Color.white);
		}

		private void OnEnable()
		{
			applied = false;
			ApplySerializedLook();
		}

		private void OnValidate()
		{
			applied = false;
			ApplySerializedLook();
		}

		private void ApplySerializedLook()
		{
			Color color = paint;
			float num = gloss;
			float num2 = rim;
			float num3 = dim;
			float num4 = emission;
			Color emissionColor = glowColor;
			Vector4 clearPreview = authoredPreview;
			SetLook(color, num, num2, default(Vector4), 0f, num3, num4, emissionColor, clearPreview);
		}

		public void CopyLook(BlockSurface source)
		{
			Color color = source.paint;
			float num = source.gloss;
			float num2 = source.rim;
			float num3 = source.dim;
			float num4 = source.emission;
			Color emissionColor = source.glowColor;
			SetLook(color, num, num2, default(Vector4), 0f, num3, num4, emissionColor);
		}

		public void SetLook(Color paint, float gloss, float rim, Vector4 sweep = default(Vector4), float flash = 0f, float dim = 0f, float emission = 0f, Color emissionColor = default(Color), Vector4 clearPreview = default(Vector4))
		{
			dim = Mathf.Clamp01(dim);
			if (!Application.isPlaying)
			{
				this.paint = paint;
				this.gloss = gloss;
				this.rim = rim;
				this.dim = dim;
				this.emission = emission;
				glowColor = emissionColor;
				authoredPreview = clearPreview;
			}
			if (!applied || !lastPaint.Equals(paint) || !lastSweep.Equals(sweep) || !lastClearPreview.Equals(clearPreview) || lastGloss != gloss || lastRim != rim || lastFlash != flash || lastDim != dim || lastEmission != emission || !lastEmissionColor.Equals(emissionColor))
			{
				if (!target)
				{
					target = GetComponent<MeshRenderer>();
				}
				if (properties == null)
				{
					properties = new MaterialPropertyBlock();
				}
				properties.SetFloat(PlateIndex, plateIndex);
				properties.SetVector(InlayUV, inlayUV);
				properties.SetFloat(Ink, inlayOpacity);
				properties.SetColor(InlayTint, inlayTint);
				properties.SetVector(ClearPreview, clearPreview);
				properties.SetVector(ShatterMotion, shatterMotion);
				properties.SetVector(ActionAccent, actionAccent);
				properties.SetColor(Tint, paint);
				properties.SetFloat(Gloss, gloss);
				properties.SetFloat(Rim, rim);
				properties.SetVector(Glint, sweep);
				properties.SetFloat(Flash, flash);
				properties.SetFloat(Dim, dim);
				properties.SetFloat(Emission, emission);
				properties.SetColor(EmissionColor, emissionColor);
				target.SetPropertyBlock(properties);
				lastPaint = paint;
				lastSweep = sweep;
				lastClearPreview = clearPreview;
				lastGloss = gloss;
				lastRim = rim;
				lastFlash = flash;
				lastDim = dim;
				lastEmission = emission;
				lastEmissionColor = emissionColor;
				applied = true;
			}
		}
	}
}
