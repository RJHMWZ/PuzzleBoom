using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzlePlatform
    {
        [MenuItem("Bluzzle/Configure Input System")]
        public static void ConfigureInput()
        {
            var settings=new SerializedObject(Resources.FindObjectsOfTypeAll<PlayerSettings>().First());
            var input=settings.FindProperty("activeInputHandler");input.intValue=1;settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();Debug.Log("Bluzzle: Input System configured; Android requires a single input backend.");
        }
        [MenuItem("Bluzzle/Restart editor for Input System")]
        public static void Restart()
        {
            if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play before restarting");
            EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();File.WriteAllText("Library/BluzzleConnectMcp","connect");
            EditorApplication.OpenProject(Directory.GetCurrentDirectory());
        }
        [MenuItem("Bluzzle/Build Android")]
        public static void Android()
        {
            if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play before Android build");
            ConfigureInput();
            Directory.CreateDirectory("Builds");Directory.CreateDirectory("Documentation/Verification");
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.optimizedFramePacing=true;
            PlayerSettings.stripEngineCode=true;PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android,ManagedStrippingLevel.Medium);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{BluzzleGameBuilder.Scene},locationPathName="Builds/Bluzzle-Garden.apk",target=BuildTarget.Android,options=BuildOptions.CompressWithLz4HC});
            File.WriteAllText("Documentation/Verification/android-build.txt",$"Result={report.summary.result}\nErrors={report.summary.totalErrors}\nWarnings={report.summary.totalWarnings}\nApkBytes={new FileInfo("Builds/Bluzzle-Garden.apk").Length}\nBuildReportBytes={report.summary.totalSize}\nDuration={report.summary.totalTime}\n");
            if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Android build failed; inspect Unity build log");
        }
    }
}
