# Bluzzle 复刻进度与证据

## 当前门槛

第一阶段：APK 静态检查、可复用资源整理和首轮运行观察已完成。完整高阶段规则仍需逐项实测。第二阶段：视觉校准进行中。后续阶段尚未验收，不能将校准场景当作最终游戏。

当前场景没有输入、棋盘数据、消除与计分脚本，因此不能操作游戏。这是尚未实现的功能，不能描述为“可正常游玩”。

本轮修复：移除 BeveledBlockMesh 对未引用 LINQ 扩展 ToArray 的调用，消除 CS1061；修正薄倒角三角形因 Vector3.normalized 阈值产生零法线的问题，重新生成模型和场景。Unity 2022.3.62f2 已重新编译成功并进入 Play；58 个 MeshRenderer 的网格检查通过，两个 Shader 编译消息为 0。闪白、暗化、金色发光、扫光参数已在实际 Play 中分别渲染，亮度差异检查通过。结果见 Verification/phase2-runtime.txt、phase2-mesh-check.txt、surface-state-check.json；这些检查不代表玩法或完整视觉还原已验收。

## 实际环境

- Unity 2022.3.62f2 / URP 14.0.12，保留原有渲染管线配置。
- 原项目尚未安装 Input System，activeInputHandler=0；第三阶段接入，不能声称已使用新输入系统。
- APK 实际路径：Assets/Reference/ShmoffeeStudios_Bluzzle.apk。206 个文件，ZIP CRC 检查通过。
- 本机 MuMu 实例 2 可运行原版，ADB 127.0.0.1:16448，原生 framebuffer 900×1600。
- 模拟器 Windows 窗口捕获有时显示错误黑屏；ADB screencap 能取得正确画面，以后者为对照证据。

## 静态分析

完整逐文件路径、大小与 SHA256 见 Reference/apk-inventory.csv。原始解包内容在被 Git 忽略的 LocalReference/APK，不把 dex/so 导入 Unity。

Manifest：包名 com.shmoffeestudios.bluzzle，1.0 (1)，minSdk 24、targetSdk 36，竖屏，GLES 3。入口 com.aboelbisher.bluzzle.BluzzleActivity，含广告和 Play Games 服务。详见 manifest-tree.txt。重建不默认复制原应用广告 ID、签名、账户集成。

DEX：037，19458 个字符串、4645 个类型、3619 个类。游戏相关类为 BluzzleActivity、WlwActivity、WlwBridge、AudioWatcher、AdMobService、PlayGamesService 等；表明 Android 宿主和引擎桥接结构。不能从类名推定玩法。

两份 ELF 均为 64 位小端共享库，分别 AArch64 和 x86-64，依赖 EGL/GLESv3/android/log/dl/m/c。符号出现 BuildModels、MakeBlockModel、BluzzleGame、BluzzlePuzzle、BluzzleFlip、DefaultStages、MusicDirector、Feedback 等。记录仅作模块证据；未把机器码反编译或转换为 C#，未以符号名推定未观察规则。

assets 下只有字体、GLSL、音乐和音效，没有发现游戏模型、图集或背景图片。res 下 PNG/9patch/XML 属于 Android 打包资源，未将它们当作棋盘模型或游戏贴图。

## 许可证及资源

- LilitaOne-Regular.ttf：OFL 1.1，版权 Juan Montoreano，保留字体原文件及 OFL.txt；不修改保留字体名称。已导入 Assets/Art/Fonts。
- 7 个音乐：附带 Licenses.txt 声明 MintoDog Sci-fi Puzzle 系列 CC0。已原字节导入 Assets/Audio/Music。
- 23 个音效：License-Kenney.txt 明确覆盖整个 sounds 目录，CC0。已原字节导入 Assets/Audio/SFX。
- 未转码、重采样；音频时长、采样率和声道见 audio-inventory.json。Unity 导入/平台压缩设置需在音频阶段独立验证。
- GLSL 没有随附独立授权声明，保存为本项目参考证据；字体与音频的许可不能外推为整个游戏的授权。

