# Bluzzle 花园彩釉

## 在 Unity 中编辑

打开 `Assets/Scenes/Bluzzle.unity`。Hierarchy 的 **Editable presentation** 下有首页、三个玩法界面及通关操作区。首页的三张卡片使用可选中的 `RawImage`，可以调整尺寸、位置、颜色和图集区域。各玩法界面和通关操作区走现有场景模板的覆盖流程。

在 **Editable presentation → Porcelain studies** 中选中样板，再点 **Bluzzle → Porcelain → Preview selected study**。这里有五幅完成后的 Puzzle、Rush 横竖同消和 Flip 花朵与花苞。用 **Preview home** 返回首页预览。

在 `Assets/Settings/BluzzleGameTuning.asset` 的 **Porcelain garden • artwork** 修改 `Plates` 的偏移、缩放和颜色。样板与运行时共用这些参数。`Unfinished Ink` 调整拼图尚未完成时的颜料浓度，`Reveal Seconds` 调整完成时的显现时长，`Prediction Ink` 调整 Rush 瓷面裂缝和 Flip 盖章预告的强度。修改图案本身时可替换 `Assets/Art/Textures/PorcelainInlays.png` 的相应区域。

## 实机画面

`Documentation/Verification/Porcelain` 收录 540 × 960 Unity Game View 截图。带 `before-` 和 `after-` 前缀的是同机位对照，`puzzle-1.png` 至 `puzzle-5.png` 是五幅花画的通关画面。`rush.mp4`、`puzzle.mp4`、`flip.mp4` 各长 4.05 秒，均为真实游戏渲染的静音片段。Rush 录制用预先排好的横竖同消棋局展示当时版本的消除提示，完整通关验证另用正常发牌。

## 验证范围

- `levels.txt` 记录十五关的 Play 模式结果。Rush 通过正常发牌和拖放达到五个分数目标，倒计时、暂停、超时及恢复另行验证。Puzzle 检查五关花纹、提示、撤销、重开和下一关。Flip 检查五关翻转、连盖、越界撤销预告，以及实际结果与每格预告的一致性。
- `quiet-layout-checks.txt` 记录 900 × 1600、1080 × 2340、900 × 1200 三种竖屏下的布局和拖放，以及模拟安全区的验证。减少动画下的 Puzzle 和 Rush 使用静态反馈。
- 新增共享透明图集 **100,747 字节**。编辑器样板标为 EditorOnly。已恢复验证前的存档和设置。Android 真机触控、GPU 性能和新版 APK 体积尚未实测。
