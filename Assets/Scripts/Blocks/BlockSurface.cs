using UnityEngine;

namespace Bluzzle.Art
{
    public enum SurfaceAccent { AmberRing, LeafRing, Glaze }

    /// <summary>Presentation-only instance data. Shared materials are never mutated.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class BlockSurface : MonoBehaviour
    {
        private static readonly int ActionAccent=Shader.PropertyToID("_ActionAccent");
        private Vector4 actionAccent;

        public void Accent(float strength,float progress=0,SurfaceAccent kind=SurfaceAccent.AmberRing)
        {
            var value=strength>0?new Vector4(strength,progress,(float)kind,0):Vector4.zero;
            if(actionAccent==value)return;
            actionAccent=value;
            if(properties==null)ApplySerializedLook();
            properties.SetVector(ActionAccent,value);
            target.SetPropertyBlock(properties);
        }

        private static readonly int ShatterMotion=Shader.PropertyToID("_ShatterMotion");
        private Vector4 shatterMotion;
        public void Shatter(float progress,float intensity=0)
        {
            var state=new Vector4(progress,intensity,0,0);
            if(shatterMotion==state)return;
            if(properties==null)ApplySerializedLook();
            shatterMotion=state;
            properties.SetVector(ShatterMotion,state);
            target.SetPropertyBlock(properties);
        }
        private static readonly int ClearPreview = Shader.PropertyToID("_ClearPreview");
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
        [SerializeField, HideInInspector] private Vector4 authoredPreview;
        [Tooltip("Use this block's Inspector appearance in the running game.")]
        public bool OverrideLook;
        [SerializeField, HideInInspector] private Vector4 inlayUV;
        [SerializeField, HideInInspector] private float inlayOpacity;
        [SerializeField, HideInInspector] private int plateIndex=-1;
        private static readonly int PlateIndex=Shader.PropertyToID("_PlateIndex");
        [SerializeField, HideInInspector] private Color inlayTint=Color.white;
        private static readonly int InlayUV=Shader.PropertyToID("_InlayUV"), Ink=Shader.PropertyToID("_Ink"), InlayTint=Shader.PropertyToID("_InlayTint");
        public void Inlay(Vector4 uv,float opacity,Color tint,int plate=-1)
        {
            if(inlayUV==uv && inlayOpacity==opacity && inlayTint==tint && plateIndex==plate)return;
            inlayUV=uv;inlayOpacity=opacity;inlayTint=tint;plateIndex=plate;
            if(properties==null)ApplySerializedLook();
            properties.SetFloat(PlateIndex,plateIndex);properties.SetVector(InlayUV,uv);properties.SetFloat(Ink,opacity);properties.SetColor(InlayTint,tint);
            target.SetPropertyBlock(properties);
        }
        public void ClearInlay()=>Inlay(default,0,Color.white);
        private void OnEnable(){applied=false;ApplySerializedLook();}
        private void OnValidate(){applied=false;ApplySerializedLook();}
        private void ApplySerializedLook(){SetLook(paint,gloss,rim,dim:dim,emission:emission,emissionColor:glowColor,clearPreview:authoredPreview);}
        public void CopyLook(BlockSurface source){SetLook(source.paint,source.gloss,source.rim,dim:source.dim,emission:source.emission,emissionColor:source.glowColor);}
        private MeshRenderer target;
        private MaterialPropertyBlock properties;
        private Color lastPaint, lastEmissionColor;
        private Vector4 lastSweep,lastClearPreview;
        private float lastGloss, lastRim, lastFlash, lastDim, lastEmission;
        private bool applied;

        public void SetLook(Color paint, float gloss, float rim, Vector4 sweep = default,
            float flash = 0, float dim = 0, float emission = 0, Color emissionColor = default, Vector4 clearPreview = default)
        {
            dim = Mathf.Clamp01(dim);
            if(!Application.isPlaying){this.paint=paint;this.gloss=gloss;this.rim=rim;this.dim=dim;this.emission=emission;glowColor=emissionColor;authoredPreview=clearPreview;}
            // Preview resets and expired gold used to upload identical instance data every frame.
            if (applied && lastPaint.Equals(paint) && lastSweep.Equals(sweep) &&
                lastClearPreview.Equals(clearPreview) && lastGloss == gloss && lastRim == rim && lastFlash == flash &&
                lastDim == dim && lastEmission == emission && lastEmissionColor.Equals(emissionColor)) return;
            if (!target) target = GetComponent<MeshRenderer>();
            if (properties == null) properties = new MaterialPropertyBlock();
            properties.SetFloat(PlateIndex,plateIndex);properties.SetVector(InlayUV,inlayUV);properties.SetFloat(Ink,inlayOpacity);properties.SetColor(InlayTint,inlayTint);
            properties.SetVector(ClearPreview,clearPreview);
            properties.SetVector(ShatterMotion,shatterMotion);
            properties.SetVector(ActionAccent,actionAccent);
            properties.SetColor(Tint, paint);
            properties.SetFloat(Gloss, gloss);
            properties.SetFloat(Rim, rim);
            properties.SetVector(Glint, sweep);
            properties.SetFloat(Flash, flash);
            properties.SetFloat(Dim, dim);
            properties.SetFloat(Emission, emission);
            properties.SetColor(EmissionColor, emissionColor);
            target.SetPropertyBlock(properties);
            lastPaint=paint;lastSweep=sweep;lastClearPreview=clearPreview;lastGloss=gloss;lastRim=rim;lastFlash=flash;
            lastDim=dim;lastEmission=emission;lastEmissionColor=emissionColor;applied=true;
        }
    }
}
