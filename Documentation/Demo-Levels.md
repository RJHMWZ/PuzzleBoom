# Five-level presentation build

All four modes offer five selectable rounds from the menu. Each level can be replayed directly. The fifth victory displays DEMO COMPLETE and PLAY AGAIN starts level 1; NEXT is ignored until the current round is won.

Classic and Rush use score goals of 250, 500, 750, 1000 and 1250. Each round starts with an empty board and zero points. Classic uses the corresponding original stage board size, stone/dealer settings, rising rows and gold schedule. Rush keeps its 8 x 10 board, 120-second timer and original scoring/time rewards. Puzzle and Flip use the original first five generated levels and retain Hint/Undo.

Classic and Rush resume unfinished demo rounds in `Bluzzle.DemoRun.<mode>` version 4. Original endless run data is retained under its old keys. Completed rounds cannot be resumed as unfinished games. Existing Puzzle/Flip progress is clamped to levels 1-5.

Unity verification menus: `Bluzzle/Verify five-level demo logic` and, in Play, `Bluzzle/Verify five-level demo in Play`. Play checks exercise all 20 rounds, goal boundaries, saves, advancement and final replay; generated-level checks solve all five Puzzle and Flip levels. The old 120-move endless-session reference check no longer describes this intentionally shorter demo progression.


The existing `Bluzzle/Verify playable modes` smoke test now backs up demo run data and both score-mode level preferences, selects Classic/Rush level 1 explicitly, and retains placement, clearing, resume, timer, revive and navigation checks. `Bluzzle/Verify repeated Flip drags` remains available for across-frame input checks.

Skip `Bluzzle/Verify native full-session replay` for this presentation build. Its 120-move fixture assumes an endless Classic session, score-triggered board expansion and old save keys. Those progression assumptions intentionally differ from five separate demo rounds. The replay source and fixture are retained as historical rule evidence; use `Bluzzle/Verify APK reference rules` for the unchanged pure rules and `Bluzzle/Verify five-level demo in Play` for current session behavior.
