// Thanks to Dan Sporici https://codingvision.net/c-inject-a-dll-into-a-process-w-createremotethread

using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace X1nputConfigurator.Misc
{
    public static class Injector
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
            uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess,
            IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

        [DllImport("psapi.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        public static extern int EnumProcessModulesEx(IntPtr hProcess, [Out] IntPtr lphModule, uint cb, out uint lpcbNeeded, uint dwFilterFlag);

        [DllImport("psapi.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        public static extern int GetModuleFileNameEx(IntPtr hProcess, IntPtr hModule, [Out] StringBuilder lpFilename, uint nSize);

        // privileges
        const int PROCESS_CREATE_THREAD = 0x0002;
        const int PROCESS_QUERY_INFORMATION = 0x0400;
        const int PROCESS_VM_OPERATION = 0x0008;
        const int PROCESS_VM_WRITE = 0x0020;
        const int PROCESS_VM_READ = 0x0010;

        // used for memory allocation
        const uint MEM_COMMIT = 0x00001000;
        const uint MEM_RESERVE = 0x00002000;
        const uint MEM_RELEASE = 0x00008000;
        const uint PAGE_READWRITE = 4;
        const uint THREAD_WAIT_MS = 5000;

        /// <summary>
        /// Unloads the X1nput DLL from specified process and waits for completion.
        /// </summary>
        public static bool Unload(ProcessInfo process)
        {
            Process newProcess;
            try
            {
                newProcess = Process.GetProcessById(process.Process.Id);
            }
            catch
            {
                return false;
            }

            IntPtr procHandle = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, false, newProcess.Id);
            if (procHandle == IntPtr.Zero)
                return false;

            try
            {
                IntPtr freeLibraryAddr = IntPtr.Add(process.Kernel32, process.IsWOW64 ? Constants.FreeLibrary32 : Constants.FreeLibrary);

                IntPtr[] hMods = new IntPtr[1024];
                GCHandle gch = GCHandle.Alloc(hMods, GCHandleType.Pinned);
                try
                {
                    IntPtr pModules = gch.AddrOfPinnedObject();
                    uint uiSize = (uint)(Marshal.SizeOf(typeof(IntPtr)) * hMods.Length);

                    uint cbNeeded;
                    if (EnumProcessModulesEx(procHandle, pModules, uiSize, out cbNeeded, 0x03) == 1)
                    {
                        int uiTotalNumberofModules = (int)(cbNeeded / Marshal.SizeOf(typeof(IntPtr)));

                        for (int i = 0; i < uiTotalNumberofModules; i++)
                        {
                            StringBuilder strbld = new StringBuilder(1024);
                            GetModuleFileNameEx(procHandle, hMods[i], strbld, (uint)strbld.Capacity);

                            if (strbld.ToString().ToLower().Contains("x1nput"))
                            {
                                IntPtr hThread = CreateRemoteThread(procHandle, IntPtr.Zero, 0, freeLibraryAddr, hMods[i], 0, IntPtr.Zero);
                                if (hThread == IntPtr.Zero)
                                    return false;

                                try
                                {
                                    WaitForSingleObject(hThread, THREAD_WAIT_MS);
                                    return true;
                                }
                                finally
                                {
                                    CloseHandle(hThread);
                                }
                            }
                        }
                    }
                }
                finally
                {
                    gch.Free();
                }

                return false;
            }
            finally
            {
                CloseHandle(procHandle);
            }
        }

        /// <summary>
        /// Injects the correct X1nput DLL into specified process and waits for completion.
        /// </summary>
        public static bool Inject(ProcessInfo process)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dllName = Path.Combine(baseDir, "X1nput.dll");

            if (IntPtr.Size == 8 && !process.IsWOW64)
            {
                dllName = Path.Combine(baseDir, "X1nput64.dll");
            }

            if (!File.Exists(dllName))
                return false;

            IntPtr procHandle = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, false, process.Process.Id);
            if (procHandle == IntPtr.Zero)
                return false;

            IntPtr allocMemAddress = IntPtr.Zero;
            try
            {
                IntPtr loadLibraryAddr = IntPtr.Add(process.Kernel32, process.IsWOW64 ? Constants.LoadLibrary32 : Constants.LoadLibrary);

                // Include explicit NUL terminator for LoadLibraryA
                byte[] dllNameBytes = Encoding.Default.GetBytes(dllName + "\0");

                allocMemAddress = VirtualAllocEx(procHandle, IntPtr.Zero, (uint)dllNameBytes.Length, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                if (allocMemAddress == IntPtr.Zero)
                    return false;

                UIntPtr bytesWritten;
                if (!WriteProcessMemory(procHandle, allocMemAddress, dllNameBytes, (uint)dllNameBytes.Length, out bytesWritten))
                    return false;

                IntPtr hThread = CreateRemoteThread(procHandle, IntPtr.Zero, 0, loadLibraryAddr, allocMemAddress, 0, IntPtr.Zero);
                if (hThread == IntPtr.Zero)
                    return false;

                try
                {
                    WaitForSingleObject(hThread, THREAD_WAIT_MS);
                    return true;
                }
                finally
                {
                    CloseHandle(hThread);
                }
            }
            finally
            {
                if (allocMemAddress != IntPtr.Zero)
                    VirtualFreeEx(procHandle, allocMemAddress, 0, MEM_RELEASE);
                CloseHandle(procHandle);
            }
        }
    }
}
