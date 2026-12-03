using System;
using System.Collections.Generic;

namespace Bluzzle.Presentation
{
    public static class GameText
    {
        private const string LevelPrefix="LEVEL ";
        private const string LevelFormat="第 {0} 关";
        public const string MovesFormat="剩 {0} 步";

        // Keep the copy separate from scene keys and button names so an English
        // presentation can reuse the same layouts, saves, and editor checks.
        private static readonly Dictionary<string,string> SimplifiedChinese=new Dictionary<string,string>(StringComparer.Ordinal)
        {
            ["BLUZZLE"]="花开成画",
            ["FLIP"]="花朵翻转",
            ["MOSAIC"]="花纹拼图",
            ["FLIP LEVELS"]="花朵翻转 · 选关",
            ["MOSAIC LEVELS"]="花纹拼图 · 选关",
            ["UNDO"]="撤销",
            ["HINT"]="提示",
            ["RESTART"]="重开",
            ["PAUSED"]="已暂停",
            ["RESUME"]="继续",
            ["MENU"]="返回首页",
            ["SETTINGS"]="设置",
            ["MUSIC"]="音乐",
            ["SOUND"]="音效",
            ["VIBRATION"]="振动",
            ["TIME UP"]="时间到",
            ["OUT OF MOVES"]="步数用完了",
            ["TRY AGAIN"]="再试一次",
            ["LEVELS"]="返回选关",
            ["NEXT"]="下一关",
            ["LEVEL COMPLETE"]="过关啦",
            ["RESTART LEVEL?"]="要重开本关吗？",
            ["Start this level from the beginning?"]="本关进度将清空。",
            ["CANCEL"]="取消",
            ["KEEP PLAYING"]="继续本关",
            ["FIT THE PIECES"]="拼出完整花纹",
            ["TWO STAMPS"]="两种印章",
            ["CLOSE EVERY FLOWER"]="让所有花朵合拢",
            ["Tap a piece to turn it."]="轻点拼块即可旋转。",
            ["Leave room for the long piece.\nIf you get stuck, Hint marks a piece to move."]="给长拼块留出位置。\n卡住时，点「提示」看该挪的块。",
            ["Try either stamp. Look at the preview\nbefore you drop."]="两种印章都能用。\n放下前，先看看格子会怎么变。",
            ["One drop still uses one move."]="每盖一次印章，消耗一步。",
            ["Every tile under the stamp flips."]="印章盖住的每一格都会翻转。",
            ["Drag the stamp to start the clock."]="拖动印章后开始计时。",
            ["GOT IT"]="明白了",
            ["HOW TO PLAY"]="玩法说明",
            ["Drag pieces to fill the shape.\nTap a tray piece to rotate it."]="拖动拼块，填满目标图形。\n轻点托盘里的拼块即可旋转。",
            ["Close every flower.\nA stamp flips every tile it covers."]="让所有花朵合拢。\n印章盖住的每一格都会翻转。",
            ["Flip: close every flower.\nMosaic: fit the pieces into the shape."]="花朵翻转：让所有花朵合拢。\n花纹拼图：用拼块填满目标图形。",
            ["Finish before time or moves run out.\nEach valid drop costs one move.\nUndo keeps spent moves."]="请在时间或步数用完前过关。\n每次有效放置消耗一步。\n首关每次挑战可免费撤销一步。",
            ["Move the marked piece"]="请挪开标出的拼块",
            ["Free undo. 1 move restored"]="免费撤销，已返还 1 步",
            ["Undo keeps spent moves"]="撤销不返还已用步数",
            ["Daisy"]="雏菊",
            ["Apple blossom"]="苹果花",
            ["Olive"]="橄榄枝",
            ["Poppy"]="虞美人",
            ["Bluebells"]="蓝铃花"
        };

        public static string Display(string label)
        {
            if(string.IsNullOrEmpty(label))return label;
            if(SimplifiedChinese.TryGetValue(label,out string translated))return translated;
            if(label.StartsWith(LevelPrefix,StringComparison.Ordinal)&&int.TryParse(label.Substring(LevelPrefix.Length),out int level))
                return string.Format(LevelFormat,level);
            return label;
        }

#if UNITY_EDITOR
        public static IEnumerable<string> ChineseCopy
        {
            get
            {
                foreach(var value in SimplifiedChinese.Values)yield return value;
                yield return LevelFormat;
                yield return MovesFormat;
            }
        }
#endif
    }
}
