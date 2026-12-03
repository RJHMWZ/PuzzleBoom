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
                    typeof(BluzzleSession).GetMethod("StartGame",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(session,new object[]{mode,false});
                    Capture(mode==GameMode.Rush?"Rush challenge UI":mode+" UI",Get<RectTransform>(hud,"page"),ui:true);
                    if(presentation.Find(session.View.LayoutKey)==null)Capture(session.View.LayoutKey,session.View.BoardRoot);
                }
                void Modal(string key,Action build){build();Capture(key,Get<RectTransform>(hud,"overlay"),ui:true);}
                Modal("PAUSED",hud.Pause);Modal("SETTINGS",hud.Settings);Modal("SCORES",hud.Scores);
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))Modal(GameHud.ModeLabel(mode)+" LEVELS",()=>hud.Levels(mode));
                Modal("HOW TO PLAY",()=>hud.Tutorial(0));Modal("A FRESH START",()=>hud.End(false));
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
        [MenuItem("Bluzzle/Porcelain/Add Rush campaign previews")]
        public static void AddRushCampaignPreviews()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");
            var game=Object.FindObjectOfType<BluzzleSession>();
            if(!game||!game.Presentation)throw new InvalidOperationException("Open the editable Bluzzle scene first");
            var presentation=game.Presentation;
            var studies=presentation.transform.Find("Porcelain studies");
            if(!studies)
            {
                studies=new GameObject("Porcelain studies").transform;
                studies.SetParent(presentation.transform,false);studies.tag="EditorOnly";studies.gameObject.SetActive(false);
                Undo.RegisterCreatedObjectUndo(studies.gameObject,"Add campaign previews");
            }
            const BindingFlags fields=BindingFlags.Instance|BindingFlags.NonPublic;
            const string key="Bluzzle.DemoLevel.Rush";
            int? level=PlayerPrefs.HasKey(key)?PlayerPrefs.GetInt(key):(int?)null;
            var oldEventSystem=Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
            var staging=Object.Instantiate(game.gameObject);
            var session=staging.GetComponent<BluzzleSession>();
            session.SetPresentation(null);
            var floor=Get<Renderer>(session,"floor");
            var originalMaterial=floor.sharedMaterial;
            var materials=new Dictionary<Material,Material>();
            try
            {
                typeof(BluzzleSession).GetMethod("Awake",fields).Invoke(session,null);
                var hud=session.GetComponentInChildren<GameHud>();
                for(int i=1;i<=DemoProgression.LevelCount;i++)
                {
                    PlayerPrefs.SetInt(key,i);
                    typeof(BluzzleSession).GetMethod("StartGame",fields).Invoke(session,new object[]{GameMode.Rush,false});
                    if(i==1)
                    {
                        CaptureUi("Rush challenge UI",Get<RectTransform>(hud,"page"));
                        hud.Levels(GameMode.Rush);
                        CaptureUi("RUSH LEVELS",Get<RectTransform>(hud,"overlay"));
                    }
                    string title="Rush "+i+" - "+session.RushLevel.Title;
                    if(studies.Find(title))continue;
                    var board=Object.Instantiate(session.View.BoardRoot,studies,false);
                    board.name=title;
                    board.gameObject.SetActive(false);
                    Undo.RegisterCreatedObjectUndo(board.gameObject,"Add Rush board preview");
                }
                Undo.RecordObject(presentation,"Replace obsolete Rush layout");
                var redundant=presentation.Find("Rush UI");
                if(redundant!=null)
                {
                    presentation.templates.Remove(redundant);
                    if(redundant.root)Undo.DestroyObjectImmediate(redundant.root.gameObject);
                }
            }
            finally
            {
                if(level.HasValue)PlayerPrefs.SetInt(key,level.Value);else PlayerPrefs.DeleteKey(key);
                Object.DestroyImmediate(staging);floor.sharedMaterial=originalMaterial;
                if(!oldEventSystem){var events=Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();if(events)Object.DestroyImmediate(events.gameObject);}
            }
            EditorUtility.SetDirty(presentation);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            EditorSceneManager.SaveScene(game.gameObject.scene);

            void CaptureUi(string name,RectTransform source)
            {
                var previous=presentation.Find(name);
                if(previous!=null)
                {
                    if(name!="RUSH LEVELS")return;
                    // Editable level labels already have a matching hierarchy.
                    foreach(var n in previous.nodes)
                    {
                        if(!n.source||!n.source.TryGetComponent<TMP_Text>(out var caption))continue;
                        for(int i=1;i<=DemoProgression.LevelCount;i++)
                        {
                            string prefix="LEVEL "+i+" - ";
                            if(!n.text.StartsWith(prefix)||!n.text.EndsWith("POINTS"))continue;
                            string title=prefix+RushChallenges.AtLevel(i).Title;
                            Undo.RecordObject(caption,"Update Rush level name");
                            if(caption.text==n.text)caption.text=title;
                            if(caption.fontSize==n.fontSize)caption.fontSize=38;
                            n.text=title;n.fontSize=38;
                            break;
                        }
                    }
                    return;
                }

                var copy=Object.Instantiate(source,presentation.transform,false);
                copy.name=name;
                var canvas=copy.gameObject.AddComponent<Canvas>();
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=game.Camera;
                canvas.planeDistance=.5f;canvas.sortingOrder=100;
                var scaler=copy.gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);
                foreach(var text in copy.GetComponentsInChildren<TMP_Text>(true))text.fontSharedMaterial=Persist(text.fontSharedMaterial,materials);
                foreach(var feel in copy.GetComponentsInChildren<ButtonFeel>(true))Object.DestroyImmediate(feel);
                presentation.Capture(name,copy);
                copy.gameObject.SetActive(false);
                Undo.RegisterCreatedObjectUndo(copy.gameObject,"Add Rush layout");
            }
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
