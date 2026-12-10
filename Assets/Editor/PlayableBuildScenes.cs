using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EditorTool
{
    public static class PlayableBuildScenes
    {
        private const string Mosaic = "Mosaic";
        private const string Flip = "Flip";
        private const string LunaConfig = "luna.json";

        [MenuItem("ExportTools/Prepare Mosaic")]
        private static void PrepareMosaic() => Prepare(Mosaic);

        [MenuItem("ExportTools/Prepare Flip")]
        private static void PrepareFlip() => Prepare(Flip);

        private static void Prepare(string mode)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            string scene = "Assets/Scenes/" + mode + ".unity";
            string config = File.ReadAllText(LunaConfig);
            config = Replace(config, @"""scenes""\s*:\s*\[[^\]]*\]",
                "\"scenes\": [\n            \"" + scene + "\"\n        ]");
            config = Replace(config, @"""disabledScenes""\s*:\s*\[[^\]]*\]", "\"disabledScenes\": []");
            config = Replace(config, @"""startupScene""\s*:\s*\d+", "\"startupScene\": 0");
            config = Replace(config, @"""creativeName""\s*:\s*""[^""]*""", "\"creativeName\": \"PuzzleBoom-" + mode + "\"");

            EditorSceneManager.OpenScene(scene);
            File.WriteAllText(LunaConfig, config, new UTF8Encoding(false));
            AssetDatabase.Refresh();
            Debug.Log("Playworks 启动场景已设为 " + mode + "，请生成新的 Luna ZIP。");
        }

        private static string Replace(string config, string pattern, string value)
        {
            var property = new Regex(pattern);
            if (!property.IsMatch(config)) throw new InvalidDataException("Luna 配置缺少 " + pattern);
            return property.Replace(config, value, 1);
        }
    }
}
