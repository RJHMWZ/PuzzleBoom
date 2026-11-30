using System;
using System.IO;
using System.Linq;
using Bluzzle.Art;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Bluzzle.EditorTools
{
    /// <summary>Explicit local phase gate for the open editor; never touches SampleScene or build settings.</summary>
    [InitializeOnLoad]
    public static class BluzzleVisualCalibration
    {
        private const string ScenePath = "Assets/Scenes/BluzzleVisualCalibration.unity";
        private const string CommandPath = "Temp/BluzzleVisualCommand.txt";
        private const string ProfilePath = "Assets/Settings/BluzzleVisualProfile.asset";
        static BluzzleVisualCalibration() { EditorApplication.update += ProcessCommand; }

        private static void ProcessCommand()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(CommandPath)) return;
            string command = File.ReadAllText(CommandPath).Trim();
            File.Delete(CommandPath);
            try
            {
                switch (command)
                {
                    case "build": Build(); break;
                    case "play": EditorApplication.isPlaying = true; break;
                    case "capture": Capture(); break;
                    case "verify": Verify(); break;
                    case "stop": EditorApplication.isPlaying = false; break;
                    default: throw new InvalidOperationException("Unknown calibration command");
                }
                if (File.Exists("Temp/BluzzleVisualFailure.txt")) File.Delete("Temp/BluzzleVisualFailure.txt");
                File.WriteAllText("Temp/BluzzleVisualResult.txt", command + " accepted at " + DateTime.UtcNow.ToString("O"));
            }
            catch (Exception error) { Debug.LogException(error); File.WriteAllText("Temp/BluzzleVisualFailure.txt", error.ToString()); }
        }

        [MenuItem("Bluzzle/Rebuild presentation meshes")]
        public static void RebuildMeshes()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play before rebuilding meshes.");
            var profile = AssetDatabase.LoadAssetAtPath<VisualProfile>(ProfilePath);
            if (!profile) throw new InvalidOperationException("Visual profile is missing.");
            MeshAsset("Block", BeveledBlockMesh.Create(profile.blockSize, profile.bevel, profile.bevelSegments));
            MeshAsset("Tile", BeveledBlockMesh.Create(new Vector3(.96f,.04f,.96f), .006f, 1));
            MeshAsset("Frame", BeveledBlockMesh.Create(new Vector3(6.48f,.22f,8.48f), .1f, 1));
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Block.mat");
            if (!material) throw new InvalidOperationException("Block material is missing.");
            material.SetFloat("_Ambient", profile.ambient);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            Debug.Log("Bluzzle: validated planar meshes rebuilt in place; scenes preserved.");
        }

        [MenuItem("Bluzzle/Build visual calibration")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play before rebuilding calibration.");
            if (Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount)
                .Any(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty))
                throw new InvalidOperationException("Save the current scene before creating the calibration scene.");
            foreach (var folder in new[] { "Assets/Art/Models", "Assets/Art/Materials", "Documentation/Verification" })
                Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            var profile = AssetDatabase.LoadAssetAtPath<VisualProfile>(ProfilePath);
            if (!profile) { profile = ScriptableObject.CreateInstance<VisualProfile>(); AssetDatabase.CreateAsset(profile, ProfilePath); }
            var blockShader = Shader.Find("Bluzzle/Block");
            var floorShader = Shader.Find("Bluzzle/Background");
            if (!blockShader || !floorShader) throw new InvalidOperationException("Calibration shaders were not imported.");
            var blockMaterial = MaterialAsset("Block", blockShader);
            blockMaterial.enableInstancing = true;
            blockMaterial.SetFloat("_Ambient", profile.ambient);
            blockMaterial.SetVector("_Band", new Vector4(profile.glossBand.x, profile.glossBand.y, 0, 0));
            var floorMaterial = MaterialAsset("Background", floorShader);
            floorMaterial.SetColor("_Top", profile.top);
            floorMaterial.SetColor("_Bottom", profile.bottom);
            floorMaterial.SetColor("_Glow", profile.glow);
            floorMaterial.SetVector("_Pool", new Vector4(0, 0, profile.poolRadii.x, profile.poolRadii.y));
            var blockMesh = MeshAsset("Block", BeveledBlockMesh.Create(profile.blockSize, profile.bevel, profile.bevelSegments));
            var tileMesh = MeshAsset("Tile", BeveledBlockMesh.Create(new Vector3(.96f, .04f, .96f), .006f, 1));
            var frameMesh = MeshAsset("Frame", BeveledBlockMesh.Create(new Vector3(6.48f, .22f, 8.48f), .1f, 1));
            var floorMesh = new Mesh { name = "Floor" };
            floorMesh.vertices = new[] { new Vector3(-30,0,-30), new Vector3(-30,0,30), new Vector3(30,0,30), new Vector3(30,0,-30) };
            floorMesh.normals = Enumerable.Repeat(Vector3.up, 4).ToArray();
            floorMesh.triangles = new[] { 0,1,2,0,2,3 };
            floorMesh = MeshAsset("Floor", floorMesh);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Orthographic camera", typeof(Camera), typeof(UniversalAdditionalCameraData), typeof(PortraitCamera));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = profile.referenceWidth / (2 * profile.referenceAspect);
            camera.nearClipPlane = .1f;
            camera.farClipPlane = 80;
            camera.allowHDR = true;
            camera.backgroundColor = profile.bottom;
            float tilt = profile.cameraTilt * Mathf.Deg2Rad;
            var aim = new Vector3(0,0,-.07f);
            camera.transform.position = aim + new Vector3(0, Mathf.Cos(tilt), -Mathf.Sin(tilt)) * 20;
            camera.transform.LookAt(aim, Vector3.forward);
            cameraObject.GetComponent<PortraitCamera>().Configure(profile);
            var sun = new GameObject("Softbox sun", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1;
            sun.color = Color.white;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .65f;
            sun.shadowBias = .015f;
            sun.shadowNormalBias = .05f;
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(.25f, -1, -.4f));
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.3f, .3f, .4f);
            MakeMesh("Shader backdrop / shadow catcher", floorMesh, floorMaterial, new Vector3(0,-.3f,0));
            MakePaint("Beveled board frame", frameMesh, blockMaterial, new Vector3(0,-.22f,0), profile.frame, 0, 0);
            var backingMesh = MeshAsset("Board backing",BeveledBlockMesh.Create(new Vector3(6.02f,.01f,8.02f),.002f,1));
            MakePaint("Dark board channels",backingMesh,blockMaterial,new Vector3(0,-.004f,0),new Color32(15,15,32,255),0,0);
            var board = new GameObject("Board surface - 6 x 8 reference").transform;
            for (int row = 0; row < 8; row++)
            for (int column = 0; column < 6; column++)
            {
                var tile = MakePaint($"Tile {column},{row}", tileMesh, blockMaterial,
                    new Vector3(column - 2.5f, .005f, 3.5f-row), profile.board, 0, 0);
                tile.transform.SetParent(board, true);
            }
            for (int slot = 0; slot < 3; slot++)
            {
                int count = slot == 0 ? 4 : slot == 1 ? 1 : 2;
                int color = slot == 0 ? 4 : slot == 1 ? 0 : 1;
                var piece = new GameObject($"Tray reference {slot}").transform;
                piece.position = new Vector3((slot-1)*2.33f, -.1f, -5.46f);
                piece.localScale = Vector3.one * .4f;
                for (int i = 0; i < count; i++)
                {
                    var block = MakePaint($"Block {i}", blockMesh, blockMaterial, Vector3.zero,
                        profile.palette[color], profile.gloss, profile.rim);
                    block.transform.SetParent(piece, false);
                    block.transform.localPosition = new Vector3(i-(count-1)*.5f,0,0);
                }
            }
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            File.WriteAllText("Temp/BluzzleVisualBuild.txt", "Scene generated; compile and Play validation pending.\n" + ScenePath);
            Debug.Log("Bluzzle: calibration scene generated. Original SampleScene and URP assets preserved.");
        }

        private static Material MaterialAsset(string name, Shader shader)
        {
            string path = $"Assets/Art/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material,path);
            return material;
        }
        private static Mesh MeshAsset(string name, Mesh mesh)
        {
            ValidateMesh(mesh);
            string path = $"Assets/Art/Models/{name}.asset";
            var saved = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (saved)
            {
                // CopySerialized can leave the native render buffer using the old
                // vertex layout after topology changes. Rebuild through Mesh's API
                // so both the CPU data and GPU buffers are invalidated together.
                saved.Clear(false);
                saved.indexFormat=mesh.indexFormat;
                saved.SetVertices(mesh.vertices);
                saved.SetNormals(mesh.normals);
                saved.SetColors(mesh.colors);
                saved.SetTriangles(mesh.triangles,0);
                saved.bounds=mesh.bounds;
                saved.name=mesh.name;
                saved.UploadMeshData(false);
                ValidateMesh(saved);
                EditorUtility.SetDirty(saved);
                UnityEngine.Object.DestroyImmediate(mesh);
                return saved;
            }
            AssetDatabase.CreateAsset(mesh,path);
            return mesh;
        }
        private static void ValidateMesh(Mesh mesh)
        {
            var vertices=mesh.vertices;
            var normals=mesh.normals;
            var triangles=mesh.triangles;
            for(int i=0;i<triangles.Length;i+=3)
            {
                int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                var cross=Vector3.Cross(vertices[b]-vertices[a],vertices[c]-vertices[a]);
                if(cross.sqrMagnitude<1e-14f) throw new InvalidOperationException(mesh.name+": degenerate triangle");
                if(Vector3.Dot(cross/Mathf.Sqrt(cross.sqrMagnitude),normals[a])<.5f)
                    throw new InvalidOperationException(mesh.name+": inverted normal");
            }
            if(vertices.Any(p=>float.IsNaN(p.x)||float.IsNaN(p.y)||float.IsNaN(p.z)))
                throw new InvalidOperationException(mesh.name+": non-finite geometry");
        }
        private static GameObject MakeMesh(string name, Mesh mesh, Material material, Vector3 position)
        {
            var go = new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.position=position;
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial=material;
            return go;
        }
        private static GameObject MakePaint(string name, Mesh mesh, Material material, Vector3 position,
            Color paint, float gloss, float rim)
        {
            var go=MakeMesh(name,mesh,material,position);
            go.AddComponent<BlockSurface>().SetLook(paint,gloss,rim);
            // Property blocks do not serialize: restore instance parameters through the scene component.
            var look=go.AddComponent<CalibrationPaint>();
            look.paint=paint; look.gloss=gloss; look.rim=rim;
            go.GetComponent<BlockSurface>().SetLook(paint,gloss,rim);
            return go;
        }

        [MenuItem("Bluzzle/Capture running calibration")]
        public static void Capture() { CaptureTo("phase2-play"); }
        private static void CaptureTo(string file)
        {
            if (!EditorApplication.isPlaying) throw new InvalidOperationException("Capture requires actual Play mode.");
            var camera=Camera.main;
            if (!camera) throw new InvalidOperationException("No calibration camera.");
            Directory.CreateDirectory("Documentation/Verification");
            var messages = ShaderUtil.GetShaderMessages(Shader.Find("Bluzzle/Block"))
                .Concat(ShaderUtil.GetShaderMessages(Shader.Find("Bluzzle/Background"))).ToArray();
            if (messages.Any(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error))
                throw new InvalidOperationException(string.Join("\n",messages.Select(m=>m.message)));
            var previous=camera.targetTexture;
            var previousActive=RenderTexture.active;
            float previousAspect=camera.aspect;
            var rt=RenderTexture.GetTemporary(900,1600,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            Texture2D texture=null;
            try
            {
                camera.targetTexture=rt; camera.aspect=900f/1600f;
                camera.Render(); RenderTexture.active=rt;
                texture=new Texture2D(900,1600,TextureFormat.RGB24,false);
                texture.ReadPixels(new Rect(0,0,900,1600),0,0); texture.Apply();
                File.WriteAllBytes("Documentation/Verification/"+file+".png",texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=previous; camera.aspect=previousAspect; RenderTexture.active=previousActive;
                RenderTexture.ReleaseTemporary(rt);
                if(texture) UnityEngine.Object.DestroyImmediate(texture);
            }
            File.WriteAllText("Documentation/Verification/phase2-runtime.txt",
                "Unity="+Application.unityVersion+"\nPlay mode=true\nRender=900x1600\n"+
                "Pipeline="+GraphicsSettings.currentRenderPipeline.name+"\nShader messages="+messages.Length+
                "\nObjects="+UnityEngine.Object.FindObjectsOfType<MeshRenderer>().Length+
                "\nVisual comparison and Android validation remain required.\n");
            Debug.Log("Bluzzle: actual Play render captured; visual review required.");
        }

        private static void Verify()
        {
            if(!EditorApplication.isPlaying) throw new InvalidOperationException("Verify requires Play mode");
            // Clear stale diagnostics before re-running; the complete history remains in Editor.log.
            // LogEntries is an editor-only diagnostic API in Unity 2022.3.
            var logEntries = typeof(EditorWindow).Assembly.GetType("UnityEditor.LogEntries");
            logEntries?.GetMethod("Clear", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.Invoke(null, null);
            foreach(var filter in UnityEngine.Object.FindObjectsOfType<MeshFilter>()) ValidateMesh(filter.sharedMesh);
            var target=GameObject.Find("Tray reference 1").GetComponentInChildren<BlockSurface>();
            var profile=AssetDatabase.LoadAssetAtPath<VisualProfile>(ProfilePath);
            try
            {
                target.SetLook(profile.palette[0],0,0); CaptureTo("surface-matte");
                target.SetLook(profile.palette[0],.4f,.3f); CaptureTo("surface-gloss-rim");
                target.SetLook(profile.palette[0],profile.gloss,profile.rim,default,1); CaptureTo("surface-flash");
                target.SetLook(profile.palette[0],profile.gloss,profile.rim,default,0,.75f); CaptureTo("surface-dim");
                target.SetLook(new Color32(255,237,161,255),profile.gloss,profile.rim,default,0,0,.7f,new Color(1,.5f,.05f)); CaptureTo("surface-gold");
                // The same stripe is rendered at two world positions, proving it is a live parameter.
                float axis=Vector2.Dot(new Vector2(target.transform.position.x,target.transform.position.z),new Vector2(.894427f,-.447214f));
                target.SetLook(profile.palette[0],profile.gloss,profile.rim,new Vector4(axis,.1f,.8f,0)); CaptureTo("surface-glint-center");
                target.SetLook(profile.palette[0],profile.gloss,profile.rim,new Vector4(axis+2,.1f,.8f,0)); CaptureTo("surface-glint-away");
            }
            finally { target.SetLook(profile.palette[0],profile.gloss,profile.rim); }
            CaptureTo("phase2-play");
            File.WriteAllText("Documentation/Verification/phase2-mesh-check.txt","All scene mesh triangles are nondegenerate and agree with normals.\nShader states rendered during actual Play: matte, gloss/rim, flash, dim, gold emission, glint center/away.\n");
        }
    }
}
