using System;
using System.Collections.Generic;
using System.Linq;
using Bluzzle.Game;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !UNITY_LUNA
using UnityEngine.InputSystem.UI;
#endif

namespace Bluzzle.Presentation
{
    public enum GameMode { Puzzle=2,Flip=3 }
    public enum RoundFailure { None,TimeUp,OutOfMoves }
    public enum GameScreen { Menu,Playing,Paused,Panel,Over,Won }
    public sealed class BluzzleSession : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private ScenePresentation scenePresentation;
        public ScenePresentation Presentation=>scenePresentation;
        public void SetPresentation(ScenePresentation value){scenePresentation=value;}
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Renderer floor;
        public Camera Camera=>mainCamera;
        public GameAudio Audio {get;private set;}
        public BoardView View {get;private set;}
        public PuzzleModel Puzzle {get;private set;}
        public FlipModel Flip {get;private set;}
        public GameMode Mode {get;private set;}
        public GameScreen ScreenState {get;private set;}
        public float Remaining {get;private set;}
        public bool ClockStarted {get;private set;}
        public int MovesRemaining {get;private set;}
        public RoundFailure Failure {get;private set;}
        public int HintsUsed {get;private set;}
        public int Level=>LevelFor(Mode);
        public bool IsTeachingLevel=>Level==1;
        public bool HasMoveLimit=>Mode==GameMode.Flip||!IsTeachingLevel;
        public bool DemoComplete=>ScreenState==GameScreen.Won&&Level==DemoProgression.LevelCount;
        public int LevelFor(GameMode mode)=>DemoProgression.Clamp(PlayerPrefs.GetInt(LevelKey(mode),1));
        private static string LevelKey(GameMode mode)=>mode==GameMode.Puzzle?"Bluzzle.PuzzleLevel":"Bluzzle.FlipLevel";
        private static string CompletionKey(GameMode mode)=>mode==GameMode.Puzzle?"Bluzzle.PuzzleCompleted":"Bluzzle.FlipCompleted";
        public bool IsCompleted(GameMode mode,int level)
            =>(PlayerPrefs.GetInt(CompletionKey(mode))&(1<<(DemoProgression.Clamp(level)-1)))!=0;
        public const string UndoNoticeKey="Bluzzle.UndoNotice";
        public int Par {get;private set;}
        public int PuzzleLevel=>LevelFor(GameMode.Puzzle);
        public int FlipLevel=>LevelFor(GameMode.Flip);
        public int AvailablePieces=>pieces?.Count(p=>p!=null)??0;
        public bool ReducedMotion {get;private set;}
        public Piece[] TrayPieces=>pieces;
        private Motion motion;
        private GameHud hud;
        private Piece[] pieces;
        private GameScreen previousScreen;
        private int selected=-1;private bool dragging, liftingPuzzleTile;
        private Vector2 pressPosition,grabOffset;private Transform dragged;
        private int hintSlot=-1,recoverySlot=-1;
        private Cell[] winningCells;
        private bool roundChanged,guideRequested;
        private Cell candidate;private bool candidateValid;
        private Vector3 draggedCenter;

        private Cell previewAt;private int previewSlot;private bool hasPreview;
        private Material background;
        private readonly List<RaycastResult> raycasts=new List<RaycastResult>();
        private PointerEventData pointerRaycast;
        private bool previewInReturnZone;
        private int screenWidth,screenHeight,gameStartFrame;
        private Rect lastPlayfield;

