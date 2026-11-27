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
        [Header("Provisional tuning: not extracted from APK; compare against later stages")]
        public int stageScoreStep=150;
        public int multiLineRotationReward=1;
        public int allClearBonus=100;
        public int comboLineBonus=5;
        public float rushSecondsPerLine=5;
        public float goldenLifetime=18;
        public int goldenEveryMoves=9;
        public int stoneHits=2;
        public int risingRowsFromStage=5;
        public int risingEveryMoves=12;
        public string[] shapeCatalogue={"X","XX","XXX","XXXX","XXXXX","XX/XX","XX/XX/XX","X./XX","X./X./XX","XXX/.X.","XX./.XX","X../XXX","X../X../XXX","X.X/XXX","XXX/.X./.X."};
    }
}
