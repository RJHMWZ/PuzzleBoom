# Five-level presentation build

All four modes offer five selectable rounds from the menu. Each level can be replayed directly. The fifth victory displays DEMO COMPLETE and PLAY AGAIN starts level 1; NEXT is ignored until the current round is won.

Classic and Rush use score goals of 250, 500, 750, 1000 and 1250. Each round starts with an empty board and zero points. Classic uses the corresponding original stage board size, stone/dealer settings, rising rows and gold schedule. Rush keeps its 8 x 10 board, 120-second timer and original scoring/time rewards. Puzzle and Flip use the original first five generated levels and retain Hint/Undo.

Classic and Rush resume unfinished demo rounds in `Bluzzle.DemoRun.<mode>` version 4. Original endless run data is retained under its old keys. Completed rounds cannot be resumed as unfinished games. Existing Puzzle/Flip progress is clamped to levels 1-5.

Unity verification menus: `Bluzzle/Verify five-level demo logic` and, in Play, `Bluzzle/Verify five-level demo in Play`. Play checks exercise all 20 rounds, goal boundaries, saves, advancement and final replay; generated-level checks solve all five Puzzle and Flip levels. The old 120-move endless-session reference check no longer describes this intentionally shorter demo progression.


The existing `Bluzzle/Verify playable modes` smoke test now backs up demo run data and both score-mode level preferences, selects Classic/Rush level 1 explicitly, and retains placement, clearing, resume, timer, revive and navigation checks. `Bluzzle/Verify repeated Flip drags` remains available for across-frame input checks.

Skip `Bluzzle/Verify native full-session replay` for this presentation build. Its 120-move fixture assumes an endless Classic session, score-triggered board expansion and old save keys. Those progression assumptions intentionally differ from five separate demo rounds. The replay source and fixture are retained as historical rule evidence; use `Bluzzle/Verify APK reference rules` for the unchanged pure rules and `Bluzzle/Verify five-level demo in Play` for current session behavior.

## Presentation and performance

The menu now runs a deterministic 13-second arrangement/drop/row-clear loop based on the supplied reference menu. It uses at most 19 pooled blocks, updates moving blocks at 30 Hz, freezes while a menu panel is open, and releases its visuals before gameplay. Reduce Motion keeps it static. The showcase never runs the puzzle solver, changes scores, or writes a game save.

Puzzle placement and Undo reconcile changed cells. Tray refresh keeps unchanged slots and replaces rotated or newly dealt shapes. Gold tint/emission, line-preview emphasis and sweep lighting compose independently, so dragging and clearing a preview no longer remove a gold block's appearance. Pausing freezes board sweeps; Reduce Motion suppresses tray entrances, sweeps, board shake and score bounce.

Placement queries (`Fits`, `PuzzleModel.CanPlace`, `FlipModel.CanStamp`) avoid temporary piece copies, LINQ iterators and occupied-cell sets. HUD counters cache displayed values and icon meshes emit ring/disc vertices without temporary arrays. These changes target allocation and rebuild spikes; actual device frame rate still depends on hardware and requires device measurement.

Additional verification menus: `Bluzzle/Verify allocation-free placement queries`, `Bluzzle/Verify incremental presentation`, and `Bluzzle/Verify menu demonstration`. `BluzzleDemoValidation.Run` also exercises repeated drags across real frames and captures menu animation, level selection and final completion. The validation runner restores the player's level, score and demo-save preferences afterwards.

Latest validation: Unity 2022.3.62f2 passed all 20 demo rounds, repeated drags, menu-loop pooling and composed visual-state checks, plus 4,440 fit comparisons, 5,917 Puzzle placement comparisons and 90 atomic previews. The Mono allocation counter returned zero for a known 4,096-byte allocation and the allocating control, so allocation measurements are marked unavailable in `Verification/hotpath-checks.txt`. No measured frame-rate or zero-allocation claim is made.
