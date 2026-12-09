using Bluzzle.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    public sealed partial class GameHud
    {
        private CanvasGroup menuWordmark;
        private RectTransform titleFlower, titleLeftLeaf, titleRightLeaf;
        private float menuTitleAge;

#if !UNITY_LUNA
        private static readonly Color MenuCream = new Color32(255, 247, 229, 255);
        private RectTransform menuPanel;

        private void BuildGardenMenu()
        {
            var backdrop = Stretch("Menu background", page).gameObject.AddComponent<RawImage>();
            backdrop.texture = Texture2D.whiteTexture;
            backdrop.color = MenuCream;
            backdrop.raycastTarget = false;
            backdrop.rectTransform.offsetMin = new Vector2(-1600, -1600);
            backdrop.rectTransform.offsetMax = new Vector2(1600, 1600);

            menuPanel = Rect("Garden menu", page, 450, 0, 900, 1600);
            menuPanel.anchorMin = menuPanel.anchorMax = new Vector2(.5f, .5f);
            FitMenu();

            var foliage = Rect("Garden illustration", menuPanel, 450, 800, 900, 1600)
                .gameObject.AddComponent<RawImage>();
            foliage.texture = tuning.backgroundMaterial.GetTexture("_GardenTex");
            foliage.color = new Color(1, 1, 1, .70f);
            foliage.raycastTarget = false;

            var demo = Rect("Automatic gameplay preview", menuPanel, 450, 625, 900, 777)
                .gameObject.AddComponent<MenuBoardPreview>();
            var caption = Label(menuPanel, "", 450, 1024, 30, Muted, 810, 58);
            caption.gameObject.name = "Preview instructions";
            demo.Initialize(game, tuning, mode =>
                caption.text = mode == GameMode.Flip ? "放下印章，让花朵合拢" : "旋转拼块，拼出完整花纹");

            BuildMenuTitle(menuPanel, 205);
            GardenModeCard(GameMode.Flip, 1160, new Color32(255, 234, 178, 255));
            GardenModeCard(GameMode.Puzzle, 1402, new Color32(218, 232, 229, 255));
            BuildMenuSettings();
        }

        private void FitMenu()
        {
            if (!menuPanel || menuPanel.parent != page) return;
            var area = root.rect.size;
            float scale = Mathf.Min(area.x / 900, area.y / 1600);
            if (scale > 0 && !Mathf.Approximately(menuPanel.localScale.x, scale))
                menuPanel.localScale = Vector3.one * scale;
        }

        private void GardenModeCard(GameMode mode, float y, Color color)
        {
            string title = ModeLabel(mode);
            var card = Button(menuPanel, "", 450, y, 820, 196, color,
                () => game.ShowLevels(mode), radius: 34);
            card.name = title + " card";

            if (mode == GameMode.Flip)
            {
                Box(card, 170, 103, 128, 128, new Color32(204, 151, 49, 255), 23);
                Box(card, 170, 92, 128, 128, tuning.visuals.palette[1], 23);
                MenuMotif(card, 170, 92, 112, GameTuning.SymbolRegion(3));
            }
            else
            {
                Box(card, 170, 103, 128, 128, new Color32(137, 173, 158, 255), 23);
                Box(card, 170, 92, 128, 128, new Color32(184, 209, 179, 255), 23);
                Box(card, 142, 64, 54, 54, new Color32(127, 170, 149, 255), 10);
                Box(card, 198, 120, 54, 54, new Color32(104, 155, 135, 255), 10);
                MenuMotif(card, 198, 120, 49, GameTuning.SymbolRegion(4));
            }

            Label(card, title, 475, 96, 64, Ink, 448, 125);
            Icon(card, Symbol.Forward, 797, 97, 38, Ink);
        }

#endif

#if UNITY_EDITOR && !UNITY_LUNA
        internal static GameHud CreateEditorMenuPreview(BluzzleSession session, GameTuning config)
        {
            var node = new GameObject("Garden menu preview", typeof(RectTransform))
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            var hud = node.AddComponent<GameHud>();
            try
            {
                hud.Initialize(session, config, null, session.Camera);
                DestroyImmediate(node.GetComponent<GraphicRaycaster>());
                node.GetComponent<Canvas>().sortingOrder++;
                hud.Menu();
                return hud;
            }
            catch
            {
                hud.DestroyEditorMenuPreview();
                throw;
            }
        }

        public void RefreshEditorMenuPreview()
        {
            UpdateSafeAreaIfChanged();
            FitMenu();
        }

        public void DestroyEditorMenuPreview()
        {
            gameObject.SetActive(false);
            var boardPreview = GetComponentInChildren<MenuBoardPreview>(true);
            if (boardPreview) boardPreview.ReleasePreview();
            ReleaseMaterials();
            DestroyImmediate(gameObject);
        }
#endif

        private void BuildMenuSettings()
        {
            var settings = Button(page, "", 90, 90, 112, 112, Slate, game.Settings,
                Symbol.Settings, radius: 56);
            settings.name = "Settings";
            settings.anchorMin = settings.anchorMax = Vector2.up;
            settings.anchoredPosition = new Vector2(90, -90);
        }

        private void BuildMenuTitle(Transform parent, float y)
        {
            var title = Label(parent, "Puzzle<color=#54704A>Garden</color>", 450, y, 103, Ink, 814, 130);
            title.name = "PuzzleGarden";
            title.enableWordWrapping = false;
            menuWordmark = title.gameObject.AddComponent<CanvasGroup>();

            titleFlower = MenuMotif(title.transform, 450, -27, 98, GameTuning.SymbolRegion(3));
            titleLeftLeaf = MenuMotif(title.transform, 382, -11, 66, GameTuning.SymbolRegion(4));
            titleRightLeaf = MenuMotif(title.transform, 518, -11, 66, GameTuning.SymbolRegion(4));
            titleFlower.name = "Title daisy";
            titleLeftLeaf.name = "Title left leaf";
            titleRightLeaf.name = "Title right leaf";

            menuTitleAge = 0;
            AnimateMenuTitle(0);
        }

        private void AnimateMenuTitle(float deltaTime)
        {
            if (!menuWordmark || !menuWordmark.gameObject.activeInHierarchy) return;

            bool animate = Application.isPlaying && !game.ReducedMotion;
            menuTitleAge += deltaTime;
            float entrance = animate ? Mathf.Clamp01(menuTitleAge / .56f) : 1;
            float bloom = animate ? Mathf.Clamp01((menuTitleAge - .10f) / .66f) : 1;
            float breeze = animate ? Mathf.Sin(menuTitleAge * 1.65f) * bloom : 0;

            menuWordmark.alpha = Mathf.Lerp(.55f, 1, Motion.Cubic(entrance));
            titleFlower.localScale = Vector3.one * Mathf.LerpUnclamped(.52f, 1, Motion.Back(bloom));
            titleFlower.localRotation = Quaternion.Euler(0, 0, -18 * (1 - bloom) + 6 * breeze);
            titleLeftLeaf.localRotation = Quaternion.Euler(0, 0, 48 * bloom + 8 * breeze);
            titleRightLeaf.localRotation = Quaternion.Euler(0, 0, -48 * bloom + 8 * breeze);
        }

        private RectTransform MenuMotif(Transform parent, float x, float y, float size, Rect region)
        {
            var motif = Rect("Porcelain motif", parent, x, y, size, size).gameObject.AddComponent<RawImage>();
            motif.texture = tuning.inlayAtlas;
            motif.uvRect = region;
            motif.raycastTarget = false;
            return motif.rectTransform;
        }
    }
}
