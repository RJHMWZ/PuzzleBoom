using UnityEngine;

namespace Bluzzle.Art
{
    [CreateAssetMenu(menuName = "Bluzzle/Visual profile")]
    public sealed class VisualProfile : ScriptableObject
    {
        [Header("Sunny garden presentation")]
        public Vector2Int boardSize = new Vector2Int(8, 10);
        [Range(10, 40)] public float cameraTilt = 21;
        public float referenceWidth = 8.4f;
        public float referenceAspect = 900f / 1600f;
        public Vector3 blockSize = new Vector3(.90f, .90f, .90f);
        [Range(.01f, .15f)] public float bevel = .10f;
        [Range(1, 4)] public int bevelSegments = 1;
        // Fitted against unobstructed pixels in the supplied first-stage capture.
        public Color top = new Color32(255, 249, 233, 255);
        public Color bottom = new Color32(246, 244, 220, 255);
        public Color glow = new Color32(255, 252, 241, 255);
        public Color board = new Color32(220, 230, 208, 255);
        public Color frame = new Color32(174, 197, 156, 255);
        public Color[] palette = {
            new Color32(231,119,103,255), new Color32(242,190,71,255),
            new Color32(104,172,129,255), new Color32(99,157,199,255),
            new Color32(170,139,192,255), new Color32(228,157,95,255),
            new Color32(80,164,160,255)
        };
        [Range(0, 1)] public float gloss = .12f;
        [Range(0, 1)] public float rim = .06f;
        [Range(0, 1)] public float ambient = .82f;
        public Vector2 glossBand = new Vector2(.13f, .16f);
        public Vector2 poolRadii = new Vector2(4.75f, 6.75f);
    }
}
