using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace X1nputConfigurator.Misc
{
    public static class PresetManager
    {
        public static event Action PresetsChanged;

        public static string PresetsDir
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Presets"); }
        }

        public static void EnsurePresetsDirectory()
        {
            if (!Directory.Exists(PresetsDir))
            {
                Directory.CreateDirectory(PresetsDir);
            }
        }

        public static void EnsureDefaultPreset()
        {
            EnsurePresetsDirectory();
            var files = Directory.GetFiles(PresetsDir, "*.ini");
            if (files.Length == 0)
            {
                const string defaultName = "Default";
                var path = GetPresetPath(defaultName);
                var preset = new IniFile(path);
                preset.IniWriteValue("Triggers", "LeftStrength", "0.7");
                preset.IniWriteValue("Triggers", "RightStrength", "1.0");
                preset.IniWriteValue("Triggers", "LeftInputModifierBase", "20.0");
                preset.IniWriteValue("Triggers", "RightInputModifierBase", "10.0");
                preset.IniWriteValue("Triggers", "LeftTriggerLink", "2");
                preset.IniWriteValue("Triggers", "RightTriggerLink", "3");
                preset.IniWriteValue("Motors", "LeftStrength", "1.0");
                preset.IniWriteValue("Motors", "RightStrength", "1.0");
                preset.IniWriteValue("Motors", "SwapSides", "False");

                if (string.IsNullOrEmpty(GetCurrentPresetName()))
                {
                    SetCurrentPresetName(defaultName);
                }
            }
        }

        public static string GetPresetPath(string name)
        {
            return Path.Combine(PresetsDir, name + ".ini");
        }

        public static List<string> GetPresetNames()
        {
            EnsureDefaultPreset();
            var files = Directory.GetFiles(PresetsDir, "*.ini");
            var names = new List<string>();
            foreach (var file in files)
            {
                names.Add(Path.GetFileNameWithoutExtension(file));
            }
            names.Sort(StringComparer.CurrentCultureIgnoreCase);
            return names;
        }

        private static string CurrentPresetFile
        {
            get { return Path.Combine(PresetsDir, "_current.txt"); }
        }

        public static string GetCurrentPresetName()
        {
            try
            {
                if (File.Exists(CurrentPresetFile))
                    return File.ReadAllText(CurrentPresetFile, System.Text.Encoding.UTF8).Trim();
            }
            catch
            {
            }
            return "";
        }

        public static void SetCurrentPresetName(string name)
        {
            try
            {
                EnsurePresetsDirectory();
                File.WriteAllText(CurrentPresetFile, name ?? "", System.Text.Encoding.UTF8);
            }
            catch
            {
            }
        }

        public static void ClearCurrentPreset()
        {
            SetCurrentPresetName("");
            NotifyChanged();
        }

        public static bool IsValidPresetName(string rawName, out string trimmedName, out string errorMessage)
        {
            trimmedName = (rawName ?? "").Trim();
            if (string.IsNullOrEmpty(trimmedName))
            {
                errorMessage = Loc.T("ErrPresetEmpty");
                return false;
            }
            if (trimmedName.Length > 64)
            {
                errorMessage = Loc.T("ErrPresetLong");
                return false;
            }
            if (trimmedName == "." || trimmedName == "..")
            {
                errorMessage = Loc.T("ErrPresetDots");
                return false;
            }
            var invalidChars = Path.GetInvalidFileNameChars();
            if (trimmedName.IndexOfAny(invalidChars) >= 0)
            {
                errorMessage = Loc.T("ErrPresetChars");
                return false;
            }
            errorMessage = null;
            return true;
        }

        public static bool ApplyPreset(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            var path = GetPresetPath(name);
            if (!File.Exists(path))
                return false;

            var preset = new IniFile(path);

            var leftStrength = preset.IniReadValue("Triggers", "LeftStrength", "1.0");
            var rightStrength = preset.IniReadValue("Triggers", "RightStrength", "1.0");
            var leftBase = preset.IniReadValue("Triggers", "LeftInputModifierBase", "100.0");
            var rightBase = preset.IniReadValue("Triggers", "RightInputModifierBase", "100.0");
            var leftLink = preset.IniReadValue("Triggers", "LeftTriggerLink", "2");
            var rightLink = preset.IniReadValue("Triggers", "RightTriggerLink", "2");

            var leftMotor = preset.IniReadValue("Motors", "LeftStrength", "1.0");
            var rightMotor = preset.IniReadValue("Motors", "RightStrength", "1.0");
            var swapSides = preset.IniReadValue("Motors", "SwapSides", "False");

            Constants.Config.IniWriteValue("Triggers", "LeftStrength", leftStrength);
            Constants.Config.IniWriteValue("Triggers", "RightStrength", rightStrength);
            Constants.Config.IniWriteValue("Triggers", "LeftInputModifierBase", leftBase);
            Constants.Config.IniWriteValue("Triggers", "RightInputModifierBase", rightBase);
            Constants.Config.IniWriteValue("Triggers", "LeftTriggerLink", leftLink);
            Constants.Config.IniWriteValue("Triggers", "RightTriggerLink", rightLink);

            Constants.Config.IniWriteValue("Motors", "LeftStrength", leftMotor);
            Constants.Config.IniWriteValue("Motors", "RightStrength", rightMotor);
            Constants.Config.IniWriteValue("Motors", "SwapSides", swapSides);

            SetCurrentPresetName(name);
            NotifyChanged();
            return true;
        }

        public static void SavePreset(
            string name,
            float leftStrength,
            float rightStrength,
            float leftBase,
            float rightBase,
            int leftLink,
            int rightLink,
            float leftMotor,
            float rightMotor,
            bool swapSides)
        {
            EnsurePresetsDirectory();
            var path = GetPresetPath(name);
            var preset = new IniFile(path);

            var ls = leftStrength.ToString(CultureInfo.InvariantCulture);
            var rs = rightStrength.ToString(CultureInfo.InvariantCulture);
            var lb = leftBase.ToString(CultureInfo.InvariantCulture);
            var rb = rightBase.ToString(CultureInfo.InvariantCulture);
            var ll = leftLink.ToString(CultureInfo.InvariantCulture);
            var rl = rightLink.ToString(CultureInfo.InvariantCulture);
            var lm = leftMotor.ToString(CultureInfo.InvariantCulture);
            var rm = rightMotor.ToString(CultureInfo.InvariantCulture);
            var ss = swapSides.ToString();

            preset.IniWriteValue("Triggers", "LeftStrength", ls);
            preset.IniWriteValue("Triggers", "RightStrength", rs);
            preset.IniWriteValue("Triggers", "LeftInputModifierBase", lb);
            preset.IniWriteValue("Triggers", "RightInputModifierBase", rb);
            preset.IniWriteValue("Triggers", "LeftTriggerLink", ll);
            preset.IniWriteValue("Triggers", "RightTriggerLink", rl);

            preset.IniWriteValue("Motors", "LeftStrength", lm);
            preset.IniWriteValue("Motors", "RightStrength", rm);
            preset.IniWriteValue("Motors", "SwapSides", ss);

            Constants.Config.IniWriteValue("Triggers", "LeftStrength", ls);
            Constants.Config.IniWriteValue("Triggers", "RightStrength", rs);
            Constants.Config.IniWriteValue("Triggers", "LeftInputModifierBase", lb);
            Constants.Config.IniWriteValue("Triggers", "RightInputModifierBase", rb);
            Constants.Config.IniWriteValue("Triggers", "LeftTriggerLink", ll);
            Constants.Config.IniWriteValue("Triggers", "RightTriggerLink", rl);

            Constants.Config.IniWriteValue("Motors", "LeftStrength", lm);
            Constants.Config.IniWriteValue("Motors", "RightStrength", rm);
            Constants.Config.IniWriteValue("Motors", "SwapSides", ss);

            SetCurrentPresetName(name);
            NotifyChanged();
        }

        public static bool DeletePreset(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            var path = GetPresetPath(name);
            if (!File.Exists(path))
                return false;

            File.Delete(path);
            if (string.Equals(GetCurrentPresetName(), name, StringComparison.CurrentCultureIgnoreCase))
            {
                SetCurrentPresetName("");
            }
            NotifyChanged();
            return true;
        }

        private static void NotifyChanged()
        {
            var handler = PresetsChanged;
            if (handler != null)
            {
                handler();
            }
        }
    }
}
