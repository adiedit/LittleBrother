using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Management;
namespace SystemControl
{
    public class ProcessManagemet {
        public static bool IsProcessContainsThisArg(string processName, string Contains)
        {
            string query =
            @$"SELECT CommandLine
            FROM Win32_Process
            WHERE Name = '{processName}.exe'";

            using (var searcher = new ManagementObjectSearcher(query))
            using (var collection = searcher.Get())
            {
                foreach (var item in collection)
                {
                    if (item["CommandLine"].ToString().Contains(Contains))
                    {
                        return true;
                    }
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
