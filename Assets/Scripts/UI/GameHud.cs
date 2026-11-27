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
        private int displayedScore;private string displayedClock;
        private Material inkMaterial;
        private ArcGraphic badgeRing;
        private RectTransform bestIcon;
        private SoftGraphic screenFlash;
        private readonly Queue<TextMeshProUGUI> floatPool=new Queue<TextMeshProUGUI>();
        public void Initialize(BluzzleSession session,GameTuning config,Motion animator,Camera camera)
        {
            game=session;tuning=config;motion=animator;
            inkMaterial=new Material(tuning.font.material);inkMaterial.SetFloat("_OutlineWidth",0);inkMaterial.DisableKeyword("UNDERLAY_ON");
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;canvas.sortingOrder=100;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(900,1600);scaler.matchWidthOrHeight=0;
            gameObject.AddComponent<GraphicRaycaster>();
            root=Stretch("Safe area",transform);ApplySafeArea();
        }
        public void ApplySafeArea()
        {
            if(!root)return;var safe=Screen.safeArea;root.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);root.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);root.offsetMin=root.offsetMax=Vector2.zero;
        }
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
            text.font=tuning.font;text.fontSharedMaterial=color==Ink?inkMaterial:tuning.font.material;text.text=value;text.fontSize=size;text.color=color;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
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
            if(!string.IsNullOrEmpty(title))Label(buttonRoot,title,icon.HasValue?485:450,height*.5f,textSize,color==Gold?Ink:White,width-40,height);
            if(icon.HasValue)Icon(buttonRoot,icon.Value,string.IsNullOrEmpty(title)?450:450-width*.23f,height*.5f,height*.38f,color==Gold?Ink:White);
            return buttonRoot;
        }
        private void Circle(Transform parent,Symbol symbol,float x,float y,float size,UnityAction action)
        {Button(parent,"",x,y,size,size,Slate,action,symbol,radius:size*.5f);}
        private void NewPage()
        {CloseOverlay();if(page){page.gameObject.SetActive(false);Destroy(page.gameObject);}page=Stretch("Page",root);score=best=badge=charge=subtitle=null;badgeRing=null;bestIcon=null;displayedClock=null;}
        public void Menu()
        {
            NewPage();Circle(page,Symbol.Trophy,90,91,120,game.Scores);Circle(page,Symbol.Settings,810,91,120,game.Settings);
            Label(page,"BEST "+game.BestClassic,290,420,37,White,350);Icon(page,Symbol.Trophy,182,420,39,Gold);
            Label(page,"STAGE "+PlayerPrefs.GetInt("Bluzzle.Stage",1),600,420,37,White,350);
            Button(page,"PLAY",450,750,640,196,Gold,()=>game.StartGame(GameMode.Classic),Symbol.Play,textSize:76);
            Label(page,"MORE WAYS TO PLAY",450,1140,36,Muted);
            ModeCard(164,"PUZZLES","LEVEL "+game.PuzzleLevel,new Color32(25,167,174,255),GameMode.Puzzle,0);
            ModeCard(450,"FLIP","LEVEL "+game.FlipLevel,new Color32(133,83,221,255),GameMode.Flip,1);
            ModeCard(736,"RUSH","2 MINUTES",new Color32(233,91,69,255),GameMode.Rush,2);
        }
        private void ModeCard(float x,string title,string sub,Color color,GameMode mode,int art)
        {
            var card=Button(page,"",x,1360,260,360,color,()=>game.StartGame(mode),bottom:true);
            Box(card,450,132,225,212,Color.Lerp(color,Ink,.4f),30);
            if(art==2)Icon(card,Symbol.Clock,450,132,139,White);
            else for(int y=0;y<3;y++)for(int col=0;col<3;col++)
            {var paint=art==0?tuning.visuals.palette[(col+y)%5]:(col+y)%2==0?new Color(1,.9f,.45f):new Color(.26f,.22f,.4f);Box(card,395+col*55,74+y*55,49,49,paint,9);}
            Label(card,title,450,258,42,White,260,60);Label(card,sub,450,316,33,Muted,260,55);
        }
        public void Play()
        {
            NewPage();displayedScore=game.Score;
            if(game.Mode==GameMode.Puzzle||game.Mode==GameMode.Flip)
            {
                Circle(page,Symbol.Back,90,91,120,game.Menu);
                Label(page,(game.Mode==GameMode.Flip?"FLIP ":"LEVEL ")+game.Level,450,110,80,Gold);
                subtitle=Label(page,"",450,195,40,Muted);
                Label(page,game.Mode==GameMode.Flip?"Stamps flip lit and dark. Make it all dark.":"Fill the shape. Tap a piece to turn it.",450,265,36,Muted,850,70);
                Button(page,"UNDO",164,1503,272,125,Slate,game.Undo,Symbol.Restart,true,43);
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
                Label(page,game.Mode==GameMode.Rush?"RUSH":"STAGE",803,134,23,Muted,140,40);
                best=Label(page,"",470,230,39,Muted,480,80);bestIcon=Icon(page,Symbol.Trophy,392,230,36,Muted);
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
                if(animate)motion.Animate(label,.3f,t=>{label.text=Mathf.RoundToInt(Mathf.Lerp(start,target,Motion.Cubic(t))).ToString();label.transform.localScale=Vector3.one*(1+.12f*Mathf.Sin(t*Mathf.PI));});
                else label.text=target.ToString();
            }
            if(best){best.text="BEST "+(game.Mode==GameMode.Rush?game.BestRush:game.BestClassic);if(bestIcon)bestIcon.anchoredPosition=new Vector2(20-best.GetPreferredValues().x*.5f-30,-230);}
            if(badgeRing)badgeRing.Value=game.Mode==GameMode.Rush?game.Remaining/tuning.rushSeconds:(game.Score%Mathf.Max(1,tuning.stageScoreStep))/(float)Mathf.Max(1,tuning.stageScoreStep);
            if(charge)charge.text=game.Rotations.ToString();
            if(badge)
            {
                string value=game.Mode==GameMode.Rush?TimeSpan.FromSeconds(Mathf.Max(0,Mathf.CeilToInt(game.Remaining))).ToString(@"m\:ss"):game.Stage.ToString();
                if(displayedClock!=value){badge.text=value;displayedClock=value;}
            }
            if(subtitle)subtitle.text=game.Mode==GameMode.Flip?$"{game.Flip.Moves} stamps - par {game.Par} - {game.Flip.Lit} lit":$"{game.AvailablePieces} pieces - {game.HintsUsed} hints used";
        }
        private void Modal(string title,float height=900)
        {
            CloseOverlay();overlay=Stretch("Modal overlay",root);Box(overlay,450,800,3000,5000,new Color(0,0,.03f,.65f),0);
            modal=Stretch("Modal content",overlay);Box(modal,450,800+12,710,height,new Color32(8,9,23,255),60);
            Box(modal,450,800,710,height,new Color32(32,37,61,255),60);
            Box(modal,450,800-height*.5f+80,666,128,new Color32(42,47,73,255),40);
            Label(modal,title,450,800-height*.5f+80,70,Gold);
            Circle(modal,Symbol.Close,775,800-height*.5f+32,110,game.ClosePanel);
            var content=modal;content.localScale=Vector3.one*.9f;motion.Animate(content,.22f,t=>content.localScale=Vector3.one*Mathf.LerpUnclamped(.9f,1,Motion.Back(t)));
        }
        public void CloseOverlay()
        {
            if(overlay)
            {
                var old=overlay;var content=modal;if(content)motion.Cancel(content);
                var group=old.gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=false;group.interactable=false;
                if(game.ReducedMotion){old.gameObject.SetActive(false);Destroy(old.gameObject);}
                else motion.Animate(old,.13f,t=>{group.alpha=1-t;if(content)content.localScale=Vector3.one*(1-.06f*Motion.Cubic(t));},()=>Destroy(old.gameObject));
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
            SettingRow("REDUCE MOTION",1015,Symbol.Play,game.ReducedMotion,()=>{game.SetReducedMotion(!game.ReducedMotion);Settings();});
            Button(modal,"HOW TO PLAY",450,1170,666,128,Slate,()=>game.Tutorial(0),Symbol.Hint,textSize:40);
        }
        private void SettingRow(string title,float y,Symbol symbol,bool value,UnityAction action)
        {
            Button(modal,"",450,y,666,128,new Color32(47,55,86,255),action);
            Icon(modal,symbol,187,y,55,White);var label=Label(modal,title,420,y,39,White,360,80);label.alignment=TextAlignmentOptions.Left;
            Box(modal,695,y,128,70,value?new Color32(80,207,111,255):Ink,35);
            Box(modal,value?722:668,y,58,58,White,29);
        }
        public void End(bool won)
        {
            Modal(won?"LEVEL CLEAR!":"GAME OVER",870);
            Label(modal,won?"BEAUTIFULLY DONE":game.Mode==GameMode.Rush?"TIME'S UP":"NO MOVES LEFT",450,600,41,Muted);
            Label(modal,won?$"{game.Level}":game.Score.ToString(),450,735,110,White);
            Button(modal,won?"NEXT":"TRY AGAIN",450,940,622,136,Gold,won?(UnityAction)game.NextLevel:game.Restart,Symbol.Play);
            Button(modal,"MENU",450,1110,622,136,Slate,game.Menu,Symbol.Home);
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
            string[] copy={"Fill a whole row or column\nand it clears.","Each turn uses a charge (under the tray).\nClear 2+ lines at once to earn more.","A clear that touches a same-colour group\nbuilt from 2+ pieces shatters all of it.","Clear a line through a gold block\nbefore its ring runs out: double points!","The board grows, stones and rising rows\nappear, the dealer gets meaner. How far?"};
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
        private void OnDestroy(){if(inkMaterial)Destroy(inkMaterial);}
    }
}
