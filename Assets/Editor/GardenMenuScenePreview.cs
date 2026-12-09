#if !UNITY_LUNA
using Bluzzle.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class GardenMenuScenePreview
{
    private static GameHud preview;
    private static Scene previewScene;

    static GardenMenuScenePreview()
    {
        EditorApplication.delayCall += Build;
        EditorApplication.update += Refresh;
        EditorApplication.quitting += Clear;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorSceneManager.activeSceneChangedInEditMode += OnActiveSceneChanged;
        EditorSceneManager.sceneOpened += OnSceneOpened;
        EditorSceneManager.sceneClosing += OnSceneClosing;
        AssemblyReloadEvents.beforeAssemblyReload += Clear;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode) Clear();
        if (state == PlayModeStateChange.EnteredEditMode) EditorApplication.delayCall += Build;
    }

    private static void OnActiveSceneChanged(Scene previous, Scene current)
    {
        Clear();
        EditorApplication.delayCall += Build;
    }

    private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        if (scene == SceneManager.GetActiveScene()) EditorApplication.delayCall += Build;
    }

    private static void OnSceneClosing(Scene scene, bool removingScene)
    {
        if (scene == previewScene) Clear();
    }

    private static void Build()
    {
        if (preview || EditorApplication.isPlayingOrWillChangePlaymode) return;

        var scene = SceneManager.GetActiveScene();
        if (!scene.isLoaded) return;

        foreach (var root in scene.GetRootGameObjects())
        {
            var session = root.GetComponentInChildren<BluzzleSession>();
            if (!session || !session.enabled || !session.gameObject.activeInHierarchy) continue;

            preview = session.CreateEditorMenuPreview();
            if (!preview) continue;
            previewScene = scene;
            EditorApplication.QueuePlayerLoopUpdate();
            return;
        }
    }

    private static void Refresh()
    {
        if (preview) preview.RefreshEditorMenuPreview();
    }

    private static void Clear()
    {
        if (preview) preview.DestroyEditorMenuPreview();
        preview = null;
        previewScene = default;
    }
}
#endif
