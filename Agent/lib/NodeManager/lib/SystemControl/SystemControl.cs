using System.ComponentModel;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
namespace SystemControl
{
    public static class Win32Native
    {
        public const uint PROCESS_BASIC_INFORMATION = 0;

        [Flags]
        public enum OpenProcessDesiredAccessFlags : uint
        {
            PROCESS_VM_READ = 0x0010,
            PROCESS_QUERY_INFORMATION = 0x0400,
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ProcessBasicInformation
        {
            public IntPtr Reserved1;
            public IntPtr PebBaseAddress;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
            public IntPtr[] Reserved2;
            public IntPtr UniqueProcessId;
            public IntPtr Reserved3;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct UnicodeString
        {
            public ushort Length;
            public ushort MaximumLength;
            public IntPtr Buffer;
        }

        // This is not the real struct!
        // I faked it to get ProcessParameters address.
        // Actual struct definition:
        // https://learn.microsoft.com/en-us/windows/win32/api/winternl/ns-winternl-peb
        [StructLayout(LayoutKind.Sequential)]
        public struct PEB
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public IntPtr[] Reserved;
            public IntPtr ProcessParameters;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RtlUserProcessParameters
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] Reserved1;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public IntPtr[] Reserved2;
            public UnicodeString ImagePathName;
            public UnicodeString CommandLine;
        }

