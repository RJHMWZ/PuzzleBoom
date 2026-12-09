#if !UNITY_LUNA
using System;
using System.Collections;
using System.Linq;
using Bluzzle.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    [RequireComponent(typeof(RawImage))]
    public sealed class MenuBoardPreview : MonoBehaviour
    {
        private const int FlipLevel = 2;
        private const int MosaicLevel = 1;
        private static readonly Vector3 StagePosition = new Vector3(128, 0, 0);
        private BluzzleSession session;
        private GameTuning tuning;
        private Action<GameMode> showCaption;
        private GameObject stage;
        private RenderTexture image;
        private Camera previewCamera;
        private BoardView board;
        private Motion motion;

        public void Initialize(BluzzleSession game, GameTuning config, Action<GameMode> caption)
        {
            session = game;
            tuning = config;
            showCaption = caption;

            // This board has no session, so it never reads or writes live game state.
            stage = new GameObject("Menu preview stage");
            stage.transform.position = StagePosition;
            motion = stage.AddComponent<Motion>();
            board = stage.AddComponent<BoardView>();
            board.Initialize(config, motion);
            board.ReducedMotion = game.ReducedMotion || !Application.isPlaying;

            image = new RenderTexture(720, 622, 24, RenderTextureFormat.ARGB32)
            {
                name = "Menu gameplay preview",
                antiAliasing = 2,
                filterMode = FilterMode.Bilinear
            };
            if (!Application.isPlaying)
            {
                stage.hideFlags = HideFlags.HideAndDontSave;
                image.hideFlags = HideFlags.HideAndDontSave;
            }
            var visual = GetComponent<RawImage>();
            visual.texture = image;
            visual.raycastTarget = false;

            previewCamera = new GameObject("Menu preview camera").AddComponent<Camera>();
            previewCamera.transform.SetParent(stage.transform, false);
            var lookAt = new Vector3(-.05f, .45f, -.65f);
            previewCamera.transform.localPosition = lookAt + new Vector3(2.3f, 11.4f, -7.5f);
            previewCamera.transform.LookAt(StagePosition + lookAt);
            previewCamera.orthographic = true;
            previewCamera.orthographicSize = 5.05f;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = Color.clear;
            previewCamera.allowHDR = false;
            previewCamera.farClipPlane = 30;
            previewCamera.depth = game.Camera.depth - 1;
            previewCamera.targetTexture = image;

            if (board.ReducedMotion)
            {
                var model = SetupFlip(out _, out var stamps);
                if (!Application.isPlaying && LevelFactory.FlipHint(model, stamps, out var move) &&
                    model.Stamp(stamps[move.Slot], move.Origin, record: false))
                    board.Flip(model);
            }
            else StartCoroutine(PlayDemos());
        }

        private void Update()
        {
            if (session && session.ScreenState != GameScreen.Menu)
                enabled = false;
        }

        private IEnumerator PlayDemos()
        {
            while (true)
            {
                yield return DemonstrateFlip();
                yield return DemonstrateMosaic();
            }
        }

        private FlipModel SetupFlip(out int moves, out Piece[] stamps)
        {
            var model = LevelFactory.Flip(FlipLevel, out moves, out stamps);
            board.PuzzleTray = false;
            board.BoardPaint = new Color32(209, 226, 205, 255);
            board.Layout(model.Width, model.Height, origin: new Vector3(.65f, 0, .45f));
            board.Flip(model);
            board.ShowTray(stamps, pop: false);
            board.Tray(0).localPosition += new Vector3(-3.25f, .1f, 1.25f);
            showCaption(GameMode.Flip);
            return model;
        }

        private IEnumerator DemonstrateFlip()
        {
            var model = SetupFlip(out int moves, out var stamps);
            yield return new WaitForSeconds(.9f);
            for (int i = 0; i < moves && LevelFactory.FlipHint(model, stamps, out var move); i++)
            {
                var stamp = stamps[move.Slot];
                var tray = board.Tray(move.Slot);
                var rest = tray.localPosition;
                yield return LiftAndPlace(stamp, move.Slot, move.Origin, model);
                if (!model.Stamp(stamp, move.Origin, record: false)) break;
                board.TurnStamp(model, stamp, move.Origin);
                if (model.Lit == 0)
                    board.BloomFlip(Array.ConvertAll(stamp.Cells, cell => cell + move.Origin));

                yield return Slide(tray, rest, Vector3.one * board.TrayScale, .42f, .62f);
                board.SetTrayDragging(move.Slot, false);
                yield return new WaitForSeconds(.34f);
            }
            yield return new WaitForSeconds(.7f);
        }

        private IEnumerator DemonstrateMosaic()
        {
            var model = LevelFactory.Puzzle(MosaicLevel, out _);
            board.PuzzleTray = true;
            board.BoardPaint = tuning.puzzleClay;
            board.Layout(8, 8, model.Target, origin: new Vector3(.35f, 0, 1.1f), puzzleLevel: MosaicLevel);
            board.ShowPuzzle(model);
            ShowMosaicTray(model);
            showCaption(GameMode.Puzzle);

            yield return new WaitForSeconds(.75f);
            while (!model.Solved && PuzzleSolver.TryHint(model, out int slot, out var origin, out int turns, preferReady: true))
            {
                for (int turn = 0; turn < turns; turn++)
                {
                    var tray = board.Tray(slot);
                    motion.Animate(tray, .21f, t => tray.localRotation = Quaternion.Euler(0, 90 * Motion.Cubic(t), 0));
                    yield return new WaitForSeconds(.23f);
                    model.Rotate(slot);
                    ShowMosaicTray(model);
                    yield return new WaitForSeconds(.12f);
                }

                yield return LiftAndPlace(model.Pieces[slot], slot, origin);
                if (!model.Place(slot, origin)) break;
                board.ShowPuzzle(model, placedSlot: slot);
                ShowMosaicTray(model);
                yield return new WaitForSeconds(.3f);
            }
            yield return new WaitForSeconds(tuning.mosaicBloomSeconds);
        }

        private void ShowMosaicTray(PuzzleModel puzzle)
        {
            var remaining = puzzle.Pieces.Select((piece, slot) => puzzle.Placed.ContainsKey(slot) ? null : piece).ToArray();
            board.ShowTray(remaining, pop: false, puzzlePieces: puzzle.Pieces);
            for (int slot = 0; slot < remaining.Length; slot++)
            {
                var tray = board.Tray(slot);
                if (!tray) continue;
                motion.Cancel(tray);
                tray.localPosition = board.TrayRestPosition(slot) + Vector3.forward * 1.6f;
                tray.localRotation = Quaternion.identity;
                tray.localScale = Vector3.one * board.TrayScale;
            }
        }

        private IEnumerator LiftAndPlace(Piece piece, int slot, Cell origin, FlipModel flip = null)
        {
            var tray = board.Tray(slot);
            var destination = board.PieceCenter(piece, origin);
            board.SetTrayDragging(slot, true);
            yield return Slide(tray, destination + Vector3.up * 1.2f, Vector3.one * board.Pitch, .72f, .38f);
            board.Preview(piece, origin, true, null, slot, flip);
            yield return new WaitForSeconds(.24f);
            board.ClearPreview();
        }

        private IEnumerator Slide(Transform piece, Vector3 destination, Vector3 scale, float seconds, float lift)
        {
            var start = piece.localPosition;
            var startScale = piece.localScale;
            bool done = false;
            motion.Animate(piece, seconds, t =>
            {
                float progress = Mathf.SmoothStep(0, 1, t);
                piece.localPosition = Vector3.Lerp(start, destination, progress) + Vector3.up * (lift * Mathf.Sin(t * Mathf.PI));
                piece.localScale = Vector3.Lerp(startScale, scale, progress);
            }, () => done = true);
            while (!done) yield return null;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            if (stage) stage.SetActive(false);
        }

        private void OnDestroy() => ReleasePreview();

        internal void ReleasePreview()
        {
            if (previewCamera) previewCamera.targetTexture = null;
            if (image) image.Release();
            Dispose(stage);
            Dispose(image);
            stage = null;
            image = null;
            previewCamera = null;
        }

        private static void Dispose(UnityEngine.Object value)
        {
            if (!value) return;
            if (Application.isPlaying) Destroy(value);
            else DestroyImmediate(value);
        }
    }
}
#endif
