using UnityEngine;
using Bluzzle.Art;

namespace Bluzzle.Game
{
    [CreateAssetMenu(menuName="Bluzzle/Game tuning")]
    public sealed class GameTuning : ScriptableObject
    {
        public VisualProfile visuals;
        public Mesh blockMesh, tileMesh, frameMesh, floorMesh;
        public Material blockMaterial, backgroundMaterial, glowMaterial;
        public TMPro.TMP_FontAsset font;
        public AudioClip[] music, sounds;
        [Header("Observed rules")]
        public int initialRotations=3;
        public float rushSeconds=120;
        public int singleLinePoints=10;
    }
}
