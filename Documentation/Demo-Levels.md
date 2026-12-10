# PuzzleBoom 试玩版

| 场景 | 玩法 | 试玩流程 |
| --- | --- | --- |
| `Assets/Scenes/Mosaic.unity` | 花纹拼图 | 进入第 1 关，通关后点「下一关」，第 10 关完成后弹出尾卡 |
| `Assets/Scenes/Flip.unity` | 花朵翻转 | 进入第 1 关，通关后点「下一关」，第 10 关完成后弹出尾卡 |

刷新试玩或重新打开场景会从第 1 关开始。游戏失败和主动重开会重试当前关。关卡数据由 `LevelFactory` 提供，时限和步数配置在 `Assets/Settings/BluzzleGameTuning.asset`。

## 素材与中台配置

两个场景的 **Bluzzle game → Config Manager** 可配置 Logo、Icon、下载按钮背景、可选下载提示图、按钮与尾卡文案、底部入口开关和商店链接。默认品牌素材来自公司模板的 ChristmasBlockBlast 场景，包括 Color Block Logo、应用图标和圣诞下载按钮背景。 [公司模板](https://github.com/RJHMWZ/puzzleTemplete/tree/feature/christmas-blockblast-replica)

尾卡和游戏内下载入口共用 CTA。Google 和 Meta 打包后调用各自的渠道 API。Unity 和 AppLovin 优先使用导出包或中台的渠道链接，留空时使用场景链接。场景预填公司模板的 ColorBlock iOS 链接，Android 等待运营提供。进度按通关数计算，第 3、5、8 关完成时分别触发 25%、50%、75%，第 10 关完成时触发通关与尾卡事件。

## 分场景导出

1. Unity 里执行 **ExportTools → Prepare Mosaic** 或 **ExportTools → Prepare Flip**。该操作写入本次 Playworks 的启动场景和创意名称。
2. 在 **Tools → Unity Playworks Plugin** 生成对应场景的原始 Luna ZIP。
3. 打开 **ExportTools → Open Window**，选择本次生成的 ZIP 和渠道，点「导出本地包」。HTML、Playground 配置和 ZIP 输出到 `Builds/Playable/`。中台上传使用窗口内的「导出并上传」。

## 待运营确认

| 项目 | 需要提供或确认 |
| --- | --- |
| 上线品牌 | 确认沿用模板的 Color Block Logo 和 Icon，或提供 PuzzleBoom 正式透明 Logo、方形 Icon、下载按钮背景及可选下载提示图 |
| 商店跳转 | 确认 iOS 是否沿用 ColorBlock，提供正式 Android Google Play 链接，以及 Google / Meta 广告后台的最终 CTA 目标 |
| 中台发布 | 提供 Mosaic、Flip 各自的项目或创意 ID、投放渠道、素材命名及预览图规格 |
| 侧边栏与桌面访问 | 提供目标平台、入口规范或 SDK、两种玩法的回流链接或参数，以及入口文案与图标 |
