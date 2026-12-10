using System;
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
        private GardenArtGraphic hintArt,recoveryArt,guide,trayReturnArt;
        private FlipBloomGraphic flipBloom;
        private MosaicFlourishGraphic mosaicFlourish;
        private TextMeshProUGUI coach;
        private bool coachShowsHintBudget;
        private Cell[] bloomCells;
        private RectTransform endCardContent;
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
            LayoutBloom();
            LayoutEndCard();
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
            if(mosaicFlourish)motion.Cancel(mosaicFlourish);
            if(page)
            {
                page.gameObject.SetActive(false);
                Dispose(page.gameObject);
            }
            coach=null;
            coachShowsHintBudget=false;
            recoveryArt=guide=trayReturnArt=null;
            flipBloom=null;
            mosaicFlourish=null;
            bloomCells=null;
            page=Stretch("Page",root);
            clockLabel=movesLabel=null;
            clockFace=movesFace=null;
            displayedClock=displayedMoves=-1;
        }
        public void Play()
        {
            NewPage();pageTemplate=game.Mode+" UI";applyPage=true;
            Circle(page,Symbol.Pause,90,105,112,game.Pause);
            Label(page,"LEVEL "+game.Level,450,105,52,Ink,380,90);
            Circle(page,Symbol.Help,810,105,112,game.Tutorial);
            float actionY=game.PlayableConfig.ShowBottomCta?1436:1500;
            Button(page,"UNDO",166,actionY,252,112,Slate,game.Undo,Symbol.Undo,true,36);
            Button(page,"HINT",450,actionY,252,112,Slate,game.Hint,Symbol.Hint,true,36);
            Button(page,"RESTART",734,actionY,252,112,Slate,game.RequestRestart,Symbol.Restart,true,34);

            if(game.PlayableConfig.ShowBottomCta)BottomCta(page);
            if(!game.HasMoveLimit)return;
            var limits=Stretch("Round limits",page);
            clockFace=Box(limits,328,187,208,66,ClockPaper,30);
            var clockIcon=Icon(limits,Symbol.Clock,267,187,31,Ink);
            clockLabel=Label(limits,"",350,187,41,Ink,134,63);
            clockLabel.gameObject.name="Countdown";
            clockLabel.enableWordWrapping=false;
            bool showClock=!game.IsTeachingLevel;
            clockFace.gameObject.SetActive(showClock);
            clockIcon.gameObject.SetActive(showClock);
            clockLabel.gameObject.SetActive(showClock);
            float movesX=showClock?563:450;
            movesFace=Box(limits,movesX,187,224,66,Slate,30);
            movesLabel=Label(limits,"",movesX,187,39,Ink,210,63);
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
        private void Modal(string title,float height=900,bool closable=true)
        {
            CloseOverlay();overlayTemplate=title;applyOverlay=true;overlay=Stretch("Modal overlay",root);Box(overlay,450,800,3000,5000,new Color(.22f,.32f,.25f,.28f),0).raycastTarget=true;
            float panelWidth=title=="SETTINGS"?756:710;
            modal=Stretch("Modal content",overlay);Box(modal,450,800+12,panelWidth,height,new Color32(164,181,155,255),60);
            Box(modal,450,800,panelWidth,height,Paper,60);
            Box(modal,450,800-height*.5f+80,panelWidth-44,128,new Color32(235,242,225,255),40);
            var heading=Label(modal,title,430,800-height*.5f+80,70,Gold,panelWidth-138,110);
            heading.enableWordWrapping=false;heading.enableAutoSizing=true;heading.fontSizeMin=40;heading.fontSizeMax=70;
            Button(modal,"",450+panelWidth*.5f-31,800-height*.5f+32,110,110,new Color32(249,221,203,255),game.ClosePanel,Symbol.Close,radius:55).gameObject.SetActive(closable);
            if(!game.ReducedMotion){var content=modal;var fade=content.gameObject.AddComponent<CanvasGroup>();fade.alpha=0;motion.Animate(content,.20f,t=>fade.alpha=t);}
        }
        public void RelayoutResult()
        {
            LayoutBloom();
            if(!mosaicFlourish)return;
            motion.Cancel(mosaicFlourish);
            mosaicFlourish.gameObject.SetActive(false);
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
            overlay=modal=endCardContent=null;
        }
        public void Pause()
        {
            Modal("PAUSED");Button(modal,"RESUME",450,600,622,136,Gold,game.Resume,Symbol.Play);
            Button(modal,"RESTART",450,768,622,136,Slate,game.RequestRestart,Symbol.Restart);
            Button(modal,"SETTINGS",450,936,622,136,Slate,game.Settings);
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
            Modal(reason==RoundFailure.TimeUp?"TIME UP":"OUT OF MOVES",590,closable:false);
            Button(modal,"TRY AGAIN",450,805,622,126,Gold,game.Restart,Symbol.Restart,textSize:44);
            var flower=GardenArt(Rect("Resting blossom",modal,450,682,105,104),GardenArtGraphic.Artwork.Retry);
            if(Application.isPlaying&&!game.ReducedMotion)
            {
                flower.Reveal(0);
                motion.Animate(flower,tuning.failureWiltSeconds,flower.Reveal,delay:.12f);
            }
        }

        public void GardenFinish()
        {
            NewPage();
            Label(page,"LEVEL "+game.Level,450,105,52,Ink,420,90);
            Button(page,"NEXT",450,1480,390,120,Gold,()=>Navigate(game.NextLevel),Symbol.Play,true,42);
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
                },delay:game.Mode==GameMode.Flip
                    ?tuning.flipTurnSeconds+tuning.flipBloomSeconds*.51f
                    :BoardView.MosaicSeatSeconds+tuning.mosaicBloomSeconds*.61f);
            }
        }

        public void EndCard()
        {
            NewPage();
            applyPage=false;
            overlay=Stretch("Playable end card",root);
            var dim=Stretch("End card dimmer",overlay).gameObject.AddComponent<Image>();
            dim.color=new Color(10/255f,7/255f,34/255f,.72f);

            endCardContent=Rect("End card artwork",overlay,450,800,900,960);
            endCardContent.anchorMin=endCardContent.anchorMax=new Vector2(.5f,.5f);
            endCardContent.anchoredPosition=Vector2.zero;
            var config=game.PlayableConfig;
            PlayableImage(endCardContent,"Logo",config.LogPic,450,245,775,402);
            var title=Label(endCardContent,config.EndCardTitle,450,520,64,Color.white,800,164);
            title.enableAutoSizing=true;
            title.fontSizeMin=30;
            title.fontSizeMax=64;
            if(config.DownloadHintPic)PlayableImage(endCardContent,"Download hint",config.DownloadHintPic,450,690,560,114);
            BottomCta(overlay);

            if(!game.ReducedMotion)
                motion.Animate(endCardContent,.32f,t=>ScaleEndCard(Motion.Back(t)));
            LayoutEndCard();
        }

        private void LayoutEndCard()=>ScaleEndCard(1);

        private void ScaleEndCard(float scale)
        {
            if(!endCardContent)return;
            float fit=Mathf.Min(1,root.rect.width/900,root.rect.height/1360);
            endCardContent.localScale=Vector3.one*fit*scale;
        }

        private void BottomCta(Transform parent)
        {
            var config=game.PlayableConfig;
            var bar=Rect("Bottom store CTA",parent,450,1540,540,110,true);
            if(config.IconPic)
                PlayableImage(bar,"Game icon",config.IconPic,292,55,102,102,game.OpenStore);
            float buttonX=config.IconPic?502:450;
            if(config.BGBUTTON)
            {
                var face=PlayableImage(bar,"Install",config.BGBUTTON,buttonX,55,270,110,game.OpenStore);
                Label(face,config.InstallText,450,60,42,new Color(1,.98f,.6f),220,68);
            }
            else Button(bar,config.InstallText,buttonX,55,260,96,Gold,game.OpenStore,textSize:40);
        }

        private RectTransform PlayableImage(Transform parent,string name,Texture2D texture,float x,float y,float width,float height,UnityAction action=null)
        {
            var rect=Rect(name,parent,x,y,width,height);
            if(!texture)return rect;
            float scale=Mathf.Min(width/texture.width,height/texture.height);
            rect.sizeDelta=new Vector2(texture.width,texture.height)*scale;
            var image=rect.gameObject.AddComponent<RawImage>();
            image.texture=texture;
            image.raycastTarget=action!=null;
            if(action!=null)
            {
                var button=rect.gameObject.AddComponent<Button>();
                button.targetGraphic=image;
                button.onClick.AddListener(action);
            }
            return rect;
        }

        public void ShowFlipBloom(Cell[] finalCells)
        {
            if(finalCells==null||finalCells.Length==0)return;
            bloomCells=finalCells;
            flipBloom=Stretch("Flip celebration",page).gameObject.AddComponent<FlipBloomGraphic>();
            flipBloom.raycastTarget=false;
            LayoutBloom();

            if(game.ReducedMotion||!Application.isPlaying)return;
            flipBloom.Reveal(0);
            motion.Animate(flipBloom,tuning.flipBloomSeconds,flipBloom.Reveal,delay:tuning.flipTurnSeconds*.80f);
        }

        private void LayoutBloom()
        {
            if(!flipBloom||bloomCells==null)return;
            var layer=flipBloom.rectTransform;
            var origin=Vector3.zero;
            foreach(var cell in bloomCells)origin+=game.View.Center(cell);
            origin/=bloomCells.Length;
            var center=game.View.BoardCenter;
            var extent=new Vector3(game.Flip.Width,0,game.Flip.Height)*game.View.Pitch*.5f;
            var area=RectFromPoints(LocalPoint(game.Camera.WorldToScreenPoint(center-extent),layer),
                LocalPoint(game.Camera.WorldToScreenPoint(center+extent),layer));
            flipBloom.Arrange(area,LocalPoint(game.Camera.WorldToScreenPoint(origin),layer));
            if(game.ReducedMotion){motion.Cancel(flipBloom);flipBloom.Reveal(1);}
        }

        public void ShowMosaicFlourish(PuzzleModel puzzle)
        {
            if(!Application.isPlaying||puzzle.Target.Count==0)return;
            if(game.ReducedMotion)
            {
                game.Audio.Sfx("jingles_PIZZI01",1,.57f);
                return;
            }
            var view=game.View;
            int plate=tuning.PlateIndex(game.Level);
            Cell anchor=default;
            Vector2 flowerOffset=default;
            bool found=false;
            foreach(var spot in MosaicFlourishGraphic.FlowerSpots(plate))
            {
                if(!view.TryMosaicAnchor(spot,out anchor,out flowerOffset))continue;
                found=true;
                break;
            }
            if(!found)
            {
                flowerOffset=Vector2.zero;
                var center=Vector3.zero;
                foreach(var cell in puzzle.Target)center+=view.Center(cell);
                center=center/puzzle.Target.Count+Vector3.forward*view.Pitch*.32f;
                float closest=float.MaxValue;
                foreach(var cell in puzzle.Target)
                {
                    float distance=(view.Center(cell)-center).sqrMagnitude;
                    if(distance>=closest)continue;
                    closest=distance;
                    anchor=cell;
                }
            }
            var layer=Stretch("Mosaic blossom",page);
            var art=layer.gameObject.AddComponent<MosaicFlourishGraphic>();
            mosaicFlourish=art;
            var route=view.MosaicRoute(anchor);
            var trail=new Vector2[route.Length+1];
            for(int i=0;i<route.Length;i++)
                trail[i]=Project(view.MosaicSurface(route[i],Vector2.zero));
            var flower=Project(view.MosaicSurface(anchor,flowerOffset));
            trail[trail.Length-1]=flower;
            float tilePitch=Vector2.Distance(Project(view.Center(anchor)),Project(view.Center(anchor)+Vector3.right*view.Pitch));
            art.Arrange(trail,flower,tilePitch,plate);
            bool chimed=false;
            motion.Animate(art,tuning.mosaicBloomSeconds,t=>
            {
                art.Reveal(t);
                if(chimed||t<.39f)return;
                chimed=true;
                game.Audio.Sfx("jingles_PIZZI01",1,.57f);
            },
                ()=>art.gameObject.SetActive(false),delay:BoardView.MosaicSeatSeconds);

            Vector2 Project(Vector3 world)=>LocalPoint(game.Camera.WorldToScreenPoint(world),layer);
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

        public void ShowPlacementGuide(Piece piece,int slot,Cell origin,bool rotate)
        {
            var art=GuideArt();
            var layer=art.rectTransform;
            var tray=game.View.transform.TransformPoint(game.View.TrayCenter(slot));
            var source=LocalPoint(game.Camera.WorldToScreenPoint(tray),layer);
            var target=(Vector2)game.Camera.WorldToScreenPoint(game.View.PieceCenter(piece,origin));
            var drop=LocalPoint(target-Vector2.up*game.DragLiftPixels,layer);
            art.ShowGesture(source,drop,rotate?null:HintCells(piece,origin,layer),rotate,game.ReducedMotion);
        }

        public void ShowReturnGuide(Piece piece,Cell origin)
        {
            var art=GuideArt();
            var layer=art.rectTransform;
            var source=LocalPoint(game.Camera.WorldToScreenPoint(game.View.PieceCenter(piece,origin)),layer);
            var tray=PlayfieldMetrics.TrayReturnHighlight(game.Camera);
            var destination=LocalPoint(tray.center,layer);
            art.ShowGesture(source,destination,new[]{new Rect(destination-new Vector2(82,40),new Vector2(164,80))},false,game.ReducedMotion);
        }

        private GardenArtGraphic GuideArt()
        {
            if(!guide)guide=GardenArt(Stretch("Gesture guide",page),GardenArtGraphic.Artwork.Gesture);
            guide.gameObject.SetActive(true);
            return guide;
        }

        public void SetGuideVisible(bool visible){if(guide)guide.gameObject.SetActive(visible&&guide.HasGesture);}
        public void ClearGuide(){if(guide)guide.ClearGesture();}

        public void ShowTrayReturnCue(bool visible,bool ready)
        {
            if(!visible)
            {
                if(trayReturnArt)trayReturnArt.gameObject.SetActive(false);
                return;
            }
            if(!trayReturnArt)
            {
                trayReturnArt=GardenArt(Stretch("Return area",page),GardenArtGraphic.Artwork.TrayReturn);
                trayReturnArt.gameObject.SetActive(false);
            }
            if(!trayReturnArt.gameObject.activeSelf)
            {
                var area=PlayfieldMetrics.TrayReturnHighlight(game.Camera);
                var layer=trayReturnArt.rectTransform;
                trayReturnArt.SetReturnArea(RectFromPoints(LocalPoint(area.min,layer),LocalPoint(area.max,layer)));
                trayReturnArt.gameObject.SetActive(true);
            }
            trayReturnArt.SetReturnReady(ready);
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

        public void MoveNotice(string message)=>ShowCoach(message,false);

        public void HintBudgetNotice(int available,int required)
        {
            ShowCoach(string.Format(GameText.HintBudgetFormat,available,required),false);
            coachShowsHintBudget=true;
        }

        public void ClearHintBudgetNotice()
        {
            if(!coachShowsHintBudget||!coach)return;
            coachShowsHintBudget=false;
            motion.Cancel(coach);
            coach.gameObject.SetActive(false);
        }

        private void ShowCoach(string message,bool persistent)
        {
            coachShowsHintBudget=false;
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

        public void RestartConfirm(bool paused=false)
        {
            Modal("RESTART LEVEL?",510);
            Label(modal,"Start this level from the beginning?",450,725,36,Ink,608,105);
            Button(modal,paused?"CANCEL":"KEEP PLAYING",450,859,622,106,Gold,game.ClosePanel,textSize:42);
            Button(modal,"RESTART",450,983,622,106,Slate,game.Restart,Symbol.Restart,textSize:42);
        }

        private static void Dispose(UnityEngine.Object value){if(Application.isPlaying)Destroy(value);else DestroyImmediate(value);}
        private void OnDestroy(){if(inkMaterial)Dispose(inkMaterial);if(outlinedMaterial)Dispose(outlinedMaterial);}
    }
}
