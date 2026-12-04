using UnityEngine;
using UnityEngine.Serialization;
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
        [Range(.1f,.8f)] public float revealSeconds=.55f;
        [Range(.5f,1)] public float predictionInk=.98f;
        public static Rect PlateRegion(int index)=>new Rect(index%2*.5f,(2-index/2)/3f,.5f,1f/3);
        public int PlateIndex(int level)=>plates!=null&&plates.Length>0?(level-1)%Mathf.Min(plates.Length,5):-1;
        public static Rect SymbolRegion(int index)=>new Rect(.5f+(index%3)/6f,(1-index/3)/6f,1f/6,1f/6);
        [Header("Tile feedback")]
        [Range(0,1)] public float rushAfterglow=.88f;
        [Range(.18f,.42f)] public float flipTurnSeconds=.29f;
        [Range(0,.30f)] public float mosaicGlaze=.21f;

        [Header("Round finish")]
        [Range(.6f,2f)] public float flipBloomSeconds=1.55f;
        [FormerlySerializedAs("mosaicPrintSeconds"),Range(.35f,2f)] public float mosaicBloomSeconds=1.65f;
        [Range(.2f,.8f)] public float failureWiltSeconds=.48f;

        [System.Serializable]
        public struct RoundLimits
        {
            [Min(1)] public int seconds;
            [Min(1)] public int moves;

            public RoundLimits(int seconds,int moves)
            {
                this.seconds=seconds;
                this.moves=moves;
            }
        }

        private static readonly RoundLimits[] DefaultFlipLimits=
        {
            new RoundLimits(45,3),new RoundLimits(90,4),new RoundLimits(95,4),
            new RoundLimits(105,5),new RoundLimits(110,5),new RoundLimits(120,6),
            new RoundLimits(125,6),new RoundLimits(135,7),new RoundLimits(145,7),new RoundLimits(150,8)
        };
        private static readonly RoundLimits[] DefaultMosaicLimits=
        {
            new RoundLimits(65,7),new RoundLimits(70,7),new RoundLimits(75,8),
            new RoundLimits(90,9),new RoundLimits(100,10),new RoundLimits(105,10),
            new RoundLimits(115,11),new RoundLimits(120,11),new RoundLimits(130,12),new RoundLimits(145,13)
        };

        [Header("Attempt limits by level")]
        [SerializeField, Tooltip("Flip levels 1 to 10. Level 1 is untimed. Moves are capped at one or two above par.")] private RoundLimits[] flipLimits=(RoundLimits[])DefaultFlipLimits.Clone();
        [SerializeField, Tooltip("Mosaic levels 1 to 10. Level 1 is untimed.")] private RoundLimits[] mosaicLimits=(RoundLimits[])DefaultMosaicLimits.Clone();

        public RoundLimits LimitsFor(Bluzzle.Presentation.GameMode mode,int level,int par=0)
        {
            bool flip=mode==Bluzzle.Presentation.GameMode.Flip;
            var levels=flip?flipLimits:mosaicLimits;
            int index=DemoProgression.Clamp(level)-1;
            var limits=levels!=null&&index<levels.Length&&levels[index].seconds>0&&levels[index].moves>0
                ?levels[index]:(flip?DefaultFlipLimits:DefaultMosaicLimits)[index];
            if(flip&&par>0)limits.moves=Mathf.Clamp(limits.moves,par+1,par+2);
            return limits;
        }
    }
}
