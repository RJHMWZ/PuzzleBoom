using UnityEngine;

namespace Bluzzle.Art
{
    [CreateAssetMenu(menuName = "Bluzzle/Visual profile")]
    public sealed class VisualProfile : ScriptableObject
    {
        [Header("Measured first-stage reference; calibration estimates")]
        public Vector2Int boardSize = new Vector2Int(6, 8);
        [Range(10, 40)] public float cameraTilt = 21;
        public float referenceWidth = 8.4f;
        public float referenceAspect = 900f / 1600f;
        public Vector3 blockSize = new Vector3(.90f, .90f, .90f);
        [Range(.01f, .15f)] public float bevel = .10f;
        [Range(1, 4)] public int bevelSegments = 1;
        // Fitted against unobstructed pixels in the supplied first-stage capture.
        public Color top = new Color32(38, 35, 85, 255);
        public Color bottom = new Color32(12, 13, 32, 255);
        public Color glow = new Color32(60, 61, 131, 255);
        public Color board = new Color32(53, 53, 92, 255);
        public Color frame = new Color32(44, 44, 72, 255);
        public Color[] palette = {
            new Color32(244,55,96,255), new Color32(255,218,72,255),
            new Color32(69,225,155,255), new Color32(58,112,255,255),
            new Color32(174,116,244,255), new Color32(246,150,64,255),
            new Color32(61,206,216,255)
        };
        [Range(0, 1)] public float gloss = .17f;
        [Range(0, 1)] public float rim = .12f;
        [Range(0, 1)] public float ambient = .45f;
        public Vector2 glossBand = new Vector2(.13f, .16f);
        public Vector2 poolRadii = new Vector2(4.75f, 6.75f);
    }
}
