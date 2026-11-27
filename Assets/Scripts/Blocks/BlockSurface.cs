using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>Presentation-only instance data. Shared materials are never mutated.</summary>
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
        private MeshRenderer target;
        private MaterialPropertyBlock properties;

        public void SetLook(Color paint, float gloss, float rim, Vector4 sweep = default,
            float flash = 0, float dim = 0, float emission = 0, Color emissionColor = default)
        {
            if (!target) target = GetComponent<MeshRenderer>();
            if (properties == null) properties = new MaterialPropertyBlock();
            properties.SetColor(Tint, paint);
            properties.SetFloat(Gloss, gloss);
            properties.SetFloat(Rim, rim);
            properties.SetVector(Glint, sweep);
            properties.SetFloat(Flash, flash);
            properties.SetFloat(Dim, Mathf.Clamp01(dim));
            properties.SetFloat(Emission, emission);
            properties.SetColor(EmissionColor, emissionColor);
            target.SetPropertyBlock(properties);
        }
    }
}
