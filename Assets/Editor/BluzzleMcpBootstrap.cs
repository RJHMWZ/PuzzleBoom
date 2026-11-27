using System.IO;
using UnityEditor;
using UnityEngine;
using MCPForUnity.Editor.Services;
using MCPForUnity.Editor.Services.Transport;

namespace Bluzzle.EditorTools
{
    [InitializeOnLoad]
    internal static class BluzzleMcpBootstrap
    {
        static BluzzleMcpBootstrap() { EditorApplication.delayCall += Connect; }
        private static async void Connect()
        {
            var marker=File.Exists("Library/BluzzleConnectMcp")?"Library/BluzzleConnectMcp":"Temp/BluzzleConnectMcp";
            if (!File.Exists(marker)) return;
            File.Delete(marker);
            try
            {
                bool connected = await MCPServiceLocator.TransportManager.StartAsync(TransportMode.Http);
                Debug.Log("Bluzzle Unity MCP connected: " + connected);
            }
            catch (System.Exception error) { Debug.LogException(error); }
        }
    }
}