        [DllImport("ntdll.dll")]
        public static extern uint NtQueryInformationProcess(
            IntPtr ProcessHandle,
            uint ProcessInformationClass,
            IntPtr ProcessInformation,
            uint ProcessInformationLength,
            out uint ReturnLength);

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(
            OpenProcessDesiredAccessFlags dwDesiredAccess,
            [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle,
            uint dwProcessId);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadProcessMemory(
            IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer,
            uint nSize, out uint lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("shell32.dll", SetLastError = true,
            CharSet = CharSet.Unicode, EntryPoint = "CommandLineToArgvW")]
        public static extern IntPtr CommandLineToArgv(string lpCmdLine, out int pNumArgs);

        private static bool ReadStructFromProcessMemory<TStruct>(
            IntPtr hProcess, IntPtr lpBaseAddress, out TStruct val)
        {
            val = default;
            var structSize = Marshal.SizeOf<TStruct>();
            var mem = Marshal.AllocHGlobal(structSize);
            try
            {
                if (Win32Native.ReadProcessMemory(
                    hProcess, lpBaseAddress, mem, (uint)structSize, out var len) &&
                    (len == structSize))
                {
                    val = Marshal.PtrToStructure<TStruct>(mem);
                    return true;
                }
            }
            finally
            {
                Marshal.FreeHGlobal(mem);
            }
            return false;
        }

        public static string ErrorToString(int error) =>
            new string[]
            {
            "Success",
            "Failed to open process for reading",
            "Failed to query process information",
            "PEB address was null",
            "Failed to read PEB information",
            "Failed to read process parameters",
            "Failed to read command line from process"
            }[Math.Abs(error)];

        public static int Retrieve(Process process, out string commandLine)
        {
            int rc = 0;
            commandLine = null;
            var hProcess = Win32Native.OpenProcess(
                Win32Native.OpenProcessDesiredAccessFlags.PROCESS_QUERY_INFORMATION |
                Win32Native.OpenProcessDesiredAccessFlags.PROCESS_VM_READ, false, (uint)process.Id);
            if (hProcess != IntPtr.Zero)
            {
                try
                {
                    var sizePBI = Marshal.SizeOf<Win32Native.ProcessBasicInformation>();
                    var memPBI = Marshal.AllocHGlobal(sizePBI);
                    try
                    {
                        var ret = Win32Native.NtQueryInformationProcess(
                            hProcess, Win32Native.PROCESS_BASIC_INFORMATION, memPBI,
                            (uint)sizePBI, out var len);
                        if (0 == ret)
                        {
                            var pbiInfo = Marshal.PtrToStructure<Win32Native.ProcessBasicInformation>(memPBI);
                            if (pbiInfo.PebBaseAddress != IntPtr.Zero)
                            {
                                if (ReadStructFromProcessMemory<Win32Native.PEB>(hProcess,
                                    pbiInfo.PebBaseAddress, out var pebInfo))
                                {
                                    if (ReadStructFromProcessMemory<Win32Native.RtlUserProcessParameters>(
                                        hProcess, pebInfo.ProcessParameters, out var ruppInfo))
                                    {
                                        var clLen = ruppInfo.CommandLine.MaximumLength;
                                        var memCL = Marshal.AllocHGlobal(clLen);
                                        try
                                        {
                                            if (Win32Native.ReadProcessMemory(hProcess,
                                                ruppInfo.CommandLine.Buffer, memCL, clLen, out len))
                                            {
                                                commandLine = Marshal.PtrToStringUni(memCL);
                                                rc = 0;
                                            }
                                            else
                                            {
                                                // couldn't read command line buffer
                                                rc = -6;
                                            }
                                        }
                                        finally
                                        {
                                            Marshal.FreeHGlobal(memCL);
                                        }
                                    }
                                    else
                                    {
                                        // couldn't read ProcessParameters
                                        rc = -5;
                                    }
                                }
                                else
                                {
                                    // couldn't read PEB information
                                    rc = -4;
                                }
                            }
                            else
                            {
                                // PebBaseAddress is null
                                rc = -3;
                            }
                        }
                        else
                        {
                            // NtQueryInformationProcess failed
                            rc = -2;
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(memPBI);
                    }
                }
                finally
                {
                    Win32Native.CloseHandle(hProcess);
                }
            }
            else
            {
                // couldn't open process for VM read
                rc = -1;
            }
            return rc;
        }

        public static IReadOnlyList<string> CommandLineToArgs(string commandLine)
        {
            if (string.IsNullOrEmpty(commandLine)) { return Array.Empty<string>(); }

            var argv = Win32Native.CommandLineToArgv(commandLine, out var argc);
            if (argv == IntPtr.Zero)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            try
            {
                var args = new string[argc];
                for (var i = 0; i < args.Length; ++i)
                {
                    var p = Marshal.ReadIntPtr(argv, i * IntPtr.Size);
                    args[i] = Marshal.PtrToStringUni(p);
                }
                return args.ToList().AsReadOnly();
            }
            finally
            {
                Marshal.FreeHGlobal(argv);
            }
        }
    }
    public class ProcessManagemet {
        // https://pinvoke.net/default.aspx/kernel32.OpenProcess
        //public enum ProcessAccessFlags : uint
        //{
        //    All = 0x001F0FFF,
        //    Terminate = 0x00000001,
        //    CreateThread = 0x00000002,
        //    VirtualMemoryOperation = 0x00000008,
        //    VirtualMemoryRead = 0x00000010,
        //    VirtualMemoryWrite = 0x00000020,
        //    DuplicateHandle = 0x00000040,
        //    CreateProcess = 0x000000080,
        //    SetQuota = 0x00000100,
        //    SetInformation = 0x00000200,
        //    QueryInformation = 0x00000400,
        //    QueryLimitedInformation = 0x00001000,
        //    Synchronize = 0x00100000
        //}
        //[DllImport("kernel32.dll", SetLastError = true)]
        //public static extern IntPtr OpenProcess( ProcessAccessFlags processAccess, bool bInheritHandle, int processId);
        //public static IntPtr OpenProcess(Process proc, ProcessAccessFlags flags)
        //{
        //    return OpenProcess(flags, false, proc.Id);
        //}
        //// https://pinvoke.net/default.aspx/kernel32.ReadProcessMemory
        //[DllImport("kernel32.dll", SetLastError = true)]
        //static extern bool ReadProcessMemory( IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, uint dwSize, out int lpNumberOfBytesRead);

        //[DllImport("kernel32.dll")]
        //private static extern bool CloseHandle(IntPtr hObject);


        //public static void PrintAllStrings(Process process) {
        //    var ProcessHandle = OpenProcess(process, ProcessAccessFlags.VirtualMemoryRead);
        //    if (ProcessHandle == IntPtr.Zero) {
        //        Console.WriteLine($"Cannot Handle the process {process.ProcessName} ID: {process.Id}");
        //        return;
        //    }
        //    byte[] bytes = new byte[4096];
        //    int bytesRead = 0;

        //    for (IntPtr Addr = new IntPtr(0); Addr.ToInt64() < Addr.ToInt64() + 0x100000; Addr += (IntPtr)bytes.Length) {
        //        if (ReadProcessMemory(ProcessHandle, Addr, bytes, (uint)bytes.Length, out bytesRead)) { 
        //            string str = Encoding.UTF8.GetString(bytes, 0, bytesRead);
        //            if(!string.IsNullOrEmpty(str))
        //                Console.WriteLine(str);
        //        }
        //    }
        //}
        //public static void PrintAllStrings(int processID)
        //{
        //    var ProcessHandle = OpenProcess(ProcessAccessFlags.VirtualMemoryRead, false , processID);
        //    if (ProcessHandle == IntPtr.Zero)
        //    {
        //        Console.WriteLine($"Cannot Handle the process with ID: {processID}");
        //        return;
        //    }
        //    byte[] bytes = new byte[1024];
        //    int bytesRead = 0;

        //    for (IntPtr Addr = new IntPtr(0); Addr.ToInt64() < Addr.ToInt64() + 0x65aea490000; Addr += (IntPtr)bytes.Length)
        //    {
        //        if (ReadProcessMemory(ProcessHandle, Addr, bytes, (uint)bytes.Length, out bytesRead))
        //        {
        //            string str = Encoding.UTF8.GetString(bytes, 0, bytesRead);
        //            if (!string.IsNullOrEmpty(str))
        //                Console.WriteLine("String Found: " + str);
        //        }
        //    }
        //    CloseHandle(ProcessHandle);
        //}
        
        public static bool IsProcessContainsThisArg(string processName, string Contains)
        {
            Process[] processes = Process.GetProcessesByName(processName);
            foreach (Process process in processes)
            {
                try
                {
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {process.Id}"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            string commandLine = obj["CommandLine"]?.ToString() ?? "";
                            if (commandLine.Contains(Contains))
                            {
                                return true;
                            }
                        }
                    }
                }
                catch
                {
                    continue;
                }
            }
            return false;
        }
    }
    public class ProgramWindow
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
        
        
        public static bool ProgramWindowIsOpened(string[] programNames)
        {   
            foreach (string programName in programNames)
            {
                Process[] processes = Process.GetProcessesByName(programName);
                foreach (Process process in processes)
                {
                    if (process.MainWindowTitle != "")
                        return true;
                }
            }
            return false;
        }

        public static bool ProgramWindowIsOpened(string programName)
        {
            Process[] processes = Process.GetProcessesByName(programName);
            foreach (Process process in processes)
            {
                if (process.MainWindowTitle != "")
                    return true;
            }
            return false;
        }

        public static bool ProgramIsFocused(string programName)
        {
            const int nChars = 256;
            IntPtr handle;
            StringBuilder Buff = new StringBuilder(nChars);

            handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string FocusedWindowTitle = Buff.ToString();
                
                if(FocusedWindowTitle.Contains(programName))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool ProgramIsFocused(string[] programNames)
        {
            const int nChars = 256;
            IntPtr handle;
            StringBuilder Buff = new StringBuilder(nChars);

            handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string FocusedWindowTitle = Buff.ToString();
                foreach (string programName in programNames)
                {
                    if (FocusedWindowTitle.Contains(programName))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
