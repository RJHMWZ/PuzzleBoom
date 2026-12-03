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
        [Header("Porcelain garden • artwork")]
        public Texture2D inlayAtlas;
        [System.Serializable]
        public sealed class Plate
        {
            public string title;
            public Vector2 offsetInCells;
            [Range(.7f,1.3f)] public float scale=1;
            [ColorUsage(false)] public Color tint=Color.white;
            public Vector4 TransferUV(int index,Vector2 localCenter,Vector2Int size)
            {
                var region=PlateRegion(index);
                var extent=new Vector2(region.width/size.x,region.height/size.y)/Mathf.Max(.01f,scale);
                var center=region.center+Vector2.Scale(localCenter-offsetInCells,extent);
                return new Vector4(center.x,center.y,extent.x,extent.y);
            }
        }
        public Plate[] plates={new Plate{title="Daisy"},new Plate{title="Apple blossom"},new Plate{title="Olive"},new Plate{title="Poppy"},new Plate{title="Bluebells"}};
        public Color puzzleClay=new Color32(235,224,199,255);
        public Color puzzleGuideTint=new Color32(116,134,120,255);
        [Range(0,.4f)] public float puzzleGuideInk=.27f;
        [Range(.2f,.85f)] public float unfinishedInk=.58f;
        [Range(.1f,.8f)] public float revealSeconds=.35f;
        [Range(.5f,1)] public float predictionInk=.98f;
        public static Rect PlateRegion(int index)=>new Rect(index%2*.5f,(2-index/2)/3f,.5f,1f/3);
        public static Rect SymbolRegion(int index)=>new Rect(.5f+(index%3)/6f,(1-index/3)/6f,1f/6,1f/6);
        [Header("Observed rules")]
        public int initialRotations=3;
        public float rushSeconds=120;
        public int singleLinePoints=10;
    }
}
