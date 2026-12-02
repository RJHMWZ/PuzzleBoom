> Current layout and drag behaviour: see [Quiet-Layout.md](Quiet-Layout.md). It supersedes the earlier per-cell fracture preview described below.

# Current game: three modes, fifteen levels

Rush, Puzzle and Flip each expose levels 1?5 from the main menu. Classic has been removed from the runtime enum, menu, scene templates and gameplay branches. Existing Rush/Puzzle/Flip preferences retain their numeric mode values and progress.

| Mode | Goal | Levels |
| --- | --- | --- |
| Rush | Reach the score goal before the timer ends | 5 |
| Puzzle | Rotate and place the pieces to fill the target | 5 |
| Flip | Turn every golden tile into the soft green resting state | 5 |

Rush uses an 8 ? 10 board, 120 seconds, and goals of 250, 500, 750, 1000 and 1250 points. Line clears, streaks and golden tiles can award time. The current Rush round can be resumed; pause freezes the countdown. The one-time local revive restores 20 seconds after timeout. Puzzle and Flip have no timer and retain Undo, Hint and Restart.

All modes show a completion panel on victory. NEXT advances only after a win; finishing level 5 shows completion and PLAY AGAIN returns to level 1. The menu offers three large mode cards and each mode has five directly selectable level buttons.

## Sunny garden theme

The cream botanical background, sage resting tiles, seven ceramic block colours, dark green typography and large pastel buttons replace the old dark presentation. The board and tray are still meshes; the background is the only new bitmap (512 ? 768 JPEG). The game uses a 512 ? 512 static ASCII font atlas and an original quiet 16-second music loop, imported as mono Vorbis. Runtime and editor previews share the same theme.

Scene content remains editable under **Editable presentation** in Assets/Scenes/Bluzzle.unity. Only Menu UI is enabled initially. Enable another UI/board group temporarily to edit it, then disable it again. Child layout, text, size and colour overrides are applied to runtime views. A BlockSurface's Override Look enables its authored appearance. Root Canvas transforms are controlled by the current screen size and are intentionally excluded from runtime overrides.

## Validation

Unity Play checks cover all 15 rounds, win/next/replay, Rush save/resume, legal and illegal placement, row clearing, tray refill, pause/resume, one-time revive, Puzzle/Flip solutions and panel navigation. Reports are in Verification/demo-logic-checks.txt, demo-play-checks.txt and playable-checks.txt. Current visuals use Verification/garden-*.png. Older captures and reference reports are historical.

The audience direction is women aged 45+ in Europe and North America, including the supplied TikTok and AppLovin acquisition contexts. The theme is a design implementation for that brief; it has not yet been tested with that audience. No ad network SDK was added in this change.

## Comfortable effects

Board shake has been removed, including its public trigger and the transform animation. The camera and board stay fixed during clears. Clearing tiles contract in place over 0.38 seconds, with a small local highlight; no spinning or flying cleared blocks. Local accents are capped at 16, with at most eight per request and short upward travel. Gold is a steady highlight; automatic board sweeps and full-screen flashes have been removed. Placements settle by 0.08 cell units without a spring. Tray entries start at 94% size with no overshoot. Score text stays the same size; floating feedback travels 28 UI units rather than 95. Panels fade instead of zooming. Reduced Motion suppresses decorative accents and placement movement.

Run Bluzzle > Verify comfortable effects for the gameplay and stationary board/camera regression check. No new image or audio assets are added by this effects pass.

## Completed-line preview

Rush drag previews highlight only completed rows and columns. The model's PreviewLines query excludes off-line bonded neighbours; the actual placement retains its original chain-clear rules. Target tiles preserve their paint and gain an inset dark green/cream rim, a slow honey-colour running edge and fine fissures. Non-target tiles retain their appearance. Invalid/no-clear candidates show only the placement footprint. Reduced Motion keeps a static rim/fissure treatment. ClearPreview and pooled block reset remove all preview properties. No extra texture or particle system is needed for the preview. Verification: Verification/line-preview-checks.txt.
