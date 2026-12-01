using System.IO;
using System.Linq;
using Bluzzle.Art;
using Bluzzle.Game;
using Bluzzle.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Bluzzle.EditorTools
{
    public static class BluzzleGameBuilder
    {
        public const string Scene="Assets/Scenes/Bluzzle.unity";
        [MenuItem("Bluzzle/Build playable game")]
        public static void Build()
        {
            if(EditorApplication.isPlaying){Debug.LogError("Stop Play before building the game scene");return;}
            if(Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Any(i=>UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty))
            {Debug.LogError("Save the current scene before building Bluzzle");return;}
            foreach(string path in new[]{"Assets/Art/Fonts","Assets/Prefabs/Blocks","Assets/Prefabs/Board","Assets/Settings"})Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
            if(!Shader.Find("TextMeshPro/Distance Field"))
            {
                var package="Library/PackageCache/com.unity.textmeshpro@3.0.7/Package Resources/TMP Essential Resources.unitypackage";
                if(!File.Exists(package))throw new System.IO.FileNotFoundException("TMP Essential Resources package is missing",package);
                AssetDatabase.importPackageCompleted+=EssentialsReady;
                AssetDatabase.ImportPackage(package,false);
                return;
            }
            const string configPath="Assets/Settings/BluzzleGameTuning.asset";
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>(configPath);
            if(!tuning){tuning=ScriptableObject.CreateInstance<GameTuning>();AssetDatabase.CreateAsset(tuning,configPath);}
            tuning.visuals=AssetDatabase.LoadAssetAtPath<VisualProfile>("Assets/Settings/BluzzleVisualProfile.asset");
            tuning.blockMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Models/Block.asset");
            tuning.tileMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Models/Tile.asset");
            tuning.frameMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Models/Frame.asset");
            tuning.floorMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Models/Floor.asset");
            tuning.blockMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Block.mat");
            tuning.backgroundMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Background.mat");
            tuning.glowMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Glow.mat");
            if(!tuning.glowMaterial){tuning.glowMaterial=new Material(Shader.Find("Bluzzle/Glow"));AssetDatabase.CreateAsset(tuning.glowMaterial,"Assets/Art/Materials/Glow.mat");}
            tuning.font=Font();
            tuning.music=AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio/Music"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            tuning.sounds=AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio/SFX"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            EditorUtility.SetDirty(tuning);
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cameraObject=new GameObject("Orthographic camera",typeof(Camera),typeof(AudioListener),typeof(UniversalAdditionalCameraData),typeof(PortraitCamera));
            cameraObject.tag="MainCamera";var camera=cameraObject.GetComponent<Camera>();camera.orthographic=true;camera.orthographicSize=7.466667f;camera.nearClipPlane=.1f;camera.farClipPlane=80;camera.allowHDR=true;
            float tilt=tuning.visuals.cameraTilt*Mathf.Deg2Rad;var aim=new Vector3(0,0,-.07f);camera.transform.position=aim+new Vector3(0,Mathf.Cos(tilt),-Mathf.Sin(tilt))*20;camera.transform.LookAt(aim,Vector3.forward);
            cameraObject.GetComponent<PortraitCamera>().Configure(tuning.visuals);cameraObject.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
            var light=new GameObject("Softbox sun",typeof(Light)).GetComponent<Light>();light.type=LightType.Directional;light.intensity=1;light.shadows=LightShadows.Soft;light.shadowStrength=.65f;light.shadowBias=.015f;light.shadowNormalBias=.05f;light.transform.rotation=Quaternion.LookRotation(new Vector3(.25f,-1,-.4f));
            RenderSettings.sun=light;RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.3f,.3f,.4f);RenderSettings.skybox=null;
            var floor=new GameObject("Shader backdrop",typeof(MeshFilter),typeof(MeshRenderer));floor.GetComponent<MeshFilter>().sharedMesh=tuning.floorMesh;floor.GetComponent<MeshRenderer>().sharedMaterial=tuning.backgroundMaterial;floor.transform.position=new Vector3(0,-.3f,0);
            var volume=new GameObject("Mobile bloom",typeof(Volume)).GetComponent<Volume>();volume.isGlobal=true;
            const string volumePath="Assets/Settings/BluzzleBloom.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(volumePath);
            if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,volumePath);var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.22f);bloom.threshold.Override(1.15f);bloom.scatter.Override(.5f);bloom.highQualityFiltering.Override(false);AssetDatabase.AddObjectToAsset(bloom,profile);}
            volume.sharedProfile=profile;
            var root=new GameObject("Bluzzle game");root.AddComponent<BluzzleSession>().Configure(tuning,camera,floor.GetComponent<MeshRenderer>());
            Prefab("Assets/Prefabs/Blocks/PaintedBlock.prefab",tuning.blockMesh,tuning.blockMaterial);
            Prefab("Assets/Prefabs/Board/Tile.prefab",tuning.tileMesh,tuning.blockMaterial);
            EditorSceneManager.SaveScene(scene,Scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;PlayerSettings.companyName="PuzzleBoom";PlayerSettings.productName="Bluzzle";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.puzzleboom.bluzzle");
            AssetDatabase.SaveAssets();BluzzleSceneAuthoring.Generate();Debug.Log("Bluzzle playable scene built: "+Scene);
        }
        private static void EssentialsReady(string package)
        {AssetDatabase.importPackageCompleted-=EssentialsReady;EditorApplication.delayCall+=Build;}
        private static TMP_FontAsset Font()
        {
            const string path="Assets/Art/Fonts/LilitaOne SDF.asset";
            var asset=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);if(asset)return asset;
            var source=AssetDatabase.LoadAssetAtPath<UnityEngine.Font>("Assets/Art/Fonts/LilitaOne-Regular.ttf");
            asset=TMP_FontAsset.CreateFontAsset(source,72,10,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,1024,1024,AtlasPopulationMode.Dynamic,true);
            asset.name="LilitaOne SDF";asset.TryAddCharacters(Enumerable.Range(32,95).Select(i=>(uint)i).ToArray(),out _);
            asset.material.EnableKeyword("OUTLINE_ON");asset.material.SetFloat("_OutlineWidth",.17f);asset.material.SetColor("_OutlineColor",new Color32(15,17,33,255));
            asset.material.EnableKeyword("UNDERLAY_ON");asset.material.SetFloat("_UnderlayOffsetY",-.7f);asset.material.SetFloat("_UnderlayDilate",.15f);asset.material.SetFloat("_UnderlaySoftness",.05f);asset.material.SetColor("_UnderlayColor",new Color(0,0,.02f,.8f));
            AssetDatabase.CreateAsset(asset,path);AssetDatabase.AddObjectToAsset(asset.material,asset);foreach(var texture in asset.atlasTextures)AssetDatabase.AddObjectToAsset(texture,asset);EditorUtility.SetDirty(asset);return asset;
        }
        private static void Prefab(string path,Mesh mesh,Material material)
        {var node=new GameObject(Path.GetFileNameWithoutExtension(path),typeof(MeshFilter),typeof(MeshRenderer),typeof(BlockSurface));node.GetComponent<MeshFilter>().sharedMesh=mesh;node.GetComponent<MeshRenderer>().sharedMaterial=material;PrefabUtility.SaveAsPrefabAsset(node,path);Object.DestroyImmediate(node);}
    }
}