## 已观察玩法（证据与范围）

截图路径均在 Reference/Captures，interaction-reference.mp4 为原版操作录屏。

| 项目 | 已确认 | 证据 |
|---|---|---|
| Classic 首局 | 6 列 8 行，三槽托盘，初始 3 次旋转 | 02、20 |
| 旋转 | 点击托盘形状旋转，扣 1 次；一次消除至少 2 条线可补充 | 07、21、22 |
| 放置 | 抬升至手指上方，释放吸附格子；已放单格得 1 分 | 23、录屏 |
| 发牌 | 当前三槽全部用完后补发一组 | 24、25 |
| 单行消除样本 | 单格 1 分，四格后 5 分，补两格消除后 17 分；该样本相当于格子分+10，其他奖励不能外推 | 23–25 |
| 消除 | 填满整行或整列；整组碎裂为附加规则 | 06、08、25 |
| 同色组 | 同色相邻组来自 2+ 次放置，被消除触及时整体碎裂，需记录 piece ID | 08 教学 |
| 金块 | 倒计时圆环，结束前通过消除线清除获得双倍分数 | 09 教学 |
| 阶段 | 棋盘增长，石块、上升行，发牌难度增长 | 10 教学；具体阈值未验证 |
| Puzzles | 填满不规则区域，点按旋转，可 Undo/Hint/Restart | 13 |
| Flip | 4×4 首关，T 形印章，翻转明暗，全暗获胜；首关 par=2 | 15 |
| Rush | 初始 2 分钟，首局 8×10，消除增加时间 | 17、18；具体加时量未验证 |
| 设置 | Music、Sound、Vibration、Reduce Motion、How to Play | 05 |

尚未确认：全部形状及权重、随机序列、关卡生成、阶段阈值、石块受击次数、上升行时机、连击中断与倍率、金块出现概率/时长、完整结算及复活、失效拖拽边界、Rush 加时、所有音乐和音效的准确事件映射。

## 视觉基准

Classic 900×1600：棋盘框约 x104–796 / y372–1223，单元水平间距约107 px，竖直间距约100 px；托盘中心 x200/450/698、y1340，旋转胶囊中心 y1505。顶部分数中心 x450/y100，最佳分数 y230。比例应按屏幕适配，勿锁死真实像素。

摄影机无可见左右偏转，纵向压缩比约0.93，据此初估相对地面法线倾角约21°；这是截图测量估计，不是从二进制得到的常量。

原方块是较宽倒角的塑料块，边角有明确平面与暗边；不是默认 Cube，也不是高度球化的圆角立方体。顶面有左上至右下对角软高光，前侧深色，阴影向右下。模型、灯光和颜色需在截图中共同校准。

background.glsl：屏幕高度 smoothstep 渐变；世界平面高斯光池 exp(-2·dot(d,d))；椭圆暗角强度0.35；主光阴影混合0.6；两个随机数相加形成±1/255三角分布抖动。不能用静态渐变图片替代。

block.glsl：顶面按法线计算 Gloss 软带与宽光泽；Schlick F0=.04 的 Rim 混合主题天空/地面色；世界平面轴(0.894427,-0.447214)的高斯 Glint；Dim 在 emission/flash 前作用；EmissionColor 黑色时回落自身颜色；Flash 加白。原引擎共用 lighting/shadows include 不在 assets 内，不能声称完整光照实现已直接取得。

## 验收原则

阶段必须记录 Unity 编译、实际 Play、截图与原版对比。视觉校准未通过时不进入玩法阶段。Android 真机、60FPS、内存与音频同步均未验证，不可作为已达成结果。

复现分析：`python Tools/inspect_apk.py --android-player "D:/Unity 2022.3.62f2/Unity 2022.3.62f2/Editor/Data/PlaybackEngines/AndroidPlayer"`，依赖 Python soundfile。截图：Tools/capture_reference.py。
