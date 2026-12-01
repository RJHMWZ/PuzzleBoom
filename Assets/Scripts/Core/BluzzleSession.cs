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
    public enum GameMode { Classic,Rush,Puzzle,Flip }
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
        public bool DemoComplete=>ScreenState==GameScreen.Won&&Level==DemoProgression.LevelCount;
        public int LevelFor(GameMode mode)=>DemoProgression.Clamp(PlayerPrefs.GetInt(LevelKey(mode),1));
        private static string LevelKey(GameMode mode)=>mode==GameMode.Puzzle?"Bluzzle.PuzzleLevel":mode==GameMode.Flip?"Bluzzle.FlipLevel":"Bluzzle.DemoLevel."+mode;
        private string RunKey=>"Bluzzle.DemoRun."+Mode;
        public int Par {get;private set;}
        public int BestClassic=>PlayerPrefs.GetInt("Bluzzle.Best.Classic",0);
        public int BestRush=>PlayerPrefs.GetInt("Bluzzle.Best.Rush",0);
        public int PuzzleLevel=>LevelFor(GameMode.Puzzle);
        public int FlipLevel=>LevelFor(GameMode.Flip);
        public bool HasClassicRun=>TryRunSummary(out _,out _);
        public int SavedClassicScore {get{TryRunSummary(out int score,out _);return score;}}
        public int SavedClassicStage {get{TryRunSummary(out _,out int stage);return stage;}}
        public int AvailablePieces=>pieces?.Count(p=>p!=null)??0;
        public bool CanRevive=>ScreenState==GameScreen.Over&&!revived&&Board!=null&&Board.Count<Board.Width*Board.Height;
        public bool ReducedMotion {get;private set;}
        public Piece[] TrayPieces=>pieces;
        private Motion motion;private BlockEffects effects;private GameHud hud;
        private MenuShowcase menuShowcase;
        private Piece[] pieces;
        private int seed,deal,moves,combo,comboGrace,riseCountdown,goldCountdown;
        private ReferenceRandom random;
        private bool revived;
        private float elapsed,lockUntil,nextGlint;
        private GameScreen previousScreen;
        private int selected=-1;private bool dragging;
        private Vector2 pressPosition;private Transform dragged;
        private Cell candidate;private bool candidateValid;
        private Vector3 draggedCenter;
        private Cell previewAt;private int previewSlot;private bool hasPreview;
        private Material background;
        private Transform logo;private readonly List<Transform> letters=new List<Transform>();
        private LineRenderer goldenRing;
        private readonly List<RaycastResult> raycasts=new List<RaycastResult>();
        private int screenWidth,screenHeight,gameStartFrame;
        private float lastClock=-1;

        private void Awake()
        {
            if(!tuning||!tuning.visuals||!tuning.font){Debug.LogError("Bluzzle: GameTuning is incomplete",this);enabled=false;return;}
            if(scenePresentation)scenePresentation.HideTemplates();
            Application.targetFrameRate=60;Application.runInBackground=true;QualitySettings.vSyncCount=0;
            motion=gameObject.AddComponent<Motion>();Audio=gameObject.AddComponent<GameAudio>();Audio.Initialize(tuning.music,tuning.sounds);
            View=gameObject.AddComponent<BoardView>();View.Initialize(tuning,motion);effects=gameObject.AddComponent<BlockEffects>();effects.Initialize(View,tuning.glowMaterial);
            var showcaseRoot=new GameObject("Menu demonstration");showcaseRoot.transform.SetParent(transform,false);menuShowcase=showcaseRoot.AddComponent<MenuShowcase>();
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
            var props=new MaterialPropertyBlock();props.SetColor("_Tint",new Color(1,.75f,.2f));props.SetFloat("_Emission",1);props.SetColor("_EmissionColor",new Color(1,.55f,.05f));goldenRing.SetPropertyBlock(props);
            Menu();
        }
        public void Configure(GameTuning config,Camera camera,Renderer backdrop){tuning=config;mainCamera=camera;floor=backdrop;}
        private void Update()
        {
            if(!hud)return;
            if(screenWidth!=UnityEngine.Screen.width||screenHeight!=UnityEngine.Screen.height){screenWidth=UnityEngine.Screen.width;screenHeight=UnityEngine.Screen.height;hud.ApplySafeArea();}
            PointerReader.Read(out var pointer,out bool down,out bool held,out bool up,out bool back);
#if DEVELOPMENT_BUILD
            if(down||up)Debug.Log("Bluzzle pointer: down="+down+" up="+up+" position="+pointer+" start="+PointerReader.PressPosition+" screen="+ScreenState+" selected="+selected);
#endif
            if(PointerReader.Canceled)CancelPointer();
            if(back){if(ScreenState==GameScreen.Playing)Pause();else if(ScreenState==GameScreen.Paused)Resume();else if(ScreenState==GameScreen.Panel)ClosePanel();else if(ScreenState==GameScreen.Menu)Settings();else Menu();}
            View.Paused=effects.Paused=ScreenState==GameScreen.Paused||ScreenState==GameScreen.Panel;
            View.ReducedMotion=ReducedMotion;
            if(ScreenState==GameScreen.Menu)
            {menuShowcase.Tick(Time.unscaledDeltaTime);if(logo&&!ReducedMotion){for(int i=0;i<letters.Count;i++)letters[i].localRotation=Quaternion.Euler(Mathf.Sin(Time.unscaledTime*1.5f+i*.7f)*2,0,Mathf.Sin(Time.unscaledTime*1.3f+i*.5f)*2);}return;}
            if(ScreenState!=GameScreen.Playing)return;
            elapsed+=Time.deltaTime;
            if(Mode==GameMode.Rush){Remaining=Mathf.Max(0,Remaining-Time.deltaTime);if(Mathf.Ceil(Remaining)!=lastClock){lastClock=Mathf.Ceil(Remaining);hud.Stats();if(Remaining<10)Audio.Sfx("pluck_001",.8f+.03f*Remaining,.3f);}if(Remaining<=0){Finish(false);return;}}
            UpdateGold();
            if(elapsed>nextGlint){nextGlint=elapsed+8;if(!ReducedMotion)View.Sweep();}
            if(down&&Time.frameCount>gameStartFrame&&elapsed>=lockUntil&&!OverUi(PointerReader.PressPosition))BeginPointer(PointerReader.PressPosition);
            if(selected>=0&&held)MovePointer(pointer);
            if(selected>=0&&up)ReleasePointer(pointer);
        }
        private bool OverUi(Vector2 pointer)
        {
            if(!EventSystem.current)return false;raycasts.Clear();var data=new PointerEventData(EventSystem.current){position=pointer};EventSystem.current.RaycastAll(data,raycasts);return raycasts.Count>0;
        }
        private Vector3 World(Vector2 pointer,float planeHeight=0)
        {
            var ray=mainCamera.ScreenPointToRay(pointer);var plane=new Plane(Vector3.up,new Vector3(0,planeHeight,0));return plane.Raycast(ray,out float distance)?ray.GetPoint(distance):Vector3.zero;
        }
        private void BeginPointer(Vector2 pointer)
        {
            selected=View.HitTray(World(pointer),pieces);pressPosition=pointer;dragging=false;hasPreview=false;
#if DEVELOPMENT_BUILD
            Debug.Log("Bluzzle tray hit: "+selected+" at "+pointer);
#endif
            if(selected<0&&Mode==GameMode.Puzzle)
            {
                var cell=View.At(World(pointer));var found=Puzzle.Placed.FirstOrDefault(e=>Puzzle.Pieces[e.Key].Cells.Any(c=>c+e.Value==cell));
                if(Puzzle.Placed.ContainsKey(found.Key)&&Puzzle.Pieces[found.Key].Cells.Any(c=>c+found.Value==cell))
                {Puzzle.TakeBack(found.Key);selected=found.Key;View.ShowPuzzle(Puzzle);RefreshTray();}
            }
            if(selected<0)return;dragged=View.Tray(selected);if(!dragged){selected=-1;return;}motion.Cancel(dragged);dragged.localRotation=Quaternion.identity;Audio.Sfx("card-fan-1",1,.65f);
        }
        private void MovePointer(Vector2 pointer)
        {
            if(!dragging&&(pointer-pressPosition).sqrMagnitude>Mathf.Pow(12*UnityEngine.Screen.width/900f,2))
            {dragging=true;effects.Burst(dragged.position,View.Paint(pieces[selected].Color),3,.4f);}
            if(!dragging||!dragged)return;
            var lifted=pointer+Vector2.up*(165*UnityEngine.Screen.width/900f);
            draggedCenter=World(lifted,.048f);var piece=pieces[selected];candidate=View.PieceOrigin(piece,draggedCenter);
            candidateValid=CanPlace(selected,candidate);
            var end=draggedCenter+Vector3.up*.35f;dragged.position=Vector3.Lerp(dragged.position,end,1-Mathf.Exp(-Time.deltaTime*28));dragged.localScale=Vector3.Lerp(dragged.localScale,Vector3.one*View.Pitch,1-Mathf.Exp(-Time.deltaTime*24));
            if(!hasPreview||previewAt!=candidate||previewSlot!=selected)
            {previewAt=candidate;previewSlot=selected;hasPreview=true;View.Preview(piece,candidate,candidateValid,Board!=null?Board.Preview(piece,candidate):new HashSet<Cell>());}
        }
        private void ReleasePointer(Vector2 pointer)
        {
            // A release can carry a newer position than the last held frame.
            MovePointer(pointer);
            int slot=selected;selected=-1;hasPreview=false;View.ClearPreview();
            if(!dragging)
            {
                if(Mode==GameMode.Classic||Mode==GameMode.Rush)
                {if(Rotations<=0){Invalid("NO ROTATIONS LEFT");ReturnTray(slot);return;}Rotations--;pieces[slot].Rotate();}
                else if(Mode==GameMode.Puzzle)Puzzle.Rotate(slot);
                else {ReturnTray(slot);return;}
                Audio.Sfx("switch_003",1,.7f);RefreshTray(false);
                var node=View.Tray(slot);if(node&&!ReducedMotion){var rotation=Quaternion.Euler(0,-90,0);node.localRotation=rotation;motion.Animate(node,.22f,t=>node.localRotation=Quaternion.SlerpUnclamped(rotation,Quaternion.identity,Motion.Back(t)));}
                hud.Stats();SaveRun();return;
            }
            dragging=false;
            if(candidateValid)Place(slot,candidate);else{Audio.Sfx("back_002",.9f,.65f);ReturnTray(slot);}
        }
        private void ReturnTray(int slot)
        {
            var node=View.Tray(slot);if(!node)return;var start=node.localPosition;var scale=node.localScale;var destination=View.SlotCenter(slot,pieces.Length);
            motion.Animate(node,.22f,t=>{node.localPosition=Vector3.LerpUnclamped(start,destination,Motion.Cubic(t));node.localScale=Vector3.LerpUnclamped(scale,Vector3.one*View.TrayScale,Motion.Back(t));});
        }
        private void CancelPointer(){if(selected>=0){ReturnTray(selected);selected=-1;}dragging=false;hasPreview=false;View?.ClearPreview();}
        public bool CanPlace(int slot,Cell at)
        {if(pieces==null||slot<0||slot>=pieces.Length||pieces[slot]==null)return false;return Mode==GameMode.Puzzle?Puzzle.CanPlace(slot,at):Mode==GameMode.Flip?Flip.CanStamp(pieces[slot],at):Board.CanPlace(pieces[slot],at);}
        public bool Place(int slot,Cell at)
        {
            if(ScreenState!=GameScreen.Playing||!CanPlace(slot,at))return false;
            if(Mode==GameMode.Puzzle)
            {
                Puzzle.Place(slot,at);View.ShowPuzzle(Puzzle);Audio.Sfx("chip-lay-1");RefreshTray();hud.Stats();if(Puzzle.Solved)Finish(true);return true;
            }
            if(Mode==GameMode.Flip)
            {
                var removed=new List<Cell>();foreach(var c in pieces[slot].Cells){var n=c+at;if(Flip[n.X,n.Y])removed.Add(n);}
                var old=View.Detach(removed);effects.Clear(old,View.Pitch,true,0);Flip.Stamp(pieces[slot],at);View.Flip(Flip);ReturnTray(slot);Audio.Sfx("glass_002");hud.Stats();if(Flip.Lit==0)Finish(true);return true;
            }
            var result=Board.Place(pieces[slot],at,elapsed,combo,tuning.singleLinePoints);if(result==null)return false;
            moves++;
            var scored=ReferenceRules.Evaluate(result,combo,comboGrace,Mode==GameMode.Rush);
            combo=scored.Streak;comboGrace=scored.Grace;int points=scored.Points,multiplier=scored.Multiplier;
            Remaining+=scored.Seconds;Rotations=Mathf.Min(ReferenceRules.MaxRotations,Rotations+scored.Rotations);
            Score+=points;pieces[slot]=null;
            var leaving=View.DetachCleared(result);View.Sync(Board,elapsed,result,draggedCenter);effects.Clear(leaving,View.Pitch,result.Gold>0,combo);
            lockUntil=elapsed+.16f;
            Audio.Sfx("chip-lay-"+(1+moves%3),1,.85f);
            if(result.Lines>0)
            {
                lockUntil=elapsed+.48f;hud.Float("+"+points,View.Center(at)+Vector3.up,.9f*GameHud.White);
                Audio.Sfx(result.Gold>0?"impactBell_heavy_000":"impactGlass_heavy_000",Mathf.Min(1.6f,1+(combo-1)*.08f),.85f);
                if(multiplier>1)hud.Float("COMBO x"+multiplier,new Vector3(0,1,2),GameHud.Gold,65);
                if(result.AllClear){hud.Float("ALL CLEAR!",Vector3.up,GameHud.Gold,88);Audio.Sfx("jingles_PIZZI01");effects.Burst(Vector3.up,GameHud.Gold,45,1,true);}
                if(result.Gold>0){hud.Float(Mode==GameMode.Rush?"GOLD +5s!":"GOLD x2!",View.Center(at),GameHud.Gold,64);Audio.Sfx("powerUp7");}
                if(result.Gold>0||result.AllClear||combo>=3)hud.Flash(result.Gold>0?GameHud.Gold:Color.white,.12f);
                Audio.Haptic();
            }
            // Native order: move scoring, rising row, stage entry, stone drop/deal, golden countdown.
            if(Mode==GameMode.Classic&&riseCountdown>0&&--riseCountdown==0)
            {ReferenceEvents.Rise(Board,ref random);riseCountdown=ReferenceRules.At(Stage).RiseInterval;View.ClearBlocks();View.Sync(Board,elapsed);}
            // Demo rounds retain placement/scoring rules, with a short explicit score goal.
            if(Score>=ScoreGoal){RecordBest();hud.Stats();Finish(true);return true;}
            if(AvailablePieces==0)
            {
                int chance=Mode==GameMode.Classic?ReferenceRules.At(Stage).StonesPerDeal:0;
                int roll=random.Range(100);ReferenceEvents.DropStones(Board,chance/100+(roll<chance%100?1:0),ref random);
                Deal();View.Sync(Board,elapsed);
            }
            else RefreshTray(false);
            bool goldActive=false;for(int y=0;y<Board.Height;y++)for(int x=0;x<Board.Width;x++)goldActive|=Board[x,y].GoldUntil>elapsed;
            if(!goldActive&&goldCountdown>0&&--goldCountdown==0)
            {
                bool spawned=ReferenceEvents.SpawnGold(Board,elapsed+GoldLifetime,ref random);if(spawned)Audio.Sfx("confirmation_004");
                goldCountdown=spawned?(Mode==GameMode.Classic?ReferenceRules.At(Stage).GoldInterval:4):1;
            }
            if(ScreenState!=GameScreen.Playing)return true;
            RecordBest();
            hud.Stats();SaveRun();
            if(!pieces.Any(p=>Board.Fits(p,Rotations)))Finish(false);
            return true;
        }
        private void RecordBest()
        {
            string key=Mode==GameMode.Rush?"Bluzzle.Best.Rush":"Bluzzle.Best.Classic";
            if(Score>PlayerPrefs.GetInt(key))PlayerPrefs.SetInt(key,Score);
        }
        private void Deal()
        {
            pieces=ReferenceDealer.Deal(Board,Mode==GameMode.Classic?ReferenceRules.At(Stage).DealerBias:0,ref random);
            deal++;RefreshTray();Audio.Sfx("card-fan-1",1,.45f);
        }
        private void RefreshTray(bool pop=true)
        {
            if(Mode==GameMode.Puzzle)pieces=Puzzle.Pieces.Select((p,i)=>Puzzle.Placed.ContainsKey(i)?null:p).ToArray();
            View.ShowTray(pieces,pop);
        }
        public void StartGame(GameMode mode){StartGame(mode,true);}
        private void StartGame(GameMode mode,bool resume)
        {
            CancelPointer();menuShowcase.Stop();effects.ResetEffects();if(logo)logo.gameObject.SetActive(false);Mode=mode;ScreenState=GameScreen.Playing;Audio.SetPaused(false);
            gameStartFrame=Time.frameCount;
            View.PuzzleTray=mode==GameMode.Puzzle;
            View.BoardPaint=mode==GameMode.Puzzle?new Color32(45,58,82,255):mode==GameMode.Flip?new Color32(57,50,92,255):new Color32(50,50,86,255);
            // The menu button's release can arrive after its new tray has been created.
            // Keep gameplay input locked through the tray's entrance animation.
            Score=0;Stage=Level;moves=combo=deal=comboGrace=riseCountdown=goldCountdown=0;elapsed=0;lockUntil=.28f;nextGlint=6;HintsUsed=0;lastClock=-1;seed=Environment.TickCount;
            random=new ReferenceRandom(unchecked((ulong)(uint)seed));
            if(mode==GameMode.Rush)goldCountdown=4;
            Remaining=tuning.rushSeconds;Rotations=tuning.initialRotations;Puzzle=null;Flip=null;Board=null;
            revived=false;
            if(mode==GameMode.Puzzle)
            {
                Puzzle=LevelFactory.Puzzle(PuzzleLevel,out _);
                View.Layout(8,8,Puzzle.Target,origin:new Vector3(0,0,.25f));RefreshTray();
            }
            else if(mode==GameMode.Flip)
            {Flip=LevelFactory.Flip(FlipLevel,out int par,out pieces);Par=par;View.Layout(Flip.Width,Flip.Height,origin:new Vector3(0,0,.15f));View.Flip(Flip);RefreshTray();}
            else
            {
                var rules=ReferenceRules.At(Stage);
                Board=new BoardModel(mode==GameMode.Rush?8:rules.Width,mode==GameMode.Rush?10:rules.Height);
                if(mode==GameMode.Classic){riseCountdown=rules.RiseInterval;goldCountdown=rules.GoldInterval;}
                // Build the board before dealing so the initial tray entrance is scheduled once.
                bool restored=resume&&LoadRun();View.Layout(Board.Width,Board.Height);View.Sync(Board,elapsed);
                if(restored)RefreshTray();else Deal();
            }
            hud.Play();SetTheme();if(Application.isPlaying)Audio.Music(mode==GameMode.Puzzle||mode==GameMode.Flip?"scifi_stage_select":"scifi_ingame_"+(1+(Stage-1)%3));
        }
        public void Restart(){PlayerPrefs.DeleteKey(RunKey);StartGame(Mode,false);}
        public void Menu()
        {
            if(ScreenState==GameScreen.Playing||ScreenState==GameScreen.Paused||ScreenState==GameScreen.Panel)SaveRun();
            CancelPointer();effects.ResetEffects();ScreenState=GameScreen.Menu;Audio.SetPaused(false);goldenRing.positionCount=0;
            menuShowcase.Stop();Board=null;pieces=Array.Empty<Piece>();View.BoardPaint=new Color32(50,50,86,255);View.Layout(8,9,origin:new Vector3(0,0,.4f),frame:false,dim:.5f);menuShowcase.Begin(View,ReducedMotion);if(!logo)BuildLogo();logo.gameObject.SetActive(true);hud.Menu();SetTheme();if(Application.isPlaying)Audio.Music("scifi_title",true,.8f);
        }
        public void NewClassicGame(){SelectLevel(GameMode.Classic,1);}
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
            ReducedMotion=value;effects.ReducedMotion=View.ReducedMotion=value;menuShowcase.SetReducedMotion(value);
            if(value)foreach(var letter in letters)letter.localRotation=Quaternion.identity;
            PlayerPrefs.SetInt("Bluzzle.ReduceMotion",value?1:0);
        }
        private void Finish(bool won)
        {
            CancelPointer();ScreenState=won?GameScreen.Won:GameScreen.Over;PlayerPrefs.DeleteKey(RunKey);
            if(!won){Audio.Sfx("lowDown");}
            else{Audio.Music("scifi_clear_jingle",false,.2f);Audio.Sfx("confirmation_004");effects.Burst(new Vector3(0,1,0),GameHud.Gold,55,1,true);}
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
            {RefreshTray(false);View.Preview(pieces[hint.Slot],hint.Origin,true,new HashSet<Cell>());HintsUsed++;hud.Float("STAMP HERE",View.PieceCenter(pieces[hint.Slot],hint.Origin),GameHud.Gold,43);}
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
            Color top=tuning.visuals.top,bottom=tuning.visuals.bottom,glow=tuning.visuals.glow;
            if(ScreenState==GameScreen.Menu){top=new Color32(14,15,35,255);bottom=new Color32(10,11,26,255);glow=new Color32(35,37,70,255);}
            else if(Mode==GameMode.Puzzle){top=new Color32(28,47,73,255);bottom=new Color32(8,5,13,255);glow=new Color32(48,82,118,255);}
            else if(Mode==GameMode.Flip){top=new Color32(54,29,91,255);bottom=new Color32(3,8,16,255);glow=new Color32(90,57,150,255);}
            else if(Mode==GameMode.Rush){top=new Color32(73,20,50,255);bottom=new Color32(13,9,21,255);glow=new Color32(119,41,84,255);}
            else if(Stage>1)
            {
                var theme=stageThemes[Mathf.Clamp(Stage-1,0,stageThemes.Length-1)];top=theme[0];bottom=theme[1];glow=theme[2];
            }
            var a=background.GetColor("_Top");var b=background.GetColor("_Bottom");var c=background.GetColor("_Glow");motion.Cancel(background);
            motion.Animate(background,.4f,t=>{background.SetColor("_Top",Color.Lerp(a,top,Motion.Cubic(t)));background.SetColor("_Bottom",Color.Lerp(b,bottom,t));background.SetColor("_Glow",Color.Lerp(c,glow,Motion.Cubic(t)));});
        }
        // kStageThemes from the supplied APK; later stages keep the sixth theme.
        private static readonly Color[][] stageThemes={
            new[]{new Color(.16f,.15f,.36f),new Color(.05f,.05f,.14f),new Color(.27f,.28f,.58f)},
            new[]{new Color(.25f,.12f,.38f),new Color(.08f,.04f,.15f),new Color(.42f,.25f,.62f)},
            new[]{new Color(.05f,.23f,.3f),new Color(.02f,.07f,.11f),new Color(.1f,.4f,.47f)},
            new[]{new Color(.31f,.1f,.27f),new Color(.1f,.03f,.1f),new Color(.5f,.22f,.44f)},
            new[]{new Color(.05f,.22f,.16f),new Color(.02f,.07f,.06f),new Color(.12f,.4f,.28f)},
            new[]{new Color(.34f,.13f,.07f),new Color(.11f,.03f,.03f),new Color(.58f,.28f,.12f)}};
        private void BuildLogo()
        {
            var authored=scenePresentation?scenePresentation.Find("Logo"):null;
            if(authored!=null){logo=Instantiate(authored.root,transform,false);logo.name="Animated BLUZZLE logo";logo.gameObject.SetActive(true);foreach(Transform child in logo)letters.Add(child);return;}
            logo=new GameObject("Animated BLUZZLE logo").transform;logo.SetParent(transform,false);
            string[] lettersBits={"XXX./X..X/XXX./X..X/XXX.","X../X../X../X../XXX","X.X/X.X/X.X/X.X/XXX","XXX/..X/.X./X../XXX","XXX/..X/.X./X../XXX","X../X../X../X../XXX","XXX/X../XX./X../XXX"};
            for(int i=0;i<lettersBits.Length;i++)
            {
                var letter=new GameObject("Letter "+i).transform;letter.SetParent(logo,false);letter.localPosition=new Vector3((i-3)*1.03f+.13f,.06f,5.12f);letters.Add(letter);
                var shape=Piece.FromRows(lettersBits[i],i);foreach(var cell in shape.Cells){var b=View.Acquire(View.Paint(i),letter);b.Transform.localPosition=new Vector3((cell.X-(i==0?2:1))*.26f,0,(2-cell.Y)*.26f);b.Transform.localScale=Vector3.one*.235f;}
            }
        }
        [Serializable] private sealed class TileSave {public int x,y,color,id,stone;public float gold;}
        [Serializable] private sealed class PieceSave {public int color;public int[] xy;}
        private float GoldLifetime=>Mode==GameMode.Rush?ReferenceRules.RushGoldLifetime:ReferenceRules.ClassicGoldLifetime;
        [Serializable] private sealed class RunSave {public int version=4,level,width,height,score,stage,rotations,seed,deal,moves,combo,comboGrace,riseCountdown,goldCountdown;public bool revived;public string randomState;public float remaining;public TileSave[] tiles;public PieceSave[] pieces;}
        private bool TryRunSummary(out int score,out int stage)
        {
            score=0;stage=1;var key="Bluzzle.DemoRun.Classic";if(!PlayerPrefs.HasKey(key))return false;
            try{var run=JsonUtility.FromJson<RunSave>(PlayerPrefs.GetString(key));if(run==null||run.version!=4||run.level!=LevelFor(GameMode.Classic)||run.score>=DemoProgression.ScoreGoal(run.level)||run.pieces==null||run.pieces.Length!=3)return false;score=run.score;stage=DemoProgression.Clamp(run.level);return true;}
            catch{return false;}
        }
        private void SaveRun()
        {
            if(Board==null||(Mode!=GameMode.Classic&&Mode!=GameMode.Rush)||(ScreenState!=GameScreen.Playing&&ScreenState!=GameScreen.Paused&&ScreenState!=GameScreen.Panel))return;
            var tiles=new List<TileSave>();for(int y=0;y<Board.Height;y++)for(int x=0;x<Board.Width;x++){var t=Board[x,y];if(t.Occupied)tiles.Add(new TileSave{x=x,y=y,color=t.Color,id=t.PieceId,stone=t.StoneHits,gold=Mathf.Max(0,t.GoldUntil-elapsed)});}
            var run=new RunSave{level=Level,width=Board.Width,height=Board.Height,score=Score,stage=Stage,rotations=Rotations,seed=seed,deal=deal,moves=moves,combo=combo,comboGrace=comboGrace,riseCountdown=riseCountdown,goldCountdown=goldCountdown,randomState=random.State.ToString(),revived=revived,remaining=Remaining,tiles=tiles.ToArray(),pieces=pieces.Select(p=>p==null?null:new PieceSave{color=p.Color,xy=p.Cells.SelectMany(c=>new[]{c.X,c.Y}).ToArray()}).ToArray()};
            PlayerPrefs.SetString(RunKey,JsonUtility.ToJson(run));
        }
        private bool LoadRun()
        {
            var key=RunKey;if(!PlayerPrefs.HasKey(key))return false;
            try
            {
                var run=JsonUtility.FromJson<RunSave>(PlayerPrefs.GetString(key));
                if(run==null||run.version!=4||run.level!=Level||run.stage!=Level||run.score>=ScoreGoal||run.width<1||run.width>10||run.height<1||run.height>12||run.pieces==null||run.pieces.Length!=3||run.tiles==null)return false;
                var restoredBoard=new BoardModel(run.width,run.height);foreach(var t in run.tiles)restoredBoard.RestoreCell(new Cell(t.x,t.y),new Tile(t.color,t.id,t.stone,t.gold));
                var restoredPieces=run.pieces.Select(p=>{if(p==null||p.xy==null||p.xy.Length<2)return null;var cells=new List<Cell>();for(int i=0;i<p.xy.Length;i+=2)cells.Add(new Cell(p.xy[i],p.xy[i+1]));return new Piece(cells,p.color);}).ToArray();
                if(restoredPieces.All(p=>p==null))return false;Board=restoredBoard;pieces=restoredPieces;
                Score=run.score;Stage=DemoProgression.Clamp(run.level);Rotations=Mathf.Clamp(run.rotations,0,ReferenceRules.MaxRotations);seed=run.seed;deal=run.deal;moves=run.moves;combo=run.combo;Remaining=run.remaining;
                comboGrace=run.comboGrace;riseCountdown=run.riseCountdown;goldCountdown=run.goldCountdown;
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
