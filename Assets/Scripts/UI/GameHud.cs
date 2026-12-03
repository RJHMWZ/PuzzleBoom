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
        private TextMeshProUGUI clockLabel,movesLabel;
        private SoftGraphic clockFace,movesFace;
        private static readonly Color ClockPaper=new Color32(251,240,214,255);
        private static readonly Color WarningPaper=new Color32(250,225,200,255);
        private static readonly Color WarningInk=new Color32(132,61,36,255);
        private int displayedClock=-1,displayedMoves=-1;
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
        private FlowerTransitionGraphic transition;
        public bool IsTransitioning=>transition&&transition.gameObject.activeSelf;
        private GardenArtGraphic hintArt,recoveryArt,flipStem;
        private TextMeshProUGUI coach;
        private Cell[] bloomCells;
        private RectTransform printCard,flipBloom;
        private Vector2Int printDimensions;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;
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
        public void Navigate(Action changeScreen)
        {
            if(IsTransitioning)return;
            if(game.ReducedMotion||!Application.isPlaying)
            {
                changeScreen();
                return;
            }

            game.CancelPointerForNavigation();
            if(!transition)
            {
                transition=Stretch("Flower transition",transform).gameObject.AddComponent<FlowerTransitionGraphic>();
                transition.Configure(tuning.backgroundMaterial.GetTexture("_GardenTex"));
            }
            transition.transform.SetAsLastSibling();
            transition.SetOpening(1);
            transition.gameObject.SetActive(true);
            motion.Animate(transition,.34f,t=>transition.SetOpening(1-Mathf.SmoothStep(0,1,t)),()=>
            {
                try
                {
                    changeScreen();
                }
                finally
                {
                    motion.Animate(transition,.42f,t=>transition.SetOpening(Mathf.SmoothStep(0,1,t)),
                        ()=>transition.gameObject.SetActive(false),delay:.08f);
                }
            });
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
            LayoutPrint();
            LayoutBloom();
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
            text.font=tuning.font;text.fontSharedMaterial=color==Ink?inkMaterial:outlinedMaterial;text.text=GameText.Display(value);text.fontSize=size;text.color=color==Gold?new Color32(141,87,26,255):color;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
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
                    float textWidth=label.GetPreferredValues(label.text).x;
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
        {
            ClearHint();
            ClearRecovery();
            CloseOverlay(true);
            if(coach)motion.Cancel(coach);
            if(printCard)motion.Cancel(printCard);
            if(page)
            {
                page.gameObject.SetActive(false);
                Dispose(page.gameObject);
            }
            coach=null;
            recoveryArt=flipStem=null;
            bloomCells=null;
            printCard=flipBloom=null;
            page=Stretch("Page",root);
            clockLabel=movesLabel=null;
            clockFace=movesFace=null;
            displayedClock=displayedMoves=-1;
        }
        public void Menu()
        {
            NewPage();pageTemplate="Menu UI";applyPage=true;
            Circle(page,Symbol.Settings,90,90,112,game.Settings);
            Label(page,"BLUZZLE",450,496,108,Ink,760,150);
            ModeCard(850,GameMode.Flip,new Color32(237,222,239,255));
            ModeCard(1152,GameMode.Puzzle,new Color32(221,235,208,255));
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
            else Icon(card,Symbol.PuzzleFit,176,115,92,Ink);
            var heading=Label(card,title,500,115,58,Ink,420,80);heading.alignment=TextAlignmentOptions.Left;
            Icon(card,Symbol.Forward,771,115,32,Ink);
        }

        public void Play()
        {
            NewPage();pageTemplate=game.Mode+" UI";applyPage=true;
            Circle(page,Symbol.Pause,90,105,112,game.Pause);
            Label(page,"LEVEL "+game.Level,450,105,52,Ink,380,90);
            Circle(page,Symbol.Help,810,105,112,game.Tutorial);
            Button(page,"UNDO",166,1500,252,112,Slate,game.Undo,Symbol.Undo,true,36);
            Button(page,"HINT",450,1500,252,112,Slate,game.Hint,Symbol.Hint,true,36);
            Button(page,"RESTART",734,1500,252,112,Slate,game.RequestRestart,Symbol.Restart,true,34);

            var limits=Stretch("Round limits",page);
            clockFace=Box(limits,328,187,208,66,ClockPaper,30);
            Icon(limits,Symbol.Clock,267,187,31,Ink);
            clockLabel=Label(limits,"",350,187,41,Ink,134,63);
            clockLabel.gameObject.name="Countdown";
            clockLabel.enableWordWrapping=false;
            movesFace=Box(limits,563,187,224,66,Slate,30);
            movesLabel=Label(limits,"",563,187,39,Ink,210,63);
            movesLabel.gameObject.name="Moves remaining";
            movesLabel.enableWordWrapping=false;
            Stats();
        }
        public void Stats()
        {
            if(!clockLabel||!movesLabel)return;
            int time=Mathf.CeilToInt(game.Remaining);
            if(displayedClock!=time)
            {
                int previous=displayedClock;
                displayedClock=time;
                if(previous<0||(previous<=10)!=(time<=10))
                {
                    clockLabel.color=time<=10?WarningInk:Ink;
                    clockFace.color=clockFace.bottom=time<=10?WarningPaper:ClockPaper;
                }
                clockLabel.SetText(time%60<10?"{0}:0{1}":"{0}:{1}",time/60,time%60);
            }
            int moves=game.MovesRemaining;
            if(displayedMoves!=moves)
            {
                int previous=displayedMoves;
                displayedMoves=moves;
                if(previous<0||(previous<=2)!=(moves<=2))
                {
                    movesLabel.color=moves<=2?WarningInk:Ink;
                    movesFace.color=movesFace.bottom=moves<=2?WarningPaper:Slate;
                }
                movesLabel.SetText(GameText.MovesFormat,moves);
            }
        }
        private void Modal(string title,float height=900)
        {
            CloseOverlay();overlayTemplate=title;applyOverlay=true;overlay=Stretch("Modal overlay",root);Box(overlay,450,800,3000,5000,new Color(.22f,.32f,.25f,.28f),0).raycastTarget=true;
            float panelWidth=title=="SETTINGS"?756:710;
            modal=Stretch("Modal content",overlay);Box(modal,450,800+12,panelWidth,height,new Color32(164,181,155,255),60);
            Box(modal,450,800,panelWidth,height,Paper,60);
            Box(modal,450,800-height*.5f+80,panelWidth-44,128,new Color32(235,242,225,255),40);
            var heading=Label(modal,title,430,800-height*.5f+80,70,Gold,panelWidth-138,110);
            heading.enableWordWrapping=false;heading.enableAutoSizing=true;heading.fontSizeMin=40;heading.fontSizeMax=70;
            Button(modal,"",450+panelWidth*.5f-31,800-height*.5f+32,110,110,new Color32(249,221,203,255),game.ClosePanel,Symbol.Close,radius:55);
            if(!game.ReducedMotion){var content=modal;var fade=content.gameObject.AddComponent<CanvasGroup>();fade.alpha=0;motion.Animate(content,.20f,t=>fade.alpha=t);}
        }
        public bool HasMosaicPrint=>printCard;
        public void RelayoutResult(){LayoutBloom();LayoutPrint();}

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
            Button(modal,"RESTART",450,768,622,136,Slate,game.RequestRestart,Symbol.Restart);
            Button(modal,"MENU",450,936,622,136,Slate,()=>Navigate(game.Menu),Symbol.Home);
            Circle(modal,Symbol.Music,282,1135,124,()=>{game.Audio.SetMusic(!game.Audio.MusicEnabled);});
            Circle(modal,Symbol.Sound,450,1135,124,()=>{game.Audio.SetSound(!game.Audio.SoundEnabled);});
            Circle(modal,Symbol.Vibrate,618,1135,124,()=>{game.Audio.SetVibration(!game.Audio.Vibration);});
        }
        public void Settings()
        {
            Modal("SETTINGS",686);
            SettingRow("MUSIC",695,Symbol.Music,game.Audio.MusicEnabled,()=>{game.Audio.SetMusic(!game.Audio.MusicEnabled);Settings();});
            SettingRow("SOUND",850,Symbol.Sound,game.Audio.SoundEnabled,()=>{game.Audio.SetSound(!game.Audio.SoundEnabled);Settings();});
            SettingRow("VIBRATION",1005,Symbol.Vibrate,game.Audio.Vibration,()=>{game.Audio.SetVibration(!game.Audio.Vibration);Settings();});
        }
        private void SettingRow(string title,float y,Symbol symbol,bool value,UnityAction action)
        {
            Button(modal,"",450,y,666,128,new Color32(238,243,230,255),action);
            Box(modal,181,y,88,88,Slate,25);Icon(modal,symbol,181,y,55,White);var label=Label(modal,title,482,y,39,White,465,80);label.alignment=TextAlignmentOptions.Left;
            Box(modal,695,y,128,70,value?new Color32(80,207,111,255):Ink,35);
            Box(modal,value?722:668,y,58,58,White,29);
        }
        public void Defeat(RoundFailure reason)
        {
            Modal(reason==RoundFailure.TimeUp?"TIME UP":"OUT OF MOVES",590);
            Button(modal,"TRY AGAIN",450,805,622,126,Gold,game.Restart,Symbol.Restart,textSize:44);
            Button(modal,"MENU",450,966,622,126,Slate,()=>Navigate(game.Menu),Symbol.Home,textSize:44);
            var flower=GardenArt(Rect("Resting blossom",modal,450,682,105,104),GardenArtGraphic.Artwork.Retry);
            if(Application.isPlaying&&!game.ReducedMotion)
            {
                flower.Reveal(0);
                motion.Animate(flower,tuning.failureWiltSeconds,flower.Reveal,delay:.12f);
            }
        }

        public void GardenFinish()
        {
            NewPage();pageTemplate="Garden finish UI";applyPage=true;
            Label(page,"LEVEL "+game.Level,450,105,52,Ink,420,90);
            Button(page,"MENU",224,1480,320,120,Slate,()=>Navigate(game.Menu),Symbol.Home,true,40);
            Button(page,game.DemoComplete?"LEVELS":"NEXT",625,1480,390,120,Gold,()=>Navigate(game.ContinueFromVictory),game.DemoComplete?Symbol.Home:Symbol.Play,true,42);
            var caption=Rect("Victory banner",page,450,190,708,84);
            Box(caption,450,42,542,84,new Color32(237,242,220,255),40);
            Label(caption,"LEVEL COMPLETE",450,42,44,Ink,510,82);
            var sprigs=GardenArt(Stretch("Botanical sprigs",caption),GardenArtGraphic.Artwork.Victory);
            if(Application.isPlaying&&!game.ReducedMotion)
            {
                sprigs.Reveal(0);
                var group=caption.gameObject.AddComponent<CanvasGroup>();
                group.alpha=0;
                motion.Animate(caption,.47f,t=>
                {
                    group.alpha=Mathf.SmoothStep(0,1,t);
                    sprigs.Reveal(t);
                },delay:.19f);
            }
        }

        public void ShowFlipBloom(Cell[] finalCells)
        {
            if(!tuning.inlayAtlas||finalCells==null||finalCells.Length==0)return;
            bloomCells=finalCells;
            var layer=Stretch("Flip blossom",page);
            flipStem=GardenArt(Stretch("Stem from the final stamp",layer),GardenArtGraphic.Artwork.Stem);
            flipBloom=Rect("Flower transfer",layer,450,800,400,400);
            flipBloom.anchorMin=flipBloom.anchorMax=new Vector2(.5f,.5f);
            var art=flipBloom.gameObject.AddComponent<RawImage>();
            art.texture=tuning.inlayAtlas;
            art.uvRect=GameTuning.SymbolRegion(3);
            art.raycastTarget=false;
            LayoutBloom();

            if(game.ReducedMotion)return;
            art.color=new Color(1,1,1,0);
            flipStem.Reveal(0);
            var bloom=flipBloom;
            var stem=flipStem;
            motion.Animate(art,tuning.flipBloomSeconds,t=>
            {
                stem.Reveal(Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.68f,t)));
                float flowering=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,1,t));
                art.color=new Color(1,1,1,flowering);
                bloom.localScale=Vector3.one*Mathf.Lerp(.68f,1,flowering);
            },delay:tuning.flipTurnSeconds+.11f);
        }

        private void LayoutBloom()
        {
            if(!flipBloom||!flipStem||bloomCells==null)return;
            var centers=new Vector2[bloomCells.Length];
            int baseIndex=0,budIndex=0;
            for(int i=0;i<bloomCells.Length;i++)
            {
                var cell=bloomCells[i];
                centers[i]=LocalPoint(game.Camera.WorldToScreenPoint(game.View.Center(cell)),root);
                if(cell.Y>bloomCells[baseIndex].Y)baseIndex=i;
                if(cell.Y<bloomCells[budIndex].Y)budIndex=i;
            }
            if(budIndex==baseIndex&&centers.Length>1)budIndex=centers.Length-1;

            // Follow shared edges between the actual cells closed by the last stamp.
            var parent=new int[bloomCells.Length];
            for(int i=0;i<parent.Length;i++)parent[i]=-1;
            parent[baseIndex]=baseIndex;
            var pending=new Queue<int>();
            pending.Enqueue(baseIndex);
            while(pending.Count>0)
            {
                int current=pending.Dequeue();
                for(int i=0;i<parent.Length;i++)
                {
                    int dx=bloomCells[i].X-bloomCells[current].X;
                    int dy=bloomCells[i].Y-bloomCells[current].Y;
                    if(parent[i]>=0||Mathf.Abs(dx)+Mathf.Abs(dy)!=1)continue;
                    parent[i]=current;
                    pending.Enqueue(i);
                }
            }
            var world=game.View.BoardCenter;
            float unit=Mathf.Abs(LocalPoint(game.Camera.WorldToScreenPoint(world+Vector3.right*game.View.Pitch),root).x-
                LocalPoint(game.Camera.WorldToScreenPoint(world),root).x);

            var route=new List<Vector2>();
            var onStem=new HashSet<int>();
            int at=budIndex;
            while(at>=0&&at!=baseIndex)
            {
                route.Add(centers[at]);
                onStem.Add(at);
                at=parent[at];
            }
            route.Add(centers[baseIndex]);
            route.Add(centers[baseIndex]+Vector2.down*(unit*.34f));
            route.Reverse();
            onStem.Add(baseIndex);

            var shoots=new List<Vector2>();
            for(int i=0;i<parent.Length;i++)
            {
                if(onStem.Contains(i)||parent[i]<0)continue;
                shoots.Add(centers[parent[i]]);
                shoots.Add(centers[i]);
            }
            flipBloom.sizeDelta=Vector2.one*Mathf.Clamp(unit*1.38f,106,202);
            flipBloom.anchoredPosition=centers[budIndex];
            flipStem.ShowStem(route.ToArray(),shoots.ToArray(),unit);
        }

        public void ShowMosaicPrint(PuzzleModel puzzle,int level)
        {
            if(!tuning.inlayAtlas||tuning.plates==null||level>tuning.plates.Length)return;
            printCard=Rect("Mosaic print",page,450,800,680,680);
            printCard.anchorMin=printCard.anchorMax=new Vector2(.5f,.5f);
            var shadow=Box(printCard,450,0,0,0,new Color32(202,199,169,255),42);
            var paper=Box(printCard,450,0,0,0,new Color32(255,250,234,255),42);
            foreach(var panel in new[]{shadow.rectTransform,paper.rectTransform})
            {
                panel.anchorMin=Vector2.zero;
                panel.anchorMax=Vector2.one;
                panel.offsetMin=panel.offsetMax=Vector2.zero;
            }
            shadow.rectTransform.anchoredPosition=Vector2.down*10;

            var rim=Box(printCard,450,0,0,0,new Color32(235,222,189,255),34);
            StretchInset(rim.rectTransform,16,16);
            var inset=Box(printCard,450,0,0,0,new Color32(252,244,219,255),30);
            StretchInset(inset.rectTransform,20,20);

            var art=Stretch("Transfer from solved tiles",printCard).gameObject.AddComponent<MosaicPrintGraphic>();
            StretchInset(art.rectTransform,56,72);
            printDimensions=art.SetPuzzle(tuning,level,puzzle);
            var title=Label(printCard,tuning.plates[level-1].title,450,0,37,Muted,540,58);
            title.rectTransform.anchorMin=title.rectTransform.anchorMax=new Vector2(.5f,0);
            title.rectTransform.anchoredPosition=Vector2.up*72;
            LayoutPrint();

            var card=printCard;
            var opacity=card.gameObject.AddComponent<CanvasGroup>();
            if(game.ReducedMotion){art.CompletePrint(1);game.View.ShowPrintedMosaic(1);return;}
            opacity.alpha=0;
            float reveal=tuning.revealSeconds+.17f;
            motion.Animate(card,tuning.mosaicPrintSeconds,t=>
            {
                opacity.alpha=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.31f,1,t));
                card.localScale=Vector3.one*Mathf.Lerp(.94f,1,Motion.Cubic(t));
                art.CompletePrint(Mathf.SmoothStep(0,1,Mathf.InverseLerp(.56f,1,t)));
                game.View.ShowPrintedMosaic(t);
            },delay:reveal);
        }

        private static void StretchInset(RectTransform target,float horizontal,float vertical)
        {
            target.anchorMin=Vector2.zero;
            target.anchorMax=Vector2.one;
            target.offsetMin=new Vector2(horizontal,vertical+19);
            target.offsetMax=new Vector2(-horizontal,-vertical+6);
        }

        private void LayoutPrint()
        {
            if(!printCard||!game)return;
            var board=PlayfieldMetrics.BoardRect(game.Camera);
            Vector2 areaMin=LocalPoint(board.min,root);
            Vector2 areaMax=LocalPoint(board.max,root);
            var area=areaMax-areaMin;
            float unit=Mathf.Max(1,Mathf.Min((area.x-142)/printDimensions.x,(area.y-188)/printDimensions.y));
            printCard.sizeDelta=new Vector2(unit*printDimensions.x+126,unit*printDimensions.y+164);
            printCard.anchoredPosition=(areaMin+areaMax)*.5f;
        }

        private static GardenArtGraphic GardenArt(RectTransform rect,GardenArtGraphic.Artwork artwork)
        {
            var graphic=rect.gameObject.AddComponent<GardenArtGraphic>();
            graphic.Configure(artwork);
            return graphic;
        }

        public void ShowHint(Piece piece,Cell origin,int slot)
        {
            if(!hintArt)hintArt=GardenArt(Stretch("Hint overlay",root),GardenArtGraphic.Artwork.Hint);
            hintArt.transform.SetAsLastSibling();
            hintArt.gameObject.SetActive(true);
            var targets=HintCells(piece,origin,hintArt.rectTransform);
            var marker=default(Rect);
            var item=game.View.Tray(slot);
            if(item)
            {
                var center=item.position;
                float x=(piece.Width*.5f+.19f)*game.View.TrayScale;
                float z=(piece.Height*.5f+.37f)*game.View.TrayScale;
                var a=LocalPoint(game.Camera.WorldToScreenPoint(center+new Vector3(-x,0,-z)),hintArt.rectTransform);
                var b=LocalPoint(game.Camera.WorldToScreenPoint(center+new Vector3(x,0,z)),hintArt.rectTransform);
                marker=RectFromPoints(a,b);
            }
            hintArt.ShowHint(targets,marker);
        }

        private Rect[] HintCells(Piece piece,Cell origin,RectTransform layer)
        {
            var targets=new Rect[piece.Cells.Length];
            for(int i=0;i<targets.Length;i++)
            {
                var center=game.View.Center(origin+piece.Cells[i])+Vector3.up*game.View.Pitch*.12f;
                float half=game.View.Pitch*.38f;
                var a=LocalPoint(game.Camera.WorldToScreenPoint(center+new Vector3(-half,0,-half)),layer);
                var b=LocalPoint(game.Camera.WorldToScreenPoint(center+new Vector3(half,0,half)),layer);
                targets[i]=RectFromPoints(a,b);
            }
            return targets;
        }

        public void ShowRecovery(Piece piece,Cell origin)
        {
            if(!recoveryArt)recoveryArt=GardenArt(Stretch("Mosaic recovery highlight",page),GardenArtGraphic.Artwork.Recovery);
            recoveryArt.gameObject.SetActive(true);
            recoveryArt.ShowHint(HintCells(piece,origin,recoveryArt.rectTransform),default);
            ShowCoach("Move the marked piece",true);
        }

        public void ClearRecovery()
        {
            if(!recoveryArt||!recoveryArt.gameObject.activeSelf)return;
            recoveryArt.gameObject.SetActive(false);
            if(coach)
            {
                motion.Cancel(coach);
                coach.gameObject.SetActive(false);
            }
        }

        public void UndoNotice(string message)=>ShowCoach(message,false);

        private void ShowCoach(string message,bool persistent)
        {
            if(!coach)
            {
                coach=Label(page,message,450,248,32,WarningInk,690,51);
                coach.gameObject.name="Move feedback";
            }
            motion.Cancel(coach);
            coach.gameObject.SetActive(true);
            coach.text=GameText.Display(message);
            coach.alpha=1;
            if(persistent)return;
            var label=coach;
            motion.Animate(label,.25f,t=>label.alpha=1-t,()=>
            {
                if(recoveryArt&&recoveryArt.gameObject.activeInHierarchy)
                    ShowCoach("Move the marked piece",true);
                else label.gameObject.SetActive(false);
            },delay:2.1f);
        }

        public void HideHintSource(){if(hintArt)hintArt.HideSource();}
        public void ClearHint(){if(hintArt)hintArt.gameObject.SetActive(false);}

        private Vector2 LocalPoint(Vector2 screen,RectTransform target)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(target,screen,game.Camera,out var point);
            return point;
        }

        private static Rect RectFromPoints(Vector2 a,Vector2 b)
        {
            var min=Vector2.Min(a,b);
            var max=Vector2.Max(a,b);
            return UnityEngine.Rect.MinMaxRect(min.x,min.y,max.x,max.y);
        }

        public void Levels(GameMode mode)
        {
            Modal(ModeLabel(mode)+" LEVELS",1010);

            for(int i=1;i<=DemoProgression.LevelCount;i++)
            {
                int level=i;
                var row=Button(modal,"LEVEL "+i,450,565+(i-1)*140,622,112,i==game.LevelFor(mode)?Gold:Slate,()=>Navigate(()=>game.ChooseLevel(mode,level)),textSize:43);
                var check=Icon(row,Symbol.Check,688,56,39,Ink);
                check.gameObject.name="Completed check";
                check.gameObject.SetActive(game.IsCompleted(mode,i));
            }
        }
        public void RestartConfirm(bool paused=false)
        {
            Modal("RESTART LEVEL?",510);
            Label(modal,"Start this level from the beginning?",450,725,36,Ink,608,105);
            Button(modal,paused?"CANCEL":"KEEP PLAYING",450,859,622,106,Gold,game.ClosePanel,textSize:42);
            Button(modal,"RESTART",450,983,622,106,Slate,game.Restart,Symbol.Restart,textSize:42);
        }

        public void FirstSteps(GameMode mode,int level)
        {
            bool mosaic=mode==GameMode.Puzzle;
            bool twoStamps=!mosaic&&level==3;
            Modal(mosaic?"FIT THE PIECES":twoStamps?"TWO STAMPS":"CLOSE EVERY FLOWER",870);
            overlayTemplate=mosaic?"Mosaic first steps":twoStamps?"Flip two stamps":"Flip first steps";

            if(mosaic)
            {
                Label(modal,"Tap a piece to turn it.",450,643,43,Ink,610,90);
                for(int i=0;i<5;i++)
                {
                    Box(modal,298+i*76,747,70,66,i<3?new Color32(233,184,92,255):Slate,12);
                    Box(modal,298+i*76,846,70,66,new Color32(216,133,105,255),12);
                }
                Label(modal,"Leave room for the long piece.\nIf you get stuck, Hint marks a piece to move.",450,995,36,Ink,610,138);
            }
            else if(twoStamps)
            {
                Label(modal,"Try either stamp. Look at the preview\nbefore you drop.",450,694,41,Ink,600,125);
                LevelFactory.Flip(3,out _,out var stamps);
                for(int i=0;i<stamps.Length;i++)
                {
                    var piece=stamps[i];
                    foreach(var cell in piece.Cells)
                        Box(modal,285+i*300+cell.X*56,823+cell.Y*56,51,51,game.View.Paint(piece.Color),10);
                }
                Label(modal,"One drop still uses one move.",450,1010,39,Muted,620,88);
            }
            else
            {
                Label(modal,"Every tile under the stamp flips.",450,629,41,Ink,610,90);
                FlipExample(747,3,4);
                FlipExample(868,4,3);
                Label(modal,"Drag the stamp to start the clock.",450,999,39,Muted,620,88);
            }
            Button(modal,"GOT IT",450,1130,444,106,Gold,game.ClosePanel,Symbol.Check,textSize:44);
        }

        private void FlipExample(int y,int before,int after)
        {
            TransferIcon(before,322,y);
            Icon(modal,Symbol.Forward,450,y,38,Ink);
            TransferIcon(after,578,y);
        }

        private void TransferIcon(int symbol,int x,int y)
        {
            Box(modal,x,y,107,102,symbol==3?ClockPaper:Slate,25);
            var icon=Rect("Flip example tile",modal,x,y,88,88).gameObject.AddComponent<RawImage>();
            icon.texture=tuning.inlayAtlas;
            icon.uvRect=GameTuning.SymbolRegion(symbol);
            icon.raycastTarget=false;
        }

        public void Tutorial(GameMode? mode)
        {
            Modal("HOW TO PLAY",810);
            overlayTemplate=mode.HasValue?"Help "+mode.Value:"Help overview";
            string goal;
            if(mode==GameMode.Puzzle)goal="Drag pieces to fill the shape.\nTap a tray piece to rotate it.";
            else if(mode==GameMode.Flip)goal="Close every flower.\nA stamp flips every tile it covers.";
            else goal="Flip: close every flower.\nMosaic: fit the pieces into the shape.";
            Label(modal,goal,450,653,41,Ink,605,145);
            Label(modal,"Finish before time or moves run out.\nEach valid drop costs one move.\nUndo keeps spent moves.",450,857,39,Muted,605,207);
            Button(modal,"GOT IT",450,1082,444,108,Gold,game.ClosePanel,Symbol.Check,textSize:44);
        }

        private static void Dispose(UnityEngine.Object value){if(Application.isPlaying)Destroy(value);else DestroyImmediate(value);}
        private void OnDestroy(){if(inkMaterial)Dispose(inkMaterial);if(outlinedMaterial)Dispose(outlinedMaterial);}
    }
}
