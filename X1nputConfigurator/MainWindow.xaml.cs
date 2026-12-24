using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using X1nputConfigurator.Misc;
using X1nputConfigurator.Properties;

namespace X1nputConfigurator
{
    public partial class MainWindow : Window
    {
        private List<ProcessInfo> foundProcesses = new List<ProcessInfo>();
        private List<ProcessInfo> injectedProcesses = new List<ProcessInfo>();
        private List<HID.HID_DEVICE> foundDevices = new List<HID.HID_DEVICE>();

        private bool _isUpdatingPresets = false;
        private bool _isSyncingControls = false;
        private bool _devicesLoadedOnce = false;

        // Cached tuning values
        private int vendorID = 1118;
        private int productID = 746;
        private float leftStrength = 0.7f;
        private float rightStrength = 1.0f;
        private float leftInputModifierBase = 20.0f;
        private float rightInputModifierBase = 10.0f;
        private int leftTriggerLink = 2;
        private int rightTriggerLink = 3;
        private float leftMotorStrength = 1.0f;
        private float rightMotorStrength = 1.0f;
        private bool swapSides = false;

        [DllImport("psapi.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        public static extern int EnumProcessModulesEx(IntPtr hProcess, [Out] IntPtr lphModule, uint cb, out uint lpcbNeeded, uint dwFilterFlag);

        [DllImport("psapi.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        public static extern int GetModuleFileNameEx(IntPtr hProcess, IntPtr hModule, [Out] StringBuilder lpFilename, uint nSize);

        [DllImport("kernel32.dll", SetLastError = true, CallingConvention = CallingConvention.Winapi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWow64Process([In] IntPtr hProcess, [Out] out bool wow64Process);

        public MainWindow()
        {
            InitializeComponent();

            OverrideConfig.IsChecked = Settings.Default.OverrideConfig;
            PresetManager.PresetsChanged += OnPresetsChanged;
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;

            ApplyLanguage();
            LoadConfigToUI();
            RefreshPresetLists();
            UpdateEmptyStatesAndBadge();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshProcesses();
            RedrawCurve();
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            PresetManager.PresetsChanged -= OnPresetsChanged;
            CloseAllHidDevices();
        }

        // ===== Instant Bilingual Switching =====
        private void LangToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            Loc.SetLanguage(!Loc.IsChinese);
            FeedbackBanner.Visibility = Visibility.Collapsed;
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            Title = Loc.T("AppTitle");
            TabInject.Content = Loc.T("TabInject");
            TabTune.Content = Loc.T("TabTune");
            TabDevice.Content = Loc.T("TabDevice");

            TopPresetLabel.Text = Loc.T("TopPresetLabel");
            TopPresetTipObj.Content = Loc.T("TopPresetTip");
            LangToggleBtn.Content = Loc.T("LangBtn");
            LangToggleTipObj.Content = Loc.T("LangBtnTip");
            DismissFeedbackBtn.ToolTip = Loc.T("DismissTip");

            // View 1: Injection
            InjectableTitleText.Text = Loc.T("InjectableTitle");
            InjectableSubText.Text = Loc.T("InjectableSub");
            BtnRefreshProc.Content = Loc.T("BtnRefresh");
            BtnRefreshProcTipObj.Content = Loc.T("BtnRefreshTip");
            EmptyInjectableTitleText.Text = Loc.T("EmptyInjectableTitle");
            EmptyInjectableSubText.Text = Loc.T("EmptyInjectableSub");
            OverrideConfig.Content = Loc.T("ChkOverride");
            OverrideConfigTipObj.Content = Loc.T("ChkOverrideTip");
            BtnInjectProc.Content = Loc.T("BtnInject");
            BtnInjectProcTipObj.Content = Loc.T("BtnInjectTip");

            InjectedTitleText.Text = Loc.T("InjectedTitle");
            InjectedSubText.Text = Loc.T("InjectedSub");
            EmptyInjectedTitleText.Text = Loc.T("EmptyInjectedTitle");
            EmptyInjectedSubText.Text = Loc.T("EmptyInjectedSub");
            BtnUnloadProc.Content = Loc.T("BtnUnload");
            BtnUnloadProcTipObj.Content = Loc.T("BtnUnloadTip");
            BtnReloadProc.Content = Loc.T("BtnReload");
            BtnReloadProcTipObj.Content = Loc.T("BtnReloadTip");

            // View 2: Tuning
            PresetSectionLabelText.Text = Loc.T("PresetSectionLabel");
            PresetNameLabelText.Text = Loc.T("PresetNameLabel");
            PresetNameTipObj.Content = Loc.T("PresetNameTip");
            BtnSavePreset.Content = Loc.T("BtnSavePreset");
            BtnSavePresetTipObj.Content = Loc.T("BtnSavePresetTip");
            BtnDeletePreset.Content = Loc.T("BtnDeletePreset");
            BtnDeletePresetTipObj.Content = Loc.T("BtnDeletePresetTip");

            CurveTitleText.Text = Loc.T("CurveTitle");
            CurveSubText.Text = Loc.T("CurveSub");
            GripTitleText.Text = Loc.T("GripTitle");
            LeftGripLabelText.Text = Loc.T("LeftGripLabel");
            RightGripLabelText.Text = Loc.T("RightGripLabel");
            SwapSides.Content = Loc.T("ChkSwapSides");

            LtTitleText.Text = Loc.T("LtTitle");
            RtTitleText.Text = Loc.T("RtTitle");
            LtStrengthLabelText.Text = Loc.T("StrengthLabel");
            RtStrengthLabelText.Text = Loc.T("StrengthLabel");
            LtCurveLabelText.Text = Loc.T("CurveLabel");
            RtCurveLabelText.Text = Loc.T("CurveLabel");
            LtCurveTipObj.Content = Loc.T("LtCurveTip");
            RtCurveTipObj.Content = Loc.T("RtCurveTip");
            LtLinkLabelText.Text = Loc.T("LinkLabel");
            RtLinkLabelText.Text = Loc.T("LinkLabel");

            int ltIdx = LeftTriggerLink.SelectedIndex;
            int rtIdx = RightTriggerLink.SelectedIndex;
            LtLinkItem0.Content = Loc.T("LinkRight");
            LtLinkItem1.Content = Loc.T("LinkLeft");
            LtLinkItem2.Content = Loc.T("LinkBoth");
            LtLinkItem3.Content = Loc.T("LinkAuto");
            RtLinkItem0.Content = Loc.T("LinkRight");
            RtLinkItem1.Content = Loc.T("LinkLeft");
            RtLinkItem2.Content = Loc.T("LinkBoth");
            RtLinkItem3.Content = Loc.T("LinkAuto");
            LeftTriggerLink.SelectedIndex = ltIdx;
            RightTriggerLink.SelectedIndex = rtIdx;

            AdvExpander.Header = Loc.T("AdvHeader");
            AdvNoteText.Text = Loc.T("AdvNote");
            VendorIdLabelText.Text = Loc.T("VendorIdLabel");
            ProductIdLabelText.Text = Loc.T("ProductIdLabel");
            BtnApplyConfig.Content = Loc.T("BtnApplyConfig");
            BtnApplyConfigTipObj.Content = Loc.T("BtnApplyConfigTip");

            // View 3: Devices
            Automatic.Content = Loc.T("ChkAuto");
            AutomaticTipObj.Content = Loc.T("ChkAutoTip");
            MultiController.Content = Loc.T("ChkMulti");
            MultiControllerTipObj.Content = Loc.T("ChkMultiTip");
            BtnRefreshDev.Content = Loc.T("BtnRefreshDev");
            EmptyDevTitleText.Text = Loc.T("EmptyDevTitle");
            EmptyDevSubText.Text = Loc.T("EmptyDevSub");
            BtnSetDefaultDev.Content = Loc.T("BtnSetDefault");
            BtnTestRumbleDev.Content = Loc.T("BtnTestRumble");
            BtnTestRumbleTipObj.Content = Loc.T("BtnTestRumbleTip");
            MultiSlotLabelText.Text = Loc.T("MultiSlotLabel");
            BtnSlot1.Content = Loc.T("BtnSlot1");
            BtnSlot2.Content = Loc.T("BtnSlot2");
            BtnSlot3.Content = Loc.T("BtnSlot3");
            BtnSlot4.Content = Loc.T("BtnSlot4");

            UpdateEmptyStatesAndBadge();
            RedrawCurve();

            if (_devicesLoadedOnce)
            {
                RefreshDeviceTooltips();
                RefreshDevices();
            }
            else
            {
                UseTip.Content = Loc.T("TipUseDefaultEmpty");
                Use1Tip.Content = Loc.F("TipSlotEmpty", 1);
                Use2Tip.Content = Loc.F("TipSlotEmpty", 2);
                Use3Tip.Content = Loc.F("TipSlotEmpty", 3);
                Use4Tip.Content = Loc.F("TipSlotEmpty", 4);
            }
        }

        // ===== Navigation =====
        private void NavTab_Checked(object sender, RoutedEventArgs e)
        {
            if (ViewInject == null || ViewTune == null || ViewDevice == null)
                return;

            ViewInject.Visibility = TabInject.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            ViewTune.Visibility = TabTune.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            ViewDevice.Visibility = TabDevice.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

            if (TabTune.IsChecked == true)
            {
                Dispatcher.BeginInvoke(new Action(RedrawCurve));
            }
            else if (TabDevice.IsChecked == true && !_devicesLoadedOnce)
            {
                _devicesLoadedOnce = true;
                LoadDeviceTabSettings();
                RefreshDevices();
            }
        }

        // ===== Inline Feedback Banner =====
        private void ShowFeedback(string message, bool isError)
        {
            FeedbackText.Text = message;
            if (isError)
            {
                FeedbackBanner.Background = (Brush)FindResource("DestructiveSoftBrush");
                FeedbackBanner.BorderBrush = (Brush)FindResource("DestructiveBorderBrush");
                FeedbackIcon.Text = "!";
                FeedbackIcon.Foreground = (Brush)FindResource("DestructiveBrush");
            }
            else
            {
                FeedbackBanner.Background = (Brush)FindResource("AccentSoftBrush");
                FeedbackBanner.BorderBrush = new SolidColorBrush(Color.FromRgb(0xBF, 0xE3, 0xBF));
                FeedbackIcon.Text = "✓";
                FeedbackIcon.Foreground = (Brush)FindResource("AccentBrush");
            }
            FeedbackBanner.Visibility = Visibility.Visible;
        }

        private void DismissFeedback_Click(object sender, RoutedEventArgs e)
        {
            FeedbackBanner.Visibility = Visibility.Collapsed;
        }

        // ===== Presets Sync =====
        private void OnPresetsChanged()
        {
            Dispatcher.Invoke(new Action(delegate
            {
                RefreshPresetLists();
                LoadConfigToUI();
            }));
        }

        private void RefreshPresetLists()
        {
            _isUpdatingPresets = true;
            try
            {
                var names = PresetManager.GetPresetNames();
                var current = PresetManager.GetCurrentPresetName();

                TopPresetComboBox.Items.Clear();
                TunePresetComboBox.Items.Clear();

                int selectedIdx = -1;
                for (int i = 0; i < names.Count; i++)
                {
                    TopPresetComboBox.Items.Add(names[i]);
                    TunePresetComboBox.Items.Add(names[i]);
                    if (!string.IsNullOrEmpty(current) && string.Equals(names[i], current, StringComparison.CurrentCultureIgnoreCase))
                    {
                        selectedIdx = i;
                    }
                }

                TopPresetComboBox.SelectedIndex = selectedIdx;
                TunePresetComboBox.SelectedIndex = selectedIdx;

                if (selectedIdx >= 0)
                {
                    PresetNameBox.Text = names[selectedIdx];
                }
            }
            finally
            {
                _isUpdatingPresets = false;
            }
        }

        private void TopPresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingPresets)
                return;

            var selected = TopPresetComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selected))
            {
                if (PresetManager.ApplyPreset(selected))
                {
                    if (injectedProcesses.Count > 0)
                        ShowFeedback(Loc.F("MsgPresetAppliedReload", selected), false);
                    else
                        ShowFeedback(Loc.F("MsgPresetApplied", selected), false);
                }
            }
        }

        private void TunePresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingPresets)
                return;

