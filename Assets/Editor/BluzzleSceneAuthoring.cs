using System;
using System.Collections.Generic;
using System.Reflection;
using Bluzzle.Presentation;
using Bluzzle.Game;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace Bluzzle.EditorTools
{
    public static class BluzzleSceneAuthoring
    {
        [MenuItem("Bluzzle/Refresh editable presentation layout")]
        public static void RefreshLayout()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
            var game=Object.FindObjectOfType<BluzzleSession>();
            if(game.Presentation){var old=game.Presentation.gameObject;game.SetPresentation(null);Object.DestroyImmediate(old);}
            Generate();
            var keep=new HashSet<string>(AssetDatabase.GetDependencies(game.gameObject.scene.path,true));
            foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{"Assets/Art/Materials/SceneUI"}))
            {var path=AssetDatabase.GUIDToAssetPath(guid);if(!keep.Contains(path))AssetDatabase.DeleteAsset(path);}
        }
        [MenuItem("Bluzzle/Generate editable scene content")]
        public static void Generate()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before generating scene content.");
            var game=Object.FindObjectOfType<BluzzleSession>();
            if(!game)throw new InvalidOperationException("Open the Bluzzle scene first.");
            if(game.Presentation){Selection.activeGameObject=game.Presentation.gameObject;Debug.Log("Editable content already exists; preserving scene edits.");return;}
            var root=new GameObject("Editable presentation");Undo.RegisterCreatedObjectUndo(root,"Generate editable presentation");
            var presentation=root.AddComponent<ScenePresentation>();
            var materials=new Dictionary<Material,Material>();
            var staging=Object.Instantiate(game.gameObject);staging.name="Authoring staging";
            var session=staging.GetComponent<BluzzleSession>();
            var floor=Get<Renderer>(session,"floor");var originalMaterial=floor.sharedMaterial;
            var oldEventSystem=Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
            try
            {
                typeof(BluzzleSession).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,null);
                var hud=staging.GetComponentInChildren<GameHud>();
                void Capture(string key,Transform source,bool visible=false,bool ui=false)
                {
                    var copy=Object.Instantiate(source,root.transform,false);copy.name=key;
                    if(ui)
                    {
                        var canvas=copy.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=game.Camera;canvas.planeDistance=.5f;canvas.sortingOrder=100;
                        var scaler=copy.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);scaler.matchWidthOrHeight=Screen.width/(float)Screen.height>900f/1600f?1:0;
                    }
                    foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
                    {var list=renderer.sharedMaterials;for(int i=0;i<list.Length;i++)list[i]=Persist(list[i],materials);renderer.sharedMaterials=list;}
                    foreach(var text in copy.GetComponentsInChildren<TMP_Text>(true))text.fontSharedMaterial=Persist(text.fontSharedMaterial,materials);
                    foreach(var canvasGroup in copy.GetComponentsInChildren<CanvasGroup>(true))canvasGroup.alpha=1;
                    foreach(var behavior in copy.GetComponentsInChildren<ButtonFeel>(true))Object.DestroyImmediate(behavior);
                    if(key.StartsWith("Board "))for(int i=copy.childCount-1;i>=0;i--)if(!copy.GetChild(i).gameObject.activeSelf||copy.GetChild(i).name=="Painted block")Object.DestroyImmediate(copy.GetChild(i).gameObject);
                    presentation.Capture(key,copy);copy.gameObject.SetActive(visible);
                }
                Capture("Menu UI",Get<RectTransform>(hud,"page"),true,true);
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
                {
                    session.StartGame(mode);
                    Capture(mode+" UI",Get<RectTransform>(hud,"page"),ui:true);
                    if(presentation.Find(session.View.LayoutKey)==null)Capture(session.View.LayoutKey,session.View.BoardRoot);
                }
                void Modal(string key,Action build){build();Capture(key,Get<RectTransform>(hud,"overlay"),ui:true);}
                Modal("PAUSED",hud.Pause);Modal("SETTINGS",hud.Settings);
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))Modal(GameHud.ModeLabel(mode)+" LEVELS",()=>hud.Levels(mode));
                Modal("Help overview",()=>hud.Tutorial(null));
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))Modal("Help "+mode,()=>hud.Tutorial(mode));
                Modal("Mosaic first steps",()=>hud.FirstSteps(GameMode.Puzzle,1));
                Modal("Flip first steps",()=>hud.FirstSteps(GameMode.Flip,1));
                Modal("Flip two stamps",()=>hud.FirstSteps(GameMode.Flip,3));
                Modal("RESTART LEVEL?",()=>hud.RestartConfirm());
                Modal("TIME UP",()=>hud.Defeat(RoundFailure.TimeUp));
                Modal("OUT OF MOVES",()=>hud.Defeat(RoundFailure.OutOfMoves));
                hud.GardenFinish();Capture("Garden finish UI",Get<RectTransform>(hud,"page"),ui:true);
                Undo.RecordObject(game,"Connect editable presentation");game.SetPresentation(presentation);EditorUtility.SetDirty(game);
                AssetDatabase.SaveAssets();
                Selection.activeGameObject=root;
                Debug.Log("Generated "+presentation.templates.Count+" editable presentation groups and saved scene.");
            }
            finally
            {
                Object.DestroyImmediate(staging);floor.sharedMaterial=originalMaterial;
                if(!oldEventSystem){var events=Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();if(events)Object.DestroyImmediate(events.gameObject);}
            }
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);EditorSceneManager.SaveScene(game.gameObject.scene);
        }
        private static T Get<T>(object source,string name)=>(T)source.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(source);
        private static Material Persist(Material source,Dictionary<Material,Material> map)
        {
            if(!source||EditorUtility.IsPersistent(source))return source;
            if(map.TryGetValue(source,out var saved))return saved;
            const string folder="Assets/Art/Materials/SceneUI";
            if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Art/Materials","SceneUI");
            saved=new Material(source);AssetDatabase.CreateAsset(saved,AssetDatabase.GenerateUniqueAssetPath(folder+"/"+source.name.Replace('/','_')+".mat"));map.Add(source,saved);return saved;
        }
    }
}
