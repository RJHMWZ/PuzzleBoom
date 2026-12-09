#if !UNITY_LUNA
using Bluzzle.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    public sealed partial class GameHud
    {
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

            var title = Label(menuPanel, "BLUZZLE", 329, 171, 116, Ink, 510, 151);
            title.alignment = TextAlignmentOptions.Left;
            title.enableWordWrapping = false;
            var settings = Button(menuPanel, "", 817, 114, 98, 98, Slate, game.Settings,
                Symbol.Settings, radius: 25);
            settings.name = "Settings";

            GardenModeCard(GameMode.Flip, 1160, new Color32(255, 234, 178, 255));
            GardenModeCard(GameMode.Puzzle, 1402, new Color32(218, 232, 229, 255));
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

        private void MenuMotif(Transform parent, float x, float y, float size, Rect region)
        {
            var motif = Rect("Porcelain motif", parent, x, y, size, size).gameObject.AddComponent<RawImage>();
            motif.texture = tuning.inlayAtlas;
            motif.uvRect = region;
            motif.raycastTarget = false;
        }
    }
}
#endif
