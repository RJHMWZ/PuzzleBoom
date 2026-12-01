using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>Presentation-only instance data. Shared materials are never mutated.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class BlockSurface : MonoBehaviour
    {
        private static readonly int Tint = Shader.PropertyToID("_Tint");
        private static readonly int Gloss = Shader.PropertyToID("_Gloss");
        private static readonly int Rim = Shader.PropertyToID("_Rim");
        private static readonly int Glint = Shader.PropertyToID("_Glint");
        private static readonly int Flash = Shader.PropertyToID("_Flash");
        private static readonly int Dim = Shader.PropertyToID("_Dim");
        private static readonly int Emission = Shader.PropertyToID("_Emission");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        [SerializeField] private Color paint=Color.white;
        [SerializeField] private float gloss=.5f,rim=.5f,dim,emission;
        [SerializeField] private Color glowColor;
        [Tooltip("Use this block's Inspector appearance in the running game.")]
        public bool OverrideLook;
        private void OnEnable(){applied=false;ApplySerializedLook();}
        private void OnValidate(){applied=false;ApplySerializedLook();}
        private void ApplySerializedLook(){SetLook(paint,gloss,rim,dim:dim,emission:emission,emissionColor:glowColor);}
        public void CopyLook(BlockSurface source){SetLook(source.paint,source.gloss,source.rim,dim:source.dim,emission:source.emission,emissionColor:source.glowColor);}
        private MeshRenderer target;
        private MaterialPropertyBlock properties;
        private Color lastPaint, lastEmissionColor;
        private Vector4 lastSweep;
        private float lastGloss, lastRim, lastFlash, lastDim, lastEmission;
        private bool applied;

        public void SetLook(Color paint, float gloss, float rim, Vector4 sweep = default,
            float flash = 0, float dim = 0, float emission = 0, Color emissionColor = default)
        {
            dim = Mathf.Clamp01(dim);
            if(!Application.isPlaying){this.paint=paint;this.gloss=gloss;this.rim=rim;this.dim=dim;this.emission=emission;glowColor=emissionColor;}
            // Preview resets and expired gold used to upload identical instance data every frame.
            if (applied && lastPaint.Equals(paint) && lastSweep.Equals(sweep) &&
                lastGloss == gloss && lastRim == rim && lastFlash == flash &&
                lastDim == dim && lastEmission == emission && lastEmissionColor.Equals(emissionColor)) return;
            if (!target) target = GetComponent<MeshRenderer>();
            if (properties == null) properties = new MaterialPropertyBlock();
            properties.SetColor(Tint, paint);
            properties.SetFloat(Gloss, gloss);
            properties.SetFloat(Rim, rim);
            properties.SetVector(Glint, sweep);
            properties.SetFloat(Flash, flash);
            properties.SetFloat(Dim, dim);
            properties.SetFloat(Emission, emission);
            properties.SetColor(EmissionColor, emissionColor);
            target.SetPropertyBlock(properties);
            lastPaint=paint;lastSweep=sweep;lastGloss=gloss;lastRim=rim;lastFlash=flash;
            lastDim=dim;lastEmission=emission;lastEmissionColor=emissionColor;applied=true;
        }
    }
}
