using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace X1nputConfigurator.Misc
{
    public static class Constants
    {
        private const string LoadLibraryName = "LoadLibraryA";
        private const string FreeLibraryName = "FreeLibraryAndExitThread";
        public static string GetControllerDisplayName(uint productId)
        {
            switch (productId)
            {
                case 0x2FF: return Loc.T("CtrlWired");
                case 0x2EA: return Loc.T("CtrlOneSWireless");
                case 0x2E0: return Loc.T("CtrlOneSBT");
                case 0xB12: return Loc.T("CtrlSeriesWireless");
                case 0xB13: return Loc.T("CtrlSeriesBT");
                default: return null;
            }
        }

        public static IniFile Config = new IniFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "X1nput.ini"));

        public static int LoadLibrary;
        public static int LoadLibrary32;

        public static int FreeLibrary;
        public static int FreeLibrary32;
        
        static Constants()
        {
            var kernel = PeThing.Parse(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "kernel32.dll"));
            LoadLibrary = kernel.GetExportAddress(LoadLibraryName);
            FreeLibrary = kernel.GetExportAddress(FreeLibraryName);

            if (IntPtr.Size == 8) // The best 64-bit detection out there
            {
                var kernel32 = PeThing.Parse(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86), "kernel32.dll"));
                LoadLibrary32 = kernel32.GetExportAddress(LoadLibraryName);
                FreeLibrary32 = kernel32.GetExportAddress(FreeLibraryName);
            }
        }
    }

    public struct ProcessInfo
    {
        public Process Process;
        public IntPtr Kernel32;
        public bool IsWOW64;
    }

}
