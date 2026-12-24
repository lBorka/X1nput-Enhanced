using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace X1nputConfigurator.Misc
{
    public static class Loc
    {
        private static bool _isChinese = true;
        private static bool _initialized = false;

        private static string LangFile
        {
            get { return Path.Combine(PresetManager.PresetsDir, "_lang.txt"); }
        }

        public static bool IsChinese
        {
            get
            {
                EnsureInitialized();
                return _isChinese;
            }
        }

        private static void EnsureInitialized()
        {
            if (_initialized)
                return;

            _initialized = true;
            try
            {
                if (File.Exists(LangFile))
                {
                    var saved = File.ReadAllText(LangFile, Encoding.UTF8).Trim().ToLowerInvariant();
                    if (saved == "en") { _isChinese = false; return; }
                    if (saved == "zh") { _isChinese = true; return; }
                }
            }
            catch
            {
            }

            _isChinese = string.Equals(
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
                "zh",
                StringComparison.OrdinalIgnoreCase);
        }

        public static void SetLanguage(bool isChinese)
        {
            _initialized = true;
            _isChinese = isChinese;
            try
            {
                PresetManager.EnsurePresetsDirectory();
                File.WriteAllText(LangFile, isChinese ? "zh" : "en", new UTF8Encoding(false));
            }
            catch
            {
            }
        }

        public static string T(string key)
        {
            EnsureInitialized();
            var dict = _isChinese ? Zh : En;
            string val;
            if (dict.TryGetValue(key, out val))
                return val;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        private static readonly Dictionary<string, string> Zh = new Dictionary<string, string>
        {
            { "AppTitle", "X1nput Enhanced · 扳机震动配置器" },
            { "TabInject", "游戏注入" },
            { "TabTune", "扳机调校" },
            { "TabDevice", "手柄检测" },
            { "TopPresetLabel", "当前方案" },
            { "TopPresetTip", "切换预设会自动写入 X1nput.ini；若游戏已注入，请在“游戏注入”页点击“重载配置”生效" },
            { "LangBtn", "EN" },
            { "LangBtnTip", "切换为英文界面 / Switch to English" },
            { "StatusIdle", "待注入" },
            { "StatusInjected", "已注入 {0} 个进程" },
            { "DismissTip", "关闭提示" },

            { "InjectableTitle", "可注入进程" },
            { "InjectableSub", "仅显示当前已加载 XInput 手柄接口的程序" },
            { "BtnRefresh", "刷新列表" },
            { "BtnRefreshTip", "重新扫描正在运行的游戏进程" },
            { "EmptyInjectableTitle", "暂未检测到可注入的游戏" },
            { "EmptyInjectableSub", "请先启动游戏进入主菜单，再点击右上角“刷新列表”" },
            { "ChkOverride", "注入/重载时覆盖游戏目录配置" },
            { "ChkOverrideTip", "自动将当前 X1nput.ini 复制到游戏目录；取消后需自行手动替换游戏目录内的配置" },
            { "BtnInject", "注入游戏" },
            { "BtnInjectTip", "将 X1nput 注入到上方选中的游戏进程" },

            { "InjectedTitle", "已注入进程" },
            { "InjectedSub", "仅限单人剧情模式使用，关闭游戏后自动恢复原样" },
            { "EmptyInjectedTitle", "当前没有已注入的进程" },
            { "EmptyInjectedSub", "从左侧列表选中游戏（如 tlou-i / RDR2）后点击“注入游戏”" },
            { "BtnUnload", "卸载" },
            { "BtnUnloadTip", "从选中进程卸载 X1nput 并恢复游戏原始震动" },
            { "BtnReload", "重载配置" },
            { "BtnReloadTip", "切换方案或调参后，热重载最新 X1nput.ini 到选中的游戏进程" },

            { "PresetSectionLabel", "预设方案" },
            { "PresetNameLabel", "方案名称" },
            { "PresetNameTip", "输入新名称另存为方案，或保持原名覆盖更新" },
            { "BtnSavePreset", "保存方案" },
            { "BtnSavePresetTip", "将当前扳机和握把参数保存为独立方案，并同时应用到 X1nput.ini" },
            { "BtnDeletePreset", "删除方案" },
            { "BtnDeletePresetTip", "删除选中的预设文件（不影响当前正在使用的配置）" },

            { "CurveTitle", "实时扳机响应曲线" },
            { "CurveSub", "按压深度 (X) 与马达输出 (Y) 的实时映射" },
            { "CurveSummary", "半按 50%：LT {0:0}% / RT {1:0}%   ·   全按 100%：LT {2:0}% / RT {3:0}%" },

            { "GripTitle", "握把马达" },
            { "LeftGripLabel", "左握把强度" },
            { "RightGripLabel", "右握把强度" },
            { "ChkSwapSides", "互换左右握把马达（一般无需开启）" },

            { "LtTitle", "左扳机（瞄准 / 刹车）" },
            { "RtTitle", "右扳机（开火 / 拉弓 / 油门）" },
            { "StrengthLabel", "震动强度" },
            { "CurveLabel", "按压曲线" },
            { "LtCurveTip", "数值越大需要按得越深才起震；≤ 1.0 时不按扳机也同步震动" },
            { "RtCurveTip", "数值越大需要按得越深才起震；建议射击游戏设为 5 ~ 15" },
            { "LinkLabel", "震动联动" },
            { "LinkRight", "右马达（高频）" },
            { "LinkLeft", "左马达（低频）" },
            { "LinkBoth", "双马达平均" },
            { "LinkAuto", "取较大值（最脆）" },

            { "AdvHeader", "高级选项 · 兼容旧版设备 ID（一般无需修改）" },
            { "AdvNote", "X1nput v3.2 底层已自动识别当前 Xbox 手柄，以下 ID 仅用于“手柄检测”页扫描设备。" },
            { "VendorIdLabel", "厂商 ID" },
            { "ProductIdLabel", "产品 ID" },
            { "BtnApplyConfig", "仅应用到当前配置" },
            { "BtnApplyConfigTip", "直接写入 X1nput.ini 而不新建或覆盖预设方案" },

            { "ChkAuto", "自动识别" },
            { "ChkAutoTip", "自动识别当前 XInput 目标手柄（推荐保持开启）" },
            { "ChkMulti", "多手柄手动绑定" },
            { "ChkMultiTip", "开启自动识别时一般无需勾选此项" },
            { "BtnRefreshDev", "刷新设备" },
            { "EmptyDevTitle", "未检测到匹配当前厂商 ID 的 Xbox HID 设备" },
            { "EmptyDevSub", "提示：部分第三方 Xbox 授权手柄厂商 ID 与微软 (1118) 不同，但 X1nput v3.2 注入时会自动生效，无需在此绑定" },
            { "BtnSetDefault", "设为默认" },
            { "BtnTestRumble", "测试震动" },
            { "BtnTestRumbleTip", "向选中的手柄发送一次短脉冲测试震动（含扳机马达）" },
            { "MultiSlotLabel", "多手柄槽位绑定：" },
            { "BtnSlot1", "手柄 1" },
            { "BtnSlot2", "手柄 2" },
            { "BtnSlot3", "手柄 3" },
            { "BtnSlot4", "手柄 4" },

            { "DefaultPresetName", "Default" },
            { "CtrlWired", "Xbox 手柄（有线）" },
            { "CtrlOneSWireless", "Xbox One S 手柄（无线）" },
            { "CtrlOneSBT", "Xbox One S 手柄（蓝牙）" },
            { "CtrlSeriesWireless", "Xbox Series X/S 手柄（无线）" },
            { "CtrlSeriesBT", "Xbox Series X/S 手柄（蓝牙）" },
            { "CtrlUnknown", "HID 手柄设备 (PID: {0})" },

            { "TipUseDefault", "将选中的设备设为默认手柄\n当前使用（厂商 ID：{0}，产品 ID：{1}）" },
            { "TipUseDefaultEmpty", "将选中的设备设为默认手柄" },
            { "TipSlotBound", "设为 {0} 号手柄\n当前绑定（{1}）" },
            { "TipSlotEmpty", "设为 {0} 号手柄" },

            { "MsgPresetAppliedReload", "已切换到方案“{0}”。请点击“重载配置”让已注入游戏实时生效。" },
            { "MsgPresetApplied", "已切换到方案“{0}”。" },
            { "MsgPresetLoadedReload", "已加载方案“{0}”。前往“游戏注入”点击“重载配置”即可实时生效。" },
            { "MsgPresetLoaded", "已加载方案“{0}”。" },
            { "MsgSelectInject", "请先在“可注入进程”列表中选中一个游戏进程。" },
            { "MsgInjectSuccess", "已成功注入 {0}，现在可以切回游戏体验扳机震动。" },
            { "MsgInjectFailTitle", "注入失败" },
            { "MsgInjectFailBody", "注入失败！\n\n请确认：\n1. 已以管理员身份运行本程序；\n2. 同目录下存在 X1nput.dll 和 X1nput64.dll；\n3. 游戏进程仍在运行中。" },
            { "MsgSelectUnload", "请先在“已注入进程”列表中选中要卸载的进程。" },
            { "MsgUnloadSuccess", "已从 {0} 卸载 X1nput，游戏已恢复原始震动。" },
            { "MsgUnloadFailTitle", "卸载失败" },
            { "MsgUnloadFailBody", "卸载失败，请确认已以管理员身份运行本程序后重试。" },
            { "MsgSelectReload", "请先在“已注入进程”列表中选中要重载的游戏进程。" },
            { "MsgReloadSuccess", "已将最新配置热重载到 {0}。" },
            { "MsgReloadFailTitle", "重载失败" },
            { "MsgReloadFailBody", "重载失败，请点击“刷新列表”确认进程状态，或以管理员身份运行本程序后重试。" },
            { "MsgCopyFailTitle", "覆盖配置失败" },
            { "MsgCopyFailBody", "复制 X1nput.ini 到游戏目录失败：\n{0}\n\n请以管理员身份运行本程序后重试。" },
            { "MsgPresetSavedReload", "方案“{0}”已保存并应用。前往“游戏注入”点击“重载配置”即可在游戏中生效。" },
            { "MsgPresetSaved", "方案“{0}”已保存并设为当前配置。" },
            { "MsgSelectDelete", "请先在左侧下拉框中选择要删除的预设方案。" },
            { "MsgDeleteConfirmTitle", "确认删除方案" },
            { "MsgDeleteConfirmBody", "确定要删除方案“{0}”吗？\n（仅删除预设文件，不会影响当前正在生效的 X1nput.ini）" },
            { "MsgPresetDeleted", "已删除方案“{0}”。" },
            { "MsgConfigSavedReload", "当前配置已写入 X1nput.ini。前往“游戏注入”点击“重载配置”即可在游戏中生效。" },
            { "MsgConfigSaved", "当前配置已写入 X1nput.ini。" },
            { "MsgSelectDevTest", "请先在列表中选中一个手柄再测试震动。" },
            { "MsgTestSent", "已向选中手柄发送测试脉冲震动。" },
            { "MsgSelectDev", "请先在列表中选中一个手柄设备。" },
            { "MsgSetDefaultOk", "已将产品 ID ({0}) 设为默认手柄。" },
            { "MsgBindSlotOk", "已绑定到 {0} 号手柄。" },

            { "ErrPresetEmpty", "请输入方案名称。" },
            { "ErrPresetLong", "方案名称不能超过 64 个字符。" },
            { "ErrPresetDots", "方案名称不能为“.”或“..”。" },
            { "ErrPresetChars", "方案名称不能包含 \\ / : * ? \" < > | 等非法字符。" },
            { "ErrLeftStrength", "“左扳机强度”必须在 0.0 到 1.0 之间（超过 1.0 会导致底层数值溢出）。" },
            { "ErrRightStrength", "“右扳机强度”必须在 0.0 到 1.0 之间（超过 1.0 会导致底层数值溢出）。" },
            { "ErrLeftBase", "“左扳机按压曲线”格式不正确，请输入非负数字（例如 20.0）。" },
            { "ErrRightBase", "“右扳机按压曲线”格式不正确，请输入非负数字（例如 10.0）。" },
            { "ErrLeftMotor", "“左握把强度”必须在 0.0 到 1.0 之间（超过 1.0 会导致底层数值溢出）。" },
            { "ErrRightMotor", "“右握把强度”必须在 0.0 到 1.0 之间（超过 1.0 会导致底层数值溢出）。" },
            { "ErrVendorId", "“厂商 ID”必须为非负整数（微软默认为 1118）。" },
            { "ErrProductId", "“产品 ID”必须为非负整数。" }
        };

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "AppTitle", "X1nput Enhanced · Impulse Trigger Configurator" },
            { "TabInject", "Injection" },
            { "TabTune", "Triggers" },
            { "TabDevice", "Devices" },
            { "TopPresetLabel", "Preset" },
            { "TopPresetTip", "Selecting a preset updates X1nput.ini; click Reload on the Injection tab for active games" },
            { "LangBtn", "中文" },
            { "LangBtnTip", "Switch to Chinese / 切换为中文界面" },
            { "StatusIdle", "Idle" },
            { "StatusInjected", "{0} Injected" },
            { "DismissTip", "Dismiss" },

            { "InjectableTitle", "Available Processes" },
            { "InjectableSub", "Shows running apps that have loaded XInput" },
            { "BtnRefresh", "Refresh" },
            { "BtnRefreshTip", "Scan running game processes" },
            { "EmptyInjectableTitle", "No injectable games detected" },
            { "EmptyInjectableSub", "Launch your game to the main menu, then click Refresh" },
            { "ChkOverride", "Sync config to game folder" },
            { "ChkOverrideTip", "Automatically overrides X1nput.ini next to the game executable" },
            { "BtnInject", "Inject" },
            { "BtnInjectTip", "Inject X1nput into the selected game process" },

            { "InjectedTitle", "Injected Processes" },
            { "InjectedSub", "Single-player only; restores automatically when game closes" },
            { "EmptyInjectedTitle", "No active injections" },
            { "EmptyInjectedSub", "Select a game (e.g. tlou-i / RDR2) on the left and click Inject" },
            { "BtnUnload", "Unload" },
            { "BtnUnloadTip", "Unload X1nput from the selected process" },
            { "BtnReload", "Reload" },
            { "BtnReloadTip", "Hot-reload the latest X1nput.ini into the selected game" },

            { "PresetSectionLabel", "Preset" },
            { "PresetNameLabel", "Name" },
            { "PresetNameTip", "Enter a new preset name or keep the existing name to overwrite" },
            { "BtnSavePreset", "Save Preset" },
            { "BtnSavePresetTip", "Save current trigger & grip values as a preset and apply to X1nput.ini" },
            { "BtnDeletePreset", "Delete" },
            { "BtnDeletePresetTip", "Delete the selected preset file (keeps active X1nput.ini intact)" },

            { "CurveTitle", "Live Trigger Response Curve" },
            { "CurveSub", "Real-time trigger travel (X) to motor output (Y)" },
            { "CurveSummary", "Half 50%: LT {0:0}% / RT {1:0}%   ·   Full 100%: LT {2:0}% / RT {3:0}%" },

            { "GripTitle", "Grip Motors" },
            { "LeftGripLabel", "Left Grip" },
            { "RightGripLabel", "Right Grip" },
            { "ChkSwapSides", "Swap left and right grip motors" },

            { "LtTitle", "Left Trigger (Aim / Brake)" },
            { "RtTitle", "Right Trigger (Fire / Bow / Gas)" },
            { "StrengthLabel", "Strength" },
            { "CurveLabel", "Curve Base" },
            { "LtCurveTip", "Higher values require deeper press; values <= 1.0 vibrate without pressing" },
            { "RtCurveTip", "Higher values require deeper press; 5 - 15 works well for shooters" },
            { "LinkLabel", "Motor Link" },
            { "LinkRight", "Right Motor (High Freq)" },
            { "LinkLeft", "Left Motor (Low Freq)" },
            { "LinkBoth", "Average Both Motors" },
            { "LinkAuto", "Higher of Both (Crisp)" },

            { "AdvHeader", "Advanced · Legacy Device IDs (Usually Not Needed)" },
            { "AdvNote", "X1nput v3.2 detects Xbox controllers automatically. These IDs are only used for HID scanning in the Devices tab." },
            { "VendorIdLabel", "Vendor ID" },
            { "ProductIdLabel", "Product ID" },
            { "BtnApplyConfig", "Apply Only" },
            { "BtnApplyConfigTip", "Write directly to X1nput.ini without saving a preset" },

            { "ChkAuto", "Automatic" },
            { "ChkAutoTip", "Automatically target active XInput controller (recommended)" },
            { "ChkMulti", "Multi-Controller" },
            { "ChkMultiTip", "Manual slot binding (usually unnecessary when Automatic is on)" },
            { "BtnRefreshDev", "Refresh" },
            { "EmptyDevTitle", "No matching Xbox HID devices found" },
            { "EmptyDevSub", "Note: Third-party Xbox-licensed controllers may use a different Vendor ID, yet still work automatically with X1nput v3.2 injection." },
            { "BtnSetDefault", "Set Default" },
            { "BtnTestRumble", "Test Rumble" },
            { "BtnTestRumbleTip", "Send a short test pulse to the selected controller (including triggers)" },
            { "MultiSlotLabel", "Controller Slots:" },
            { "BtnSlot1", "Slot 1" },
            { "BtnSlot2", "Slot 2" },
            { "BtnSlot3", "Slot 3" },
            { "BtnSlot4", "Slot 4" },

            { "DefaultPresetName", "Default" },
            { "CtrlWired", "Xbox Controller (Wired)" },
            { "CtrlOneSWireless", "Xbox One S Controller (Wireless)" },
            { "CtrlOneSBT", "Xbox One S Controller (Bluetooth)" },
            { "CtrlSeriesWireless", "Xbox Series X/S Controller (Wireless)" },
            { "CtrlSeriesBT", "Xbox Series X/S Controller (Bluetooth)" },
            { "CtrlUnknown", "HID Controller (PID: {0})" },

            { "TipUseDefault", "Set selected device as default\nCurrent (VendorID: {0}, ProductID: {1})" },
            { "TipUseDefaultEmpty", "Set selected device as default controller" },
            { "TipSlotBound", "Bind as controller #{0}\nCurrent ({1})" },
            { "TipSlotEmpty", "Bind as controller #{0}" },

            { "MsgPresetAppliedReload", "Switched to preset \"{0}\". Click Reload to apply to active games." },
            { "MsgPresetApplied", "Switched to preset \"{0}\"." },
            { "MsgPresetLoadedReload", "Loaded preset \"{0}\". Go to Injection and click Reload to apply live." },
            { "MsgPresetLoaded", "Loaded preset \"{0}\"." },
            { "MsgSelectInject", "Select a game process in Available Processes first." },
            { "MsgInjectSuccess", "Injected into {0}. Switch back to your game to test trigger rumble." },
            { "MsgInjectFailTitle", "Injection Failed" },
            { "MsgInjectFailBody", "Injection failed.\n\nPlease verify:\n1. Running as Administrator;\n2. X1nput.dll and X1nput64.dll exist in this folder;\n3. The game process is still running." },
            { "MsgSelectUnload", "Select an injected process to unload first." },
            { "MsgUnloadSuccess", "Unloaded X1nput from {0}. Original vibration restored." },
            { "MsgUnloadFailTitle", "Unload Failed" },
            { "MsgUnloadFailBody", "Unload failed. Please run as Administrator and try again." },
            { "MsgSelectReload", "Select an injected process to reload first." },
            { "MsgReloadSuccess", "Hot-reloaded latest settings into {0}." },
            { "MsgReloadFailTitle", "Reload Failed" },
            { "MsgReloadFailBody", "Reload failed. Click Refresh to verify process status or run as Administrator." },
            { "MsgCopyFailTitle", "Copy Config Failed" },
            { "MsgCopyFailBody", "Failed to copy X1nput.ini to the game folder:\n{0}\n\nPlease run as Administrator and try again." },
            { "MsgPresetSavedReload", "Saved preset \"{0}\". Go to Injection and click Reload to apply live." },
            { "MsgPresetSaved", "Saved and applied preset \"{0}\"." },
            { "MsgSelectDelete", "Select a preset to delete from the dropdown first." },
            { "MsgDeleteConfirmTitle", "Delete Preset" },
            { "MsgDeleteConfirmBody", "Delete preset \"{0}\"?\n(Only removes the preset file; current X1nput.ini is kept.)" },
            { "MsgPresetDeleted", "Deleted preset \"{0}\"." },
            { "MsgConfigSavedReload", "Saved to X1nput.ini. Go to Injection and click Reload to apply live." },
            { "MsgConfigSaved", "Saved current settings to X1nput.ini." },
            { "MsgSelectDevTest", "Select a controller from the list to test rumble." },
            { "MsgTestSent", "Sent test rumble pulse to the selected controller." },
            { "MsgSelectDev", "Select a controller from the list first." },
            { "MsgSetDefaultOk", "Set Product ID ({0}) as default controller." },
            { "MsgBindSlotOk", "Bound to controller slot #{0}." },

            { "ErrPresetEmpty", "Please enter a preset name." },
            { "ErrPresetLong", "Preset name cannot exceed 64 characters." },
            { "ErrPresetDots", "Preset name cannot be \".\" or \"..\"." },
            { "ErrPresetChars", "Preset name cannot contain \\ / : * ? \" < > |." },
            { "ErrLeftStrength", "Left Trigger Strength must be between 0.0 and 1.0." },
            { "ErrRightStrength", "Right Trigger Strength must be between 0.0 and 1.0." },
            { "ErrLeftBase", "Left Trigger Curve Base must be a non-negative number (e.g. 20.0)." },
            { "ErrRightBase", "Right Trigger Curve Base must be a non-negative number (e.g. 10.0)." },
            { "ErrLeftMotor", "Left Grip Strength must be between 0.0 and 1.0." },
            { "ErrRightMotor", "Right Grip Strength must be between 0.0 and 1.0." },
            { "ErrVendorId", "Vendor ID must be a non-negative integer (1118 for Microsoft)." },
            { "ErrProductId", "Product ID must be a non-negative integer." }
        };
    }
}
