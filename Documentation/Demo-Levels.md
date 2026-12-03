# Three modes, fifteen levels

The home screen shows Flip, Mosaic and Rush. Each mode has five directly selectable levels. NEXT advances after a win and PLAY AGAIN returns from level five to level one.

## Flip

| Level | Board | Stamps | Shortest solution |
| --- | --- | --- | --- |
| 1 | 4 × 4 | 1 | 2 moves |
| 2 | 5 × 5 | 1 | 3 moves |
| 3 | 5 × 5 | 2 | 5 moves |
| 4 | 6 × 6 | 2 | 7 moves |
| 5 | 7 × 7 | 2 | 9 moves |

The move counts describe the shortest solutions. Players can take extra moves and use Undo, Hint or Restart without a timer. Mosaic continues to use five shapes with a botanical engraving and no timer.

## Rush

Every board begins with a hand-designed cluster of tiles and a set of pieces that can trigger its objective. Clear the objective to move to the next prepared board. The countdown, score and rotation budget carry forward. Diversions can still be played with spare pieces and the regular refill dealer.

| Level | Board objective | Boards | Starting clock |
| --- | --- | --- | --- |
| 1 · Line Sweep | Clear two lines | 2 | 70 s |
| 2 · Double Cut | Clear two lines in a single drop | 2 | 65 s |
| 3 · Gold Chain | Clear lines on two consecutive drops. Catch the gold tile for bonus time | 2 | 65 s |
| 4 · Cross Cut | Clear a row and a column in the same drop | 2 | 60 s |
| 5 · Finale | Clear three lines in a single drop | 3 | 75 s |

The goal and progress sit above the board. Clearing earns time using the existing rules and briefly warms the clock plate. Tiles shatter outward from the drop. A double or triple clear spreads the shards farther with a layered sound. Camera and board remain fixed. Reduce Motion skips the break-up animation and advances immediately.

A paused Rush save includes the current board and objective progress. Previously saved score-based runs can still finish with their original goal when loaded. Starting a fresh level uses the new campaign. One revive remains available and restores 20 seconds after a time-out.

Rush opening previews are under **Editable presentation → Porcelain studies**. The editable HUD is **Rush challenge UI**. The layout and hand descriptions are in `Assets/Scripts/Pieces/RushChallenges.cs`.

## Sunny garden theme

The cream botanical background, sage resting tiles, seven ceramic block colours, dark green typography and large pastel buttons replace the old dark presentation. The board and tray are still meshes; the background is the only new bitmap (512 ? 768 JPEG). The game uses a 512 ? 512 static ASCII font atlas and an original quiet 16-second music loop, imported as mono Vorbis. Runtime and editor previews share the same theme.

Scene content remains editable under **Editable presentation** in Assets/Scenes/Bluzzle.unity. Only Menu UI is enabled initially. Enable another UI/board group temporarily to edit it, then disable it again. Child layout, text, size and colour overrides are applied to runtime views. A BlockSurface's Override Look enables its authored appearance. Root Canvas transforms are controlled by the current screen size and are intentionally excluded from runtime overrides.

## Validation

Unity Play checks cover all 15 rounds, win/next/replay, Rush save/resume, legal and illegal placement, row clearing, tray refill, pause/resume, one-time revive, Puzzle/Flip solutions and panel navigation. Reports are in Verification/demo-logic-checks.txt, demo-play-checks.txt and playable-checks.txt. Current visuals use Verification/garden-*.png. Older captures and reference reports are historical.

The audience direction is women aged 45+ in Europe and North America, including the supplied TikTok and AppLovin acquisition contexts. The theme is a design implementation for that brief; it has not yet been tested with that audience. No ad network SDK was added in this change.

## Effects verification

Run **Bluzzle → Verify comfortable effects** to check the stationary board, shard pooling, gold timing and the reduced-motion path. Rush previews show fractures on the completed rows and columns. Same-colour bonded neighbours shatter slightly after the completed lines. `Verification/Campaign` contains actual editor captures of the new boards and a recording of the finale.
