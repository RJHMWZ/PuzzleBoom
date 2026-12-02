> Current version: Classic has been removed. The game now has Rush, Puzzle and Flip (five levels each) and the Sunny Garden theme. See [Demo-Levels.md](Demo-Levels.md) and [Garden-Assets.md](Garden-Assets.md). The reconstruction notes and captures below describe the earlier reference build.

# Bluzzle 重建工程与验证记录

更新：2026-11-29。当前是可运行的 Unity 游戏重建工程，四种模式均有完整的本地游玩流程。核心规则已做原版程序对照；像素级视觉、平台服务和 Android 实机验收仍有缺口，不能视为完整 1:1 验收通过。

## 打开与运行

- Unity：2022.3.62f3c1，URP 14，Input System 1.14，仅启用 Input System。
- 场景：Assets/Scenes/Bluzzle.unity。打开后进入 Play。
- Classic：拖放、点击旋转、行列消除、同色跨放置批次连锁、连击、对称奖励、阶段扩张、石块、上升行、金块、一次复活、存档继续。
- Rush：8×10 棋盘、120 秒倒计时、消除与连击加时、金块额外 5 秒、超时复活 20 秒。
- Puzzles：按关卡编号生成目标与方块；支持旋转、取回、Undo、Hint、Restart、胜利与下一关。
- Flip：按关卡编号生成棋盘与固定印章；后期支持两个印章，包含 Undo、Hint、Restart、最少步数与下一关。
- 主菜单、暂停、设置、教学、本机最高分、音效、音乐、振动、减少动画均已接入。
- 复活目前为本地按钮直接触发，未接广告服务。排行榜为本机成绩。

编辑器 Bluzzle 菜单提供规则检查、实际 Play 检查、预览和 Android 构建入口。设备模拟器会接管鼠标，编辑器鼠标验收使用普通 Game 视图。

## 原版来源与复现方法

参考 APK：C:/Users/yangjinsheng/Desktop/ShmoffeeStudios_Bluzzle.apk

SHA256：0017a959afeded4742542dd94082f8a9ac9135b04e6a900b7dd8d12c63db4919

原版包名为 com.shmoffeestudios.bluzzle，重建包名为 com.puzzleboom.bluzzle。原版的包签名、广告 ID 和账号服务未复制。

分析工具在离线 Unicorn 环境中执行 APK 的纯游戏函数，以原版输出作为对照。内存分配与有限 libc 调用由工具实现，遇到未支持的导入会失败。Android 应用本身和原版动态库没有加入 Unity 运行时。地址只适用于上述 APK 指纹。原始二进制保留在被 Git 忽略的 LocalReference/APK。

Python 依赖：pyelftools、unicorn。重新生成：

1. python Tools/extract_reference_rules.py --apk "C:/Users/yangjinsheng/Desktop/ShmoffeeStudios_Bluzzle.apk" --fixtures
2. python Tools/probe_game_rules.py
3. python Tools/probe_dealer_rules.py
4. python Tools/probe_event_rules.py
5. python Tools/probe_session_rules.py

规则和对照数据位于 Documentation/Reference。既有原版截图与操作视频位于 Documentation/Reference/Captures。

## 已完成的对照

| 检查 | 结果与范围 |
|---|---|
| 原版形状 | 13 个加权形状家族、37 个旋转/镜像变体 |
| Puzzles | 23 个关卡的目标、顺序与初始朝向一致，覆盖 1—20、25、50、100 关 |
| Flip | 同样 23 个关卡的尺寸、亮格、印章和 par 一致 |
| 计分 | 17 组 Classic/Rush 对照，覆盖单线、交叉线、同色连锁、连击宽限、金块、全清、石块、对称奖励和 Rush 加时 |
| 发牌与复活 | 21 组形状、颜色及随机状态对照，含稀疏/拥挤棋盘与后期阶段 |
| 棋盘事件 | 9 组石块、上升行、金块位置与随机状态对照 |
| 整局流程 | 连续 120 步原版 Classic 重放，每一步比较完整棋盘、得分、阶段、旋转、托盘、连击、倒计时及随机状态 |
| 存档继续 | 第 60 步退出到菜单后继续，剩余步骤仍一致；最终第 7 阶段，13544 分 |
| 实际 Unity Play | 合法/非法放置、消除、发牌、暂停、存档、四模式、解题、复活与界面导航通过 |
| 输入 | 真实 Windows 点击旋转通过；Input System 分帧放置通过；Android 同帧短点击、100ms 拖拽及连续印章通过 |
| Android | MuMu / API 32 / 900×1600 安装运行通过；Classic 消除与持久化状态、Puzzle 三块通关、Flip 两步通关、Rush 进入及计时已实测 |
| 编译 | 最近一次完成检查时无 C# 编译错误 |

