using System;
using System.Collections.Generic;
using Bluzzle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    public sealed class GameHud : MonoBehaviour
    {
        public static readonly Color Gold=new Color32(249,204,110,255), White=new Color32(41,72,62,255), Muted=new Color32(83,104,92,255), Slate=new Color32(222,234,215,255), Ink=new Color32(41,72,62,255), Paper=new Color32(255,253,247,255);
        private BluzzleSession game;private Motion motion;private GameTuning tuning;private RectTransform root,page,overlay,modal;
        private TextMeshProUGUI score,badge,charge;
        private SoftGraphic[] waveFills;
        private SoftGraphic clockFace,turnFace;
        private static readonly Color WaveGreen=new Color32(88,135,102,255);
        private static readonly Color RewardAmber=new Color32(232,168,69,255);
        private static readonly Color ClockPaper=new Color32(251,240,214,255);
        private static readonly Color ClockBonus=new Color32(251,213,125,255);
        private int displayedScore,displayedClock=-1,displayedCharge=-1;
        private Material inkMaterial,outlinedMaterial;
        private CanvasScaler scaler;
        private string pageTemplate,overlayTemplate;
        private bool applyPage,applyOverlay;
        private void LateUpdate()
        {
            if(!game||!game.Presentation)return;
            if(applyPage){game.Presentation.Apply(pageTemplate,page);applyPage=false;}
            if(applyOverlay){game.Presentation.Apply(overlayTemplate,overlay);applyOverlay=false;}
        }
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;
        private TextMeshProUGUI floating;
        private readonly Queue<TextMeshProUGUI> floatPool=new Queue<TextMeshProUGUI>();
        public void Initialize(BluzzleSession session,GameTuning config,Motion animator,Camera camera)
        {
            game=session;tuning=config;motion=animator;
            outlinedMaterial=new Material(tuning.font.material);
            outlinedMaterial.SetFloat("_OutlineWidth",0);
            outlinedMaterial.DisableKeyword("OUTLINE_ON");outlinedMaterial.DisableKeyword("UNDERLAY_ON");
            inkMaterial=new Material(outlinedMaterial);
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;canvas.sortingOrder=100;
            scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);
            gameObject.AddComponent<GraphicRaycaster>();
            root=Stretch("Safe area",transform);ApplySafeArea();
        }
        public void ApplySafeArea()
        {
            if(!root||Screen.width<=0||Screen.height<=0)return;
            var safe=PlayfieldMetrics.SafeRect(game.Camera);var viewport=game.Camera.pixelRect;
            // Some editor/device-simulator transitions report the previous display's safe area.
            // An invalid rectangle must never move the entire interface off screen.
            if(safe.width<=0||safe.height<=0||safe.xMin<0||safe.yMin<0||safe.xMax>Screen.width+.5f||safe.yMax>Screen.height+.5f)
                safe=new Rect(0,0,Screen.width,Screen.height);
            scaler.matchWidthOrHeight=Screen.width/(float)Screen.height>900f/1600f?1:0;
            root.anchorMin=new Vector2((safe.xMin-viewport.xMin)/viewport.width,(safe.yMin-viewport.yMin)/viewport.height);
            root.anchorMax=new Vector2((safe.xMax-viewport.xMin)/viewport.width,(safe.yMax-viewport.yMin)/viewport.height);root.offsetMin=root.offsetMax=Vector2.zero;
            lastSafeArea=Screen.safeArea;lastScreenSize=new Vector2Int(Screen.width,Screen.height);
        }
        private void Update()
        {if(lastScreenSize.x!=Screen.width||lastScreenSize.y!=Screen.height||lastSafeArea!=Screen.safeArea)ApplySafeArea();}
        private RectTransform Stretch(string title,Transform parent)
        {var node=new GameObject(title,typeof(RectTransform)).GetComponent<RectTransform>();node.SetParent(parent,false);node.anchorMin=Vector2.zero;node.anchorMax=Vector2.one;node.offsetMin=node.offsetMax=Vector2.zero;return node;}
        private RectTransform Rect(string title,Transform parent,float x,float y,float width,float height,bool bottom=false)
        {
            var node=new GameObject(title,typeof(RectTransform),typeof(CanvasRenderer)).GetComponent<RectTransform>();node.SetParent(parent,false);
            node.anchorMin=node.anchorMax=new Vector2(.5f,bottom?0:1);node.pivot=new Vector2(.5f,.5f);node.anchoredPosition=new Vector2(x-450,bottom?1600-y:-y);node.sizeDelta=new Vector2(width,height);return node;
        }
        private SoftGraphic Box(Transform parent,float x,float y,float width,float height,Color color,float radius=28,bool bottom=false)
        {var rect=Rect("Rounded surface",parent,x,y,width,height,bottom);var g=rect.gameObject.AddComponent<SoftGraphic>();g.radius=radius;g.color=color;g.bottom=color;g.raycastTarget=false;return g;}
        private TextMeshProUGUI Label(Transform parent,string value,float x,float y,float size,Color color,float width=850,float height=130,bool bottom=false)
        {
            var text=Rect(value,parent,x,y,width,height,bottom).gameObject.AddComponent<TextMeshProUGUI>();
            text.font=tuning.font;text.fontSharedMaterial=color==Ink?inkMaterial:outlinedMaterial;text.text=value;text.fontSize=size;text.color=color==Gold?new Color32(141,87,26,255):color;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
            if(size>=48)text.fontStyle=FontStyles.Bold;
            text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Overflow;return text;
        }
        private RectTransform Icon(Transform parent,Symbol symbol,float x,float y,float size,Color color,bool bottom=false)
        {var rect=Rect(symbol.ToString(),parent,x,y,size,size,bottom);var graphic=rect.gameObject.AddComponent<SymbolGraphic>();graphic.symbol=symbol;graphic.color=color;graphic.raycastTarget=false;return rect;}
        private RectTransform Button(Transform parent,string title,float x,float y,float width,float height,Color color,UnityAction action,Symbol? icon=null,bool bottom=false,float textSize=49,float radius=-1)
        {
            var buttonRoot=Rect(title,parent,x,y,width,height,bottom);
            if(radius<0)radius=Mathf.Min(40,height*.29f);
            var shadow=Box(buttonRoot,450, height*.5f+12,width,height,Color.Lerp(color,new Color32(114,135,106,255),.23f),radius);
            shadow.rectTransform.anchorMin=shadow.rectTransform.anchorMax=new Vector2(.5f,1);
            var face=Box(buttonRoot,450,height*.5f,width,height,color,radius);face.raycastTarget=true;

            var button=buttonRoot.gameObject.AddComponent<Button>();button.targetGraphic=face;button.transition=Selectable.Transition.None;
            button.onClick.AddListener(()=>{game.Audio.Sfx("click_002");action();});
            var feel=buttonRoot.gameObject.AddComponent<ButtonFeel>();feel.Motion=motion;
            float iconSize=height*.38f;
            if(!string.IsNullOrEmpty(title))
            {
                var label=Label(buttonRoot,title,450,height*.5f,textSize,Ink,width-40,height);
                if(icon.HasValue)
                {
                    float textWidth=label.GetPreferredValues(title).x;
                    float gap=Mathf.Min(25,height*.18f);
                    label.rectTransform.anchoredPosition+=Vector2.right*((iconSize+gap)*.5f);
                    Icon(buttonRoot,icon.Value,450-(textWidth+gap)*.5f,height*.5f,iconSize,Ink);
                }
            }
            else if(icon.HasValue)Icon(buttonRoot,icon.Value,450,height*.5f,iconSize,Ink);
            return buttonRoot;
        }
        private void Circle(Transform parent,Symbol symbol,float x,float y,float size,UnityAction action)
        {Button(parent,"",x,y,size,size,Slate,action,symbol,radius:size*.5f);}
        private void NewPage()
        {ClearFloating();CloseOverlay(true);if(page){page.gameObject.SetActive(false);Dispose(page.gameObject);}page=Stretch("Page",root);score=badge=charge=null;waveFills=null;clockFace=turnFace=null;displayedScore=displayedClock=displayedCharge=-1;}
        public void Menu()
        {
            NewPage();pageTemplate="Menu UI";applyPage=true;
            Circle(page,Symbol.Trophy,90,90,112,game.Scores);Circle(page,Symbol.Settings,810,90,112,game.Settings);
            Label(page,"BLUZZLE",450,220,108,Ink,760,150);
            ModeCard(570,GameMode.Flip,new Color32(237,222,239,255));
            ModeCard(885,GameMode.Puzzle,new Color32(221,235,208,255));
            ModeCard(1200,GameMode.Rush,new Color32(252,222,176,255));
        }
        private void TextButton(Transform parent,string title,float x,float y,float width,float height,float size,UnityAction action)
        {
            var label=Label(parent,title,x,y,size,Muted,width,height);label.raycastTarget=true;
            var button=label.gameObject.AddComponent<Button>();button.targetGraphic=label;button.transition=Selectable.Transition.None;
            button.onClick.AddListener(()=>{game.Audio.Sfx("click_002");action();});
            label.gameObject.AddComponent<ButtonFeel>().Motion=motion;
        }
        public static string ModeLabel(GameMode mode)=>mode==GameMode.Puzzle?"MOSAIC":mode.ToString().ToUpperInvariant();

        private void ModeCard(float y,GameMode mode,Color color)
        {
            string title=ModeLabel(mode);
            var card=Button(page,title+" card",450,y,760,246,Paper,()=>game.ShowLevels(mode),textSize:0,radius:42);
            // The card owns the hit target; all decoration remains editable in the scene.
            var hiddenTitle=card.GetComponentInChildren<TextMeshProUGUI>();if(hiddenTitle){hiddenTitle.text="";hiddenTitle.gameObject.name="Card label";}
            Box(card,176,115,132,132,color,38);
            if(mode==GameMode.Flip)
            {
                var mark=Rect("Flip porcelain motif",card,176,115,106,106);
                var art=mark.gameObject.AddComponent<RawImage>();
                art.texture=tuning.inlayAtlas;art.uvRect=GameTuning.SymbolRegion(2);art.raycastTarget=false;
            }
            else Icon(card,mode==GameMode.Rush?Symbol.Clock:Symbol.PuzzleFit,176,115,92,Ink);
            var heading=Label(card,title,500,115,58,Ink,420,80);heading.alignment=TextAlignmentOptions.Left;
            Icon(card,Symbol.Forward,771,115,32,Ink);
        }

        public void Play()
        {
            NewPage();pageTemplate=game.Mode+" UI";applyPage=true;displayedScore=-1;
            if(game.Mode==GameMode.Puzzle||game.Mode==GameMode.Flip)
            {
                Circle(page,Symbol.Back,90,105,112,game.Menu);
                Label(page,"LEVEL "+game.Level,450,105,52,Ink,380,90);
                Circle(page,Symbol.Help,810,105,112,()=>game.Tutorial(0));
                Button(page,"UNDO",166,1500,252,112,Slate,game.Undo,Symbol.Undo,true,36);
                Button(page,"HINT",450,1500,252,112,Slate,game.Hint,Symbol.Hint,true,36);
                Button(page,"RESTART",734,1500,252,112,Slate,game.Restart,Symbol.Restart,true,34);
            }
            else
            {
                pageTemplate="Rush challenge UI";
                Circle(page,Symbol.Pause,90,105,112,game.Pause);
                RushHeader();
                var turn=Button(page,"",450,1500,200,104,Paper,()=>game.Tutorial(1),bottom:true);
                turnFace=(SoftGraphic)turn.GetComponent<Button>().targetGraphic;
                Icon(turn,Symbol.Rotate,425,52,40,Ink);charge=Label(turn,"",493,52,42,Ink,65,70);
            }
            Stats(false);
        }
        private void RushHeader()
        {
            score=Label(page,"",420,88,45,Ink,490,80);
            score.enableWordWrapping=false;
            int waves=game.LegacyRush?1:game.RushLevel.Openings.Length;
            waveFills=new SoftGraphic[waves];
            const float span=344,gap=12;
            float width=(span-gap*(waves-1))/waves;
            var meter=Stretch("Wave progress",page);
            for(int i=0;i<waves;i++)
            {
                float left=420-span*.5f+i*(width+gap);
                Box(meter,left+width*.5f,150,width,16,Slate,8);
                var fill=Box(meter,left,150,width,16,WaveGreen,8);
                fill.rectTransform.pivot=new Vector2(0,.5f);
                waveFills[i]=fill;
            }
            clockFace=Box(page,786,105,176,90,ClockPaper,28);
            Icon(page,Symbol.Clock,730,105,30,Muted);
            badge=Label(page,"",801,105,42,Ink,112,70);
        }
        public void Stats(bool animate=true)
        {
            if(score)
            {
                var level=game.RushLevel;
                bool won=game.ScreenState==GameScreen.Won;
                int value=game.LegacyRush||won?game.Score:game.RushProgress;
                if(displayedScore!=value)
                {
                    displayedScore=value;
                    if(won)score.SetText("{0} PTS",game.Score);
                    else if(game.LegacyRush)score.SetText("{0} / {1}",game.Score,game.ScoreGoal);
                    else if(level.Required>1)score.SetText(level.Target==RushTarget.Chain?"CHAIN {0} / {1}":"LINES {0} / {1}",Mathf.Min(value,level.Required),level.Required);
                    else score.text=level.Objective;
                }
                float fraction=game.LegacyRush?Mathf.Clamp01(game.Score/(float)game.ScoreGoal):
                    Mathf.Clamp01(game.RushProgress/(float)level.Required);
                float width=(344-12*(waveFills.Length-1))/waveFills.Length;
                for(int i=0;i<waveFills.Length;i++)
                    waveFills[i].rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,width*(i<game.RushWave?1:i==game.RushWave?fraction:0));
            }
            if(charge&&displayedCharge!=game.Rotations){displayedCharge=game.Rotations;charge.SetText("{0}",displayedCharge);}
            if(badge)
            {
                int value=Mathf.Max(0,Mathf.CeilToInt(game.Remaining));
                if(displayedClock!=value){displayedClock=value;badge.color=value<=10?new Color32(143,69,44,255):Ink;badge.SetText(value%60<10?"{0}:0{1}":"{0}:{1}",value/60,value%60);}
            }
        }
        private void Modal(string title,float height=900)
        {
            CloseOverlay();overlayTemplate=title;applyOverlay=true;overlay=Stretch("Modal overlay",root);Box(overlay,450,800,3000,5000,new Color(.22f,.32f,.25f,.28f),0);
            float panelWidth=title=="SETTINGS"?756:710;
            modal=Stretch("Modal content",overlay);Box(modal,450,800+12,panelWidth,height,new Color32(164,181,155,255),60);
            Box(modal,450,800,panelWidth,height,Paper,60);
            Box(modal,450,800-height*.5f+80,panelWidth-44,128,new Color32(235,242,225,255),40);
            var heading=Label(modal,title,430,800-height*.5f+80,70,Gold,panelWidth-138,110);
            heading.enableWordWrapping=false;heading.enableAutoSizing=true;heading.fontSizeMin=40;heading.fontSizeMax=70;
            Button(modal,"",450+panelWidth*.5f-31,800-height*.5f+32,110,110,new Color32(249,221,203,255),game.ClosePanel,Symbol.Close,radius:55);
            if(!game.ReducedMotion){var content=modal;var fade=content.gameObject.AddComponent<CanvasGroup>();fade.alpha=0;motion.Animate(content,.20f,t=>fade.alpha=t);}
        }
        public void CloseOverlay(bool immediate=false)
        {
            if(overlay)
            {
                var old=overlay;var content=modal;if(content)motion.Cancel(content);
                var group=old.gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=false;group.interactable=false;
                if(immediate||!Application.isPlaying||game.ReducedMotion){old.gameObject.SetActive(false);Dispose(old.gameObject);}
                else motion.Animate(old,.13f,t=>{group.alpha=1-t;},()=>Dispose(old.gameObject));
            }
            overlay=modal=null;
        }
        public void Pause()
        {
            Modal("PAUSED");Button(modal,"RESUME",450,600,622,136,Gold,game.Resume,Symbol.Play);
            Button(modal,"RESTART",450,768,622,136,Slate,game.Restart,Symbol.Restart);
            Button(modal,"MENU",450,936,622,136,Slate,game.Menu,Symbol.Home);
            Circle(modal,Symbol.Music,282,1135,124,()=>{game.Audio.SetMusic(!game.Audio.MusicEnabled);});
            Circle(modal,Symbol.Sound,450,1135,124,()=>{game.Audio.SetSound(!game.Audio.SoundEnabled);});
            Circle(modal,Symbol.Vibrate,618,1135,124,()=>{game.Audio.SetVibration(!game.Audio.Vibration);});
        }
        public void Settings()
        {
            Modal("SETTINGS",1010);
            SettingRow("MUSIC",550,Symbol.Music,game.Audio.MusicEnabled,()=>{game.Audio.SetMusic(!game.Audio.MusicEnabled);Settings();});
            SettingRow("SOUND",705,Symbol.Sound,game.Audio.SoundEnabled,()=>{game.Audio.SetSound(!game.Audio.SoundEnabled);Settings();});
            SettingRow("VIBRATION",860,Symbol.Vibrate,game.Audio.Vibration,()=>{game.Audio.SetVibration(!game.Audio.Vibration);Settings();});
            SettingRow("REDUCE MOTION",1015,Symbol.ReduceMotion,game.ReducedMotion,()=>{game.SetReducedMotion(!game.ReducedMotion);Settings();});
            Button(modal,"",450,1170,666,128,new Color32(238,243,230,255),()=>game.Tutorial(0));
            Box(modal,181,1170,88,88,Slate,25);Icon(modal,Symbol.Help,181,1170,50,White);
            var help=Label(modal,"HOW TO PLAY",482,1170,40,White,465,80);help.alignment=TextAlignmentOptions.Left;Icon(modal,Symbol.Forward,727,1170,40,Muted);
        }
        private void SettingRow(string title,float y,Symbol symbol,bool value,UnityAction action)
        {
            Button(modal,"",450,y,666,128,new Color32(238,243,230,255),action);
            Box(modal,181,y,88,88,Slate,25);Icon(modal,symbol,181,y,55,White);var label=Label(modal,title,482,y,39,White,465,80);label.alignment=TextAlignmentOptions.Left;
            Box(modal,695,y,128,70,value?new Color32(80,207,111,255):Ink,35);
            Box(modal,value?722:668,y,58,58,White,29);
        }
        public void End(bool won)
        {
            if(won)
            {
                GardenFinish();return;
            }
            Modal("A FRESH START",870);
            Label(modal,"NICE EFFORT. TRY ANOTHER ROUND!",450,600,41,Muted);
            Label(modal,game.Score.ToString(),450,735,110,White);
            if(game.CanRevive)Button(modal,"REVIVE",450,900,622,120,Gold,game.Revive,Symbol.Play);
            Button(modal,"PLAY AGAIN",450,game.CanRevive?1040:940,622,game.CanRevive?110:136,Slate,game.Restart,Symbol.Play);
            Button(modal,"MENU",450,game.CanRevive?1170:1110,622,game.CanRevive?110:136,Slate,game.Menu,Symbol.Home);
        }
        public void GardenFinish()
        {
            NewPage();pageTemplate="Garden finish UI";applyPage=true;
            // Keep the button layout in the same sibling order for all three modes.
            if(game.Mode==GameMode.Rush)Label(page,"LEVEL "+game.Level,450,200,35,Muted,420,60);
            else Label(page,"LEVEL "+game.Level,450,105,52,Ink,420,90);
            Button(page,"MENU",224,1480,320,120,Slate,game.Menu,Symbol.Home,true,40);
            Button(page,game.DemoComplete?"PLAY AGAIN":"NEXT",625,1480,390,120,Gold,game.NextLevel,Symbol.Play,true,42);
            if(game.Mode==GameMode.Rush){RushHeader();Stats(false);}
        }
        public void Levels(GameMode mode)
        {
            Modal(ModeLabel(mode)+" LEVELS",1010);

            for(int i=1;i<=DemoProgression.LevelCount;i++)
            {
                int level=i;
                string detail="";
                if(mode==GameMode.Rush)detail=" - "+RushChallenges.AtLevel(i).Title;
                Button(modal,"LEVEL "+i+detail,450,565+(i-1)*140,622,112,i==game.LevelFor(mode)?Gold:Slate,()=>game.SelectLevel(mode,level),textSize:mode==GameMode.Rush?38:43);
            }
        }
        public void Scores()
        {
            Modal("SCORES",1010);Label(modal,"ON THIS DEVICE",450,530,34,Muted);
            Label(modal,"RUSH BEST",450,675,49,Ink);Label(modal,game.BestRush.ToString(),450,770,88,White);

        }
        public void Tutorial(int index)
        {
            if(game.ScreenState!=GameScreen.Menu&&game.Mode!=GameMode.Rush)
            {
                Modal("HOW TO PLAY",750);
                string instructions=game.Mode==GameMode.Puzzle?"Drag pieces to fill the shape.\nTap a piece to rotate it.\nUse Undo or Hint whenever you need.":"Drag a stamp onto the board.\nGolden and green tiles swap.\nTurn every tile green to finish.";
                Label(modal,instructions,450,775,42,Ink,600,350);
                Button(modal,"GOT IT",450,1030,444,108,Gold,game.ClosePanel,Symbol.Check);
                return;
            }
            string[] titles={"DRAG PIECES ONTO THE BOARD","TAP A PIECE TO TURN IT","SAME COLOURS BOND","GOLDEN BLOCKS","LITTLE WINS ADD UP"};
            string[] copy={"Rush: fill a row or column to clear it.\nComplete each board before time runs out.","Each turn uses a charge (under the tray).\nClear 2+ lines at once to earn more.","A clear that touches a same-colour group\nbuilt from 2+ pieces shatters all of it.","Clear a gold block before its ring empties\nfor 5 extra seconds and 1 rotation.","Clear the goal on each board.\nThe clock carries over to the next board."};
            Modal("HOW TO PLAY",950);Label(modal,titles[index],450,485,47,Gold,820,100);Label(modal,copy[index],450,955,39,White,800,160);
            for(int i=0;i<5;i++)Box(modal,370+i*40,1065,22,22,i==index?Gold:Muted,11);
            for(int x=0;x<7;x++)
            {
                bool blue=index==0&&x==4;Color paint=index==2?(x<3?tuning.visuals.palette[0]:tuning.visuals.palette[3]):blue?tuning.visuals.palette[3]:Gold;
                float y=blue?705:775;Box(modal,250+x*66,y+10,61,61,Color.Lerp(paint,Ink,.35f),12);var block=Box(modal,250+x*66,y,61,48,paint,12);

            }
            if(index==4)Button(modal,"GOT IT",450,1165,444,108,Gold,game.ClosePanel,Symbol.Check);
            else{Button(modal,"SKIP",273,1165,290,108,Slate,game.ClosePanel,textSize:44);Button(modal,"NEXT",628,1165,290,108,Gold,()=>game.Tutorial(index+1),textSize:44);}
        }
        public void RushReward(bool extraTime)
        {
            if(game.ReducedMotion||waveFills==null)return;
            var meter=waveFills[game.RushWave];
            Pulse(meter,WaveGreen,RewardAmber,.39f);
            if(extraTime)Pulse(clockFace,ClockPaper,ClockBonus,.52f);
        }

        public void RushTurnUnavailable()
        {
            if(!game.ReducedMotion)Pulse(turnFace,Paper,ClockBonus,.45f);
        }

        private void Pulse(SoftGraphic graphic,Color normal,Color highlight,float seconds)
        {
            if(!graphic)return;
            motion.Cancel(graphic);
            motion.Animate(graphic,seconds,t=>graphic.color=graphic.bottom=Color.Lerp(highlight,normal,Motion.Cubic(t)));
        }

        public void Float(string value,Vector3 world,Color color,float size=47)
        {
            ScreenFloat(value,game.Camera.WorldToScreenPoint(world),color,size,28);
        }
        private void ScreenFloat(string value,Vector2 screen,Color color,float size,float travel)
        {
            var text=floating?floating:floatPool.Count>0?floatPool.Dequeue():Label(root,"",450,800,size,color);
            motion.Cancel(text);floating=text;
            text.gameObject.SetActive(true);text.transform.SetAsLastSibling();text.text=value;text.fontSize=size;text.color=color;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,screen,game.Camera,out var local);
            text.rectTransform.anchorMin=text.rectTransform.anchorMax=new Vector2(.5f,.5f);text.rectTransform.anchoredPosition=local;
            text.transform.localScale=Vector3.one;bool reduced=game.ReducedMotion;
            motion.Animate(text,1.05f,t=>{text.rectTransform.anchoredPosition=local+Vector2.up*(reduced?0:Motion.Cubic(t)*travel);text.color=new Color(color.r,color.g,color.b,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.6f,1,t)));},()=>{text.gameObject.SetActive(false);floatPool.Enqueue(text);floating=null;});
        }
        private void ClearFloating()
        {if(!floating)return;motion.Cancel(floating);floating.gameObject.SetActive(false);floatPool.Enqueue(floating);floating=null;}
        private static void Dispose(UnityEngine.Object value){if(Application.isPlaying)Destroy(value);else DestroyImmediate(value);}
        private void OnDestroy(){if(inkMaterial)Dispose(inkMaterial);if(outlinedMaterial)Dispose(outlinedMaterial);}
    }
}
