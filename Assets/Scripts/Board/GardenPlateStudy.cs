using Bluzzle.Art;
using Bluzzle.Game;
using UnityEngine;

namespace Bluzzle.Presentation
{
    // The authoring command places these studies under an EditorOnly root.
    [ExecuteAlways]
    public sealed class GardenPlateStudy : MonoBehaviour
    {
        public GameTuning settings;
        [Range(1,5)] public int level=1;
        public Vector2Int bounds;
        public BlockSurface[] faces;
        public Vector2[] cellCentres;
#if UNITY_EDITOR
        private void Update()
        {
            if(Application.isPlaying || !settings || faces==null || settings.plates.Length<level)return;
            var design=settings.plates[level-1];
            for(int i=0;i<faces.Length;i++)
                if(faces[i])faces[i].Inlay(design.TransferUV(level-1,cellCentres[i],bounds),1,design.tint,level-1);
        }
#endif
    }
}
