using UnityEngine;

namespace Bluzzle.Art
{
    /// <summary>Serializable visual fixture for the isolated calibration scene.</summary>
    [ExecuteAlways, RequireComponent(typeof(BlockSurface))]
    public sealed class CalibrationPaint : MonoBehaviour
    {
        public Color paint = Color.white;
        [Range(0, 1)] public float gloss = .17f;
        [Range(0, 1)] public float rim = .12f;
        private void OnEnable() { Apply(); }
        private void OnValidate() { Apply(); }
        private void Apply() { GetComponent<BlockSurface>().SetLook(paint, gloss, rim); }
    }
}