        private void Awake()
        {
            if(!tuning||!tuning.visuals||!tuning.font){Debug.LogError("Bluzzle: GameTuning is incomplete",this);enabled=false;return;}
            if(scenePresentation)scenePresentation.HideTemplates();
            Application.targetFrameRate=60;Application.runInBackground=true;QualitySettings.vSyncCount=0;
            motion=gameObject.AddComponent<Motion>();Audio=gameObject.AddComponent<GameAudio>();Audio.Initialize(tuning.music,tuning.sounds);
            View=gameObject.AddComponent<BoardView>();View.Initialize(tuning,motion);
            ReducedMotion=View.ReducedMotion=PlayerPrefs.GetInt("Bluzzle.ReduceMotion",0)!=0;
            if(!FindObjectOfType<EventSystem>())
            {
                var node=new GameObject("Event system",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !UNITY_LUNA
                node.AddComponent<InputSystemUIInputModule>();
#else
                node.AddComponent<StandaloneInputModule>();
#endif
            }
            var ui=new GameObject("Bluzzle interface",typeof(RectTransform));ui.transform.SetParent(transform,false);
            hud=ui.AddComponent<GameHud>();hud.Initialize(this,tuning,motion,mainCamera);
            background=new Material(tuning.backgroundMaterial);floor.sharedMaterial=background;
            Menu();
        }
        public void Configure(GameTuning config,Camera camera,Renderer backdrop){tuning=config;mainCamera=camera;floor=backdrop;}
#if UNITY_EDITOR && !UNITY_LUNA
        public GameHud CreateEditorMenuPreview()
        {
            if (!tuning || !tuning.visuals || !tuning.font || !tuning.backgroundMaterial || !mainCamera) return null;
            return GameHud.CreateEditorMenuPreview(this, tuning);
        }
#endif
        private void Update()
        {
            if(!hud)return;
            var safe=PlayfieldMetrics.SafeRect(mainCamera);
            if(screenWidth!=UnityEngine.Screen.width||screenHeight!=UnityEngine.Screen.height||lastPlayfield!=safe)
            {
                screenWidth=UnityEngine.Screen.width;screenHeight=UnityEngine.Screen.height;lastPlayfield=safe;
                hud.ApplySafeArea();
                if(Puzzle!=null||Flip!=null){CancelPointer();Relayout();}
            }
            hud.SetGuideVisible(ScreenState==GameScreen.Playing&&selected<0&&!hud.IsTransitioning);
            if(hud.IsTransitioning)return;
            PointerReader.Read(out var pointer,out bool down,out bool held,out bool up,out bool back);
#if DEVELOPMENT_BUILD
            if(down||up)Debug.Log("Bluzzle pointer: down="+down+" up="+up+" position="+pointer+" start="+PointerReader.PressPosition+" screen="+ScreenState+" selected="+selected);
#endif
            if(PointerReader.Canceled)CancelPointer();
            if(back){if(ScreenState==GameScreen.Playing)Pause();else if(ScreenState==GameScreen.Paused)Resume();else if(ScreenState==GameScreen.Panel)ClosePanel();else if(ScreenState==GameScreen.Menu)Settings();else hud.Navigate(Menu);}
            View.Paused=motion.GameplayPaused=ScreenState==GameScreen.Paused||ScreenState==GameScreen.Panel;
            if(ScreenState!=GameScreen.Playing)return;
            if(ClockStarted)
            {
                Remaining=Mathf.Max(0,Remaining-Time.unscaledDeltaTime);
                hud.Stats();
                if(Remaining<=0)
                {
                    Finish(RoundFailure.TimeUp);
                    return;
                }
            }
            if(down&&Time.frameCount>gameStartFrame&&!OverUi(PointerReader.PressPosition))BeginPointer(PointerReader.PressPosition);
            if(selected>=0&&held)MovePointer(pointer);
            if(selected>=0&&up)ReleasePointer(pointer);
        }
        private bool OverUi(Vector2 pointer)
        {
            var events=EventSystem.current;
            if(!events)return false;
            if(pointerRaycast==null)pointerRaycast=new PointerEventData(events);
            pointerRaycast.Reset();
            pointerRaycast.position=pointer;
            raycasts.Clear();
            events.RaycastAll(pointerRaycast,raycasts);
            return raycasts.Count>0;
        }
        private Vector3 World(Vector2 pointer,float planeHeight=0)
        {
            return PlayfieldMetrics.OnPlane(mainCamera,pointer,planeHeight);
        }
        private void BeginPointer(Vector2 pointer)
        {
            selected=View.HitTray(pointer,pieces);pressPosition=pointer;dragging=false;hasPreview=false;
#if DEVELOPMENT_BUILD
            Debug.Log("Bluzzle tray hit: "+selected+" at "+pointer);
#endif
            if(selected<0&&Mode==GameMode.Puzzle)
            {
                var cell=View.At(World(pointer,PlayfieldMetrics.PlaneHeight));var found=Puzzle.Placed.FirstOrDefault(e=>Puzzle.Pieces[e.Key].Cells.Any(c=>c+e.Value==cell));
                if(Puzzle.Placed.ContainsKey(found.Key)&&Puzzle.Pieces[found.Key].Cells.Any(c=>c+found.Value==cell))
                {
                    selected=found.Key;
                    liftingPuzzleTile=true;
                    View.ShowPuzzle(Puzzle,liftedSlot:selected);
                    RefreshTray(false);
                }
            }
            if(hintSlot>=0)
            {
                if(selected==hintSlot)hud.HideHintSource();
                else ClearHint();
            }
            if(selected<0)return;
            hud.SetGuideVisible(false);
            dragged=View.Tray(selected);
            if(!dragged){CancelPointer();return;}
            motion.Cancel(dragged);
            dragged.localRotation=Quaternion.identity;
            var center=liftingPuzzleTile?View.PieceCenter(pieces[selected],Puzzle.Placed[selected]):dragged.position;
            var anchor=(Vector2)mainCamera.WorldToScreenPoint(center);
            grabOffset=anchor-pointer;
            if(liftingPuzzleTile)
            {
                dragged.position=World(anchor,PlayfieldMetrics.PlaneHeight+View.Pitch*1.05f);
                dragged.localScale=Vector3.one*View.Pitch;
                View.SetTrayDragging(selected,true);
            }
        }
        private void MovePointer(Vector2 pointer)
        {
            if(selected<0||!dragged)return;
            if(!dragging&&(pointer-pressPosition).sqrMagnitude>Mathf.Pow(12*PlayfieldMetrics.Unit(mainCamera),2))
            {
                dragging=true;
                View.SetTrayDragging(selected,true);
                Audio.Sfx("pluck_001",.92f,.26f);
            }
            if(!dragging)return;

            var lifted=pointer+grabOffset+Vector2.up*DragLiftPixels;
            draggedCenter=World(lifted,PlayfieldMetrics.PlaneHeight);var piece=pieces[selected];candidate=View.PieceOrigin(piece,draggedCenter);
            bool changedTarget=!hasPreview||previewAt!=candidate||previewSlot!=selected;
            if(changedTarget)candidateValid=CanPlace(selected,candidate);
            bool inReturnZone=liftingPuzzleTile&&PlayfieldMetrics.IsTrayReturn(mainCamera,pointer,
                candidateValid&&candidate!=Puzzle.Placed[selected]);
            if(liftingPuzzleTile)hud.ShowTrayReturnCue(true,inReturnZone);
            // Lift the mesh along the projection line, not by adding world Y: this avoids
            // z-fighting on occupied cells without shifting its screen-space anchor.
            float shrink=0;
            if(inReturnZone)
            {
                var safe=PlayfieldMetrics.SafeRect(mainCamera);
                float u=PlayfieldMetrics.Unit(mainCamera);
                shrink=Mathf.SmoothStep(0,1,Mathf.InverseLerp(PlayfieldMetrics.TrayReturnRect(mainCamera).yMax,safe.yMin+315*u,pointer.y));
                lifted=Vector2.Lerp(lifted,pointer+grabOffset*(View.TrayScale/View.Pitch)+Vector2.up*20*u,shrink);
            }
            dragged.position=World(lifted,PlayfieldMetrics.PlaneHeight+View.Pitch*1.05f);
            dragged.localScale=Vector3.one*Mathf.Lerp(View.Pitch,View.TrayScale,shrink);
            if(changedTarget||previewInReturnZone!=inReturnZone)
            {
                previewAt=candidate;previewSlot=selected;previewInReturnZone=inReturnZone;hasPreview=true;
                View.Preview(piece,candidate,candidateValid&&!inReturnZone,null,selected,Flip);
            }
        }
        public float DragLiftPixels=>110*PlayfieldMetrics.Unit(mainCamera);
        public Vector2 PointerForPlacement(int slot,Cell at)
        {return (Vector2)mainCamera.WorldToScreenPoint(View.PieceCenter(pieces[slot],at))-grabOffset-Vector2.up*DragLiftPixels;}
        public void Relayout()
        {
            if(View==null||(Puzzle==null&&Flip==null))return;
            if(Mode==GameMode.Puzzle&&Puzzle!=null){View.Layout(8,8,Puzzle.Target,puzzleLevel:Level);View.ShowPuzzle(Puzzle);}
            else if(Mode==GameMode.Flip&&Flip!=null){View.Layout(Flip.Width,Flip.Height);View.Flip(Flip);}
            if(ScreenState==GameScreen.Won)
            {
                View.ClearTray();
                if(Flip!=null)View.BloomFlip(winningCells,true);
                hud.RelayoutResult();
            }
            else
            {
                RefreshTray(false);
                RefreshRecoveryHint();
                RefreshGuide();
            }
        }

        private void ReleasePointer(Vector2 pointer)
        {
            if(selected<0)return;
            // A release can carry a newer position than the last held frame.
            MovePointer(pointer);
            hud.ShowTrayReturnCue(false,false);
            int slot=selected;selected=-1;hasPreview=false;ClearHint();View.ClearPreview();
            bool wasDragging=dragging;
            bool wasLifting=liftingPuzzleTile;
            bool returnToTray=previewInReturnZone;
            previewInReturnZone=false;
            dragging=liftingPuzzleTile=false;
            if(wasLifting)
            {
                if(wasDragging&&returnToTray)
                {
                    Puzzle.TakeBack(slot);
                    hud.ClearHintBudgetNotice();
                    roundChanged=true;
                    View.ShowPuzzle(Puzzle);
                    RefreshTray(false);
                    Audio.Sfx("minimize_008",1,.55f);
                    if(recoverySlot>=0)RefreshRecoveryHint(recalculate:true);
                    RefreshGuide();
                    return;
                }
                if(!wasDragging||!candidateValid||Puzzle.Placed[slot]==candidate)
                {
                    View.ShowPuzzle(Puzzle);
                    RefreshTray(false);
                    return;
                }
            }
            else if(!wasDragging)
            {
                if(Mode==GameMode.Puzzle)
                {
                    Puzzle.Rotate(slot);
                    roundChanged=true;
                    Audio.Sfx("switch_003",1,.7f);
                    RefreshTray(false);
                    RefreshGuide();
                }
                else ReturnTray(slot);
                return;
            }
            if(!candidateValid||!Place(slot,candidate))ReturnTray(slot);
        }
        private void ReturnTray(int slot)
        {
            var node=View.Tray(slot);if(!node)return;var start=node.localPosition;var scale=node.localScale;var destination=View.TrayRestPosition(slot);
            motion.Animate(node,.22f,t=>{node.localPosition=Vector3.LerpUnclamped(start,destination,Motion.Cubic(t));node.localScale=Vector3.LerpUnclamped(scale,Vector3.one*View.TrayScale,Motion.Cubic(t));},()=>View.SetTrayDragging(slot,false));
        }
        internal void CancelPointerForNavigation()=>CancelPointer();

        private void CancelPointer()
        {
            int slot=selected;
            selected=-1;
            dragging=hasPreview=previewInReturnZone=false;
            if(hud)hud.ShowTrayReturnCue(false,false);
            ClearHint();
            View?.ClearPreview();
            if(liftingPuzzleTile)
            {
                liftingPuzzleTile=false;
                View.ShowPuzzle(Puzzle);
                RefreshTray(false);
            }
            else if(slot>=0)ReturnTray(slot);
        }
        public bool CanPlace(int slot,Cell at)
        {
            if(pieces==null||slot<0||slot>=pieces.Length||pieces[slot]==null)return false;
            return Mode==GameMode.Puzzle?Puzzle.CanPlace(slot,at):Flip.CanStamp(pieces[slot],at);
        }
        public bool Place(int slot,Cell at)
        {
            if(ScreenState!=GameScreen.Playing||(HasMoveLimit&&MovesRemaining<=0)||(!IsTeachingLevel&&Remaining<=0)||!CanPlace(slot,at))return false;
            hud.ClearHintBudgetNotice();
            ClearHint();
            roundChanged=true;
            if(!IsTeachingLevel)ClockStarted=true;
            bool won;
            if(Mode==GameMode.Puzzle)
            {
                Puzzle.Place(slot,at);
                View.ShowPuzzle(Puzzle,placedSlot:slot);
                float fitted=Puzzle.Placed.Count/(float)Puzzle.Pieces.Length;
                Audio.Sfx("chip-lay-2",Mathf.Lerp(.94f,1.18f,fitted),.84f);
                RefreshTray();
                won=Puzzle.Solved;
                if(won)Audio.Haptic();
            }
            else
            {
                var stamp=pieces[slot];
                int before=Flip.Lit;
                Flip.Stamp(stamp,at);
                View.TurnStamp(Flip,stamp,at);
                ReturnTray(slot);
                Audio.Sfx("switch_003",Flip.Lit<before?1.13f:.95f,.72f);
                Audio.Sfx("chip-lay-1",1.24f,.40f);
                Audio.Haptic();
                won=Flip.Lit==0;
                if(won)
                {
                    winningCells=Array.ConvertAll(stamp.Cells,cell=>cell+at);
                }
            }
            if(HasMoveLimit)MovesRemaining--;
            if(recoverySlot>=0)RefreshRecoveryHint(recalculate:true);
            hud.Stats();
            if(won)Finish();
            else if(HasMoveLimit&&MovesRemaining==0)Finish(RoundFailure.OutOfMoves);
            else RefreshGuide();
            return true;
        }
        private void RefreshTray(bool pop=true)
        {
            if(Mode==GameMode.Puzzle)pieces=Puzzle.Pieces.Select((p,i)=>Puzzle.Placed.ContainsKey(i)&&!(liftingPuzzleTile&&i==selected)?null:p).ToArray();
            View.ShowTray(pieces,pop,Puzzle?.Pieces,liftingPuzzleTile?selected:-1);
        }
        public void StartGame(GameMode mode)
        {
            if(!Enum.IsDefined(typeof(GameMode),mode))throw new ArgumentOutOfRangeException(nameof(mode));
            CancelPointer();
            ClearRecoveryHint();
            roundChanged=false;
            winningCells=null;
            Mode=mode;
            guideRequested=IsTeachingLevel;
            ScreenState=GameScreen.Playing;
            Failure=RoundFailure.None;
            ClockStarted=mode==GameMode.Puzzle&&!IsTeachingLevel;
            HintsUsed=Par=0;
            Audio.SetPaused(false);
            View.Paused=motion.GameplayPaused=false;
            View.BoardRoot.gameObject.SetActive(true);
            gameStartFrame=Time.frameCount;
            View.PuzzleTray=mode==GameMode.Puzzle;
            View.BoardPaint=mode==GameMode.Puzzle?tuning.puzzleClay:new Color32(209,226,205,255);
            Puzzle=null;
            Flip=null;
            if(mode==GameMode.Puzzle)
            {
                Puzzle=LevelFactory.Puzzle(PuzzleLevel,out _);
                View.Layout(8,8,Puzzle.Target,origin:new Vector3(0,0,.25f),puzzleLevel:Level);
            }
            else
            {
                Flip=LevelFactory.Flip(FlipLevel,out int par,out pieces);
                Par=par;
                View.Layout(Flip.Width,Flip.Height,origin:new Vector3(0,0,.15f));
                View.Flip(Flip);
            }
            var limits=tuning.LimitsFor(mode,Level,Par);
            Remaining=limits.seconds;
            MovesRemaining=limits.moves;
            RefreshTray();
            hud.Play();RefreshGuide();SetTheme();if(Application.isPlaying)Audio.Music("garden");
        }
        public void Restart()=>StartGame(Mode);
        public void RequestRestart()
        {
            if(ScreenState!=GameScreen.Playing&&ScreenState!=GameScreen.Paused)return;
            if(!roundChanged){Restart();return;}
            previousScreen=ScreenState;
            CancelPointer();
            ScreenState=GameScreen.Panel;
            Audio.SetPaused(true);
            hud.RestartConfirm(previousScreen==GameScreen.Paused);
        }
        public void Menu()
        {
            CancelPointer();
            ClearRecoveryHint();
            guideRequested=false;
            ScreenState=GameScreen.Menu;
            Audio.SetPaused(false);
            Puzzle=null;
            Flip=null;
            pieces=new Piece[0];
            View.ClearBlocks();View.ClearTray();View.BoardRoot.gameObject.SetActive(false);
            hud.Menu();SetTheme();if(Application.isPlaying)Audio.Music("garden",true,.8f);
        }

        public void ShowLevels(GameMode mode)
        {if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;ScreenState=GameScreen.Panel;hud.Levels(mode);}
        public void SelectLevel(GameMode mode,int level)
        {
            if(!Enum.IsDefined(typeof(GameMode),mode))throw new ArgumentOutOfRangeException(nameof(mode));
            PlayerPrefs.SetInt(LevelKey(mode),DemoProgression.Clamp(level));
            StartGame(mode);
        }
        public void Pause()
        {
            if(ScreenState!=GameScreen.Playing)return;
            CancelPointer();
            ScreenState=GameScreen.Paused;
            Audio.SetPaused(true);
            hud.Pause();
        }
        public void Resume()
        {
            if(ScreenState!=GameScreen.Paused)return;
            ScreenState=GameScreen.Playing;
            Audio.SetPaused(false);
            hud.CloseOverlay();
        }
        public void Settings()
        {
            if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;
            CancelPointer();
            ScreenState=GameScreen.Panel;
            Audio.SetPaused(true);
            hud.Settings();
        }
        public void Tutorial()
        {
            if(ScreenState!=GameScreen.Playing)return;
            CancelPointer();
            ClearRecoveryHint();
            guideRequested=true;
            RefreshGuide(notify:true);
        }
        private void RefreshGuide(bool notify=false)
        {
            if(guideRequested&&!OfferHint(gesture:true,notify:notify))hud.ClearGuide();
        }
        public void ClosePanel()
        {
            if(ScreenState==GameScreen.Paused){Resume();return;}
            if(ScreenState==GameScreen.Over||ScreenState==GameScreen.Won){hud.Navigate(Menu);return;}
            ScreenState=previousScreen;
            Audio.SetPaused(ScreenState==GameScreen.Paused);
            hud.CloseOverlay();
            if(ScreenState==GameScreen.Menu)hud.Menu();
            else if(ScreenState==GameScreen.Paused)hud.Pause();
        }
        public void SetReducedMotion(bool value)
        {
            ReducedMotion=View.ReducedMotion=value;
            PlayerPrefs.SetInt("Bluzzle.ReduceMotion",value?1:0);
            if(value&&View.BoardRoot.gameObject.activeSelf&&pieces!=null){CancelPointer();Relayout();}
        }
        private void Finish(RoundFailure reason=RoundFailure.None)
        {
            CancelPointer();
            ClearRecoveryHint();
            Failure=reason;
            if(reason==RoundFailure.None)
            {
                ScreenState=GameScreen.Won;
                var key=CompletionKey(Mode);
                PlayerPrefs.SetInt(key,PlayerPrefs.GetInt(key)|(1<<(Level-1)));
                if(Mode==GameMode.Flip)Audio.Sfx("confirmation_004");
                View.ClearTray();
                hud.GardenFinish();
                if(Mode==GameMode.Flip)
                {
                    View.BloomFlip(winningCells);
                    hud.ShowFlipBloom(winningCells);
                }
                else hud.ShowMosaicFlourish(Puzzle);
            }
            else
            {
                ScreenState=GameScreen.Over;
                Audio.Sfx("back_002");
                hud.Defeat(reason);
            }
            PlayerPrefs.Save();
        }
        public void NextLevel()
        {
            if(ScreenState!=GameScreen.Won)return;
            if(DemoComplete)
            {
                var mode=Mode;
                Menu();
                ShowLevels(mode);
                return;
            }
            SelectLevel(Mode,Level+1);
        }
        public void Undo()
        {
            if(ScreenState!=GameScreen.Playing)return;
            CancelPointer();
            bool spentMove=false;
            bool changed=Mode==GameMode.Puzzle?Puzzle.Undo(out spentMove):Flip.Undo();
            if(!changed){Audio.Sfx("back_002");return;}
            hud.ClearHintBudgetNotice();
            Audio.Sfx("minimize_008");
            if(Mode==GameMode.Puzzle){View.ShowPuzzle(Puzzle);RefreshTray(false);}
            else
            {
                View.Flip(Flip);
                MovesRemaining++;
            }
            if(recoverySlot>=0)RefreshRecoveryHint(recalculate:true);
            if(spentMove&&!IsTeachingLevel&&PlayerPrefs.GetInt(UndoNoticeKey)==0)
            {
                PlayerPrefs.SetInt(UndoNoticeKey,1);
                hud.MoveNotice("Undo keeps spent moves");
            }
            RefreshGuide();
            hud.Stats();
        }
        public void Hint()
        {
            if(ScreenState!=GameScreen.Playing)return;
            if(IsTeachingLevel){Tutorial();return;}
            CancelPointer();
            guideRequested=false;
            hud.ClearGuide();
            ClearRecoveryHint();
            Audio.Sfx(OfferHint(gesture:false,notify:true)?"select_002":"back_002");
        }

        private bool OfferHint(bool gesture,bool notify)
        {
            if(Mode==GameMode.Flip)
            {
                if(!LevelFactory.FlipHint(Flip,pieces,out var flip,out int required)||!CanAffordHint(required,notify))return false;
                PresentPlacementHint(flip.Slot,flip.Origin,0,gesture);
                return true;
            }
            if(PuzzleSolver.TryHint(Puzzle,out int slot,out var at,out int turns,preferReady:IsTeachingLevel))
            {
                if(!CanAffordHint(Puzzle.Pieces.Length-Puzzle.Placed.Count,notify))return false;
                PresentPlacementHint(slot,at,turns,gesture);
                return true;
            }
            if(!PuzzleSolver.TryRecovery(Puzzle,out int release,out int recoveryMoves)||!CanAffordHint(recoveryMoves,notify))return false;
            if(gesture)hud.ShowReturnGuide(Puzzle.Pieces[release],Puzzle.Placed[release]);
            else
            {
                recoverySlot=release;
                HintsUsed++;
                RefreshRecoveryHint();
            }
            return true;
        }

        private bool CanAffordHint(int moves,bool notify)
        {
            if(!HasMoveLimit||moves<=MovesRemaining)
            {
                if(notify)hud.ClearHintBudgetNotice();
                return true;
            }
            if(notify)hud.HintBudgetNotice(MovesRemaining,moves);
            return false;
        }

        private void PresentPlacementHint(int slot,Cell at,int turns,bool gesture)
        {
            if(gesture)
            {
                hud.ShowPlacementGuide(pieces[slot],slot,at,turns>0);
                return;
            }
            for(int i=0;i<turns;i++)Puzzle.Rotate(slot);
            RefreshTray(false);
            View.Preview(pieces[slot],at,true,null,-1,Flip);
            HintsUsed++;
            ShowHint(slot,at);
        }
        private void ShowHint(int slot,Cell at)
        {
            hintSlot=slot;
            hud.ShowHint(pieces[slot],at,slot);
        }
        private void ClearHint()
        {
            if(hintSlot<0)return;
            hintSlot=-1;
            hud.ClearHint();
            View.ClearPreview();
        }
        private void RefreshRecoveryHint(bool recalculate=false)
        {
            if(recoverySlot<0)return;
            if(recalculate)
            {
                if(Puzzle.Solved||LevelFactory.PuzzleHint(Puzzle,out _,out _,out _)||
                    !PuzzleSolver.TryRecovery(Puzzle,out int suggested,out int required)||!CanAffordHint(required,notify:false))
                {
                    ClearRecoveryHint();
                    return;
                }
                recoverySlot=suggested;
            }
            if(Puzzle.Placed.TryGetValue(recoverySlot,out var origin))
                hud.ShowRecovery(Puzzle.Pieces[recoverySlot],origin);
        }
        private void ClearRecoveryHint()
        {
            if(recoverySlot<0)return;
            recoverySlot=-1;
            hud.ClearRecovery();
        }
        private void SetTheme()
        {
            background.SetFloat("_ArtStrength",ScreenState==GameScreen.Menu?1:.22f);
            background.SetColor("_Top",tuning.visuals.top);background.SetColor("_Bottom",tuning.visuals.bottom);background.SetColor("_Glow",tuning.visuals.glow);
        }
        private void OnApplicationFocus(bool focused)
        {
#if !UNITY_EDITOR
            if(!focused&&ScreenState==GameScreen.Playing)Pause();
#endif
        }
        private void OnApplicationPause(bool paused){if(paused&&ScreenState==GameScreen.Playing)Pause();if(paused)PlayerPrefs.Save();}
        private void OnDestroy(){if(background){if(Application.isPlaying)Destroy(background);else DestroyImmediate(background);}if(Application.isPlaying)PlayerPrefs.Save();}
    }
}
