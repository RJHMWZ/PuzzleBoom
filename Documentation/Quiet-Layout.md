> Preview update: enclosing row/column outlines have now been removed. Completed-line cues live on each target block: a warm chamfer highlight and a slow 2.8-second surface sheen. Drag meshes use a pooled depth-priority material throughout drag and return to prevent colour/depth interleaving; the normal material is restored when returned or pooled.

# Quiet layout and placement feedback

The scene and runtime generators now use a compact header, a reserved board rectangle, a separate candidate lane and a bottom control lane. Rush shows score/goal progress, a timer and pause. Puzzle and Flip show the current level, Back and Help. Undo, Hint and Restart retain both short labels and icons. Removed permanent explanation sentences, best-score statistics, stamp/par/lit statistics, hints-used/pieces statistics, repeated mode labels and menu progress dots. Help explains the selected mode. Floating feedback is limited to one active message and is cleared on a page change; a previous modal closes immediately when a new gameplay page opens.

The existing garden texture is reused, with stronger attenuation in gameplay and low central contrast. No new bitmap, sound, font or resource package was added in this pass.

## Input cause and fix

The old invalid branch explicitly created a red footprint. In addition, the dragged visual was eased toward a position raised in world Y while validity was calculated on a different plane. A far off-screen orthographic ray could intersect behind its origin; the old failed-ray fallback returned world zero, which could become a valid central board cell.

PlayfieldMetrics now supplies the shared board/tray/safe-area geometry and projection plane. The hand-to-piece grab offset is captured once and retained; the same screen-space centre and snapped candidate are used for preview and release. The floating mesh is reprojected at a higher elevation along that same screen point, so it cannot z-fight with occupied blocks; its logical footprint stays on the board plane. Projection extends the full camera line rather than substituting world zero. The footprint is created only for a valid whole piece, in its own paint with a matching-colour inset rim. Invalid, occupied, out-of-bounds and cancelled candidates clear all footprint and line-preview objects. The dragged piece stays in its own colour and returns smoothly after an invalid release. Flip intentionally accepts overlap because stamping toggles occupied cells; Puzzle and Rush reject it.

## Preview hierarchy

Ordinary placement uses the piece's own colour and a flat inset footprint. Completed rows or columns use one quiet enclosing green outline per line with a restrained local tint. Removed per-block fracture scribbles, stacked bright rims and white wash. Bonded neighbours outside the completed lines are not included in the preview; actual scoring and bond clearing are unchanged. No board/camera shake or screen flash is introduced. Reusable line renderers and pooled footprint blocks avoid repeated material creation.

## Verification

Run **Bluzzle > Verify quiet layout and drags** while in Play. The coroutine restores preferences and the prior Game view resolution when finished.

- Actual Game view dimensions: 900 ? 1600, 1080 ? 2340 and 900 ? 1200.
- All five board/tray layouts in each mode at each dimension: 45 layout combinations.
- Off-centre grabs, legal to invalid to legal transitions, cancellation, invalid return, mode-specific tap rotation, edge placement and repeated Flip drags.
- Logical/visual candidate agreement, original material tint, all-or-none footprints and absence of invalid line highlights.
- Rush/Puzzle overlap rejection and legal Flip stamping; no stale modal over a newly opened gameplay page.
- Renderer bounds stay within the board/candidate/control regions; labels fit, essential text counts stay small and touch targets remain large.
- Editor-only simulated safe-area insets: top 100 pixels, bottom 70 pixels. All three modes checked.
- Existing 15-round rule, solution, score, save/resume, revive and progression checks.

Results: [quiet-layout-checks.txt](Verification/quiet-layout-checks.txt). These are Unity Editor Play checks of the actual input handler route, not a physical-device touch certification. The APK from the earlier garden-theme build has not been rebuilt for these changes.

Actual Unity captures:

- [Menu](Verification/quiet-menu.png)
- [Rush](Verification/quiet-rush.png)
- [Puzzle](Verification/quiet-puzzle.png)
- [Flip](Verification/quiet-flip.png)
- [Valid drag](Verification/quiet-drag-valid.png)
- [Invalid drag, no footprint](Verification/quiet-drag-invalid.png)

Scene-authored groups are refreshed under **Editable presentation** in Assets/Scenes/Bluzzle.unity. Only Menu UI is enabled by default. Use **Bluzzle > Refresh editable presentation layout** when intentionally regenerating these groups from the current generator; it replaces the presentation templates and preserves the other scene roots.
