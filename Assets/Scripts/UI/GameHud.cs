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
        public static readonly Color Gold=new Color32(255,199,60,255), White=new Color32(252,252,255,255), Muted=new Color32(164,174,212,255), Slate=new Color32(76,87,133,255), Ink=new Color32(18,20,38,255);
        private BluzzleSession game;private Motion motion;private GameTuning tuning;private RectTransform root,page,overlay,modal;
        private TextMeshProUGUI score,best,badge,charge,subtitle;
        private int displayedScore,displayedClock=-1,displayedBest=-1,displayedCharge=-1;
        private int displayedPieces=-1,displayedHints=-1,displayedMoves=-1,displayedLit=-1;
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
        private ArcGraphic badgeRing;
        private RectTransform bestIcon;
        private SoftGraphic screenFlash;
        private readonly Queue<TextMeshProUGUI> floatPool=new Queue<TextMeshProUGUI>();
        public void Initialize(BluzzleSession session,GameTuning config,Motion animator,Camera camera)
        {
            game=session;tuning=config;motion=animator;
            outlinedMaterial=new Material(tuning.font.material);
            outlinedMaterial.SetFloat("_OutlineWidth",.30f);
            outlinedMaterial.SetFloat("_UnderlayOffsetY",-1f);
            outlinedMaterial.SetFloat("_UnderlayDilate",.25f);
            outlinedMaterial.SetColor("_OutlineColor",((Color)new Color32(15,17,33,255)).linear);
            outlinedMaterial.SetColor("_UnderlayColor",new Color(0,0,.02f,.8f).linear);
            inkMaterial=new Material(outlinedMaterial);inkMaterial.SetFloat("_OutlineWidth",0);inkMaterial.DisableKeyword("UNDERLAY_ON");
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;canvas.sortingOrder=100;
            scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);
            gameObject.AddComponent<GraphicRaycaster>();
            root=Stretch("Safe area",transform);ApplySafeArea();
        }
        public void ApplySafeArea()
        {
            if(!root||Screen.width<=0||Screen.height<=0)return;
            var safe=Screen.safeArea;
            // Some editor/device-simulator transitions report the previous display's safe area.
            // An invalid rectangle must never move the entire interface off screen.
            if(safe.width<=0||safe.height<=0||safe.xMin<0||safe.yMin<0||safe.xMax>Screen.width+.5f||safe.yMax>Screen.height+.5f)
                safe=new Rect(0,0,Screen.width,Screen.height);
            scaler.matchWidthOrHeight=Screen.width/(float)Screen.height>900f/1600f?1:0;
            root.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);
            root.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);root.offsetMin=root.offsetMax=Vector2.zero;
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
            text.font=tuning.font;text.fontSharedMaterial=color==Ink?inkMaterial:outlinedMaterial;text.text=value;text.fontSize=size;text.color=color==Gold?new Color32(255,214,73,255):color;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
            text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Overflow;return text;
        }
        private RectTransform Icon(Transform parent,Symbol symbol,float x,float y,float size,Color color,bool bottom=false)
        {var rect=Rect(symbol.ToString(),parent,x,y,size,size,bottom);var graphic=rect.gameObject.AddComponent<SymbolGraphic>();graphic.symbol=symbol;graphic.color=color;graphic.raycastTarget=false;return rect;}
        private RectTransform Button(Transform parent,string title,float x,float y,float width,float height,Color color,UnityAction action,Symbol? icon=null,bool bottom=false,float textSize=49,float radius=-1)
        {
            var buttonRoot=Rect(title,parent,x,y,width,height,bottom);
            if(radius<0)radius=Mathf.Min(40,height*.29f);
            var shadow=Box(buttonRoot,450, height*.5f+12,width,height,new Color(color.r*.36f,color.g*.36f,color.b*.36f,1),radius);
            shadow.rectTransform.anchorMin=shadow.rectTransform.anchorMax=new Vector2(.5f,1);
            var face=Box(buttonRoot,450,height*.5f,width,height,color,radius);face.raycastTarget=true;
            if(width>height*1.4f)Box(buttonRoot,450,32,width-45,40,Color.Lerp(color,Color.white,.16f),20);
            var button=buttonRoot.gameObject.AddComponent<Button>();button.targetGraphic=face;button.transition=Selectable.Transition.None;
            button.onClick.AddListener(()=>{game.Audio.Sfx("click_002");action();});
            var feel=buttonRoot.gameObject.AddComponent<ButtonFeel>();feel.Motion=motion;
            float iconSize=height*.38f;
            if(!string.IsNullOrEmpty(title))
            {
                var label=Label(buttonRoot,title,450,height*.5f,textSize,color==Gold?Ink:White,width-40,height);
                if(icon.HasValue)
                {
                    float textWidth=label.GetPreferredValues(title).x;
                    float gap=Mathf.Min(25,height*.18f);
                    label.rectTransform.anchoredPosition+=Vector2.right*((iconSize+gap)*.5f);
                    Icon(buttonRoot,icon.Value,450-(textWidth+gap)*.5f,height*.5f,iconSize,color==Gold?Ink:White);
                }
            }
            else if(icon.HasValue)Icon(buttonRoot,icon.Value,450,height*.5f,iconSize,color==Gold?Ink:White);
            return buttonRoot;
        }
        private void Circle(Transform parent,Symbol symbol,float x,float y,float size,UnityAction action)
        {Button(parent,"",x,y,size,size,Slate,action,symbol,radius:size*.5f);}
        private void NewPage()
        {CloseOverlay();if(page){page.gameObject.SetActive(false);Dispose(page.gameObject);}page=Stretch("Page",root);score=best=badge=charge=subtitle=null;badgeRing=null;bestIcon=null;displayedClock=displayedBest=displayedCharge=displayedPieces=displayedHints=displayedMoves=displayedLit=-1;}
        public void Menu()
        {
            NewPage();pageTemplate="Menu UI";applyPage=true;Circle(page,Symbol.Trophy,90,91,120,game.Scores);Circle(page,Symbol.Settings,810,91,120,game.Settings);
            Label(page,"BEST "+game.BestClassic,340,420,37,White,280);Icon(page,Symbol.Trophy,246,420,39,Gold);
            Label(page,"LEVEL "+game.LevelFor(GameMode.Classic)+" / 5",615,420,37,White,280);Icon(page,Symbol.Star,512,420,46,Gold);
            bool resume=game.HasClassicRun;
            Button(page,resume?"CONTINUE":"PLAY",450,752,644,196,Gold,()=>game.StartGame(GameMode.Classic),Symbol.Play,textSize:76);
            if(resume)
            {
                Label(page,$"LEVEL {game.SavedClassicStage} / 5 - {game.SavedClassicScore} POINTS",450,920,45,Muted);
                TextButton(page,"NEW GAME",450,980,440,80,39,game.NewClassicGame);
            }
            TextButton(page,"SELECT LEVEL",450,1060,440,80,39,()=>game.ShowLevels(GameMode.Classic));
            Label(page,"MORE WAYS TO PLAY",450,1140,40,Muted);
            ModeCard(164,"PUZZLES","LEVEL "+game.PuzzleLevel+" / 5",new Color32(25,151,155,255),GameMode.Puzzle,0);
            ModeCard(450,"FLIP","LEVEL "+game.FlipLevel+" / 5",new Color32(133,83,221,255),GameMode.Flip,1);
            ModeCard(736,"RUSH","5 LEVELS",new Color32(233,91,69,255),GameMode.Rush,2);
        }
        private void TextButton(Transform parent,string title,float x,float y,float width,float height,float size,UnityAction action)
        {
            var label=Label(parent,title,x,y,size,Muted,width,height);label.raycastTarget=true;
            var button=label.gameObject.AddComponent<Button>();button.targetGraphic=label;button.transition=Selectable.Transition.None;
            button.onClick.AddListener(()=>{game.Audio.Sfx("click_002");action();});
            label.gameObject.AddComponent<ButtonFeel>().Motion=motion;
        }
        private void ModeCard(float x,string title,string sub,Color color,GameMode mode,int art)
        {
            var card=Button(page,"",x,1370,260,360,color,()=>game.ShowLevels(mode),bottom:true);
            Box(card,450,112,225,187,Color.Lerp(color,Ink,.4f),25);
            if(art==2)Icon(card,Symbol.Clock,450,132,139,White);
            else for(int y=0;y<3;y++)for(int col=0;col<3;col++)
            {
                Color[] paints={new Color32(26,69,218,255),new Color32(237,25,66,255),new Color32(255,216,51,255),new Color32(51,66,84,255)};
                int[] pattern={0,1,1,0,0,2,3,2,2};
                Color paint=art==0?paints[pattern[y*3+col]]:(Color)((col+y)%2==0?new Color32(255,242,151,255):new Color32(70,62,113,255));
                Box(card,395+col*54,61+y*53,49,49,Color.Lerp(paint,Ink,.3f),9);
                Box(card,395+col*54,54+y*53,49,39,paint,9);
            }
            Label(card,title,450,258,48,White,260,60);Label(card,sub,450,316,36,Muted,260,55);
        }
        public void Play()
        {
            NewPage();pageTemplate=game.Mode+" UI";applyPage=true;displayedScore=game.Score;
            if(game.Mode==GameMode.Puzzle||game.Mode==GameMode.Flip)
            {
                Circle(page,Symbol.Back,90,91,120,game.Menu);
                Label(page,(game.Mode==GameMode.Flip?"FLIP ":"LEVEL ")+game.Level+" / 5",450,110,80,Gold);
                subtitle=Label(page,"",450,195,40,Muted);
                Label(page,game.Mode==GameMode.Flip?"Stamps flip lit and dark. Make it all dark.":"Fill the shape. Tap a piece to turn it.",450,265,36,Muted,850,70);
                Button(page,"UNDO",164,1503,272,125,Slate,game.Undo,Symbol.Undo,true,43);
                Button(page,"HINT",450,1503,272,125,Gold,game.Hint,Symbol.Hint,true,43);
                Button(page,"RESTART",736,1503,272,125,Slate,game.Restart,Symbol.Restart,true,41);
            }
            else
            {
                Circle(page,Symbol.Pause,90,91,120,game.Pause);
                score=Label(page,game.Score.ToString(),450,100,124,White,350,170);
                Box(page,803,96,140,140,Ink,70);Box(page,803,96,124,124,Slate,62);Box(page,803,96,108,108,Ink,54);
                badgeRing=Rect("Progress ring",page,803,96,124,124).gameObject.AddComponent<ArcGraphic>();badgeRing.raycastTarget=false;badgeRing.color=game.Mode==GameMode.Rush?new Color32(77,199,237,255):Gold;
                badge=Label(page,"",803,92,game.Mode==GameMode.Rush?44:53,White,140,80);
                Label(page,game.Mode==GameMode.Rush?"RUSH":"LEVEL / 5",803,134,23,Muted,140,40);
                subtitle=Label(page,$"LEVEL {game.Level} / 5 - GOAL {game.ScoreGoal}",450,180,32,Gold,580,50);
                best=Label(page,"",470,250,39,Muted,480,80);bestIcon=Icon(page,Symbol.Trophy,392,230,36,Muted);
                Box(page,450,1505,164,98,Gold,49,true);Box(page,450,1505,154,88,new Color32(54,48,34,255),44,true);
                Icon(page,Symbol.Rotate,426,1505,46,Gold,true);charge=Label(page,"",487,1505,48,White,60,80,true);
            }
            Stats(false);
        }
        public void Stats(bool animate=true)
        {
            if(score&&displayedScore!=game.Score)
            {
                int start=displayedScore,target=game.Score;var label=score;displayedScore=target;motion.Cancel(label);
                if(animate&&!game.ReducedMotion)motion.Animate(label,.3f,t=>{label.SetText("{0}",Mathf.RoundToInt(Mathf.Lerp(start,target,Motion.Cubic(t))));label.transform.localScale=Vector3.one*(1+.12f*Mathf.Sin(t*Mathf.PI));});
                else{label.SetText("{0}",target);label.transform.localScale=Vector3.one;}
            }
            int highScore=game.Mode==GameMode.Rush?game.BestRush:game.BestClassic;
            if(best&&displayedBest!=highScore){displayedBest=highScore;best.SetText("BEST {0}",highScore);if(bestIcon)bestIcon.anchoredPosition=new Vector2(20-best.GetPreferredValues().x*.5f-30,-250);}
            if(badgeRing)badgeRing.Value=game.Mode==GameMode.Rush?game.Remaining/tuning.rushSeconds:Mathf.Clamp01(game.Score/(float)game.ScoreGoal);
            if(charge&&displayedCharge!=game.Rotations){displayedCharge=game.Rotations;charge.SetText("{0}",displayedCharge);}
            if(badge)
            {
                int value=game.Mode==GameMode.Rush?Mathf.Max(0,Mathf.CeilToInt(game.Remaining)):game.Stage;
                if(displayedClock!=value)
                {
                    displayedClock=value;
                    if(game.Mode==GameMode.Rush)badge.SetText(value%60<10?"{0}:0{1}":"{0}:{1}",value/60,value%60);
                    else badge.SetText("{0}",value);
                }
            }
            if(subtitle&&game.Mode==GameMode.Flip&&(displayedMoves!=game.Flip.Moves||displayedLit!=game.Flip.Lit))
            {displayedMoves=game.Flip.Moves;displayedLit=game.Flip.Lit;subtitle.SetText("{0} stamps - par {1} - {2} lit",displayedMoves,game.Par,displayedLit);}
            else if(subtitle&&game.Mode==GameMode.Puzzle&&(displayedPieces!=game.AvailablePieces||displayedHints!=game.HintsUsed))
            {displayedPieces=game.AvailablePieces;displayedHints=game.HintsUsed;subtitle.SetText("{0} pieces - {1} hints used",displayedPieces,displayedHints);}
        }
        private void Modal(string title,float height=900)
        {
            CloseOverlay();overlayTemplate=title;applyOverlay=true;overlay=Stretch("Modal overlay",root);Box(overlay,450,800,3000,5000,new Color(0,0,.03f,.65f),0);
            float panelWidth=title=="SETTINGS"?756:710;
            modal=Stretch("Modal content",overlay);Box(modal,450,800+12,panelWidth,height,new Color32(8,9,23,255),60);
            Box(modal,450,800,panelWidth,height,new Color32(32,37,61,255),60);
            Box(modal,450,800-height*.5f+80,panelWidth-44,128,new Color32(42,47,73,255),40);
            var heading=Label(modal,title,430,800-height*.5f+80,70,Gold,panelWidth-138,110);
            heading.enableWordWrapping=false;heading.enableAutoSizing=true;heading.fontSizeMin=40;heading.fontSizeMax=70;
            Button(modal,"",450+panelWidth*.5f-31,800-height*.5f+32,110,110,new Color32(237,79,92,255),game.ClosePanel,Symbol.Close,radius:55);
            if(!game.ReducedMotion){var content=modal;content.localScale=Vector3.one*.9f;motion.Animate(content,.22f,t=>content.localScale=Vector3.one*Mathf.LerpUnclamped(.9f,1,Motion.Back(t)));}
        }
        public void CloseOverlay()
        {
            if(overlay)
            {
                var old=overlay;var content=modal;if(content)motion.Cancel(content);
                var group=old.gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=false;group.interactable=false;
                if(!Application.isPlaying||game.ReducedMotion){old.gameObject.SetActive(false);Dispose(old.gameObject);}
                else motion.Animate(old,.13f,t=>{group.alpha=1-t;if(content)content.localScale=Vector3.one*(1-.06f*Motion.Cubic(t));},()=>Dispose(old.gameObject));
            }
            overlay=modal=null;
        }
        public void Flash(Color color,float strength)
        {
            if(game.ReducedMotion)return;
            if(!screenFlash)screenFlash=Box(root,450,800,3000,5000,new Color(0,0,0,0),0);
            screenFlash.transform.SetAsLastSibling();motion.Cancel(screenFlash);
            motion.Animate(screenFlash,.18f,t=>{var c=new Color(color.r,color.g,color.b,Mathf.Sin(t*Mathf.PI)*strength);screenFlash.color=screenFlash.bottom=c;screenFlash.SetVerticesDirty();});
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
            Button(modal,"",450,1170,666,128,new Color32(47,55,86,255),()=>game.Tutorial(0));
            Box(modal,181,1170,88,88,Slate,25);Icon(modal,Symbol.Help,181,1170,50,White);
            var help=Label(modal,"HOW TO PLAY",482,1170,40,White,465,80);help.alignment=TextAlignmentOptions.Left;Icon(modal,Symbol.Forward,727,1170,40,Muted);
        }
        private void SettingRow(string title,float y,Symbol symbol,bool value,UnityAction action)
        {
            Button(modal,"",450,y,666,128,new Color32(47,55,86,255),action);
            Box(modal,181,y,88,88,Slate,25);Icon(modal,symbol,181,y,55,White);var label=Label(modal,title,482,y,39,White,465,80);label.alignment=TextAlignmentOptions.Left;
            Box(modal,695,y,128,70,value?new Color32(80,207,111,255):Ink,35);
            Box(modal,value?722:668,y,58,58,White,29);
        }
        public void End(bool won)
        {
            Modal(won?(game.DemoComplete?"DEMO COMPLETE!":"LEVEL CLEAR!"):"GAME OVER",870);
            Label(modal,won?(game.DemoComplete?"ALL 5 LEVELS CLEARED":"BEAUTIFULLY DONE"):game.Mode==GameMode.Rush?"TIME'S UP":"NO MOVES LEFT",450,600,41,Muted);
            Label(modal,won?$"{game.Level} / 5":game.Score.ToString(),450,735,110,White);
            if(!won&&game.CanRevive)Button(modal,"REVIVE",450,900,622,120,Gold,game.Revive,Symbol.Play);
            Button(modal,won?(game.DemoComplete?"PLAY AGAIN":"NEXT"):"TRY AGAIN",450,!won&&game.CanRevive?1040:940,622,!won&&game.CanRevive?110:136,won?Gold:Slate,won?(UnityAction)game.NextLevel:game.Restart,Symbol.Play);
            Button(modal,"MENU",450,!won&&game.CanRevive?1170:1110,622,!won&&game.CanRevive?110:136,Slate,game.Menu,Symbol.Home);
        }
        public void Levels(GameMode mode)
        {
            Modal(mode.ToString().ToUpperInvariant()+" LEVELS",1010);
            Label(modal,"CHOOSE A LEVEL",450,460,36,Muted);
            for(int i=1;i<=DemoProgression.LevelCount;i++)
            {
                int level=i;
                string detail=mode==GameMode.Classic||mode==GameMode.Rush?" - "+DemoProgression.ScoreGoal(i)+" POINTS":"";
                Button(modal,"LEVEL "+i+detail,450,565+(i-1)*140,622,112,i==game.LevelFor(mode)?Gold:Slate,()=>game.SelectLevel(mode,level),textSize:43);
            }
        }
        public void Scores()
        {
            Modal("SCORES",1010);Label(modal,"ON THIS DEVICE",450,530,34,Muted);
            Label(modal,"CLASSIC",450,675,49,Gold);Label(modal,game.BestClassic.ToString(),450,770,88,White);
            Label(modal,"RUSH",450,950,49,Gold);Label(modal,game.BestRush.ToString(),450,1045,88,White);
        }
        public void Tutorial(int index)
        {
            string[] titles={"DRAG PIECES ONTO THE BOARD","TAP A PIECE TO TURN IT","SAME COLOURS BOND","GOLDEN BLOCKS","CLIMB THE STAGES"};
            string[] copy={"Fill a whole row or column\nand it clears.","Each turn uses a charge (under the tray).\nClear 2+ lines at once to earn more.","A clear that touches a same-colour group\nbuilt from 2+ pieces shatters all of it.","Clear a line through a gold block\nbefore its ring runs out: double points!","Clear each score goal to advance.\nFive levels, with larger boards and new obstacles."};
            Modal("HOW TO PLAY",950);Label(modal,titles[index],450,485,47,Gold,820,100);Label(modal,copy[index],450,955,39,White,800,160);
            for(int i=0;i<5;i++)Box(modal,370+i*40,1065,22,22,i==index?Gold:Muted,11);
            for(int x=0;x<7;x++)
            {
                bool blue=index==0&&x==4;Color paint=index==2?(x<3?tuning.visuals.palette[0]:tuning.visuals.palette[3]):blue?tuning.visuals.palette[3]:Gold;
                float y=blue?705:775;Box(modal,250+x*66,y+10,61,61,Color.Lerp(paint,Ink,.35f),12);var block=Box(modal,250+x*66,y,61,48,paint,12);
                if(blue&&!game.ReducedMotion)motion.Animate(block,1.2f,t=>block.rectTransform.anchoredPosition+=Vector2.down*(Mathf.Sin(t*Mathf.PI)*.2f));
            }
            if(index==4)Button(modal,"GOT IT",450,1165,444,108,Gold,game.ClosePanel,Symbol.Check);
            else{Button(modal,"SKIP",273,1165,290,108,Slate,game.ClosePanel,textSize:44);Button(modal,"NEXT",628,1165,290,108,Gold,()=>game.Tutorial(index+1),textSize:44);}
        }
        public void Float(string value,Vector3 world,Color color,float size=47)
        {
            var text=floatPool.Count>0?floatPool.Dequeue():Label(root,"",450,800,size,color);
            text.gameObject.SetActive(true);text.transform.SetAsLastSibling();text.text=value;text.fontSize=size;text.color=color;
            Vector2 screen=game.Camera.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,screen,game.Camera,out var local);
            text.rectTransform.anchorMin=text.rectTransform.anchorMax=new Vector2(.5f,.5f);text.rectTransform.anchoredPosition=local;
            motion.Animate(text,.85f,t=>{text.rectTransform.anchoredPosition=local+Vector2.up*(Motion.Cubic(t)*95);text.color=new Color(color.r,color.g,color.b,1-Mathf.Pow(t,3));text.transform.localScale=Vector3.one*Mathf.LerpUnclamped(.6f,1,Motion.Back(Mathf.Min(1,t*4)));},()=>{text.gameObject.SetActive(false);floatPool.Enqueue(text);});
        }
        private static void Dispose(UnityEngine.Object value){if(Application.isPlaying)Destroy(value);else DestroyImmediate(value);}
        private void OnDestroy(){if(inkMaterial)Dispose(inkMaterial);if(outlinedMaterial)Dispose(outlinedMaterial);}
    }
}
