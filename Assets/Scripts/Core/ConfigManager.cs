using Luna.Unity;
using UnityEngine;

namespace Manager
{
    public enum AnalyticsProgressSelection
    {
        关闭进度 = 0,
        通关进度 = 3
    }

    // Keep the template's component and field names for Luna Playground overrides.
    public sealed class ConfigManager : MonoBehaviour
    {
        [LunaPlaygroundAsset("Logo", 1, "Image Settings")]
        public Texture2D LogPic;

        [LunaPlaygroundAsset("Icon", 2, "Image Settings")]
        public Texture2D IconPic;

        [LunaPlaygroundAsset("下载按钮背景", 5, "Image Settings")]
        public Texture2D BGBUTTON;

        [LunaPlaygroundAsset("下载提示图", 6, "Image Settings")]
        public Texture2D DownloadHintPic;

        [LunaPlaygroundField("底部下载入口", 60, "CTA")]
        public bool ShowBottomCta = true;

        [LunaPlaygroundField("下载按钮文案", 61, "CTA")]
        public string InstallText = "INSTALL";

        [LunaPlaygroundField("尾卡文案", 62, "CTA")]
        public string EndCardTitle = "ALL LEVELS COMPLETE";

        [LunaPlaygroundField("iOS 跳转链接", 63, "CTA")]
        public string IosLink = "https://apps.apple.com/us/app/colorblock-combo-blast/id6478063606?mt=8";

        [LunaPlaygroundField("Android 跳转链接", 64, "CTA")]
        public string AndroidLink = "";

        [LunaPlaygroundField("是否使用中台配置", 0, "Analytics")]
        public bool UsePlatformConfig = true;

        [LunaPlaygroundField("进度类型", 52, "Analytics")]
        public AnalyticsProgressSelection AnalyticsProgressType = AnalyticsProgressSelection.通关进度;

        [LunaPlaygroundField("输出打点调试日志", 59, "打点高级设置")]
        public bool AnalyticsDebugLog;
    }
}
