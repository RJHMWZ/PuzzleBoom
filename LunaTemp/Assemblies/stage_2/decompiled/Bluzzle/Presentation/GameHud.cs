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
		public static readonly Color Gold = new Color32(249, 204, 110, byte.MaxValue);

		public static readonly Color White = new Color32(41, 72, 62, byte.MaxValue);

		public static readonly Color Muted = new Color32(83, 104, 92, byte.MaxValue);

		public static readonly Color Slate = new Color32(222, 234, 215, byte.MaxValue);

		public static readonly Color Ink = new Color32(41, 72, 62, byte.MaxValue);

		public static readonly Color Paper = new Color32(byte.MaxValue, 253, 247, byte.MaxValue);

		private BluzzleSession game;

		private Motion motion;

		private GameTuning tuning;

		private RectTransform root;

		private RectTransform page;

		private RectTransform overlay;

		private RectTransform modal;

		private TextMeshProUGUI clockLabel;

		private TextMeshProUGUI movesLabel;

		private SoftGraphic clockFace;

		private SoftGraphic movesFace;

		private static readonly Color ClockPaper = new Color32(251, 240, 214, byte.MaxValue);

		private static readonly Color WarningPaper = new Color32(250, 225, 200, byte.MaxValue);

		private static readonly Color WarningInk = new Color32(132, 61, 36, byte.MaxValue);

		private int displayedClock = -1;

		private int displayedMoves = -1;

		private Material inkMaterial;

		private Material outlinedMaterial;

		private CanvasScaler scaler;

		private string pageTemplate;

		private string overlayTemplate;

		private bool applyPage;

		private bool applyOverlay;

		private FlowerTransitionGraphic transition;

		private GardenArtGraphic hintArt;

		private GardenArtGraphic recoveryArt;

		private GardenArtGraphic guide;

		private GardenArtGraphic trayReturnArt;

		private FlipBloomGraphic flipBloom;

		private MosaicFlourishGraphic mosaicFlourish;

		private TextMeshProUGUI coach;

		private bool coachShowsHintBudget;

		private Cell[] bloomCells;

		private RectTransform levelPicker;

		private Rect lastSafeArea;

		private Vector2Int lastScreenSize;

		public bool IsTransitioning => (bool)transition && transition.gameObject.activeSelf;

		private void LateUpdate()
		{
			if ((bool)game && (bool)game.Presentation)
			{
				if (applyPage)
				{
					game.Presentation.Apply(pageTemplate, page);
					applyPage = false;
				}
				if (applyOverlay)
				{
					game.Presentation.Apply(overlayTemplate, overlay);
					applyOverlay = false;
				}
			}
		}

		public void Initialize(BluzzleSession session, GameTuning config, Motion animator, Camera camera)
		{
			game = session;
			tuning = config;
			motion = animator;
			outlinedMaterial = new Material(tuning.font.material);
			outlinedMaterial.SetFloat("_OutlineWidth", 0f);
			outlinedMaterial.DisableKeyword("OUTLINE_ON");
			outlinedMaterial.DisableKeyword("UNDERLAY_ON");
			inkMaterial = new Material(outlinedMaterial);
			Canvas canvas = base.gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			canvas.worldCamera = camera;
			canvas.planeDistance = 0.5f;
			canvas.sortingOrder = 100;
			scaler = base.gameObject.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(900f, 1600f);
			base.gameObject.AddComponent<GraphicRaycaster>();
			root = Stretch("Safe area", base.transform);
			ApplySafeArea();
		}

		public void Navigate(Action changeScreen)
		{
			if (IsTransitioning)
			{
				return;
			}
			if (game.ReducedMotion || !Application.isPlaying)
			{
				changeScreen();
				return;
			}
			game.CancelPointerForNavigation();
			if (!transition)
			{
				transition = Stretch("Flower transition", base.transform).gameObject.AddComponent<FlowerTransitionGraphic>();
				transition.Configure(tuning.backgroundMaterial.GetTexture("_GardenTex"));
			}
			transition.transform.SetAsLastSibling();
			transition.SetOpening(1f);
			transition.gameObject.SetActive(true);
			motion.Animate(transition, 0.34f, delegate(float t)
			{
				transition.SetOpening(1f - Mathf.SmoothStep(0f, 1f, t));
			}, delegate
			{
				try
				{
					changeScreen();
				}
				finally
				{
					motion.Animate(transition, 0.42f, delegate(float t)
					{
						transition.SetOpening(Mathf.SmoothStep(0f, 1f, t));
					}, delegate
					{
						transition.gameObject.SetActive(false);
					}, 0.08f);
				}
			});
		}

		public void ApplySafeArea()
		{
			if ((bool)root && Screen.width > 0 && Screen.height > 0)
			{
				Rect safe = PlayfieldMetrics.SafeRect(game.Camera);
				Rect viewport = game.Camera.pixelRect;
				if (safe.width <= 0f || safe.height <= 0f || safe.xMin < 0f || safe.yMin < 0f || safe.xMax > (float)Screen.width + 0.5f || safe.yMax > (float)Screen.height + 0.5f)
				{
					safe = new Rect(0f, 0f, Screen.width, Screen.height);
				}
				scaler.matchWidthOrHeight = (((float)Screen.width / (float)Screen.height > 0.5625f) ? 1 : 0);
				root.anchorMin = new Vector2((safe.xMin - viewport.xMin) / viewport.width, (safe.yMin - viewport.yMin) / viewport.height);
				root.anchorMax = new Vector2((safe.xMax - viewport.xMin) / viewport.width, (safe.yMax - viewport.yMin) / viewport.height);
				Vector2 vector2 = (root.offsetMin = (root.offsetMax = Vector2.zero));
				LayoutBloom();
				LayoutLevelPicker();
				lastSafeArea = Screen.safeArea;
				lastScreenSize = new Vector2Int(Screen.width, Screen.height);
			}
		}

		private void Update()
		{
			if (lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height || lastSafeArea != Screen.safeArea)
			{
				ApplySafeArea();
			}
		}

		private RectTransform Stretch(string title, Transform parent)
		{
			RectTransform node = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
			node.SetParent(parent, false);
			node.anchorMin = Vector2.zero;
			node.anchorMax = Vector2.one;
			Vector2 vector2 = (node.offsetMin = (node.offsetMax = Vector2.zero));
			return node;
		}

		private RectTransform Rect(string title, Transform parent, float x, float y, float width, float height, bool bottom = false)
		{
			RectTransform node = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer)).GetComponent<RectTransform>();
			node.SetParent(parent, false);
			Vector2 vector3 = (node.anchorMin = (node.anchorMax = new Vector2(0.5f, (!bottom) ? 1 : 0)));
			node.pivot = new Vector2(0.5f, 0.5f);
			node.anchoredPosition = new Vector2(x - 450f, bottom ? (1600f - y) : (0f - y));
			node.sizeDelta = new Vector2(width, height);
			return node;
		}

		private SoftGraphic Box(Transform parent, float x, float y, float width, float height, Color color, float radius = 28f, bool bottom = false)
		{
			RectTransform rect = Rect("Rounded surface", parent, x, y, width, height, bottom);
			SoftGraphic g = rect.gameObject.AddComponent<SoftGraphic>();
			g.radius = radius;
			g.color = color;
			g.bottom = color;
			g.raycastTarget = false;
			return g;
		}

		private TextMeshProUGUI Label(Transform parent, string value, float x, float y, float size, Color color, float width = 850f, float height = 130f, bool bottom = false)
		{
			TextMeshProUGUI text = Rect(value, parent, x, y, width, height, bottom).gameObject.AddComponent<TextMeshProUGUI>();
			text.font = tuning.font;
			text.fontSharedMaterial = ((color == Ink) ? inkMaterial : outlinedMaterial);
			text.text = GameText.Display(value);
			text.fontSize = size;
			text.color = ((color == Gold) ? ((Color)new Color32(141, 87, 26, byte.MaxValue)) : color);
			text.alignment = TextAlignmentOptions.Center;
			text.raycastTarget = false;
			if (size >= 48f)
			{
				text.fontStyle = FontStyles.Bold;
			}
			text.enableWordWrapping = true;
			text.overflowMode = TextOverflowModes.Overflow;
			return text;
		}

		private RectTransform Icon(Transform parent, Symbol symbol, float x, float y, float size, Color color, bool bottom = false)
		{
			RectTransform rect = Rect(symbol.ToString(), parent, x, y, size, size, bottom);
			SymbolGraphic graphic = rect.gameObject.AddComponent<SymbolGraphic>();
			graphic.symbol = symbol;
			graphic.color = color;
			graphic.raycastTarget = false;
			return rect;
		}

		private RectTransform Button(Transform parent, string title, float x, float y, float width, float height, Color color, UnityAction action, Symbol? icon = null, bool bottom = false, float textSize = 49f, float radius = -1f)
		{
			RectTransform buttonRoot = Rect(title, parent, x, y, width, height, bottom);
			if (radius < 0f)
			{
				radius = Mathf.Min(40f, height * 0.29f);
			}
			SoftGraphic shadow = Box(buttonRoot, 450f, height * 0.5f + 12f, width, height, Color.Lerp(color, new Color32(114, 135, 106, byte.MaxValue), 0.23f), radius);
			Vector2 vector3 = (shadow.rectTransform.anchorMin = (shadow.rectTransform.anchorMax = new Vector2(0.5f, 1f)));
			SoftGraphic face = Box(buttonRoot, 450f, height * 0.5f, width, height, color, radius);
			face.raycastTarget = true;
			Button button = buttonRoot.gameObject.AddComponent<Button>();
			button.targetGraphic = face;
			button.transition = Selectable.Transition.None;
			button.onClick.AddListener(delegate
			{
				game.Audio.Sfx("click_002");
				action();
			});
			ButtonFeel feel = buttonRoot.gameObject.AddComponent<ButtonFeel>();
			feel.Motion = motion;
			float iconSize = height * 0.38f;
			if (!string.IsNullOrEmpty(title))
			{
				TextMeshProUGUI label = Label(buttonRoot, title, 450f, height * 0.5f, textSize, Ink, width - 40f, height);
				if (icon.HasValue)
				{
					float textWidth = label.GetPreferredValues(label.text).x;
					float gap = Mathf.Min(25f, height * 0.18f);
					label.rectTransform.anchoredPosition += Vector2.right * ((iconSize + gap) * 0.5f);
					Icon(buttonRoot, icon.Value, 450f - (textWidth + gap) * 0.5f, height * 0.5f, iconSize, Ink);
				}
			}
			else if (icon.HasValue)
			{
				Icon(buttonRoot, icon.Value, 450f, height * 0.5f, iconSize, Ink);
			}
			return buttonRoot;
		}

		private void Circle(Transform parent, Symbol symbol, float x, float y, float size, UnityAction action)
		{
			Button(parent, "", x, y, size, size, Slate, action, symbol, false, 49f, size * 0.5f);
		}

		private void NewPage()
		{
			ClearHint();
			ClearRecovery();
			CloseOverlay(true);
			if ((bool)coach)
			{
				motion.Cancel(coach);
			}
			if ((bool)mosaicFlourish)
			{
				motion.Cancel(mosaicFlourish);
			}
			if ((bool)page)
			{
				page.gameObject.SetActive(false);
				Dispose(page.gameObject);
			}
			coach = null;
			coachShowsHintBudget = false;
			recoveryArt = (guide = (trayReturnArt = null));
			flipBloom = null;
			mosaicFlourish = null;
			bloomCells = null;
			page = Stretch("Page", root);
			clockLabel = (movesLabel = null);
			clockFace = (movesFace = null);
			displayedClock = (displayedMoves = -1);
		}

		public void Menu()
		{
			NewPage();
			pageTemplate = "Menu UI";
			applyPage = true;
			Circle(page, Symbol.Settings, 90f, 90f, 112f, game.Settings);
			Label(page, "BLUZZLE", 450f, 496f, 108f, Ink, 760f, 150f);
			ModeCard(850f, GameMode.Flip, new Color32(237, 222, 239, byte.MaxValue));
			ModeCard(1152f, GameMode.Puzzle, new Color32(221, 235, 208, byte.MaxValue));
		}

		private void TextButton(Transform parent, string title, float x, float y, float width, float height, float size, UnityAction action)
		{
			TextMeshProUGUI label = Label(parent, title, x, y, size, Muted, width, height);
			label.raycastTarget = true;
			Button button = label.gameObject.AddComponent<Button>();
			button.targetGraphic = label;
			button.transition = Selectable.Transition.None;
			button.onClick.AddListener(delegate
			{
				game.Audio.Sfx("click_002");
				action();
			});
			label.gameObject.AddComponent<ButtonFeel>().Motion = motion;
		}

		public static string ModeLabel(GameMode mode)
		{
			return (mode == GameMode.Puzzle) ? "MOSAIC" : mode.ToString().ToUpperInvariant();
		}

		private void ModeCard(float y, GameMode mode, Color color)
		{
			string title = ModeLabel(mode);
			RectTransform card = Button(page, title + " card", 450f, y, 760f, 246f, Paper, delegate
			{
				game.ShowLevels(mode);
			}, null, false, 0f, 42f);
			TextMeshProUGUI hiddenTitle = card.GetComponentInChildren<TextMeshProUGUI>();
			if ((bool)hiddenTitle)
			{
				hiddenTitle.text = "";
				hiddenTitle.gameObject.name = "Card label";
			}
			Box(card, 176f, 115f, 132f, 132f, color, 38f);
			if (mode == GameMode.Flip)
			{
				RectTransform mark = Rect("Flip porcelain motif", card, 176f, 115f, 106f, 106f);
				RawImage art = mark.gameObject.AddComponent<RawImage>();
				art.texture = tuning.inlayAtlas;
				art.uvRect = GameTuning.SymbolRegion(2);
				art.raycastTarget = false;
			}
			else
			{
				Icon(card, Symbol.PuzzleFit, 176f, 115f, 92f, Ink);
			}
			TextMeshProUGUI heading = Label(card, title, 500f, 115f, 58f, Ink, 420f, 80f);
			heading.alignment = TextAlignmentOptions.Left;
			Icon(card, Symbol.Forward, 771f, 115f, 32f, Ink);
		}

		public void Play()
		{
			NewPage();
			pageTemplate = game.Mode.ToString() + " UI";
			applyPage = true;
			Circle(page, Symbol.Pause, 90f, 105f, 112f, game.Pause);
			Label(page, "LEVEL " + game.Level, 450f, 105f, 52f, Ink, 380f, 90f);
			Circle(page, Symbol.Help, 810f, 105f, 112f, game.Tutorial);
			Button(page, "UNDO", 166f, 1500f, 252f, 112f, Slate, game.Undo, Symbol.Undo, true, 36f);
			Button(page, "HINT", 450f, 1500f, 252f, 112f, Slate, game.Hint, Symbol.Hint, true, 36f);
			Button(page, "RESTART", 734f, 1500f, 252f, 112f, Slate, game.RequestRestart, Symbol.Restart, true, 34f);
			if (game.HasMoveLimit)
			{
				RectTransform limits = Stretch("Round limits", page);
				clockFace = Box(limits, 328f, 187f, 208f, 66f, ClockPaper, 30f);
				RectTransform clockIcon = Icon(limits, Symbol.Clock, 267f, 187f, 31f, Ink);
				clockLabel = Label(limits, "", 350f, 187f, 41f, Ink, 134f, 63f);
				clockLabel.gameObject.name = "Countdown";
				clockLabel.enableWordWrapping = false;
				bool showClock = !game.IsTeachingLevel;
				clockFace.gameObject.SetActive(showClock);
				clockIcon.gameObject.SetActive(showClock);
				clockLabel.gameObject.SetActive(showClock);
				float movesX = (showClock ? 563 : 450);
				movesFace = Box(limits, movesX, 187f, 224f, 66f, Slate, 30f);
				movesLabel = Label(limits, "", movesX, 187f, 39f, Ink, 210f, 63f);
				movesLabel.gameObject.name = "Moves remaining";
				movesLabel.enableWordWrapping = false;
				Stats();
			}
		}

		public void Stats()
		{
			if (!clockLabel || !movesLabel)
			{
				return;
			}
			int time = Mathf.CeilToInt(game.Remaining);
			if (displayedClock != time)
			{
				int previous = displayedClock;
				displayedClock = time;
				if (previous < 0 || previous <= 10 != time <= 10)
				{
					clockLabel.color = ((time <= 10) ? WarningInk : Ink);
					clockFace.color = (clockFace.bottom = ((time <= 10) ? WarningPaper : ClockPaper));
				}
				clockLabel.SetText((time % 60 < 10) ? "{0}:0{1}" : "{0}:{1}", time / 60, time % 60);
			}
			int moves = game.MovesRemaining;
			if (displayedMoves != moves)
			{
				int previous2 = displayedMoves;
				displayedMoves = moves;
				if (previous2 < 0 || previous2 <= 2 != moves <= 2)
				{
					movesLabel.color = ((moves <= 2) ? WarningInk : Ink);
					movesFace.color = (movesFace.bottom = ((moves <= 2) ? WarningPaper : Slate));
				}
				movesLabel.SetText("剩 {0} 步", moves);
			}
		}

		private void Modal(string title, float height = 900f)
		{
			CloseOverlay();
			overlayTemplate = title;
			applyOverlay = true;
			overlay = Stretch("Modal overlay", root);
			Box(overlay, 450f, 800f, 3000f, 5000f, new Color(0.22f, 0.32f, 0.25f, 0.28f), 0f).raycastTarget = true;
			float panelWidth = ((title == "SETTINGS") ? 756 : 710);
			modal = Stretch("Modal content", overlay);
			Box(modal, 450f, 812f, panelWidth, height, new Color32(164, 181, 155, byte.MaxValue), 60f);
			Box(modal, 450f, 800f, panelWidth, height, Paper, 60f);
			Box(modal, 450f, 800f - height * 0.5f + 80f, panelWidth - 44f, 128f, new Color32(235, 242, 225, byte.MaxValue), 40f);
			TextMeshProUGUI heading = Label(modal, title, 430f, 800f - height * 0.5f + 80f, 70f, Gold, panelWidth - 138f, 110f);
			heading.enableWordWrapping = false;
			heading.enableAutoSizing = true;
			heading.fontSizeMin = 40f;
			heading.fontSizeMax = 70f;
			Button(modal, "", 450f + panelWidth * 0.5f - 31f, 800f - height * 0.5f + 32f, 110f, 110f, new Color32(249, 221, 203, byte.MaxValue), game.ClosePanel, Symbol.Close, false, 49f, 55f);
			if (!game.ReducedMotion)
			{
				RectTransform content = modal;
				CanvasGroup fade = content.gameObject.AddComponent<CanvasGroup>();
				fade.alpha = 0f;
				motion.Animate(content, 0.2f, delegate(float t)
				{
					fade.alpha = t;
				});
			}
		}

		public void RelayoutResult()
		{
			LayoutBloom();
			if ((bool)mosaicFlourish)
			{
				motion.Cancel(mosaicFlourish);
				mosaicFlourish.gameObject.SetActive(false);
			}
		}

		public void CloseOverlay(bool immediate = false)
		{
			if ((bool)overlay)
			{
				RectTransform old = overlay;
				RectTransform content = (modal ? modal : levelPicker);
				if ((bool)content)
				{
					motion.Cancel(content);
				}
				CanvasGroup group = old.gameObject.AddComponent<CanvasGroup>();
				group.blocksRaycasts = false;
				group.interactable = false;
				if (immediate || !Application.isPlaying || game.ReducedMotion)
				{
					old.gameObject.SetActive(false);
					Dispose(old.gameObject);
				}
				else
				{
					motion.Animate(old, 0.13f, delegate(float t)
					{
						group.alpha = 1f - t;
					}, delegate
					{
						Dispose(old.gameObject);
					});
				}
			}
			overlay = (modal = (levelPicker = null));
		}

		public void Pause()
		{
			Modal("PAUSED");
			Button(modal, "RESUME", 450f, 600f, 622f, 136f, Gold, game.Resume, Symbol.Play);
			Button(modal, "RESTART", 450f, 768f, 622f, 136f, Slate, game.RequestRestart, Symbol.Restart);
			Button(modal, "MENU", 450f, 936f, 622f, 136f, Slate, delegate
			{
				Navigate(game.Menu);
			}, Symbol.Home);
			Circle(modal, Symbol.Music, 282f, 1135f, 124f, delegate
			{
				game.Audio.SetMusic(!game.Audio.MusicEnabled);
			});
			Circle(modal, Symbol.Sound, 450f, 1135f, 124f, delegate
			{
				game.Audio.SetSound(!game.Audio.SoundEnabled);
			});
			Circle(modal, Symbol.Vibrate, 618f, 1135f, 124f, delegate
			{
				game.Audio.SetVibration(!game.Audio.Vibration);
			});
		}

		public void Settings()
		{
			Modal("SETTINGS", 686f);
			SettingRow("MUSIC", 695f, Symbol.Music, game.Audio.MusicEnabled, delegate
			{
				game.Audio.SetMusic(!game.Audio.MusicEnabled);
				Settings();
			});
			SettingRow("SOUND", 850f, Symbol.Sound, game.Audio.SoundEnabled, delegate
			{
				game.Audio.SetSound(!game.Audio.SoundEnabled);
				Settings();
			});
			SettingRow("VIBRATION", 1005f, Symbol.Vibrate, game.Audio.Vibration, delegate
			{
				game.Audio.SetVibration(!game.Audio.Vibration);
				Settings();
			});
		}

		private void SettingRow(string title, float y, Symbol symbol, bool value, UnityAction action)
		{
			Button(modal, "", 450f, y, 666f, 128f, new Color32(238, 243, 230, byte.MaxValue), action);
			Box(modal, 181f, y, 88f, 88f, Slate, 25f);
			Icon(modal, symbol, 181f, y, 55f, White);
			TextMeshProUGUI label = Label(modal, title, 482f, y, 39f, White, 465f, 80f);
			label.alignment = TextAlignmentOptions.Left;
			Box(modal, 695f, y, 128f, 70f, value ? ((Color)new Color32(80, 207, 111, byte.MaxValue)) : Ink, 35f);
			Box(modal, value ? 722 : 668, y, 58f, 58f, White, 29f);
		}

		public void Defeat(RoundFailure reason)
		{
			Modal((reason == RoundFailure.TimeUp) ? "TIME UP" : "OUT OF MOVES", 590f);
			Button(modal, "TRY AGAIN", 450f, 805f, 622f, 126f, Gold, game.Restart, Symbol.Restart, false, 44f);
			Button(modal, "MENU", 450f, 966f, 622f, 126f, Slate, delegate
			{
				Navigate(game.Menu);
			}, Symbol.Home, false, 44f);
			GardenArtGraphic flower = GardenArt(Rect("Resting blossom", modal, 450f, 682f, 105f, 104f), GardenArtGraphic.Artwork.Retry);
			if (Application.isPlaying && !game.ReducedMotion)
			{
				flower.Reveal(0f);
				motion.Animate(flower, tuning.failureWiltSeconds, flower.Reveal, null, 0.12f);
			}
		}

		public void GardenFinish()
		{
			NewPage();
			pageTemplate = "Garden finish UI";
			applyPage = true;
			Label(page, "LEVEL " + game.Level, 450f, 105f, 52f, Ink, 420f, 90f);
			Button(page, "MENU", 224f, 1480f, 320f, 120f, Slate, delegate
			{
				Navigate(game.Menu);
			}, Symbol.Home, true, 40f);
			Button(page, game.DemoComplete ? "LEVELS" : "NEXT", 625f, 1480f, 390f, 120f, Gold, delegate
			{
				Navigate(game.NextLevel);
			}, game.DemoComplete ? Symbol.Home : Symbol.Play, true, 42f);
			RectTransform caption = Rect("Victory banner", page, 450f, 190f, 708f, 84f);
			Box(caption, 450f, 42f, 542f, 84f, new Color32(237, 242, 220, byte.MaxValue), 40f);
			Label(caption, "LEVEL COMPLETE", 450f, 42f, 44f, Ink, 510f, 82f);
			GardenArtGraphic sprigs = GardenArt(Stretch("Botanical sprigs", caption), GardenArtGraphic.Artwork.Victory);
			if (Application.isPlaying && !game.ReducedMotion)
			{
				sprigs.Reveal(0f);
				CanvasGroup group = caption.gameObject.AddComponent<CanvasGroup>();
				group.alpha = 0f;
				motion.Animate(caption, 0.47f, delegate(float t)
				{
					group.alpha = Mathf.SmoothStep(0f, 1f, t);
					sprigs.Reveal(t);
				}, null, (game.Mode == GameMode.Flip) ? (tuning.flipTurnSeconds + tuning.flipBloomSeconds * 0.51f) : (0.2f + tuning.mosaicBloomSeconds * 0.61f));
			}
		}

		public void ShowFlipBloom(Cell[] finalCells)
		{
			if (finalCells != null && finalCells.Length != 0)
			{
				bloomCells = finalCells;
				flipBloom = Stretch("Flip celebration", page).gameObject.AddComponent<FlipBloomGraphic>();
				flipBloom.raycastTarget = false;
				LayoutBloom();
				if (!game.ReducedMotion && Application.isPlaying)
				{
					flipBloom.Reveal(0f);
					motion.Animate(flipBloom, tuning.flipBloomSeconds, flipBloom.Reveal, null, tuning.flipTurnSeconds * 0.8f);
				}
			}
		}

		private void LayoutBloom()
		{
			if ((bool)flipBloom && bloomCells != null)
			{
				RectTransform layer = flipBloom.rectTransform;
				Vector3 origin = Vector3.zero;
				Cell[] array = bloomCells;
				foreach (Cell cell in array)
				{
					origin += game.View.Center(cell);
				}
				origin /= (float)bloomCells.Length;
				Vector3 center = game.View.BoardCenter;
				Vector3 extent = new Vector3(game.Flip.Width, 0f, game.Flip.Height) * game.View.Pitch * 0.5f;
				Rect area = RectFromPoints(LocalPoint(game.Camera.WorldToScreenPoint(center - extent), layer), LocalPoint(game.Camera.WorldToScreenPoint(center + extent), layer));
				flipBloom.Arrange(area, LocalPoint(game.Camera.WorldToScreenPoint(origin), layer));
				if (game.ReducedMotion)
				{
					motion.Cancel(flipBloom);
					flipBloom.Reveal(1f);
				}
			}
		}

		public void ShowMosaicFlourish(PuzzleModel puzzle)
		{
			if (!Application.isPlaying || puzzle.Target.Count == 0)
			{
				return;
			}
			if (game.ReducedMotion)
			{
				game.Audio.Sfx("jingles_PIZZI01", 1f, 0.57f);
				return;
			}
			BoardView view = game.View;
			int plate = tuning.PlateIndex(game.Level);
			Cell anchor = default(Cell);
			Vector2 flowerOffset = default(Vector2);
			bool found = false;
			foreach (Vector2 spot in MosaicFlourishGraphic.FlowerSpots(plate))
			{
				if (!view.TryMosaicAnchor(spot, out anchor, out flowerOffset))
				{
					continue;
				}
				found = true;
				break;
			}
			if (!found)
			{
				flowerOffset = Vector2.zero;
				Vector3 center = Vector3.zero;
				foreach (Cell cell2 in puzzle.Target)
				{
					center += view.Center(cell2);
				}
				center = center / puzzle.Target.Count + Vector3.forward * view.Pitch * 0.32f;
				float closest = float.MaxValue;
				foreach (Cell cell in puzzle.Target)
				{
					float distance = (view.Center(cell) - center).sqrMagnitude;
					if (!(distance >= closest))
					{
						closest = distance;
						anchor = cell;
					}
				}
			}
			RectTransform layer = Stretch("Mosaic blossom", page);
			MosaicFlourishGraphic art = layer.gameObject.AddComponent<MosaicFlourishGraphic>();
			mosaicFlourish = art;
			Cell[] route = view.MosaicRoute(anchor);
			Vector2[] trail = new Vector2[route.Length + 1];
			for (int i = 0; i < route.Length; i++)
			{
				trail[i] = Project(view.MosaicSurface(route[i], Vector2.zero));
			}
			Vector2 flower = Project(view.MosaicSurface(anchor, flowerOffset));
			trail[trail.Length - 1] = flower;
			float tilePitch = Vector2.Distance(Project(view.Center(anchor)), Project(view.Center(anchor) + Vector3.right * view.Pitch));
			art.Arrange(trail, flower, tilePitch, plate);
			bool chimed = false;
			motion.Animate(art, tuning.mosaicBloomSeconds, delegate(float t)
			{
				art.Reveal(t);
				if (!chimed && !(t < 0.39f))
				{
					chimed = true;
					game.Audio.Sfx("jingles_PIZZI01", 1f, 0.57f);
				}
			}, delegate
			{
				art.gameObject.SetActive(false);
			}, 0.2f);
			Vector2 Project(Vector3 world)
			{
				return LocalPoint(game.Camera.WorldToScreenPoint(world), layer);
			}
		}

		private static GardenArtGraphic GardenArt(RectTransform rect, GardenArtGraphic.Artwork artwork)
		{
			GardenArtGraphic graphic = rect.gameObject.AddComponent<GardenArtGraphic>();
			graphic.Configure(artwork);
			return graphic;
		}

		public void ShowHint(Piece piece, Cell origin, int slot)
		{
			if (!hintArt)
			{
				hintArt = GardenArt(Stretch("Hint overlay", root), GardenArtGraphic.Artwork.Hint);
			}
			hintArt.transform.SetAsLastSibling();
			hintArt.gameObject.SetActive(true);
			Rect[] targets = HintCells(piece, origin, hintArt.rectTransform);
			Rect marker = default(Rect);
			Transform item = game.View.Tray(slot);
			if ((bool)item)
			{
				Vector3 center = item.position;
				float x = ((float)piece.Width * 0.5f + 0.19f) * game.View.TrayScale;
				float z = ((float)piece.Height * 0.5f + 0.37f) * game.View.TrayScale;
				Vector2 a = LocalPoint(game.Camera.WorldToScreenPoint(center + new Vector3(0f - x, 0f, 0f - z)), hintArt.rectTransform);
				Vector2 b = LocalPoint(game.Camera.WorldToScreenPoint(center + new Vector3(x, 0f, z)), hintArt.rectTransform);
				marker = RectFromPoints(a, b);
			}
			hintArt.ShowHint(targets, marker);
		}

		private Rect[] HintCells(Piece piece, Cell origin, RectTransform layer)
		{
			Rect[] targets = new Rect[piece.Cells.Length];
			for (int i = 0; i < targets.Length; i++)
			{
				Vector3 center = game.View.Center(origin + piece.Cells[i]) + Vector3.up * game.View.Pitch * 0.12f;
				float half = game.View.Pitch * 0.38f;
				Vector2 a = LocalPoint(game.Camera.WorldToScreenPoint(center + new Vector3(0f - half, 0f, 0f - half)), layer);
				Vector2 b = LocalPoint(game.Camera.WorldToScreenPoint(center + new Vector3(half, 0f, half)), layer);
				targets[i] = RectFromPoints(a, b);
			}
			return targets;
		}

		public void ShowPlacementGuide(Piece piece, int slot, Cell origin, bool rotate)
		{
			GardenArtGraphic art = GuideArt();
			RectTransform layer = art.rectTransform;
			Vector3 tray = game.View.transform.TransformPoint(game.View.TrayCenter(slot));
			Vector2 source = LocalPoint(game.Camera.WorldToScreenPoint(tray), layer);
			Vector2 target = game.Camera.WorldToScreenPoint(game.View.PieceCenter(piece, origin));
			Vector2 drop = LocalPoint(target - Vector2.up * game.DragLiftPixels, layer);
			art.ShowGesture(source, drop, rotate ? null : HintCells(piece, origin, layer), rotate, game.ReducedMotion);
		}

		public void ShowReturnGuide(Piece piece, Cell origin)
		{
			GardenArtGraphic art = GuideArt();
			RectTransform layer = art.rectTransform;
			Vector2 source = LocalPoint(game.Camera.WorldToScreenPoint(game.View.PieceCenter(piece, origin)), layer);
			Vector2 destination = LocalPoint(PlayfieldMetrics.TrayReturnHighlight(game.Camera).center, layer);
			art.ShowGesture(source, destination, new Rect[1]
			{
				new Rect(destination - new Vector2(82f, 40f), new Vector2(164f, 80f))
			}, false, game.ReducedMotion);
		}

		private GardenArtGraphic GuideArt()
		{
			if (!guide)
			{
				guide = GardenArt(Stretch("Gesture guide", page), GardenArtGraphic.Artwork.Gesture);
			}
			guide.gameObject.SetActive(true);
			return guide;
		}

		public void SetGuideVisible(bool visible)
		{
			if ((bool)guide)
			{
				guide.gameObject.SetActive(visible && guide.HasGesture);
			}
		}

		public void ClearGuide()
		{
			if ((bool)guide)
			{
				guide.ClearGesture();
			}
		}

		public void ShowTrayReturnCue(bool visible, bool ready)
		{
			if (!visible)
			{
				if ((bool)trayReturnArt)
				{
					trayReturnArt.gameObject.SetActive(false);
				}
				return;
			}
			if (!trayReturnArt)
			{
				trayReturnArt = GardenArt(Stretch("Return area", page), GardenArtGraphic.Artwork.TrayReturn);
				trayReturnArt.gameObject.SetActive(false);
			}
			if (!trayReturnArt.gameObject.activeSelf)
			{
				Rect area = PlayfieldMetrics.TrayReturnHighlight(game.Camera);
				RectTransform layer = trayReturnArt.rectTransform;
				trayReturnArt.SetReturnArea(RectFromPoints(LocalPoint(area.min, layer), LocalPoint(area.max, layer)));
				trayReturnArt.gameObject.SetActive(true);
			}
			trayReturnArt.SetReturnReady(ready);
		}

		public void ShowRecovery(Piece piece, Cell origin)
		{
			if (!recoveryArt)
			{
				recoveryArt = GardenArt(Stretch("Mosaic recovery highlight", page), GardenArtGraphic.Artwork.Recovery);
			}
			recoveryArt.gameObject.SetActive(true);
			recoveryArt.ShowHint(HintCells(piece, origin, recoveryArt.rectTransform), default(Rect));
			ShowCoach("Move the marked piece", true);
		}

		public void ClearRecovery()
		{
			if ((bool)recoveryArt && recoveryArt.gameObject.activeSelf)
			{
				recoveryArt.gameObject.SetActive(false);
				if ((bool)coach)
				{
					motion.Cancel(coach);
					coach.gameObject.SetActive(false);
				}
			}
		}

		public void MoveNotice(string message)
		{
			ShowCoach(message, false);
		}

		public void HintBudgetNotice(int available, int required)
		{
			ShowCoach($"剩 {available} 步，过关还要 {required} 步", false);
			coachShowsHintBudget = true;
		}

		public void ClearHintBudgetNotice()
		{
			if (coachShowsHintBudget && (bool)coach)
			{
				coachShowsHintBudget = false;
				motion.Cancel(coach);
				coach.gameObject.SetActive(false);
			}
		}

		private void ShowCoach(string message, bool persistent)
		{
			coachShowsHintBudget = false;
			if (!coach)
			{
				coach = Label(page, message, 450f, 248f, 32f, WarningInk, 690f, 51f);
				coach.gameObject.name = "Move feedback";
			}
			motion.Cancel(coach);
			coach.gameObject.SetActive(true);
			coach.text = GameText.Display(message);
			coach.alpha = 1f;
			if (persistent)
			{
				return;
			}
			TextMeshProUGUI label = coach;
			motion.Animate(label, 0.25f, delegate(float t)
			{
				label.alpha = 1f - t;
			}, delegate
			{
				if ((bool)recoveryArt && recoveryArt.gameObject.activeInHierarchy)
				{
					ShowCoach("Move the marked piece", true);
				}
				else
				{
					label.gameObject.SetActive(false);
				}
			}, 2.1f);
		}

		public void HideHintSource()
		{
			if ((bool)hintArt)
			{
				hintArt.HideSource();
			}
		}

		public void ClearHint()
		{
			if ((bool)hintArt)
			{
				hintArt.gameObject.SetActive(false);
			}
		}

		private Vector2 LocalPoint(Vector2 screen, RectTransform target)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(target, screen, game.Camera, out var point);
			return point;
		}

		private static Rect RectFromPoints(Vector2 a, Vector2 b)
		{
			Vector2 min = Vector2.Min(a, b);
			Vector2 max = Vector2.Max(a, b);
			return UnityEngine.Rect.MinMaxRect(min.x, min.y, max.x, max.y);
		}

		public void Levels(GameMode mode)
		{
			CloseOverlay(true);
			overlayTemplate = null;
			applyOverlay = false;
			overlay = Stretch("Level selection overlay", root);
			Box(overlay, 450f, 800f, 3000f, 5000f, new Color(0.12f, 0.2f, 0.17f, 0.45f), 0f).raycastTarget = true;
			levelPicker = Rect("Level selection", overlay, 450f, 800f, 900f, 1600f);
			Vector2 vector3 = (levelPicker.anchorMin = (levelPicker.anchorMax = new Vector2(0.5f, 0.5f)));
			levelPicker.anchoredPosition = Vector2.zero;
			LayoutLevelPicker();
			RectTransform panel = levelPicker;
			Color32 header = new Color32(40, 73, 61, byte.MaxValue);
			Color32 cream = new Color32(byte.MaxValue, 246, 223, byte.MaxValue);
			Box(panel, 450f, 813f, 788f, 1076f, new Color32(76, 104, 83, byte.MaxValue), 54f);
			Box(panel, 450f, 800f, 788f, 1076f, Paper, 54f);
			Box(panel, 450f, 389f, 750f, 214f, header, 42f);
			Box(panel, 153f, 356f, 102f, 102f, new Color32(75, 111, 90, byte.MaxValue), 33f);
			if (mode == GameMode.Flip)
			{
				RawImage mark = Rect("Flip porcelain motif", panel, 153f, 356f, 81f, 81f).gameObject.AddComponent<RawImage>();
				mark.texture = tuning.inlayAtlas;
				mark.uvRect = GameTuning.SymbolRegion(3);
				mark.raycastTarget = false;
			}
			else
			{
				Icon(panel, Symbol.PuzzleFit, 153f, 356f, 66f, cream);
			}
			TextMeshProUGUI title = Label(panel, ModeLabel(mode), 403f, 357f, 57f, cream, 360f, 80f);
			title.alignment = TextAlignmentOptions.Left;
			title.enableWordWrapping = false;
			Button(panel, "", 752f, 354f, 70f, 70f, Slate, game.ClosePanel, Symbol.Close, false, 49f, 35f);
			int completed = 0;
			for (int level = 1; level <= 10; level++)
			{
				if (game.IsCompleted(mode, level))
				{
					completed++;
				}
			}
			Box(panel, 336f, 442f, 420f, 12f, new Color32(83, 117, 97, byte.MaxValue), 6f);
			if (completed > 0)
			{
				float filled = 420f * (float)completed / 10f;
				Box(panel, 126f + filled * 0.5f, 442f, filled, 12f, Gold, 6f);
			}
			Label(panel, $"{completed} / {10}", 655f, 442f, 34f, cream, 176f, 58f);
			LevelTile(panel, mode, 1, 450f, 596f, 674f, 132f, 0, new Color32(233, 240, 219, byte.MaxValue));
			for (int row = 0; row < 3; row++)
			{
				float y = 777 + row * 196;
				Color32 color;
				switch (row)
				{
				default:
					color = new Color32(244, 229, 233, byte.MaxValue);
					break;
				case 1:
					color = new Color32(248, 236, 207, byte.MaxValue);
					break;
				case 0:
					color = new Color32(232, 241, 226, byte.MaxValue);
					break;
				}
				Color32 tint = color;
				for (int column = 0; column < 3; column++)
				{
					LevelTile(panel, mode, 2 + row * 3 + column, 221 + column * 229, y, 216f, 162f, row + 1, tint);
				}
			}
			if (Application.isPlaying && !game.ReducedMotion)
			{
				CanvasGroup fade = panel.gameObject.AddComponent<CanvasGroup>();
				fade.alpha = 0f;
				motion.Animate(panel, 0.22f, delegate(float t)
				{
					fade.alpha = Mathf.SmoothStep(0f, 1f, t);
				});
			}
		}

		private void LevelTile(Transform panel, GameMode mode, int level, float x, float y, float width, float height, int difficulty, Color tint)
		{
			bool selected = game.LevelFor(mode) == level;
			bool completed = game.IsCompleted(mode, level);
			Color face = (selected ? ((Color)new Color32(249, 217, 143, byte.MaxValue)) : tint);
			RectTransform card = Button(panel, "", x, y, width, height, face, delegate
			{
				Navigate(delegate
				{
					game.SelectLevel(mode, level);
				});
			}, null, false, 49f, 30f);
			card.gameObject.name = "Level " + level;
			if (level == 1)
			{
				Box(card, 181f, 66f, 78f, 78f, Paper, 26f);
				Icon(card, Symbol.Play, 181f, 66f, 43f, Ink);
				TextMeshProUGUI label = Label(card, "LEVEL 1", 380f, 66f, 47f, Ink, 262f, 76f);
				label.alignment = TextAlignmentOptions.Left;
			}
			else
			{
				Label(card, level.ToString("00"), 450f, 66f, 59f, Ink, 134f, 80f);
				for (int dot = 0; dot < 3; dot++)
				{
					Color color = ((dot < difficulty) ? Muted : Color.Lerp(face, Ink, 0.17f));
					Box(card, 428 + dot * 22, 126f, 9f, 9f, color, 5f);
				}
			}
			if (completed || selected)
			{
				float badgeX = 450f + width * 0.5f - 28f;
				float badgeY = ((level == 1) ? 66 : 28);
				Box(card, badgeX - (float)((level == 1) ? 24 : 0), badgeY, (level == 1) ? 44 : 34, (level == 1) ? 44 : 34, completed ? Ink : Paper, 24f);
				Icon(card, completed ? Symbol.Check : Symbol.Forward, badgeX - (float)((level == 1) ? 24 : 0), badgeY, 23f, completed ? Paper : Ink);
			}
		}

		private void LayoutLevelPicker()
		{
			if ((bool)levelPicker)
			{
				float fit = Mathf.Min(1f, root.rect.width / 850f, root.rect.height / 1140f);
				if (fit > 0f)
				{
					levelPicker.localScale = Vector3.one * fit;
				}
			}
		}

		public void RestartConfirm(bool paused = false)
		{
			Modal("RESTART LEVEL?", 510f);
			Label(modal, "Start this level from the beginning?", 450f, 725f, 36f, Ink, 608f, 105f);
			Button(modal, paused ? "CANCEL" : "KEEP PLAYING", 450f, 859f, 622f, 106f, Gold, game.ClosePanel, null, false, 42f);
			Button(modal, "RESTART", 450f, 983f, 622f, 106f, Slate, game.Restart, Symbol.Restart, false, 42f);
		}

		private static void Dispose(UnityEngine.Object value)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(value);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(value);
			}
		}

		private void OnDestroy()
		{
			if ((bool)inkMaterial)
			{
				Dispose(inkMaterial);
			}
			if ((bool)outlinedMaterial)
			{
				Dispose(outlinedMaterial);
			}
		}
	}
}
