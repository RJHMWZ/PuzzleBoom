using System;
using System.Collections.Generic;
using System.Linq;
using Bluzzle.Game;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Bluzzle.Presentation
{
    public enum GameMode { Rush=1,Puzzle=2,Flip=3 }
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
        public BoardModel Board {get;private set;}
        public PuzzleModel Puzzle {get;private set;}
        public FlipModel Flip {get;private set;}
        public GameMode Mode {get;private set;}
        public GameScreen ScreenState {get;private set;}
        public int Score {get;private set;}
        public int Stage {get;private set;}=1;
        public int Rotations {get;private set;}
        public float Remaining {get;private set;}
        public int HintsUsed {get;private set;}
        public int Level=>LevelFor(Mode);
        public int ScoreGoal=>DemoProgression.ScoreGoal(Level);
        public RushChallenge RushLevel=>RushChallenges.AtLevel(Level);
        public int RushWave {get;private set;}
        public int RushProgress {get;private set;}
        public bool LegacyRush {get;private set;}
        private bool RushWaveComplete=>!LegacyRush&&RushProgress>=RushLevel.Required;
        public bool DemoComplete=>ScreenState==GameScreen.Won&&Level==DemoProgression.LevelCount;
        public int LevelFor(GameMode mode)=>DemoProgression.Clamp(PlayerPrefs.GetInt(LevelKey(mode),1));
        private static string LevelKey(GameMode mode)=>mode==GameMode.Puzzle?"Bluzzle.PuzzleLevel":mode==GameMode.Flip?"Bluzzle.FlipLevel":"Bluzzle.DemoLevel."+mode;
        private string RunKey=>"Bluzzle.DemoRun."+Mode;
        public int Par {get;private set;}
        public int BestRush=>PlayerPrefs.GetInt("Bluzzle.Best.Rush",0);
        public int PuzzleLevel=>LevelFor(GameMode.Puzzle);
        public int FlipLevel=>LevelFor(GameMode.Flip);
        public int AvailablePieces=>pieces?.Count(p=>p!=null)??0;
        public bool CanRevive=>ScreenState==GameScreen.Over&&!revived&&Board!=null&&Board.Count<Board.Width*Board.Height;
        public bool ReducedMotion {get;private set;}
        public Piece[] TrayPieces=>pieces;
        private Motion motion;private BlockEffects effects;private GameHud hud;
        private Piece[] pieces;
        private int seed,deal,moves,combo,comboGrace,goldCountdown;
        private ReferenceRandom random;
        private bool revived;
        private float elapsed,rushWaveReadyAt;
        private GameScreen previousScreen;
        private int selected=-1;private bool dragging;
        private Vector2 pressPosition,grabOffset;private Transform dragged;
        private Cell candidate;private bool candidateValid;
        private Vector3 draggedCenter;
        private readonly HashSet<Cell> projectedLines=new HashSet<Cell>();
        private bool previewValid;
        private Cell previewAt;private int previewSlot;private bool hasPreview;
        private Material background;
        private LineRenderer goldenRing;
        private readonly List<RaycastResult> raycasts=new List<RaycastResult>();
        private int screenWidth,screenHeight,gameStartFrame;
        private Rect lastPlayfield;
        private float lastClock=-1;

        private void Awake()
        {
            if(!tuning||!tuning.visuals||!tuning.font){Debug.LogError("Bluzzle: GameTuning is incomplete",this);enabled=false;return;}
            if(scenePresentation)scenePresentation.HideTemplates();
            Application.targetFrameRate=60;Application.runInBackground=true;QualitySettings.vSyncCount=0;
            motion=gameObject.AddComponent<Motion>();Audio=gameObject.AddComponent<GameAudio>();Audio.Initialize(tuning.music,tuning.sounds);
            View=gameObject.AddComponent<BoardView>();View.Initialize(tuning,motion);effects=gameObject.AddComponent<BlockEffects>();effects.Initialize(View,tuning.glowMaterial);
            ReducedMotion=PlayerPrefs.GetInt("Bluzzle.ReduceMotion",0)!=0;effects.ReducedMotion=ReducedMotion;
            if(!FindObjectOfType<EventSystem>())
            {
                var node=new GameObject("Event system",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                node.AddComponent<InputSystemUIInputModule>();
#else
                node.AddComponent<StandaloneInputModule>();
#endif
            }
            var ui=new GameObject("Bluzzle interface",typeof(RectTransform));ui.transform.SetParent(transform,false);
            hud=ui.AddComponent<GameHud>();hud.Initialize(this,tuning,motion,mainCamera);
            background=new Material(tuning.backgroundMaterial);floor.sharedMaterial=background;
            goldenRing=new GameObject("Golden countdown",typeof(LineRenderer)).GetComponent<LineRenderer>();goldenRing.transform.SetParent(transform,false);
            goldenRing.sharedMaterial=tuning.blockMaterial;goldenRing.useWorldSpace=true;goldenRing.startWidth=goldenRing.endWidth=.026f;goldenRing.numCapVertices=2;goldenRing.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var props=new MaterialPropertyBlock();props.SetColor("_Tint",new Color(1,.75f,.2f));props.SetFloat("_Emission",.08f);props.SetColor("_EmissionColor",new Color(1,.55f,.05f));goldenRing.SetPropertyBlock(props);
            Menu();
        }
        public void Configure(GameTuning config,Camera camera,Renderer backdrop){tuning=config;mainCamera=camera;floor=backdrop;}
        private void Update()
        {
            if(!hud)return;
            var safe=PlayfieldMetrics.SafeRect(mainCamera);
            if(screenWidth!=UnityEngine.Screen.width||screenHeight!=UnityEngine.Screen.height||lastPlayfield!=safe)
            {
                screenWidth=UnityEngine.Screen.width;screenHeight=UnityEngine.Screen.height;lastPlayfield=safe;
                hud.ApplySafeArea();
                if(ScreenState!=GameScreen.Menu&&pieces!=null){CancelPointer();Relayout();}
            }
            PointerReader.Read(out var pointer,out bool down,out bool held,out bool up,out bool back);
#if DEVELOPMENT_BUILD
            if(down||up)Debug.Log("Bluzzle pointer: down="+down+" up="+up+" position="+pointer+" start="+PointerReader.PressPosition+" screen="+ScreenState+" selected="+selected);
#endif
            if(PointerReader.Canceled)CancelPointer();
            if(back){if(ScreenState==GameScreen.Playing)Pause();else if(ScreenState==GameScreen.Paused)Resume();else if(ScreenState==GameScreen.Panel)ClosePanel();else if(ScreenState==GameScreen.Menu)Settings();else Menu();}
            View.Paused=effects.Paused=ScreenState==GameScreen.Paused||ScreenState==GameScreen.Panel;
            View.ReducedMotion=ReducedMotion;
            if(ScreenState==GameScreen.Menu)return;
            if(ScreenState!=GameScreen.Playing)return;
            elapsed+=Time.deltaTime;
            if(Mode==GameMode.Rush&&RushWaveComplete)
            {
                if(elapsed>=rushWaveReadyAt)CompleteRushWave();
                return;
            }
            if(Mode==GameMode.Rush){Remaining=Mathf.Max(0,Remaining-Time.deltaTime);if(Mathf.Ceil(Remaining)!=lastClock){lastClock=Mathf.Ceil(Remaining);hud.Stats();if(Remaining<10)Audio.Sfx("pluck_001",.8f+.03f*Remaining,.3f);}if(Remaining<=0){Finish(false);return;}}
            UpdateGold();
            if(down&&Time.frameCount>gameStartFrame&&!OverUi(PointerReader.PressPosition))BeginPointer(PointerReader.PressPosition);
            if(selected>=0&&held)MovePointer(pointer);
            if(selected>=0&&up)ReleasePointer(pointer);
        }
        private bool OverUi(Vector2 pointer)
        {
            if(!EventSystem.current)return false;raycasts.Clear();var data=new PointerEventData(EventSystem.current){position=pointer};EventSystem.current.RaycastAll(data,raycasts);return raycasts.Count>0;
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
                var cell=View.At(World(pointer));var found=Puzzle.Placed.FirstOrDefault(e=>Puzzle.Pieces[e.Key].Cells.Any(c=>c+e.Value==cell));
                if(Puzzle.Placed.ContainsKey(found.Key)&&Puzzle.Pieces[found.Key].Cells.Any(c=>c+found.Value==cell))
                {Puzzle.TakeBack(found.Key);selected=found.Key;View.ShowPuzzle(Puzzle);RefreshTray();}
            }
            if(selected<0)return;dragged=View.Tray(selected);if(!dragged){selected=-1;return;}motion.Cancel(dragged);dragged.localRotation=Quaternion.identity;grabOffset=(Vector2)mainCamera.WorldToScreenPoint(dragged.position)-pointer;Audio.Sfx("card-fan-1",1,.65f);
        }
        private void MovePointer(Vector2 pointer)
        {
            if(selected<0||!dragged)return;
            if(!dragging&&(pointer-pressPosition).sqrMagnitude>Mathf.Pow(12*PlayfieldMetrics.Unit(mainCamera),2))
            {dragging=true;View.SetTrayDragging(selected,true);}
            if(!dragging)return;

            var lifted=pointer+grabOffset+Vector2.up*DragLiftPixels;
            draggedCenter=World(lifted,PlayfieldMetrics.PlaneHeight);var piece=pieces[selected];candidate=View.PieceOrigin(piece,draggedCenter);
            candidateValid=CanPlace(selected,candidate);
            // Lift the mesh along the projection line, not by adding world Y: this avoids
            // z-fighting on occupied cells without shifting its screen-space anchor.
            dragged.position=World(lifted,PlayfieldMetrics.PlaneHeight+View.Pitch*1.05f);dragged.localScale=Vector3.one*View.Pitch;
            if(!hasPreview||previewAt!=candidate||previewSlot!=selected||previewValid!=candidateValid)
            {
                previewAt=candidate;previewSlot=selected;previewValid=candidateValid;hasPreview=true;
                projectedLines.Clear();if(Board!=null&&candidateValid)Board.PreviewLines(piece,candidate,projectedLines);
                View.Preview(piece,candidate,candidateValid,projectedLines,selected,Flip);
            }
        }
        public float DragLiftPixels=>110*PlayfieldMetrics.Unit(mainCamera);
        public Vector2 PointerForPlacement(int slot,Cell at)
        {return (Vector2)mainCamera.WorldToScreenPoint(View.PieceCenter(pieces[slot],at))-grabOffset-Vector2.up*DragLiftPixels;}
        public void Relayout()
        {
            if(View==null||pieces==null)return;
            effects.ResetEffects();
            if(Mode==GameMode.Puzzle&&Puzzle!=null){View.Layout(8,8,Puzzle.Target,puzzleLevel:Level);View.ShowPuzzle(Puzzle);}
            else if(Mode==GameMode.Flip&&Flip!=null){View.Layout(Flip.Width,Flip.Height);View.Flip(Flip);}
            else if(Board!=null){View.Layout(Board.Width,Board.Height);View.Sync(Board,elapsed);}
            if(ScreenState==GameScreen.Won)View.ClearTray();else RefreshTray(false);
        }

        private void ReleasePointer(Vector2 pointer)
        {
            if(selected<0)return;
            // A release can carry a newer position than the last held frame.
            MovePointer(pointer);
            int slot=selected;selected=-1;hasPreview=false;View.ClearPreview();
            if(!dragging)
            {
                if(Mode==GameMode.Rush)
                {if(Rotations<=0){Audio.Sfx("back_002",.85f);hud.RushTurnUnavailable();ReturnTray(slot);return;}Rotations--;pieces[slot].Rotate();}
                else if(Mode==GameMode.Puzzle)Puzzle.Rotate(slot);
                else {ReturnTray(slot);return;}
                Audio.Sfx("switch_003",1,.7f);RefreshTray(false);
                hud.Stats();SaveRun();return;
            }
            dragging=false;
            if(candidateValid)Place(slot,candidate);else{ReturnTray(slot);}
        }
        private void ReturnTray(int slot)
        {
            var node=View.Tray(slot);if(!node)return;var start=node.localPosition;var scale=node.localScale;var destination=View.SlotCenter(slot,pieces.Length);
            motion.Animate(node,.22f,t=>{node.localPosition=Vector3.LerpUnclamped(start,destination,Motion.Cubic(t));node.localScale=Vector3.LerpUnclamped(scale,Vector3.one*View.TrayScale,Motion.Cubic(t));},()=>View.SetTrayDragging(slot,false));
        }
        private void CancelPointer(){if(selected>=0){ReturnTray(selected);selected=-1;}dragging=false;hasPreview=false;View?.ClearPreview();}
        public bool CanPlace(int slot,Cell at)
        {if(pieces==null||slot<0||slot>=pieces.Length||pieces[slot]==null)return false;return Mode==GameMode.Puzzle?Puzzle.CanPlace(slot,at):Mode==GameMode.Flip?Flip.CanStamp(pieces[slot],at):Board.CanPlace(pieces[slot],at);}
        public bool Place(int slot,Cell at)
        {
            if(ScreenState!=GameScreen.Playing||(Mode==GameMode.Rush&&RushWaveComplete)||!CanPlace(slot,at))return false;
            if(Mode==GameMode.Puzzle)
            {
                Puzzle.Place(slot,at);View.ShowPuzzle(Puzzle,true);Audio.Sfx("chip-lay-1");RefreshTray();hud.Stats();if(Puzzle.Solved)Finish(true);return true;
            }
            if(Mode==GameMode.Flip)
            {
                var removed=new List<Cell>();foreach(var c in pieces[slot].Cells){var n=c+at;if(Flip[n.X,n.Y])removed.Add(n);}
                var old=View.Detach(removed);effects.Clear(old,View.Pitch,true,0);Flip.Stamp(pieces[slot],at);View.Flip(Flip,true);ReturnTray(slot);Audio.Sfx("switch_003");hud.Stats();if(Flip.Lit==0)Finish(true);return true;
            }
            var result=Board.Place(pieces[slot],at,elapsed,combo,tuning.singleLinePoints);if(result==null)return false;
            moves++;
            var scored=ReferenceRules.Evaluate(result,combo,comboGrace,Mode==GameMode.Rush);
            combo=scored.Streak;comboGrace=scored.Grace;int points=scored.Points;
            Remaining+=scored.Seconds;Rotations=Mathf.Min(ReferenceRules.MaxRotations,Rotations+scored.Rotations);
            Score+=points;pieces[slot]=null;
            if(!LegacyRush)RushProgress=RushLevel.Advance(RushProgress,result);
            var leaving=View.DetachCleared(result);View.Sync(Board,elapsed,result,draggedCenter);effects.Shatter(leaving,result.Lines);
            if(result.Gold>0)goldenRing.positionCount=0;
            Audio.Sfx("chip-lay-"+(1+moves%3),1,.85f);
            if(result.Lines>0)
            {
                Audio.Sfx(result.Gold>0?"impactBell_heavy_000":"confirmation_001",Mathf.Min(1.6f,1+(combo-1)*.08f),.85f);
                if(result.Lines>=2)Audio.Sfx("confirmation_004",result.Lines>=3?1.14f:1,.55f);
                if(result.AllClear)Audio.Sfx("jingles_PIZZI01",1,.65f);
                if(result.Gold>0){Audio.Sfx("powerUp7");}

                Audio.Haptic();
            }
            if(result.Lines>0)hud.RushReward(scored.Seconds>0);
            if(LegacyRush&&Score>=ScoreGoal){RecordBest();hud.Stats();Finish(true);return true;}
            if(RushWaveComplete)
            {
                // Delay only the next board while the outgoing tiles shatter.
                rushWaveReadyAt=elapsed+.46f;
                RefreshTray(false);
                RecordBest();hud.Stats();SaveRun();
                if(ReducedMotion)CompleteRushWave();
                return true;
            }
            RefreshTray(false);
            bool goldActive=false;for(int y=0;y<Board.Height;y++)for(int x=0;x<Board.Width;x++)goldActive|=Board[x,y].GoldUntil>elapsed;
            if(!goldActive&&goldCountdown>0&&--goldCountdown==0)
            {
                bool spawned=ReferenceEvents.SpawnGold(Board,elapsed+GoldLifetime,ref random);if(spawned)Audio.Sfx("confirmation_004");
                goldCountdown=spawned?4:1;
            }
            if(ScreenState!=GameScreen.Playing)return true;
            RecordBest();
            hud.Stats();SaveRun();
            if(!pieces.Any(p=>Board.Fits(p,Rotations)))Finish(false);
            return true;
        }
        private void CompleteRushWave()
        {
            if(RushWave+1>=RushLevel.Openings.Length){Finish(true);return;}
            RushWave++;
            goldenRing.positionCount=0;
            LoadRushOpening();
            hud.Stats();
            Audio.Sfx("confirmation_004",1,.72f);
            SaveRun();
        }

        private void LoadRushOpening()
        {
            RushProgress=0;
            Board=RushLevel.Openings[RushWave].Create(out pieces,elapsed);
            View.Layout(Board.Width,Board.Height);
            View.Sync(Board,elapsed,entrance:Application.isPlaying);
            RefreshTray();
            UpdateGold();
        }

        private void RecordBest()
        {
            string key="Bluzzle.Best.Rush";
            if(Score>PlayerPrefs.GetInt(key))PlayerPrefs.SetInt(key,Score);
        }
        private void RefreshTray(bool pop=true)
        {
            if(Mode==GameMode.Puzzle)pieces=Puzzle.Pieces.Select((p,i)=>Puzzle.Placed.ContainsKey(i)?null:p).ToArray();
            if(Mode==GameMode.Rush&&ScreenState==GameScreen.Playing&&!RushWaveComplete&&AvailablePieces==0)
            {
                pieces=ReferenceDealer.Deal(Board,0,ref random);
                deal++;
                pop=true;
                Audio.Sfx("card-fan-1",1,.45f);
            }
            View.ShowTray(pieces,pop);
        }
        public void StartGame(GameMode mode){StartGame(mode,true);}
        private void StartGame(GameMode mode,bool resume)
        {
            if(!Enum.IsDefined(typeof(GameMode),mode))throw new ArgumentOutOfRangeException(nameof(mode));
            CancelPointer();effects.ResetEffects();View.BoardRoot.gameObject.SetActive(true);Mode=mode;ScreenState=GameScreen.Playing;Audio.SetPaused(false);
            gameStartFrame=Time.frameCount;
            View.PuzzleTray=mode==GameMode.Puzzle;
            View.BoardPaint=mode==GameMode.Puzzle?tuning.puzzleClay:mode==GameMode.Flip?new Color32(209,226,205,255):new Color32(220,230,208,255);
            Score=0;Stage=Level;moves=combo=deal=comboGrace=goldCountdown=0;elapsed=rushWaveReadyAt=0;HintsUsed=0;lastClock=-1;seed=Environment.TickCount;
            random=new ReferenceRandom(unchecked((ulong)(uint)seed));
            if(mode==GameMode.Rush)goldCountdown=4;
            RushWave=RushProgress=0;LegacyRush=false;
            goldenRing.positionCount=0;
            Remaining=mode==GameMode.Rush?RushLevel.Seconds:tuning.rushSeconds;Rotations=tuning.initialRotations;Puzzle=null;Flip=null;Board=null;
            revived=false;
            if(mode==GameMode.Puzzle)
            {
                Puzzle=LevelFactory.Puzzle(PuzzleLevel,out _);
                View.Layout(8,8,Puzzle.Target,origin:new Vector3(0,0,.25f),puzzleLevel:Level);RefreshTray();
            }
            else if(mode==GameMode.Flip)
            {Flip=LevelFactory.Flip(FlipLevel,out int par,out pieces);Par=par;View.Layout(Flip.Width,Flip.Height,origin:new Vector3(0,0,.15f));View.Flip(Flip);RefreshTray();}
            else
            {
                if(resume&&LoadRun())
                {
                    View.Layout(Board.Width,Board.Height);
                    View.Sync(Board,elapsed);
                    bool emptyHand=AvailablePieces==0&&!RushWaveComplete;
                    RefreshTray();
                    if(emptyHand)SaveRun();
                    UpdateGold();
                }
                else LoadRushOpening();
            }
            hud.Play();SetTheme();if(Application.isPlaying)Audio.Music("garden");
        }
        public void Restart(){PlayerPrefs.DeleteKey(RunKey);StartGame(Mode,false);}
        public void Menu()
        {
            if(ScreenState==GameScreen.Playing||ScreenState==GameScreen.Paused||ScreenState==GameScreen.Panel)SaveRun();
            CancelPointer();effects.ResetEffects();ScreenState=GameScreen.Menu;Audio.SetPaused(false);goldenRing.positionCount=0;
            Board=null;pieces=Array.Empty<Piece>();View.ClearBlocks();View.ClearTray();View.BoardRoot.gameObject.SetActive(false);
            hud.Menu();SetTheme();if(Application.isPlaying)Audio.Music("garden",true,.8f);
        }

        public void ShowLevels(GameMode mode)
        {if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;ScreenState=GameScreen.Panel;hud.Levels(mode);}
        public void SelectLevel(GameMode mode,int level)
        {PlayerPrefs.SetInt(LevelKey(mode),DemoProgression.Clamp(level));Mode=mode;Restart();}
        public void Pause(){if(ScreenState!=GameScreen.Playing)return;CancelPointer();ScreenState=GameScreen.Paused;Audio.SetPaused(true);hud.Pause();SaveRun();}
        public void Resume(){ScreenState=GameScreen.Playing;Audio.SetPaused(false);hud.CloseOverlay();}
        public void Settings(){if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;ScreenState=GameScreen.Panel;Audio.SetPaused(true);hud.Settings();}
        public void Scores(){if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;ScreenState=GameScreen.Panel;hud.Scores();}
        public void Tutorial(int page){if(ScreenState!=GameScreen.Panel)previousScreen=ScreenState;ScreenState=GameScreen.Panel;hud.Tutorial(page);}
        public void ClosePanel()
        {
            if(ScreenState==GameScreen.Paused){Resume();return;}
            if(ScreenState==GameScreen.Over||ScreenState==GameScreen.Won){Menu();return;}
            ScreenState=previousScreen;Audio.SetPaused(ScreenState==GameScreen.Paused);hud.CloseOverlay();if(ScreenState==GameScreen.Menu)hud.Menu();else if(ScreenState==GameScreen.Paused)hud.Pause();
        }
        public void SetReducedMotion(bool value)
        {
            ReducedMotion=value;effects.ReducedMotion=View.ReducedMotion=value;
            PlayerPrefs.SetInt("Bluzzle.ReduceMotion",value?1:0);
        }
        private void Finish(bool won)
        {
            CancelPointer();goldenRing.positionCount=0;ScreenState=won?GameScreen.Won:GameScreen.Over;PlayerPrefs.DeleteKey(RunKey);
            if(!won){Audio.Sfx("back_002");}
            else{Audio.Sfx("confirmation_004");View.ClearTray();}
            hud.End(won);PlayerPrefs.Save();
        }
        public void NextLevel()
        {
            if(ScreenState!=GameScreen.Won)return;
            PlayerPrefs.SetInt(LevelKey(Mode),DemoProgression.Next(Level));StartGame(Mode,false);
        }
        public void Revive()
        {
            if(!CanRevive)return;var tray=ReferenceDealer.Revive(Board,ref random);if(tray==null)return;
            pieces=tray;revived=true;if(Mode==GameMode.Rush&&Remaining<=0)Remaining=20;
            ScreenState=GameScreen.Playing;Audio.SetPaused(false);Audio.Sfx("powerUp7");RefreshTray();hud.Play();SaveRun();
        }
        public void Undo()
        {
            CancelPointer();bool changed=Mode==GameMode.Puzzle?Puzzle.Undo():Mode==GameMode.Flip&&Flip.Undo();
            if(!changed){Audio.Sfx("back_002");return;}Audio.Sfx("minimize_008");
            if(Mode==GameMode.Puzzle){View.ShowPuzzle(Puzzle);RefreshTray(false);}else View.Flip(Flip);hud.Stats();
        }
        public void Hint()
        {
            CancelPointer();
            if(Mode==GameMode.Puzzle)
            {
                if(LevelFactory.PuzzleHint(Puzzle,out int slot,out var at,out int rotations))
                {for(int i=0;i<rotations;i++)Puzzle.Rotate(slot);RefreshTray(false);View.Preview(pieces[slot],at,true,new HashSet<Cell>());HintsUsed++;hud.Stats();hud.Float("TRY HERE",View.PieceCenter(pieces[slot],at),GameHud.Gold,43);}
                else Invalid("UNDO A PIECE TO MAKE ROOM");
            }
            else if(Mode==GameMode.Flip&&LevelFactory.FlipHint(Flip,pieces,out var hint))
            {RefreshTray(false);View.Preview(pieces[hint.Slot],hint.Origin,true,null,-1,Flip);HintsUsed++;hud.Float("STAMP HERE",View.PieceCenter(pieces[hint.Slot],hint.Origin),GameHud.Gold,43);}
            Audio.Sfx("select_002");
        }
        private void Invalid(string message){Audio.Sfx("back_002",.85f);hud.Float(message,new Vector3(0,1,-3.5f),GameHud.Muted,34);}
        private void UpdateGold()
        {
            if(Board==null){if(goldenRing.positionCount!=0)goldenRing.positionCount=0;return;}
            for(int y=0;y<Board.Height;y++)for(int x=0;x<Board.Width;x++)
            {
                if(Board[x,y].GoldUntil>0)View.GoldLook(new Cell(x,y),Board[x,y].GoldUntil>elapsed,elapsed);
                if(Board[x,y].GoldUntil<=elapsed)continue;
                float fraction=Mathf.Clamp01((Board[x,y].GoldUntil-elapsed)/GoldLifetime);int segments=Mathf.Max(2,Mathf.CeilToInt(fraction*44));goldenRing.positionCount=segments;
                var center=View.Center(new Cell(x,y))+Vector3.up*(.7f*View.Pitch);for(int i=0;i<segments;i++){float a=(90-fraction*360*i/(segments-1))*Mathf.Deg2Rad;goldenRing.SetPosition(i,center+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.56f*View.Pitch));}
                return;
            }
            if(goldenRing.positionCount!=0)goldenRing.positionCount=0;
        }
        private void SetTheme()
        {
            background.SetFloat("_ArtStrength",ScreenState==GameScreen.Menu?1:.22f);
            background.SetColor("_Top",tuning.visuals.top);background.SetColor("_Bottom",tuning.visuals.bottom);background.SetColor("_Glow",tuning.visuals.glow);
        }
        [Serializable] private sealed class TileSave {public int x,y,color,id,stone;public float gold;}
        [Serializable] private sealed class PieceSave {public int color;public int[] xy;}
        private float GoldLifetime=>ReferenceRules.RushGoldLifetime;
        [Serializable] private sealed class RunSave {public int version=5,wave,rushProgress,level,width,height,score,stage,rotations,seed,deal,moves,combo,comboGrace,goldCountdown;public bool revived,legacyRush;public string randomState;public float remaining;public TileSave[] tiles;public PieceSave[] pieces;}
        private void SaveRun()
        {
            if(Board==null||Mode!=GameMode.Rush||(ScreenState!=GameScreen.Playing&&ScreenState!=GameScreen.Paused&&ScreenState!=GameScreen.Panel))return;
            var tiles=new List<TileSave>();for(int y=0;y<Board.Height;y++)for(int x=0;x<Board.Width;x++){var t=Board[x,y];if(t.Occupied)tiles.Add(new TileSave{x=x,y=y,color=t.Color,id=t.PieceId,stone=t.StoneHits,gold=Mathf.Max(0,t.GoldUntil-elapsed)});}
            var run=new RunSave{level=Level,wave=RushWave,rushProgress=RushProgress,legacyRush=LegacyRush,width=Board.Width,height=Board.Height,score=Score,stage=Stage,rotations=Rotations,seed=seed,deal=deal,moves=moves,combo=combo,comboGrace=comboGrace,goldCountdown=goldCountdown,randomState=random.State.ToString(),revived=revived,remaining=Remaining,tiles=tiles.ToArray(),pieces=pieces.Select(p=>p==null?null:new PieceSave{color=p.Color,xy=p.Cells.SelectMany(c=>new[]{c.X,c.Y}).ToArray()}).ToArray()};
            PlayerPrefs.SetString(RunKey,JsonUtility.ToJson(run));
        }
        private bool LoadRun()
        {
            var key=RunKey;if(!PlayerPrefs.HasKey(key))return false;
            try
            {
                var run=JsonUtility.FromJson<RunSave>(PlayerPrefs.GetString(key));
                if(run==null||(run.version!=4&&run.version!=5)||run.level!=Level||run.stage!=Level||run.width<1||run.width>10||run.height<1||run.height>12||run.pieces==null||run.pieces.Length!=3||run.tiles==null)return false;
                bool legacy=run.version==4||run.legacyRush;
                if(legacy&&run.score>=ScoreGoal)return false;
                if(run.wave<0||run.wave>=RushLevel.Openings.Length||run.rushProgress<0)return false;
                var restoredBoard=new BoardModel(run.width,run.height);foreach(var t in run.tiles)restoredBoard.RestoreCell(new Cell(t.x,t.y),new Tile(t.color,t.id,t.stone,t.gold));
                var restoredPieces=run.pieces.Select(p=>{if(p==null||p.xy==null||p.xy.Length<2)return null;var cells=new List<Cell>();for(int i=0;i<p.xy.Length;i+=2)cells.Add(new Cell(p.xy[i],p.xy[i+1]));return new Piece(cells,p.color);}).ToArray();
                Board=restoredBoard;pieces=restoredPieces;
                RushWave=run.wave;RushProgress=run.rushProgress;LegacyRush=legacy;
                Score=run.score;Stage=DemoProgression.Clamp(run.level);Rotations=Mathf.Clamp(run.rotations,0,ReferenceRules.MaxRotations);seed=run.seed;deal=run.deal;moves=run.moves;combo=run.combo;Remaining=run.remaining;
                comboGrace=run.comboGrace;goldCountdown=run.goldCountdown;
                revived=run.revived;
                random=new ReferenceRandom(run.version>=3&&ulong.TryParse(run.randomState,out ulong state)?state:ReferenceRandom.Mix(unchecked((ulong)(uint)seed+(ulong)deal*7919)));
                return true;
            }
            catch(Exception error){Debug.LogWarning("Bluzzle: invalid saved run was ignored: "+error.Message);PlayerPrefs.DeleteKey(key);return false;}
        }
        private void OnApplicationFocus(bool focused)
        {
#if !UNITY_EDITOR
            if(!focused&&ScreenState==GameScreen.Playing)Pause();
#endif
        }
        private void OnApplicationPause(bool paused){if(paused&&ScreenState==GameScreen.Playing)Pause();if(paused){SaveRun();PlayerPrefs.Save();}}
        private void OnDestroy(){if(background){if(Application.isPlaying)Destroy(background);else DestroyImmediate(background);}if(Application.isPlaying)PlayerPrefs.Save();}
    }
}