            var selected = TunePresetComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selected))
            {
                PresetNameBox.Text = selected;
                if (PresetManager.ApplyPreset(selected))
                {
                    if (injectedProcesses.Count > 0)
                        ShowFeedback(Loc.F("MsgPresetLoadedReload", selected), false);
                    else
                        ShowFeedback(Loc.F("MsgPresetLoaded", selected), false);
                }
            }
        }

        // ===== Process Injection =====
        private void UpdateEmptyStatesAndBadge()
        {
            EmptyInjectableHint.Visibility = Processes.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            EmptyInjectedHint.Visibility = InjectedProcesses.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            if (injectedProcesses.Count > 0)
            {
                StatusBadge.Background = (Brush)FindResource("AccentSoftBrush");
                StatusDot.Fill = (Brush)FindResource("AccentBrush");
                StatusDot.Stroke = (Brush)FindResource("AccentBrush");
                StatusBadgeText.Foreground = (Brush)FindResource("AccentBrush");
                StatusBadgeText.Text = Loc.F("StatusInjected", injectedProcesses.Count);
            }
            else
            {
                StatusBadge.Background = (Brush)FindResource("SurfaceSubtleBrush");
                StatusDot.Fill = Brushes.Transparent;
                StatusDot.Stroke = (Brush)FindResource("TextSecondaryBrush");
                StatusBadgeText.Foreground = (Brush)FindResource("TextSecondaryBrush");
                StatusBadgeText.Text = Loc.T("StatusIdle");
            }
        }

        private void RefreshProcesses()
        {
            var processlist = Process.GetProcesses();
            var sessionId = Process.GetCurrentProcess().SessionId;

            Processes.Items.Clear();
            InjectedProcesses.Items.Clear();
            foundProcesses.Clear();
            injectedProcesses.Clear();

            foreach (var process in processlist)
            {
                if (process.SessionId == sessionId)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(process.MainModule.FileName))
                            continue;
                        if (process.Handle == IntPtr.Zero)
                            continue;
                    }
                    catch
                    {
                        continue;
                    }

                    var foundXinput = false;
                    var foundX1nput = false;

                    IntPtr[] hMods = new IntPtr[1024];
                    GCHandle gch = GCHandle.Alloc(hMods, GCHandleType.Pinned);
                    IntPtr kernel32 = IntPtr.Zero;
                    var isWOW64 = false;

                    try
                    {
                        IntPtr pModules = gch.AddrOfPinnedObject();
                        uint uiSize = (uint)(Marshal.SizeOf(typeof(IntPtr)) * hMods.Length);
                        uint cbNeeded;

                        if (EnumProcessModulesEx(process.Handle, pModules, uiSize, out cbNeeded, 0x03) == 1)
                        {
                            int uiTotalNumberofModules = (int)(cbNeeded / Marshal.SizeOf(typeof(IntPtr)));

                            for (int i = 0; i < uiTotalNumberofModules; i++)
                            {
                                StringBuilder strbld = new StringBuilder(1024);
                                GetModuleFileNameEx(process.Handle, hMods[i], strbld, (uint)strbld.Capacity);

                                var lower = strbld.ToString().ToLower();
                                if (lower.EndsWith(".dll"))
                                {
                                    if (lower.Contains("kernel32"))
                                    {
                                        kernel32 = hMods[i];
                                        bool isProcessWow64;
                                        if (IsWow64Process(process.Handle, out isProcessWow64))
                                            isWOW64 = isProcessWow64 && IntPtr.Size == 8;
                                    }
                                    else if (lower.Contains("x1nput"))
                                    {
                                        foundX1nput = true;
                                    }
                                    else if (lower.Contains("xinput"))
                                    {
                                        foundXinput = true;
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        gch.Free();
                    }

                    if (foundX1nput)
                    {
                        var proc = new ListBoxItem { Content = process.ProcessName };
                        var processInfo = new ProcessInfo { Process = process, Kernel32 = kernel32, IsWOW64 = isWOW64 };
                        injectedProcesses.Add(processInfo);
                        InjectedProcesses.Items.Add(proc);
                    }
                    else if (foundXinput)
                    {
                        var proc = new ListBoxItem { Content = process.ProcessName };
                        var processInfo = new ProcessInfo { Process = process, Kernel32 = kernel32, IsWOW64 = isWOW64 };
                        foundProcesses.Add(processInfo);
                        Processes.Items.Add(proc);
                    }
                }
            }

            UpdateEmptyStatesAndBadge();
        }

        private bool CopyConfig(Process process)
        {
            if (OverrideConfig.IsChecked != true)
                return true;

            try
            {
                var path = System.IO.Path.GetDirectoryName(process.MainModule.FileName);
                File.Copy(Constants.Config.path, System.IO.Path.Combine(path, "X1nput.ini"), true);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Loc.F("MsgCopyFailBody", ex.Message),
                    Loc.T("MsgCopyFailTitle"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return false;
            }
        }

        private void InjectClick(object sender, RoutedEventArgs e)
        {
            var sel = Processes.SelectedIndex;
            if (sel == -1)
            {
                ShowFeedback(Loc.T("MsgSelectInject"), true);
                return;
            }

            var process = foundProcesses[sel];
            if (!CopyConfig(process.Process))
                return;

            if (Injector.Inject(process))
            {
                var procName = process.Process.ProcessName;
                foundProcesses.RemoveAt(sel);
                Processes.Items.RemoveAt(sel);

                injectedProcesses.Add(process);
                InjectedProcesses.Items.Add(new ListBoxItem { Content = procName });
                UpdateEmptyStatesAndBadge();
                ShowFeedback(Loc.F("MsgInjectSuccess", procName), false);
            }
            else
            {
                MessageBox.Show(
                    Loc.T("MsgInjectFailBody"),
                    Loc.T("MsgInjectFailTitle"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void RefreshClick(object sender, RoutedEventArgs e)
        {
            RefreshProcesses();
        }

        private void UnloadClick(object sender, RoutedEventArgs e)
        {
            var sel = InjectedProcesses.SelectedIndex;
            if (sel == -1)
            {
                ShowFeedback(Loc.T("MsgSelectUnload"), true);
                return;
            }

            var process = injectedProcesses[sel];
            var procName = process.Process.ProcessName;

            if (process.Process.HasExited)
            {
                injectedProcesses.RemoveAt(sel);
                InjectedProcesses.Items.RemoveAt(sel);
                UpdateEmptyStatesAndBadge();
                return;
            }

            if (Injector.Unload(process))
            {
                injectedProcesses.RemoveAt(sel);
                InjectedProcesses.Items.RemoveAt(sel);

                foundProcesses.Add(process);
                Processes.Items.Add(new ListBoxItem { Content = procName });
                UpdateEmptyStatesAndBadge();
                ShowFeedback(Loc.F("MsgUnloadSuccess", procName), false);
            }
            else
            {
                MessageBox.Show(
                    Loc.T("MsgUnloadFailBody"),
                    Loc.T("MsgUnloadFailTitle"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void ReloadClick(object sender, RoutedEventArgs e)
        {
            var sel = InjectedProcesses.SelectedIndex;
            if (sel == -1)
            {
                ShowFeedback(Loc.T("MsgSelectReload"), true);
                return;
            }

            var process = injectedProcesses[sel];
            var procName = process.Process.ProcessName;

            if (process.Process.HasExited)
            {
                injectedProcesses.RemoveAt(sel);
                InjectedProcesses.Items.RemoveAt(sel);
                UpdateEmptyStatesAndBadge();
                return;
            }

            if (!CopyConfig(process.Process))
                return;

            if (Injector.Unload(process) && Injector.Inject(process))
            {
                ShowFeedback(Loc.F("MsgReloadSuccess", procName), false);
            }
            else
            {
                MessageBox.Show(
                    Loc.T("MsgReloadFailBody"),
                    Loc.T("MsgReloadFailTitle"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                RefreshProcesses();
            }
        }

        private void OverrideConfig_OnClick(object sender, RoutedEventArgs e)
        {
            Settings.Default.OverrideConfig = OverrideConfig.IsChecked ?? false;
            Settings.Default.Save();
        }

        // ===== Tuning Controls & Logarithmic Curve Slider =====
        private static double BaseToSlider(float baseVal)
        {
            if (baseVal <= 1.0f) return 0.0;
            if (baseVal >= 100.0f) return 100.0;
            return Math.Log10(baseVal) * 50.0;
        }

        private static float SliderToBase(double sliderVal)
        {
            if (sliderVal <= 0.0) return 1.0f;
            double raw = Math.Pow(10.0, sliderVal / 50.0);
            if (raw < 10.0) return (float)Math.Round(raw, 1);
            return (float)Math.Round(raw, 0);
        }

        private void LoadConfigToUI()
        {
            _isSyncingControls = true;
            try
            {
                int parsedInt;
                float parsedFloat;
                bool parsedBool;

                vendorID = int.TryParse(Constants.Config.IniReadValue("Controller", "VendorID", "1118"), out parsedInt) ? parsedInt : 1118;
                VendorID.Text = vendorID.ToString(CultureInfo.InvariantCulture);

                productID = int.TryParse(Constants.Config.IniReadValue("Controller", "ProductID", "746"), out parsedInt) ? parsedInt : 746;
                ProductID.Text = productID.ToString(CultureInfo.InvariantCulture);

                leftStrength = float.TryParse(Constants.Config.IniReadValue("Triggers", "LeftStrength", "0.7"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 0.7f;
                leftStrength = Clamp(leftStrength, 0.0f, 1.0f);
                LeftStrength.Text = leftStrength.ToString("0.00", CultureInfo.InvariantCulture);
                LeftStrengthSlider.Value = leftStrength;

                rightStrength = float.TryParse(Constants.Config.IniReadValue("Triggers", "RightStrength", "1.0"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 1.0f;
                rightStrength = Clamp(rightStrength, 0.0f, 1.0f);
                RightStrength.Text = rightStrength.ToString("0.00", CultureInfo.InvariantCulture);
                RightStrengthSlider.Value = rightStrength;

                leftInputModifierBase = float.TryParse(Constants.Config.IniReadValue("Triggers", "LeftInputModifierBase", "20.0"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 20.0f;
                if (leftInputModifierBase < 0.0f) leftInputModifierBase = 0.0f;
                LeftInputModifierBase.Text = leftInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                LeftBaseSlider.Value = BaseToSlider(leftInputModifierBase);

                rightInputModifierBase = float.TryParse(Constants.Config.IniReadValue("Triggers", "RightInputModifierBase", "10.0"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 10.0f;
                if (rightInputModifierBase < 0.0f) rightInputModifierBase = 0.0f;
                RightInputModifierBase.Text = rightInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                RightBaseSlider.Value = BaseToSlider(rightInputModifierBase);

                leftTriggerLink = int.TryParse(Constants.Config.IniReadValue("Triggers", "LeftTriggerLink", "2"), out parsedInt) ? parsedInt : 2;
                LeftTriggerLink.SelectedIndex = (leftTriggerLink >= 0 && leftTriggerLink <= 3) ? leftTriggerLink : 2;

                rightTriggerLink = int.TryParse(Constants.Config.IniReadValue("Triggers", "RightTriggerLink", "3"), out parsedInt) ? parsedInt : 3;
                RightTriggerLink.SelectedIndex = (rightTriggerLink >= 0 && rightTriggerLink <= 3) ? rightTriggerLink : 3;

                leftMotorStrength = float.TryParse(Constants.Config.IniReadValue("Motors", "LeftStrength", "1.0"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 1.0f;
                leftMotorStrength = Clamp(leftMotorStrength, 0.0f, 1.0f);
                LeftMotorStrength.Text = leftMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                LeftMotorSlider.Value = leftMotorStrength;

                rightMotorStrength = float.TryParse(Constants.Config.IniReadValue("Motors", "RightStrength", "1.0"), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat) ? parsedFloat : 1.0f;
                rightMotorStrength = Clamp(rightMotorStrength, 0.0f, 1.0f);
                RightMotorStrength.Text = rightMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                RightMotorSlider.Value = rightMotorStrength;

                swapSides = bool.TryParse(Constants.Config.IniReadValue("Motors", "SwapSides", "False"), out parsedBool) && parsedBool;
                SwapSides.IsChecked = swapSides;
            }
            finally
            {
                _isSyncingControls = false;
            }

            RedrawCurve();
        }

        private static float Clamp(float val, float min, float max)
        {
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isSyncingControls || LeftStrength == null)
                return;

            _isSyncingControls = true;
            try
            {
                if (sender == LeftStrengthSlider)
                {
                    leftStrength = (float)Math.Round(LeftStrengthSlider.Value, 2);
                    LeftStrength.Text = leftStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (sender == RightStrengthSlider)
                {
                    rightStrength = (float)Math.Round(RightStrengthSlider.Value, 2);
                    RightStrength.Text = rightStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (sender == LeftBaseSlider)
                {
                    leftInputModifierBase = SliderToBase(LeftBaseSlider.Value);
                    LeftInputModifierBase.Text = leftInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                }
                else if (sender == RightBaseSlider)
                {
                    rightInputModifierBase = SliderToBase(RightBaseSlider.Value);
                    RightInputModifierBase.Text = rightInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                }
                else if (sender == LeftMotorSlider)
                {
                    leftMotorStrength = (float)Math.Round(LeftMotorSlider.Value, 2);
                    LeftMotorStrength.Text = leftMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (sender == RightMotorSlider)
                {
                    rightMotorStrength = (float)Math.Round(RightMotorSlider.Value, 2);
                    RightMotorStrength.Text = rightMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
            }
            finally
            {
                _isSyncingControls = false;
            }

            RedrawCurve();
        }

        private void NumericBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_isSyncingControls)
                return;

            var tb = sender as TextBox;
            if (tb == null)
                return;

            float val;
            if (!float.TryParse(tb.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out val) || float.IsNaN(val) || float.IsInfinity(val))
                return;

            _isSyncingControls = true;
            try
            {
                if (tb == LeftStrength)
                {
                    leftStrength = Clamp(val, 0.0f, 1.0f);
                    LeftStrengthSlider.Value = leftStrength;
                    LeftStrength.Text = leftStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (tb == RightStrength)
                {
                    rightStrength = Clamp(val, 0.0f, 1.0f);
                    RightStrengthSlider.Value = rightStrength;
                    RightStrength.Text = rightStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (tb == LeftInputModifierBase)
                {
                    leftInputModifierBase = val < 0.0f ? 0.0f : val;
                    LeftBaseSlider.Value = BaseToSlider(leftInputModifierBase);
                    LeftInputModifierBase.Text = leftInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                }
                else if (tb == RightInputModifierBase)
                {
                    rightInputModifierBase = val < 0.0f ? 0.0f : val;
                    RightBaseSlider.Value = BaseToSlider(rightInputModifierBase);
                    RightInputModifierBase.Text = rightInputModifierBase.ToString("0.0", CultureInfo.InvariantCulture);
                }
                else if (tb == LeftMotorStrength)
                {
                    leftMotorStrength = Clamp(val, 0.0f, 1.0f);
                    LeftMotorSlider.Value = leftMotorStrength;
                    LeftMotorStrength.Text = leftMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (tb == RightMotorStrength)
                {
                    rightMotorStrength = Clamp(val, 0.0f, 1.0f);
                    RightMotorSlider.Value = rightMotorStrength;
                    RightMotorStrength.Text = rightMotorStrength.ToString("0.00", CultureInfo.InvariantCulture);
                }
            }
            finally
            {
                _isSyncingControls = false;
            }

            RedrawCurve();
        }

        // ===== Live Trigger Response Curve Canvas =====
        private void CurveCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RedrawCurve();
        }

        private static double EvaluateTriggerOutput(double t, float baseVal, float strength)
        {
            double mod = baseVal > 1.0f ? (Math.Pow(baseVal, t) - 1.0) / (baseVal - 1.0) : 1.0;
            double output = mod * strength;
            if (output < 0.0) output = 0.0;
            if (output > 1.0) output = 1.0;
            return output;
        }

        private void RedrawCurve()
        {
            if (CurveCanvas == null || CurveSummaryText == null)
                return;

            double ltHalfVal = EvaluateTriggerOutput(0.5, leftInputModifierBase, leftStrength);
            double rtHalfVal = EvaluateTriggerOutput(0.5, rightInputModifierBase, rightStrength);
            CurveSummaryText.Text = Loc.F(
                "CurveSummary",
                ltHalfVal * 100.0, rtHalfVal * 100.0, leftStrength * 100.0, rightStrength * 100.0);

            double w = CurveCanvas.ActualWidth;
            double h = CurveCanvas.ActualHeight;
            if (w < 60 || h < 60)
                return;

            CurveCanvas.Children.Clear();

            double padL = 34;
            double padR = 12;
            double padT = 10;
            double padB = 22;
            double plotW = w - padL - padR;
            double plotH = h - padT - padB;
            if (plotW <= 10 || plotH <= 10)
                return;

            var gridBrush = new SolidColorBrush(Color.FromRgb(0xE8, 0xE8, 0xEE));
            var axisTextBrush = (Brush)FindResource("TextSecondaryBrush");
            var monoFont = (FontFamily)FindResource("MonoFontFamily");

            for (int i = 0; i <= 4; i++)
            {
                double ratio = i / 4.0;
                double y = padT + plotH * (1.0 - ratio);
                double x = padL + plotW * ratio;

                var hLine = new Line
                {
                    X1 = padL,
                    Y1 = y,
                    X2 = padL + plotW,
                    Y2 = y,
                    Stroke = gridBrush,
                    StrokeThickness = (i == 0) ? 1.2 : 1.0
                };
                CurveCanvas.Children.Add(hLine);

                var vLine = new Line
                {
                    X1 = x,
                    Y1 = padT,
                    X2 = x,
                    Y2 = padT + plotH,
                    Stroke = gridBrush,
                    StrokeThickness = (i == 0) ? 1.2 : 1.0
                };
                CurveCanvas.Children.Add(vLine);

                if (i == 0 || i == 2 || i == 4)
                {
                    var yLabel = new TextBlock
                    {
                        Text = string.Format("{0}%", i * 25),
                        FontFamily = monoFont,
                        FontSize = 10,
                        Foreground = axisTextBrush
                    };
                    Canvas.SetLeft(yLabel, 0);
                    Canvas.SetTop(yLabel, y - 7);
                    CurveCanvas.Children.Add(yLabel);

                    var xLabel = new TextBlock
                    {
                        Text = string.Format("{0}%", i * 25),
                        FontFamily = monoFont,
                        FontSize = 10,
                        Foreground = axisTextBrush
                    };
                    Canvas.SetLeft(xLabel, x - (i == 4 ? 22 : (i == 0 ? 4 : 10)));
                    Canvas.SetTop(xLabel, padT + plotH + 4);
                    CurveCanvas.Children.Add(xLabel);
                }
            }

            var ltPoints = new PointCollection();
            var rtPoints = new PointCollection();
            int steps = 60;
            for (int s = 0; s <= steps; s++)
            {
                double t = s / (double)steps;
                double px = padL + t * plotW;

                double ltOut = EvaluateTriggerOutput(t, leftInputModifierBase, leftStrength);
                double rtOut = EvaluateTriggerOutput(t, rightInputModifierBase, rightStrength);

                ltPoints.Add(new Point(px, padT + plotH * (1.0 - ltOut)));
                rtPoints.Add(new Point(px, padT + plotH * (1.0 - rtOut)));
            }

            var rtFillPoints = new PointCollection();
            rtFillPoints.Add(new Point(padL, padT + plotH));
            foreach (var pt in rtPoints)
                rtFillPoints.Add(pt);
            rtFillPoints.Add(new Point(padL + plotW, padT + plotH));

            var rtFill = new Polygon
            {
                Points = rtFillPoints,
                Fill = new SolidColorBrush(Color.FromArgb(0x16, 0x0F, 0x7B, 0x10))
            };
            CurveCanvas.Children.Add(rtFill);

            var ltLine = new Polyline
            {
                Points = ltPoints,
                Stroke = (Brush)FindResource("CurveLtBrush"),
                StrokeThickness = 2.2,
                StrokeDashArray = new DoubleCollection { 5, 3 },
                StrokeLineJoin = PenLineJoin.Round
            };
            CurveCanvas.Children.Add(ltLine);

            var rtLine = new Polyline
            {
                Points = rtPoints,
                Stroke = (Brush)FindResource("AccentBrush"),
                StrokeThickness = 2.6,
                StrokeLineJoin = PenLineJoin.Round
            };
            CurveCanvas.Children.Add(rtLine);

            double halfX = padL + plotW * 0.5;
            AddCurveDot(halfX, padT + plotH * (1.0 - ltHalfVal), (Brush)FindResource("CurveLtBrush"));
            AddCurveDot(halfX, padT + plotH * (1.0 - rtHalfVal), (Brush)FindResource("AccentBrush"));
        }

        private void AddCurveDot(double cx, double cy, Brush fill)
        {
            var dot = new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = fill,
                Stroke = Brushes.White,
                StrokeThickness = 1.5
            };
            Canvas.SetLeft(dot, cx - 3.5);
            Canvas.SetTop(dot, cy - 3.5);
            CurveCanvas.Children.Add(dot);
        }

        // ===== Validation & Saving =====
        private void IntOnly_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int unused;
            if (!int.TryParse(e.Text, out unused))
                e.Handled = true;
        }

        private void IntOnly_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        private void FloatOnly_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int unused;
            if (!int.TryParse(e.Text, out unused) && e.Text != "." && e.Text != ",")
                e.Handled = true;
        }

        private bool TryParseVibrationFields(out string errorMessage)
        {
            if (!float.TryParse(LeftStrength.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out leftStrength) || float.IsNaN(leftStrength) || float.IsInfinity(leftStrength) || leftStrength < 0.0f || leftStrength > 1.0f)
            {
                errorMessage = Loc.T("ErrLeftStrength");
                return false;
            }
            if (!float.TryParse(RightStrength.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out rightStrength) || float.IsNaN(rightStrength) || float.IsInfinity(rightStrength) || rightStrength < 0.0f || rightStrength > 1.0f)
            {
                errorMessage = Loc.T("ErrRightStrength");
                return false;
            }
            if (!float.TryParse(LeftInputModifierBase.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out leftInputModifierBase) || float.IsNaN(leftInputModifierBase) || float.IsInfinity(leftInputModifierBase) || leftInputModifierBase < 0.0f)
            {
                errorMessage = Loc.T("ErrLeftBase");
                return false;
            }
            if (!float.TryParse(RightInputModifierBase.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out rightInputModifierBase) || float.IsNaN(rightInputModifierBase) || float.IsInfinity(rightInputModifierBase) || rightInputModifierBase < 0.0f)
            {
                errorMessage = Loc.T("ErrRightBase");
                return false;
            }
            if (!float.TryParse(LeftMotorStrength.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out leftMotorStrength) || float.IsNaN(leftMotorStrength) || float.IsInfinity(leftMotorStrength) || leftMotorStrength < 0.0f || leftMotorStrength > 1.0f)
            {
                errorMessage = Loc.T("ErrLeftMotor");
                return false;
            }
            if (!float.TryParse(RightMotorStrength.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out rightMotorStrength) || float.IsNaN(rightMotorStrength) || float.IsInfinity(rightMotorStrength) || rightMotorStrength < 0.0f || rightMotorStrength > 1.0f)
            {
                errorMessage = Loc.T("ErrRightMotor");
                return false;
            }

            leftTriggerLink = LeftTriggerLink.SelectedIndex < 0 ? 2 : LeftTriggerLink.SelectedIndex;
            rightTriggerLink = RightTriggerLink.SelectedIndex < 0 ? 2 : RightTriggerLink.SelectedIndex;
            swapSides = SwapSides.IsChecked ?? false;

            errorMessage = null;
            return true;
        }

        private bool TryParseControllerFields(out string errorMessage)
        {
            if (!int.TryParse(VendorID.Text, out vendorID) || vendorID < 0)
            {
                errorMessage = Loc.T("ErrVendorId");
                return false;
            }
            if (!int.TryParse(ProductID.Text, out productID) || productID < 0)
            {
                errorMessage = Loc.T("ErrProductId");
                return false;
            }
            errorMessage = null;
            return true;
        }

        private void SavePresetClick(object sender, RoutedEventArgs e)
        {
            string trimmedName;
            string errorMessage;
            if (!PresetManager.IsValidPresetName(PresetNameBox.Text, out trimmedName, out errorMessage))
            {
                ShowFeedback(errorMessage, true);
                return;
            }

            if (!TryParseVibrationFields(out errorMessage))
            {
                ShowFeedback(errorMessage, true);
                return;
            }

            PresetManager.SavePreset(
                trimmedName,
                leftStrength,
                rightStrength,
                leftInputModifierBase,
                rightInputModifierBase,
                leftTriggerLink,
                rightTriggerLink,
                leftMotorStrength,
                rightMotorStrength,
                swapSides);

            if (injectedProcesses.Count > 0)
                ShowFeedback(Loc.F("MsgPresetSavedReload", trimmedName), false);
            else
                ShowFeedback(Loc.F("MsgPresetSaved", trimmedName), false);
        }

        private void DeletePresetClick(object sender, RoutedEventArgs e)
        {
            var selected = TunePresetComboBox.SelectedItem as string;
            if (string.IsNullOrEmpty(selected))
            {
                ShowFeedback(Loc.T("MsgSelectDelete"), true);
                return;
            }

            var result = MessageBox.Show(
                Loc.F("MsgDeleteConfirmBody", selected),
                Loc.T("MsgDeleteConfirmTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                PresetManager.DeletePreset(selected);
                PresetNameBox.Text = "";
                ShowFeedback(Loc.F("MsgPresetDeleted", selected), false);
            }
        }

        private void SaveConfigClick(object sender, RoutedEventArgs e)
        {
            string errorMessage;
            if (!TryParseControllerFields(out errorMessage) || !TryParseVibrationFields(out errorMessage))
            {
                ShowFeedback(errorMessage, true);
                return;
            }

            Constants.Config.IniWriteValue("Controller", "VendorID", vendorID.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Controller", "ProductID", productID.ToString(CultureInfo.InvariantCulture));

            Constants.Config.IniWriteValue("Triggers", "LeftStrength", leftStrength.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Triggers", "RightStrength", rightStrength.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Triggers", "LeftInputModifierBase", leftInputModifierBase.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Triggers", "RightInputModifierBase", rightInputModifierBase.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Triggers", "LeftTriggerLink", leftTriggerLink.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Triggers", "RightTriggerLink", rightTriggerLink.ToString(CultureInfo.InvariantCulture));

            Constants.Config.IniWriteValue("Motors", "LeftStrength", leftMotorStrength.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Motors", "RightStrength", rightMotorStrength.ToString(CultureInfo.InvariantCulture));
            Constants.Config.IniWriteValue("Motors", "SwapSides", swapSides.ToString());

            PresetManager.ClearCurrentPreset();

            if (injectedProcesses.Count > 0)
                ShowFeedback(Loc.T("MsgConfigSavedReload"), false);
            else
                ShowFeedback(Loc.T("MsgConfigSaved"), false);
        }

        // ===== Device Detection Tab =====
        private void LoadDeviceTabSettings()
        {
            bool autoVal;
            Automatic.IsChecked = !bool.TryParse(Constants.Config.IniReadValue("Controllers", "Auto", "True"), out autoVal) || autoVal;
            bool multiVal;
            MultiController.IsChecked = bool.TryParse(Constants.Config.IniReadValue("Controllers", "Enabled", "False"), out multiVal) && multiVal;
            RefreshDeviceTooltips();
        }

        private void CloseAllHidDevices()
        {
            foreach (var device in foundDevices)
            {
                HID.CloseHidDevice(device);
            }
            foundDevices.Clear();
        }

        private void RefreshDevices()
        {
            Devices.Items.Clear();
            CloseAllHidDevices();

            var devices = HID.FindKnownHidDevices();
            int vendor;
            if (!int.TryParse(Constants.Config.IniReadValue("Controller", "VendorID", "1118"), out vendor))
                vendor = 1118;

            foreach (var device in devices)
            {
                if (device.Attributes.VendorID == vendor)
                {
                    var rawPath = device.DevicePath ?? "";
                    var split = rawPath.Split('\\');
                    var split2 = split.Length > 0 ? split.Last() : "";
                    var split3 = split2.Split('#');

                    var devicePath = split3.Length >= 3
                        ? string.Join(@"\", split3, 0, 3).ToUpper()
                        : rawPath.ToUpper();

                    var name = HID.GetProductString(device);
                    if (name != null)
                        name = name.Trim('\0', ' ');

                    var knownName = Constants.GetControllerDisplayName(device.Attributes.ProductID);
                    if (!string.IsNullOrEmpty(knownName))
                        name = knownName;

                    if (string.IsNullOrEmpty(name))
                        name = Loc.F("CtrlUnknown", device.Attributes.ProductID);

                    if (split3.Length >= 2)
                    {
                        var split4 = split3[1].Split('&');
                        foreach (var test in split4)
                        {
                            if (test.StartsWith("ig"))
                            {
                                var split5 = test.Split('_');
                                uint id;
                                if (split5.Length >= 2 && uint.TryParse(split5[1], NumberStyles.HexNumber, null, out id) && id > 0)
                                    name += string.Format(" ({0})", id / 2);
                            }
                        }
                    }

                    var dev = new ListBoxItem
                    {
                        ToolTip = new ToolTip { Content = devicePath },
                        Content = name
                    };

                    foundDevices.Add(device);
                    Devices.Items.Add(dev);
                }
                else
                {
                    HID.CloseHidDevice(device);
                }
            }

            EmptyDevicesHint.Visibility = Devices.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RefreshDeviceTooltips()
        {
            var useVID = Constants.Config.IniReadValue("Controller", "VendorID");
            var usePID = Constants.Config.IniReadValue("Controller", "ProductID");
            if (!string.IsNullOrEmpty(useVID) && !string.IsNullOrEmpty(usePID))
                UseTip.Content = Loc.F("TipUseDefault", useVID, usePID);
            else
                UseTip.Content = Loc.T("TipUseDefaultEmpty");

            var useOne = Constants.Config.IniReadValue("Controllers", "One");
            Use1Tip.Content = !string.IsNullOrEmpty(useOne) ? Loc.F("TipSlotBound", 1, useOne) : Loc.F("TipSlotEmpty", 1);

            var useTwo = Constants.Config.IniReadValue("Controllers", "Two");
            Use2Tip.Content = !string.IsNullOrEmpty(useTwo) ? Loc.F("TipSlotBound", 2, useTwo) : Loc.F("TipSlotEmpty", 2);

            var useThree = Constants.Config.IniReadValue("Controllers", "Three");
            Use3Tip.Content = !string.IsNullOrEmpty(useThree) ? Loc.F("TipSlotBound", 3, useThree) : Loc.F("TipSlotEmpty", 3);

            var useFour = Constants.Config.IniReadValue("Controllers", "Four");
            Use4Tip.Content = !string.IsNullOrEmpty(useFour) ? Loc.F("TipSlotBound", 4, useFour) : Loc.F("TipSlotEmpty", 4);
        }

        private void TestDevClick(object sender, RoutedEventArgs e)
        {
            if (Devices.SelectedIndex == -1)
            {
                ShowFeedback(Loc.T("MsgSelectDevTest"), true);
                return;
            }
            HID.Write(foundDevices[Devices.SelectedIndex]);
            ShowFeedback(Loc.T("MsgTestSent"), false);
        }

        private void UseDevClick(object sender, RoutedEventArgs e)
        {
            if (Devices.SelectedIndex == -1)
            {
                ShowFeedback(Loc.T("MsgSelectDev"), true);
                return;
            }
            var pid = foundDevices[Devices.SelectedIndex].Attributes.ProductID.ToString();
            Constants.Config.IniWriteValue("Controller", "ProductID", pid);
            ProductID.Text = pid;
            RefreshDeviceTooltips();
            ShowFeedback(Loc.F("MsgSetDefaultOk", pid), false);
        }

        private void RefreshDevClick(object sender, RoutedEventArgs e)
        {
            RefreshDevices();
        }

        private void Automatic_OnClick(object sender, RoutedEventArgs e)
        {
            Constants.Config.IniWriteValue("Controllers", "Auto", (Automatic.IsChecked ?? false).ToString());
        }

        private void MultiController_OnClick(object sender, RoutedEventArgs e)
        {
            Constants.Config.IniWriteValue("Controllers", "Enabled", (MultiController.IsChecked ?? false).ToString());
        }

        private void UseSlot(string slotKey, int slotNum)
        {
            if (Devices.SelectedIndex == -1)
            {
                ShowFeedback(Loc.T("MsgSelectDev"), true);
                return;
            }
            Constants.Config.IniWriteValue("Controllers", slotKey, foundDevices[Devices.SelectedIndex].DevicePath);
            RefreshDeviceTooltips();
            ShowFeedback(Loc.F("MsgBindSlotOk", slotNum), false);
        }

        private void UseOne(object sender, RoutedEventArgs e) { UseSlot("One", 1); }
        private void UseTwo(object sender, RoutedEventArgs e) { UseSlot("Two", 2); }
        private void UseThree(object sender, RoutedEventArgs e) { UseSlot("Three", 3); }
        private void UseFour(object sender, RoutedEventArgs e) { UseSlot("Four", 4); }
    }
}
