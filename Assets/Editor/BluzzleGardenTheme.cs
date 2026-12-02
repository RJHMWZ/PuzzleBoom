using System;
using System.IO;
using System.Linq;
using Bluzzle.Art;
using Bluzzle.Game;
using Bluzzle.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Bluzzle.EditorTools
{
    public static class BluzzleGardenTheme
    {
        public const string FontPath="Assets/Art/Fonts/Garden Sans SDF.asset";
        public static TMP_FontAsset CreateFont()
        {
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);if(font)return font;
            var source=AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
            font=TMP_FontAsset.CreateFontAsset(source,56,5,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,512,512,AtlasPopulationMode.Dynamic,true);
            font.name="Garden Sans SDF";font.TryAddCharacters(Enumerable.Range(32,95).Select(i=>(uint)i).ToArray(),out var missing);
            if(missing!=null&&missing.Length>0)throw new InvalidOperationException("Garden font atlas is missing ASCII characters");
            font.atlasPopulationMode=AtlasPopulationMode.Static;
            font.material.DisableKeyword("OUTLINE_ON");font.material.DisableKeyword("UNDERLAY_ON");font.material.SetFloat("_OutlineWidth",0);
            AssetDatabase.CreateAsset(font,FontPath);AssetDatabase.AddObjectToAsset(font.material,font);
            foreach(var texture in font.atlasTextures)AssetDatabase.AddObjectToAsset(texture,font);
            EditorUtility.SetDirty(font);return font;
        }
        [MenuItem("Bluzzle/Apply sunny garden theme")]
        public static void Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
            var game=Object.FindObjectOfType<BluzzleSession>();if(!game)throw new InvalidOperationException("Open Bluzzle scene first");
            long before=Directory.GetFiles("Assets","*",SearchOption.AllDirectories).Sum(p=>new FileInfo(p).Length);
            const string audit="Documentation/Verification/garden-assets.txt";
            var previousDeleted=new System.Collections.Generic.List<string>();
            if(File.Exists(audit))
            {
                var lines=File.ReadAllLines(audit);long initial;
                if(lines.Length>0&&long.TryParse(lines[0].Split('=')[1],out initial))before=initial;
                previousDeleted.AddRange(lines.Where(line=>line.StartsWith("Assets/")));
            }
            if(game.Presentation){var old=game.Presentation.gameObject;game.SetPresentation(null);Object.DestroyImmediate(old);}
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
            var v=tuning.visuals;v.boardSize=new Vector2Int(8,10);v.top=new Color32(255,249,233,255);v.bottom=new Color32(246,244,220,255);v.glow=new Color32(255,252,241,255);
            v.board=new Color32(220,230,208,255);v.frame=new Color32(174,197,156,255);v.gloss=.12f;v.rim=.06f;v.ambient=.82f;
            v.palette=new[]{C(231,119,103),C(242,190,71),C(104,172,129),C(99,157,199),C(170,139,192),C(228,157,95),C(80,164,160)};
            EditorUtility.SetDirty(v);tuning.font=CreateFont();tuning.music=new[]{AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/garden.wav")};
            var musicImporter=(AudioImporter)AssetImporter.GetAtPath("Assets/Audio/Music/garden.wav");
            musicImporter.forceToMono=true;var audio=musicImporter.defaultSampleSettings;audio.compressionFormat=AudioCompressionFormat.Vorbis;audio.quality=.32f;audio.loadType=AudioClipLoadType.CompressedInMemory;musicImporter.defaultSampleSettings=audio;musicImporter.SaveAndReimport();
            string[] clips={"back_002","card-fan-1","chip-lay-1","chip-lay-2","chip-lay-3","click_002","confirmation_001","confirmation_004","impactBell_heavy_000","jingles_PIZZI01","minimize_008","pluck_001","powerUp7","select_002","switch_003"};
            tuning.sounds=clips.Select(name=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/"+name+".ogg")).Where(c=>c).ToArray();
            var block=tuning.blockMaterial;block.SetFloat("_Ambient",.82f);block.SetColor("_Sky",C(255,251,234));block.SetColor("_Ground",C(193,208,175));EditorUtility.SetDirty(block);
            var backdrop=tuning.backgroundMaterial;backdrop.SetColor("_Top",v.top);backdrop.SetColor("_Bottom",v.bottom);backdrop.SetColor("_Glow",v.glow);
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/Textures/Garden.jpg");importer.maxTextureSize=1024;importer.mipmapEnabled=false;importer.isReadable=false;importer.wrapMode=TextureWrapMode.Clamp;importer.textureCompression=TextureImporterCompression.Compressed;
            var android=new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=1024,format=TextureImporterFormat.ASTC_6x6};importer.SetPlatformTextureSettings(android);importer.SaveAndReimport();
            backdrop.SetTexture("_GardenTex",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/Garden.jpg"));backdrop.SetFloat("_ArtStrength",1);EditorUtility.SetDirty(backdrop);
            var sun=Object.FindObjectsOfType<Light>().FirstOrDefault(l=>l.type==LightType.Directional);if(sun){sun.intensity=.8f;sun.shadowStrength=.22f;EditorUtility.SetDirty(sun);}
            var settings=AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
            var so=new SerializedObject(settings);so.FindProperty("m_defaultFontAsset").objectReferenceValue=tuning.font;so.FindProperty("m_fallbackFontAssets").ClearArray();so.FindProperty("m_defaultSpriteAsset").objectReferenceValue=null;so.ApplyModifiedPropertiesWithoutUndo();
            ApplyIcon();EditorUtility.SetDirty(tuning);AssetDatabase.SaveAssets();
            // Refresh scene-authored templates using the new UI and palette.
            BluzzleSceneAuthoring.Generate();
            var scene=game.gameObject.scene;
            var floor=Object.FindObjectsOfType<MeshRenderer>().First(r=>r.name=="Shader backdrop");floor.sharedMaterial=backdrop;
            EditorUtility.SetDirty(floor);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            var keep=new System.Collections.Generic.HashSet<string>(AssetDatabase.GetDependencies(new[]{scene.path,"Assets/TextMesh Pro/Resources/TMP Settings.asset"},true));
            var deleted=new System.Collections.Generic.List<string>(previousDeleted);
            void DeleteUnused(string path){if(!keep.Contains(path)&&AssetDatabase.DeleteAsset(path))deleted.Add(path);}
            foreach(var path in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio"}).Select(AssetDatabase.GUIDToAssetPath))DeleteUnused(path);
            foreach(var path in AssetDatabase.FindAssets("t:Material",new[]{"Assets/Art/Materials/SceneUI"}).Select(AssetDatabase.GUIDToAssetPath))DeleteUnused(path);
            foreach(var path in new[]{"Assets/Reference/ShmoffeeStudios_Bluzzle.apk","Assets/Scenes/SampleScene.unity","Assets/Scenes/BluzzleVisualCalibration.unity","Assets/Readme.asset","Assets/Art/Fonts/LilitaOne SDF.asset","Assets/Art/Fonts/LilitaOne-Regular.ttf","Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset","Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat","Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat","Assets/TextMesh Pro/Resources/Sprite Assets/EmojiOne.asset","Assets/TextMesh Pro/Sprites/EmojiOne.png","Assets/TextMesh Pro/Documentation/TextMesh Pro User Guide 2016.pdf"})DeleteUnused(path);
            AssetDatabase.SaveAssets();
            long after=Directory.GetFiles("Assets","*",SearchOption.AllDirectories).Sum(p=>new FileInfo(p).Length);
            Directory.CreateDirectory("Documentation/Verification");
            File.WriteAllText("Documentation/Verification/garden-assets.txt","Assets source bytes before="+before+"\nAssets source bytes after="+after+"\nRemoved bytes="+(before-after)+"\nThis is source asset size, not a measured APK size.\nRemoved unused assets:\n"+string.Join("\n",deleted.Distinct()));
            Selection.activeGameObject=game.Presentation.gameObject;Debug.Log("Sunny garden theme applied; removed "+deleted.Count+" unused assets.");
        }
        public static void ApplyIcon()
        {
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/GardenIcon.png");if(!icon)return;
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/Textures/GardenIcon.png");
            importer.mipmapEnabled=false;importer.maxTextureSize=512;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
            int count=PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android).Length;
            if(count>0)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,Enumerable.Repeat(icon,count).ToArray());
        }
        private static Color C(byte r,byte g,byte b)=>new Color32(r,g,b,255);
    }
}
