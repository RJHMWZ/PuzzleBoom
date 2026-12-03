# Flip and Mosaic

The home screen shows Flip first and Mosaic second. Each mode has five selectable levels. Next advances after a win. At level five, Levels returns to the same mode?s picker. A check indicates a completed level.

| Level | Flip board | Flip stamps | Flip shortest solution | Flip time / moves | Mosaic time / moves |
| --- | --- | --- | --- | --- | --- |
| 1 | 4 ? 4 | 1 | 2 | 45 s / 5 | 65 s / 7 |
| 2 | 5 ? 5 | 1 | 3 | 55 s / 7 | 70 s / 7 |
| 3 | 5 ? 5 | 2 | 5 | 65 s / 9 | 75 s / 8 |
| 4 | 6 ? 6 | 2 | 7 | 80 s / 11 | 90 s / 9 |
| 5 | 7 ? 7 | 2 | 9 | 95 s / 13 | 100 s / 10 |

Flip wins when every flower is closed. Mosaic wins when all pieces fill the target. A legal stamp or a piece dropped into a new valid position spends one move. A cancelled or invalid drop, a rotation and Hint are free. The first Undo of a paid placement in a level-one attempt returns one move. Further placement undos restore the board and keep spent moves. Drag a fitted Mosaic piece back into the tray to lift it out for free. If the board has no solution from the current placements, Hint marks a piece to move.

In level one the clock waits for a tray interaction. It freezes in Help, Pause, the restart confirmation and when the app goes to the background. The first visit to level one shows the mode?s example, and Flip level three introduces the two stamps. A solution on the last move wins. Reaching zero time or moves on an unfinished board opens Try Again and Menu. Try Again starts the same level with its full budget.

## Editing in Unity

Adjust **Flip Limits** and **Mosaic Limits** in `Assets/Settings/BluzzleGameTuning.asset`. The arrays list levels 1 to 5. The scene hierarchy under **Editable presentation** includes **Menu UI**, **Flip UI**, **Puzzle UI**, and both failure panels. Each gameplay UI has a **Round limits** group. Enable a template in Edit mode to see its layout.

Use **Bluzzle ? Verify five-level demo in Play** to verify completion and progression for all ten levels. **Verify quiet layout and drags** covers all ten level layouts, portrait ratios, simulated safe area and drag interactions. Older Rush captures in Verification show earlier versions.
