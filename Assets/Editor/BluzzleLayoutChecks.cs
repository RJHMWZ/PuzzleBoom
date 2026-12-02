using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace Bluzzle.EditorTools
{
    public static class BluzzleLayoutChecks
    {
        private const BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        private static readonly List<string> results=new List<string>();
        private static readonly Dictionary<string,string> prefs=new Dictionary<string,string>();
        private static readonly string[] integerKeys={"Bluzzle.PuzzleLevel","Bluzzle.FlipLevel","Bluzzle.DemoLevel.Rush","Bluzzle.Best.Rush"};
        private static Vector2 previousResolution;
        private static bool previousEnabled;
        [MenuItem("Bluzzle/Verify quiet layout and drags")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            var game=Object.FindObjectOfType<BluzzleSession>();game.StopAllCoroutines();
            previousResolution=new Vector2(Screen.width,Screen.height);previousEnabled=game.enabled;
            game.Menu();results.Clear();prefs.Clear();
            foreach(var key in integerKeys)prefs[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetInt(key).ToString():null;
            prefs["Bluzzle.DemoRun.Rush"]=PlayerPrefs.HasKey("Bluzzle.DemoRun.Rush")?PlayerPrefs.GetString("Bluzzle.DemoRun.Rush"):null;
            game.enabled=false;game.StartCoroutine(Guard(game));
        }
        private static IEnumerator Guard(BluzzleSession game)
        {
            Exception error=null;var routine=Verify(game);
            while(true)
            {
                bool more;
                try{more=routine.MoveNext();}
                catch(Exception e){error=e;break;}
                if(!more)break;yield return routine.Current;
            }
            PlayfieldMetrics.SafeAreaOverride=null;game.GetComponentInChildren<GameHud>().ApplySafeArea();game.Menu();
            foreach(var pair in prefs)
            {if(pair.Value==null)PlayerPrefs.DeleteKey(pair.Key);else if(pair.Key.Contains("DemoRun"))PlayerPrefs.SetString(pair.Key,pair.Value);else PlayerPrefs.SetInt(pair.Key,int.Parse(pair.Value));}
            PlayerPrefs.Save();game.enabled=previousEnabled;SetResolution((int)previousResolution.x,(int)previousResolution.y);game.Menu();
            results.Add(error==null?"PASS: completed validation; preferences restored.":"FAIL: "+error);
            File.WriteAllLines("Documentation/Verification/quiet-layout-checks.txt",results);
            if(error==null)Debug.Log(results.Last());else Debug.LogError(error);
        }
        private static IEnumerator Verify(BluzzleSession game)
        {
            BluzzleDemoChecks.Logic();BluzzleDemoChecks.Play();BluzzlePlayChecks.Run();BluzzlePreviewChecks.Run();
            results.Add("PASS: all 15 level solutions, scoring, win/next/replay, Rush save/resume/revive, line-preview regressions.");
            foreach(var size in new[]{new Vector2Int(900,1600),new Vector2Int(1080,2340),new Vector2Int(900,1200)})
            {
                SetResolution(size.x,size.y);for(int f=0;f<8;f++)yield return null;
                Check(Screen.width==size.x&&Screen.height==size.y,"actual Game view resolution "+size);
                foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
                {
                    game.SelectLevel(mode,1);game.enabled=false;game.Relayout();
                    for(int f=0;f<5;f++)yield return null;
                    CheckLayout(game);
                    for(int level=1;level<=5;level++)
                    {
                        game.SelectLevel(mode,level);game.Relayout();for(int f=0;f<2;f++)yield return null;
                        CheckLayout(game);
                    }
                    game.SelectLevel(mode,1);game.Relayout();for(int f=0;f<3;f++)yield return null;
                    int slot;Cell at;
                    if(mode==GameMode.Puzzle)
                    {
                        Check(LevelFactory.PuzzleHint(game.Puzzle,out slot,out at,out int turns),"Puzzle hint");
                        for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);game.Relayout();
                    }
                    else if(mode==GameMode.Flip)
                    {Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var hint),"Flip hint");slot=hint.Slot;at=hint.Origin;}
                    else
                    {slot=0;game.TrayPieces[0]=Piece.FromRows("XX/X.",3);game.Relayout();at=new Cell(0,0);}
                    var piece=game.TrayPieces[slot];var boardPosition=game.View.BoardRoot.position;var cameraPosition=game.Camera.transform.position;
                    Begin(game,slot,new Vector2(18,-8));Move(game,slot,at);AssertPreview(game,slot,at,true);
                    Move(game,slot,new Cell(-3,-3));AssertPreview(game,slot,new Cell(-3,-3),false);
                    Move(game,slot,at);AssertPreview(game,slot,at,true);
                    // Cancellation returns the original-colour piece smoothly without a stale footprint.
                    Call(game,"CancelPointer");
                    foreach(var r in game.View.Tray(slot).GetComponentsInChildren<MeshRenderer>())Check(r.sharedMaterial.GetFloat("_DragOverlay")==1,"depth priority retained during return");
                    yield return new WaitForSeconds(.28f);
                    foreach(var r in game.View.Tray(slot).GetComponentsInChildren<MeshRenderer>())Check(r.sharedMaterial.GetFloat("_DragOverlay")==0,"return restores normal material");
                    Check(game.View.PlacementPreviewCount==0&&game.View.PreviewLineCount==0,"cancel clears all previews");
                    Check(Vector3.Distance(game.View.Tray(slot).localPosition,game.View.SlotCenter(slot,game.TrayPieces.Length))<.001f,"cancel returns tray");
                    Begin(game,slot,Vector2.zero);Move(game,slot,new Cell(99,99));var invalidPointer=game.PointerForPlacement(slot,new Cell(99,99));
                    Call(game,"ReleasePointer",invalidPointer);yield return new WaitForSeconds(.28f);
                    Check(game.View.PlacementPreviewCount==0,"invalid release has no footprint");
                    Check(Vector3.Distance(game.View.Tray(slot).localPosition,game.View.SlotCenter(slot,game.TrayPieces.Length))<.001f,"invalid release returns tray");
                    // Rotation is a logical tap, with no animated spin. Flip keeps its fixed stamp.
                    var before=piece.Cells;int rotations=game.Rotations;Begin(game,slot,Vector2.zero);
                    var press=(Vector2)game.Camera.WorldToScreenPoint(game.View.Tray(slot).position);Call(game,"ReleasePointer",press);
                    Check(mode==GameMode.Flip?ReferenceEquals(before,piece.Cells):!ReferenceEquals(before,piece.Cells),"tap rotation follows mode rule");
                    if(mode==GameMode.Rush)Check(game.Rotations==rotations-1,"Rush rotation charge");
                    // Restore a legal orientation and target after rotation.
                    if(mode==GameMode.Puzzle)
                    {Check(LevelFactory.PuzzleHint(game.Puzzle,out slot,out at,out int turns),"rotated Puzzle hint");for(int i=0;i<turns;i++)game.Puzzle.Rotate(slot);game.Relayout();}
                    if(mode==GameMode.Rush)at=new Cell(game.Board.Width-game.TrayPieces[slot].Width,game.Board.Height-game.TrayPieces[slot].Height);
                    if(mode==GameMode.Rush)
                    {
                        var occupied=at+game.TrayPieces[slot].Cells[0];game.Board.RestoreCell(occupied,new Tile(1,999));game.Relayout();
                        Begin(game,slot,Vector2.zero);Move(game,slot,at);AssertPreview(game,slot,at,false);Call(game,"CancelPointer");
                        game.Board.RestoreCell(occupied,default);game.Relayout();
                    }
                    Begin(game,slot,new Vector2(-14,6));Move(game,slot,at);AssertPreview(game,slot,at,true);
                    var finalCells=game.TrayPieces[slot].Cells.Select(c=>c+at).ToArray();var release=game.PointerForPlacement(slot,at);
                    Call(game,"ReleasePointer",release);yield return new WaitForSeconds(.30f);
                    Check(game.View.PlacementPreviewCount==0&&game.View.PreviewLineCount==0,"legal release clears preview");
                    if(mode==GameMode.Rush)foreach(var cell in finalCells)Check(game.Board[cell.X,cell.Y].Occupied,"Rush final cells agree with preview");
                    if(mode==GameMode.Puzzle)
                    {
                        Check(game.Puzzle.Placed.ContainsKey(slot)&&game.Puzzle.Placed[slot]==at,"Puzzle placement agrees with preview");
                        int other=Array.FindIndex(game.TrayPieces,p=>p!=null);
                        if(other>=0)
                        {
                            var first=game.TrayPieces[other].Cells[0];var collision=new Cell(finalCells[0].X-first.X,finalCells[0].Y-first.Y);
                            Begin(game,other,Vector2.zero);Move(game,other,collision);AssertPreview(game,other,collision,false);Call(game,"CancelPointer");
                            yield return new WaitForSeconds(.28f);
                        }
                    }
                    if(mode==GameMode.Flip)
                    {
                        Check(game.Flip.Moves==1,"Flip stamp applied once");
                        Check(LevelFactory.FlipHint(game.Flip,game.TrayPieces,out var next),"second Flip hint");
                        Begin(game,next.Slot,Vector2.zero);Move(game,next.Slot,next.Origin);AssertPreview(game,next.Slot,next.Origin,true);
                        Call(game,"ReleasePointer",game.PointerForPlacement(next.Slot,next.Origin));yield return new WaitForSeconds(.28f);
                        Check(game.ScreenState==GameScreen.Won,"successive Flip drags solve level");
                    }
                    Check(game.View.BoardRoot.position==boardPosition&&game.Camera.transform.position==cameraPosition,"board and camera remain still");
                    results.Add("PASS: "+mode+" "+size.x+"x"+size.y+": layout levels 1–5; off-centre grab; legal→invalid→legal; cancellation; invalid return; rotation; edge release matches preview; original colour.");
                    if(size.x==900&&size.y==1600)
                    {
                        game.SelectLevel(mode,1);game.Relayout();for(int f=0;f<4;f++)yield return null;
                        Capture(game.Camera,"quiet-"+mode.ToString().ToLowerInvariant());
                        if(mode==GameMode.Rush)
                        {
                            game.TrayPieces[0]=Piece.FromRows("XX/X.",3);game.Board.RestoreCell(new Cell(2,3),new Tile(1,500));game.Relayout();
                            Begin(game,0,Vector2.zero);Call(game,"MovePointer",game.PointerForPlacement(0,new Cell(4,5))+new Vector2(16,8));
                            Check(game.View.PlacementPreviewCount==3,"valid screenshot footprint");Capture(game.Camera,"quiet-drag-valid");
                            Move(game,0,new Cell(2,3));Check(game.View.PlacementPreviewCount==0,"invalid screenshot no footprint");Capture(game.Camera,"quiet-drag-invalid");Call(game,"CancelPointer");
                        }
                    }
                }
                game.Menu();for(int f=0;f<3;f++)yield return null;
                Check(((RectTransform)typeof(GameHud).GetField("page",Fields).GetValue(game.GetComponentInChildren<GameHud>())).GetComponentsInChildren<TMP_Text>().Count(t=>!string.IsNullOrWhiteSpace(t.text))==4,"menu only title and mode names");
                if(size.x==900&&size.y==1600)Capture(game.Camera,"quiet-menu");
            }
            PlayfieldMetrics.SafeAreaOverride=new Rect(0,70,Screen.width,Screen.height-170);
            game.GetComponentInChildren<GameHud>().ApplySafeArea();
            foreach(GameMode mode in Enum.GetValues(typeof(GameMode)))
            {
                game.SelectLevel(mode,1);game.Relayout();for(int frame=0;frame<3;frame++)yield return null;CheckLayout(game);
            }
            results.Add("PASS: simulated 100px top and 70px bottom safe-area insets; all three modes stay inside reserved zones.");
            PlayfieldMetrics.SafeAreaOverride=null;game.GetComponentInChildren<GameHud>().ApplySafeArea();
        }
        private static void Begin(BluzzleSession game,int slot,Vector2 delta)
        {Call(game,"BeginPointer",(Vector2)game.Camera.WorldToScreenPoint(game.View.Tray(slot).position)+delta);Check((int)Get(game,"selected")==slot,"correct tray hit");}
        private static void Move(BluzzleSession game,int slot,Cell at){Call(game,"MovePointer",game.PointerForPlacement(slot,at));}
        private static void AssertPreview(BluzzleSession game,int slot,Cell at,bool valid)
        {
            Check((bool)Get(game,"candidateValid")==valid,"candidate validity");Check((Cell)Get(game,"candidate")==at,"pointer-to-cell round trip");
            Check(game.View.PlacementPreviewCount==(valid?game.TrayPieces[slot].Cells.Length:0),"all-or-none footprint");
            if(!valid)Check(game.View.PreviewLineCount==0,"invalid clears line effect");
            var expected=game.View.Paint(game.TrayPieces[slot].Color);var props=new MaterialPropertyBlock();
            foreach(var renderer in game.View.Tray(slot).GetComponentsInChildren<MeshRenderer>())
            {renderer.GetPropertyBlock(props);Check(props.GetColor("_Tint")==expected,"dragged block preserves paint");
                Check(renderer.sharedMaterial.GetFloat("_DragOverlay")==1&&renderer.sharedMaterial.renderQueue==2490,"drag layer has independent depth priority");
                Check(renderer.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.Off&&!renderer.receiveShadows,"dragged piece cannot cast or receive board shadows");}
            if(valid)
            {
                var ghosts=(List<BlockVisual>)typeof(BoardView).GetField("ghost",Fields).GetValue(game.View);
                foreach(var ghost in ghosts){ghost.Renderer.GetPropertyBlock(props);Check(props.GetColor("_Tint")==expected,"footprint preserves paint");}
                var logical=game.Camera.WorldToScreenPoint((Vector3)Get(game,"draggedCenter"));
                var visual=game.Camera.WorldToScreenPoint(game.View.Tray(slot).position);
                Check(Vector2.Distance(logical,visual)<.05f,"floating visual shares logical screen anchor");
                Check(game.View.Tray(slot).position.y>PlayfieldMetrics.PlaneHeight+game.View.Pitch*.9f,"floating piece stays above occupied tiles");
            }
        }
        private static void CheckLayout(BluzzleSession game)
        {
            var camera=game.Camera;var safe=PlayfieldMetrics.SafeRect(camera);float u=PlayfieldMetrics.Unit(camera);
            var board=PlayfieldMetrics.BoardRect(camera);var point=new Vector3[8];
            foreach(var renderer in game.View.BoardRoot.GetComponentsInChildren<MeshRenderer>())
            {
                if(!renderer.gameObject.activeInHierarchy)continue;var b=renderer.bounds;
                for(int i=0;i<8;i++)
                {
                    var corner=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
                    var p=camera.WorldToScreenPoint(corner);
                    Check(p.x>=safe.xMin+25*u&&p.x<=safe.xMax-25*u&&p.y>=safe.yMin+430*u&&p.y<=safe.yMax-200*u,"board within reserved playfield");
                }
            }
            for(int slot=0;slot<game.TrayPieces.Length;slot++)
            {
                var root=game.View.Tray(slot);if(!root)continue;
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    var b=renderer.bounds;
                    for(int i=0;i<8;i++)
                    {
                        var p=camera.WorldToScreenPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                        Check(p.y>safe.yMin+180*u&&p.y<safe.yMin+445*u&&p.x>safe.xMin+20*u&&p.x<safe.xMax-20*u,"tray separated from board and controls");
                    }
                }
            }
            Canvas.ForceUpdateCanvases();var hud=game.GetComponentInChildren<GameHud>();
            var page=(RectTransform)typeof(GameHud).GetField("page",Fields).GetValue(hud);
            Check(typeof(GameHud).GetField("overlay",Fields).GetValue(hud)==null,"no stale overlay over new gameplay page");
            var texts=page.GetComponentsInChildren<TMP_Text>();
            Check(texts.Length==(game.Mode==GameMode.Rush?3:4),"only essential gameplay text");
            foreach(var text in texts)Check(!text.isTextOverflowing,"label fits "+text.text);
            foreach(var button in page.GetComponentsInChildren<Button>())
            {var r=(RectTransform)button.transform;Check(r.rect.width>=104&&r.rect.height>=104,"large touch target");}
        }
        private static object Get(object target,string name)=>target.GetType().GetField(name,Fields).GetValue(target);
        private static void Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,Fields).Invoke(target,args);
        public static void SetResolution(int width,int height)
        {
            var type=typeof(Editor).Assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);
            type.GetMethod("SetCustomResolution",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(view,new object[]{new Vector2(width,height),"Quiet layout "+width+"x"+height});view.Repaint();
        }
        public static void Capture(Camera camera,string name)
        {
            Canvas.ForceUpdateCanvases();var old=camera.targetTexture;var active=RenderTexture.active;
            var texture=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            Texture2D image=null;
            try{camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;image=new Texture2D(texture.width,texture.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);image.Apply();File.WriteAllBytes("Documentation/Verification/"+name+".png",image.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=active;RenderTexture.ReleaseTemporary(texture);if(image)Object.Destroy(image);}
        }
        private static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    }
}
