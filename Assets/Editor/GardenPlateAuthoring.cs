using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Bluzzle.Art;
using Bluzzle.Game;
using Bluzzle.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace Bluzzle.EditorTools
{
    public static class GardenPlateAuthoring
    {
        [MenuItem("Bluzzle/Porcelain/Install artwork and scene studies")]
        public static void Install()
        {
            if(Application.isPlaying)throw new System.InvalidOperationException("Stop Play first");
            var session=Object.FindObjectOfType<BluzzleSession>();
            var presentation=session.Presentation;
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
            const string path="Assets/Art/Textures/PorcelainInlays.png";
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
            importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            tuning.inlayAtlas=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var blockMaterial=tuning.blockMaterial;
            blockMaterial.SetTexture("_GardenAtlas",tuning.inlayAtlas);
            EditorUtility.SetDirty(blockMaterial);
            AssetDatabase.SaveAssetIfDirty(blockMaterial);
            if(blockMaterial.GetTexture("_GardenAtlas")!=tuning.inlayAtlas)
                throw new System.InvalidOperationException("Block material did not retain the botanical atlas.");
            EditorUtility.SetDirty(tuning);EditorUtility.SetDirty(tuning.blockMaterial);
            var oldVictory=presentation.Find("LEVEL CLEAR!");
            if(oldVictory!=null)
            {
                Undo.RecordObject(presentation,"Remove replaced victory template");
                presentation.templates.Remove(oldVictory);
                if(oldVictory.root)Undo.DestroyObjectImmediate(oldVictory.root.gameObject);
            }
            var menu=presentation.Find("Menu UI").root;
            RefreshModeArtwork(presentation,tuning);
            foreach(var key in new[]{"Puzzle UI","Flip UI"})
            {
                var hint=presentation.Find(key).root.Find("HINT");
                foreach(var graphic in hint.GetComponentsInChildren<SoftGraphic>(true))
                {
                    var node=presentation.Find(key).nodes.Find(n=>n.source==graphic.transform);
                    if(node==null||graphic.color!=node.color||graphic.color==GameHud.Slate)continue;
                    var paint=graphic.color==GameHud.Gold?GameHud.Slate:Color.Lerp(GameHud.Slate,new Color32(114,135,106,255),.23f);
                    graphic.color=graphic.bottom=paint;
                }
            }
            var stage=new GameObject("Temporary porcelain authoring");
            try
            {
                var temp=stage.AddComponent<BluzzleSession>();temp.Configure(tuning,session.Camera,null);
                var motion=stage.AddComponent<Bluzzle.Presentation.Motion>();var view=stage.AddComponent<BoardView>();view.Initialize(tuning,motion);
                var group=presentation.transform.Find("Porcelain studies");
                if(!group){group=new GameObject("Porcelain studies").transform;group.SetParent(presentation.transform,false);group.tag="EditorOnly";}
                for(int level=1;level<=5;level++)
                {
                    string title=level+" - "+tuning.plates[level-1].title;
                    if(group.Find(title))continue;
                    var puzzle=LevelFactory.Puzzle(level,out _);
                    while(!puzzle.Solved)
                    {
                        if(!LevelFactory.PuzzleHint(puzzle,out int slot,out var origin,out int rot))throw new System.InvalidOperationException("Missing solution");
                        for(int i=0;i<rot;i++)puzzle.Rotate(slot);puzzle.Place(slot,origin);
                    }
                    view.PuzzleTray=true;view.BoardPaint=tuning.puzzleClay;view.Layout(8,8,puzzle.Target,puzzleLevel:level);view.ShowPuzzle(puzzle);
                    var copy=CopyBoard(view,group,title);
                    var study=copy.gameObject.AddComponent<GardenPlateStudy>();study.settings=tuning;study.level=level;
                    int x0=puzzle.Target.Min(c=>c.X),y0=puzzle.Target.Min(c=>c.Y);
                    study.bounds=new Vector2Int(puzzle.Target.Max(c=>c.X)-x0+1,puzzle.Target.Max(c=>c.Y)-y0+1);
                    var skins=new List<BlockSurface>();var centres=new List<Vector2>();var plate=tuning.plates[level-1];
                    foreach(Transform t in copy)
                    {
                        if(t.name!="Painted block")continue;
                        var cell=view.At(t.position);var skin=t.GetComponent<BlockSurface>();
                        var c=new Vector2(cell.X-x0+.5f-study.bounds.x*.5f,study.bounds.y*.5f-cell.Y+y0-.5f);
                        skins.Add(skin);centres.Add(c);t.name="Glazed tile "+cell.X+","+cell.Y;
                        skin.Inlay(plate.TransferUV(level-1,c,study.bounds),1,plate.tint,level-1);
                    }
                    study.faces=skins.ToArray();study.cellCentres=centres.ToArray();copy.gameObject.SetActive(false);
                }
                if(!group.Find("Rush - ceramic cracks"))
                {
                    var model=new BoardModel(8,10);var at=new Cell(4,4);var one=Piece.FromRows("X",1);
                    for(int i=0;i<8;i++)if(i!=4)model.RestoreCell(new Cell(i,4),new Tile(i%5,i+1));
                    for(int i=0;i<10;i++)if(i!=4)model.RestoreCell(new Cell(4,i),new Tile(i%4,i+10));
                    view.PuzzleTray=false;view.Layout(8,10);view.Sync(model,0);view.Preview(one,at,true,model.PreviewLines(one,at));CopyBoard(view,group,"Rush - ceramic cracks").gameObject.SetActive(false);
                }
                if(!group.Find("Flip - flowers and buds"))
                {
                    var model=LevelFactory.Flip(1,out _,out var stamps);view.PuzzleTray=false;view.Layout(model.Width,model.Height);view.Flip(model);
                    CopyBoard(view,group,"Flip - flowers and buds").gameObject.SetActive(false);
                }
                if(presentation.Find("Garden finish UI")==null)
                {
                    var hud=new GameObject("Finish layout").AddComponent<GameHud>();hud.transform.SetParent(stage.transform);
                    hud.Initialize(temp,tuning,motion,session.Camera);hud.GardenFinish();
                    var page=(RectTransform)typeof(GameHud).GetField("page",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
                    var copy=Object.Instantiate(page,presentation.transform,false);copy.name="Garden finish UI";
                    var canvas=copy.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=session.Camera;canvas.planeDistance=.5f;canvas.sortingOrder=100;
                    var scaler=copy.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);
                    var material=menu.GetComponentInChildren<TMP_Text>(true).fontSharedMaterial;
                    foreach(var t in copy.GetComponentsInChildren<TMP_Text>(true))t.fontSharedMaterial=material;
                    foreach(var f in copy.GetComponentsInChildren<ButtonFeel>(true))Object.DestroyImmediate(f);
                    presentation.Capture(copy.name,copy);copy.gameObject.SetActive(false);
                }
                group.gameObject.SetActive(false);
            }
            finally{Object.DestroyImmediate(stage);}
            EditorUtility.SetDirty(presentation);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(session.gameObject.scene);EditorSceneManager.SaveScene(session.gameObject.scene);
        }
        [MenuItem("Bluzzle/Porcelain/Refresh mode artwork")]
        public static void RefreshModeArtwork()
        {
            if(Application.isPlaying)throw new System.InvalidOperationException("Stop Play first");
            var presentation=Object.FindObjectOfType<ScenePresentation>();
            if(!presentation)throw new System.InvalidOperationException("Open the Bluzzle scene first");
            var tuning=AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/Settings/BluzzleGameTuning.asset");
            RefreshModeArtwork(presentation,tuning);
            EditorSceneManager.MarkSceneDirty(presentation.gameObject.scene);
            EditorSceneManager.SaveScene(presentation.gameObject.scene);
        }

        static void RefreshModeArtwork(ScenePresentation presentation,GameTuning tuning)
        {
            var menu=presentation.Find("Menu UI")?.root;
            if(menu)
            {
                foreach(var image in menu.GetComponentsInChildren<RawImage>(true))
                {
                    var card=image.transform.parent.name;
                    if(card!="RUSH card"&&card!=GameHud.ModeLabel(GameMode.Puzzle)+" card")continue;
                    var rect=image.rectTransform;
                    Undo.DestroyObjectImmediate(image);
                    var glyph=Undo.AddComponent<SymbolGraphic>(rect.gameObject);
                    glyph.symbol=card=="RUSH card"?Symbol.Clock:Symbol.PuzzleFit;
                    glyph.raycastTarget=false;glyph.color=GameHud.Ink;
                    rect.sizeDelta=new Vector2(92,92);
                    rect.name=glyph.symbol.ToString();
                }
            }

            var board=presentation.Find("Board 8x8 Puzzle")?.root;
            if(!board)return;
            var tiles=new Dictionary<Cell,BlockSurface>();
            foreach(Transform tile in board)
            {
                if(!tile.name.StartsWith("Tile ")||!tile.TryGetComponent<BlockSurface>(out var surface))continue;
                var coords=tile.name.Substring(5).Split(',');
                if(coords.Length==2&&int.TryParse(coords[0],out int x)&&int.TryParse(coords[1],out int y))
                    tiles[new Cell(x,y)]=surface;
            }
            if(tiles.Count==0)return;
            for(int i=0;i<tuning.plates.Length;i++)
            {
                var model=LevelFactory.Puzzle(i+1,out _);
                if(!model.Target.SetEquals(tiles.Keys))continue;
                int minX=tiles.Keys.Min(cell=>cell.X),minY=tiles.Keys.Min(cell=>cell.Y);
                var bounds=new Vector2Int(tiles.Keys.Max(cell=>cell.X)-minX+1,tiles.Keys.Max(cell=>cell.Y)-minY+1);
                var plate=tuning.plates[i];
                foreach(var pair in tiles)
                {
                    var skin=pair.Value;
                    if(skin.OverrideLook)continue;
                    Undo.RecordObject(skin,"Refresh Puzzle engraving");
                    var c=new Vector2(pair.Key.X-minX+.5f-bounds.x*.5f,bounds.y*.5f-pair.Key.Y+minY-.5f);
                    skin.SetLook(tuning.puzzleClay,0,0);
                    skin.Inlay(plate.TransferUV(i,c,bounds),tuning.puzzleGuideInk,tuning.puzzleGuideTint*plate.tint,i);
                }
                break;
            }
        }

        static Transform CopyBoard(BoardView view,Transform group,string title)
        {
            var copy=Object.Instantiate(view.BoardRoot,group,false);copy.name=title;
            for(int i=copy.childCount-1;i>=0;i--)if(!copy.GetChild(i).gameObject.activeSelf)Object.DestroyImmediate(copy.GetChild(i).gameObject);
            return copy;
        }
        [MenuItem("Bluzzle/Porcelain/Preview selected study")]
        public static void PreviewSelected()
        {
            if(Application.isPlaying)return;
            var p=Object.FindObjectOfType<ScenePresentation>();var group=p.transform.Find("Porcelain studies");
            var selected=Selection.activeTransform;
            while(selected && selected.parent!=group)selected=selected.parent;
            if(!selected)selected=group.GetChild(0);
            p.HideTemplates();group.gameObject.SetActive(true);
            foreach(Transform child in group)child.gameObject.SetActive(child==selected);
            if(selected.GetComponent<GardenPlateStudy>())p.Find("Garden finish UI").root.gameObject.SetActive(true);
            Selection.activeGameObject=selected.gameObject;
        }
        [MenuItem("Bluzzle/Porcelain/Preview home")]
        public static void Home()
        {
            if(Application.isPlaying)return;
            var p=Object.FindObjectOfType<ScenePresentation>();p.HideTemplates();p.Find("Menu UI").root.gameObject.SetActive(true);
        }
    }
}
