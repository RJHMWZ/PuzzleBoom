using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bluzzle.EditorTools
{
    public static class BluzzleHtmlExport
    {
        [MenuItem("Bluzzle/\u5bfc\u51fa HTML \u5230\u684c\u9762",false,180)]
        public static void ExportToDesktop()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||BuildPipeline.isBuildingPlayer)return;
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
                throw new InvalidOperationException("Install WebGL Build Support to export HTML.");

            var scene=SceneManager.GetSceneByPath(BluzzleGameBuilder.Scene);
            if(scene.isLoaded&&scene.isDirty&&!EditorSceneManager.SaveScene(scene))return;

            var desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string title=GameText.Display("BLUZZLE");
            string output=Path.Combine(desktop,title+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".html");
            string staging=Path.GetFullPath(Path.Combine("Temp","BluzzleHtml-"+Guid.NewGuid().ToString("N")));
            var target=EditorUserBuildSettings.activeBuildTarget;
            var compression=PlayerSettings.WebGL.compressionFormat;
            bool caching=PlayerSettings.WebGL.dataCaching;
            try
            {
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.dataCaching=false;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes=new[]{BluzzleGameBuilder.Scene},target=BuildTarget.WebGL,
                    locationPathName=staging,options=BuildOptions.CompressWithLz4HC
                });
                if(report.summary.result!=BuildResult.Succeeded)
                    throw new InvalidOperationException("WebGL build failed. See the Unity Console.");
                string htmlFile=Path.Combine(staging,"standalone.html");
                WriteHtml(Path.Combine(staging,"Build"),htmlFile,title);
                File.Copy(htmlFile,output,false);
                Debug.Log($"HTML: {output} ({new FileInfo(output).Length:N0} bytes)");
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat=compression;
                PlayerSettings.WebGL.dataCaching=caching;
                AssetDatabase.SaveAssets();
                if(EditorUserBuildSettings.activeBuildTarget!=target)
                    EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildPipeline.GetBuildTargetGroup(target),target);
                if(Directory.Exists(staging))Directory.Delete(staging,true);
            }
        }

        private static void WriteHtml(string build,string output,string title)
        {
            using(var html=new StreamWriter(output,false,new UTF8Encoding(false)))
            {
                string shell=File.ReadAllText("Assets/Editor/BluzzleHtmlShell.html");
                html.Write(shell.Replace("__TITLE__",System.Net.WebUtility.HtmlEncode(title)));
                WriteCompressed(html,build,"*.data","application/octet-stream");
                html.Write(',');
                WriteCompressed(html,build,"*.framework.js","text/javascript");
                html.Write(',');
                WriteCompressed(html,build,"*.wasm","application/wasm");
                html.Write(',');
                WriteCompressed(html,build,"*.loader.js","text/javascript");
                html.Write("]).then(urls=>start(...urls)).catch(fail);</script></body></html>");
            }
        }

        private static void WriteCompressed(TextWriter html,string build,string pattern,string mime)
        {
            string source=Directory.EnumerateFiles(build,pattern).Single();
            using(var compressed=new MemoryStream())
            {
                using(var gzip=new GZipStream(compressed,System.IO.Compression.CompressionLevel.Optimal,true))
                using(var input=File.OpenRead(source))
                    input.CopyTo(gzip);
                html.Write("resource('"+mime+"','");
                html.Write(Convert.ToBase64String(compressed.GetBuffer(),0,(int)compressed.Length));
                html.Write("')");
            }
        }
    }
}