完整结果见 Verification/core-checks.txt、apk-reference-checks.txt、playable-checks.txt、native-session-checks.txt、repeated-drag-checks.txt 和 android-device-checks.txt。独立样本与 120 步回放证明对应范围的一致性，不等于所有种子与所有关卡已经穷尽验证。

存档升级到版本 3，保存完整随机状态与一次复活标志。版本 1/2 旧档可继续，旧的错误阶段阈值会迁移，棋盘已有方块保留；旧档没有原版随机状态，因此从升级前的临时发牌序列无法追溯为原版序列。验证使用的存档和关卡进度已恢复。

## 画面与输入验收范围

已调整菜单、继续游戏、图标、文字描边、棋盘通道、拼图位置、Flip 印章及安全区。八块拼图托盘采用两排并上移，避免覆盖底部按钮。相机按当前屏幕尺寸重新计算比例，避免设备模拟器与 Game 视图切换后缩放错误。Motion 支持动画回调内取消或新建动画，避免迭代集合失效。

编辑器截图以 Verification/release-*.png 为准；Android 验证见 android-fast-drag-clear.png、android-puzzle-win.png、android-flip-win.png、android-rush.png 和 android-final-menu.png。audit-*、replica-*、validated-* 和早期 final-* 是过程截图，不代表最终状态。

Windows 自动化拖拽被编辑器合并成终点按下/释放，不能作为真实拖拽通过的证据；该项记为未确认。Android 模拟器中已验证短点击、拖拽、暂停和存档恢复。实测修复了同帧点击丢失、切换模式时点击误入新托盘、Flip 印章不回托盘的问题。实体手机的触摸取消、安全区与多种长宽比仍需验收。

仍待完成：
- 方块倒角、侧面高度、阴影、光照、文字笔画、按钮与图标的逐像素校准。
- 完整动画节奏、粒子数量、声音事件与背景主题的逐项原版对照。
- 原版菜单自动演示棋盘与飘落方块；当前菜单背景尚未完整重建。
- 原版广告复活流程、Play Games 登录、在线排行榜及相关服务。
- Android 实机安装、触摸拖放、安全区、音频同步、内存及持续帧率验收。

## Android 构建

入口：Bluzzle/Build Android，或 Bluzzle.EditorTools.BluzzlePlatform.Android。

配置：最低 API 24、目标 API 34、IL2CPP、ARM64 与 x86_64、Development 构建、仅 Input System。当前 SDK 有 API 34；此配置用于本地安装验证，不代表应用商店发布验收。

产物路径：Builds/Bluzzle.apk。最终构建成功，0 错误、0 警告，APK 为 76,119,358 字节（构建报告总字节数另含调试符号）。包 CRC、两种原生架构及清单已检查，安装和上述模拟器操作通过。最终 SHA256 与包信息见 Verification/android-artifact.json、android-package.txt；构建报告见 android-build.txt。本轮未在实体手机运行。

## 可复用资源

原版字体 LilitaOne-Regular.ttf 采用 OFL 1.1，音乐与音效附带 CC0 许可，已保留对应许可证。模型、界面与 C# 玩法由 Unity 工程重建。原版 GLSL 仅作为分析参考，字体与音频许可不代表整款游戏的授权。
