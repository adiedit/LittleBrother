using Microsoft.Win32;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using SystemControl;
using UsingProtobuf;
using static System.Net.Mime.MediaTypeNames;

namespace Browser
{

    public class BrowserManager
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);



        private string[] InstalledBrowsers;
        private List<ProtobufMessage> MessageList;
        public static string[] GlobalBrowserProgramNames = { "chrome", "firefox", "vivaldi", "opera", "yandex", "tor", "brave" };
        public BrowserManager(List<ProtobufMessage> messageList)
        {
            InstalledBrowsers = GetAllBrowsers();
            this.MessageList = messageList;
        }
        //private static bool ChecksForIncognitoFlags(string[] browsers) { 
            
        //}
        public static bool BrowserIsInPrivateMode() {
            string[] ChromiumStyleBrowsers = { "chrome", "brave", "msedge", "opera", "vivaldi", "duckduckgo" };
            try
            {
                foreach (string browser in ChromiumStyleBrowsers)
                {
                    Process[] processess = Process.GetProcessesByName(browser);
                    foreach (Process process in processess)
                    {
                        if (!string.IsNullOrEmpty(process.MainWindowTitle))
                        {
                            if (process.MainWindowTitle.Contains("Private Window Introduction") || process.MainWindowTitle.Contains("New Incognito Tab") || process.MainWindowTitle.Contains("Private browsing") || process.MainWindowTitle.Contains("[InPrivate]") || process.MainWindowTitle.Contains("New Fire Tab"))
                            {
                                if (process.MainWindowTitle.Contains("-"))
                                {
                                    if (process.MainWindowTitle == "New Fire Tab")
                                        return true;
                                    string[] ProcessTitles = process.MainWindowTitle.Split(" - ");
                                    string TitleStart = ProcessTitles[0];
                                    if (ProcessTitles[ProcessTitles.Length - 2] == "[InPrivate]")
                                    {
                                        Console.WriteLine("InPrivate detected");
                                        return true;
                                    }
                                    if (TitleStart == "New Incognito Tab" || TitleStart == "Private Window Introduction" || TitleStart == "Private browsing")
                                    {
                                        return true;
                                    }
                                }
                                else
                                {
                                    return true;
                                }
                            }
                            string commandArg;
                            Win32Native.Retrieve(process, out commandArg);
                            if (!string.IsNullOrEmpty(commandArg))
                            {
                                if (commandArg.Contains("--incognito"))
                                    return true;
                            }
                        }
                    }
                }
                Process[] processes = Process.GetProcessesByName("firefox");
                foreach (Process process in processes)
                {
                    if (process.MainWindowTitle.Contains("Private"))
                    {
                        if (process.MainWindowTitle.Contains("-"))
                        {
                            string[] ProcessTitles = process.MainWindowTitle.Split("-");
                            string TitleEnd = ProcessTitles[ProcessTitles.Length - 1];
                            if (TitleEnd.Contains("Private"))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return false;
        }

        public static bool BrowserIsFocused() {
            const int nChars = 256;
            IntPtr handle;
            StringBuilder Buff = new StringBuilder(nChars);

            handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string[] ProgramHeader = Buff.ToString().Split(" - ");
                string ProgramName = ProgramHeader[ProgramHeader.Length - 1];
                if (ProgramName.Contains("Google") || ProgramName.Contains("Brave") || ProgramName.Contains("Vivaldi") || ProgramName.Contains("Firefox") || ProgramName.Contains("Tor")
                || ProgramName.Contains("Edge") || ProgramName.Contains("Opera"))
                {
                    return true;
                }
            }
            return false;
        }


        public ProtobufMessage BrowserHistoryDump(string Condition)
        {
            string localPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            localPath = localPath.Remove(localPath.Length - 7) + @"Local\";
            string RoamingPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            Console.WriteLine("Starting Browser History Dump");
            HistoryDumpOutputt MSG = new HistoryDumpOutputt(Condition, "Browser.HistoryDump", "", "", new byte[10]);
            ProtobufMessage protobufMessage = new ProtobufMessage();
            protobufMessage.ProtobufType = "HistoryDumpOutput";
            for (int i = 0; i < InstalledBrowsers.Length; i++)
            {
                
                switch (InstalledBrowsers[i])
                {
                    case "Google Chrome":
                        string HistoryLocation = localPath + @"Google\Chrome\User Data";
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("Default");
                        MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation));
                        protobufMessage.ProtobufData = MSG.ToByteArray();
                        MessageList.Add(protobufMessage);
                        Thread.Sleep(1000);
                        break;
                    case "Brave":
                        HistoryLocation = localPath + @"\Google\User Data";
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("Default");
                        MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation));
                        protobufMessage.ProtobufData = MSG.ToByteArray();
                        MessageList.Add(protobufMessage);
                        Thread.Sleep(1000);
                        //MessageList.Add(ChromeManager.GetTheChromiumTypeHistoryFile(Environment.SpecialFolder.ApplicationData.ToString() + @"\Local\"));
                        break;
                    case "Firefox":
                        HistoryLocation = RoamingPath + @"\Mozilla\Firefox";
                        List<byte[]> FirefoxHistoryFiles = FirefoxManager.GetTheHistoryFiles(HistoryLocation);
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("FirefoxUser");

                        foreach (byte[] file in FirefoxHistoryFiles)
                        {
                            MSG.SetHistoryFile(file);
                            protobufMessage.ProtobufData = MSG.ToByteArray();
                            MessageList.Add(protobufMessage);
                        }
                        Thread.Sleep(1000);
                        break;
                    case "Tor":
                        RegistryKey TorKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Tor Project\Firefox\DllPrefetchExperiment");
                        string[] names = TorKey.GetValueNames();
                        HistoryLocation = names[1];
                        HistoryLocation = HistoryLocation.Remove(HistoryLocation.Length - 11);
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("TorUser");
                        MSG.SetHistoryFile(TorManager.GetTheHistoryFile(HistoryLocation));
                        protobufMessage.ProtobufData = MSG.ToByteArray();
                        MessageList.Add(protobufMessage);
                        Thread.Sleep(1000);
                        break;
                    case "Vivaldi":
                        HistoryLocation = localPath + @"\Vivaldi\User Data";
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("Default");
                        MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation));

                        protobufMessage.ProtobufData = MSG.ToByteArray();
                        MessageList.Add(protobufMessage);
                        Thread.Sleep(1000);
                        break;
                    case "Microsoft Edge":
                        HistoryLocation = localPath + @"\Microsoft\Edge\User Data";
                        if (File.Exists(HistoryLocation))
                        {
                            MSG.SetBrowserName(InstalledBrowsers[i]);
                            MSG.SetUserProfile("Default");
                            MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation));

                            protobufMessage.ProtobufData = MSG.ToByteArray();
                            MessageList.Add(protobufMessage);
                            Thread.Sleep(1000);
                        }
                        //EdgeManager.GetTheHistoryFile(FilePath);
                        break;
                    case "Opera":
                        HistoryLocation = RoamingPath + @"\Opera Software\Opera Stable";
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("Default");
                        MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation));

                        protobufMessage.ProtobufData = MSG.ToByteArray();
                        MessageList.Add(protobufMessage);
                        //OperaManager.GetTheHistoryFile(FilePath);
                        Thread.Sleep(1000);
                        break;
                    default:
                        break;
                }
            }
            return new ProtobufMessage { ProtobufType = "null", ProtobufData = null };
        }

        public static string[] GetAllBrowsers()
        { // checks for google chrome, firefox, edge, ie, opera, brave, vivaldi, yandex, tor, duckduckgo
            string[] Browsers = new string[1];
            RegistryKey browserKeys;
            //on 64bit the browsers are in a different location
            browserKeys = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Clients\StartMenuInternet");
            if (browserKeys == null)
                browserKeys = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Clients\StartMenuInternet");

            string[] browserNames = browserKeys.GetSubKeyNames();
            for (int i = 0; i < browserNames.Length; i++)
            {
                if (browserNames[i] == "Google Chrome")
                {
                    Browsers[Browsers.Length - 1] = browserNames[i];
                    Console.WriteLine("Found Chrome Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i] == "Brave")
                {
                    Browsers[Browsers.Length - 1] = browserNames[i];
                    Console.WriteLine("Found Brave Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i].Contains("Firefox")) // some registries are not exactly "Firefox"
                {
                    Browsers[Browsers.Length - 1] = "Firefox";
                    Console.WriteLine("Found Firefox Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i] == "Microsoft Edge")
                {
                    Browsers[Browsers.Length - 1] = browserNames[i];
                    Console.WriteLine("Found Edge Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i] == "IEXPLORE.EXE")
                {
                    Browsers[Browsers.Length - 1] = "IE";
                    Console.WriteLine("Found Internet Explorer");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }

            }

            //check current user as well
            browserKeys = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Clients\StartMenuInternet");
            browserNames = browserKeys.GetSubKeyNames();
            for (int i = 0; i < browserNames.Length; i++)
            {
                if (browserNames[i].Contains("Opera"))
                {
                    Browsers[Browsers.Length - 1] = "Opera";
                    Console.WriteLine("Found Opera Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i].Contains("Vivaldi"))
                {
                    Browsers[Browsers.Length - 1] = "Vivaldi";
                    Console.WriteLine("Found Vivaldi Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i].Contains("Yandex"))
                {
                    Browsers[Browsers.Length - 1] = "Yandex";
                    Console.WriteLine("Found Yandex Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }

            }
            browserKeys = Registry.CurrentUser.OpenSubKey(@"SOFTWARE");
            browserNames = browserKeys.GetSubKeyNames();
            for (int i = 0; i < browserNames.Length; i++)
            {
                if (browserNames[i] == "Tor Project")
                {
                    Browsers[Browsers.Length - 1] = "Tor";
                    Console.WriteLine("Found Tor Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }

            }
            Array.Resize<string>(ref Browsers, Browsers.Length - 1);
            return Browsers;
        }
    }
    class ChromeManager
    {

        public static byte[] GetTheChromiumTypeHistoryFile(string FilePath) // this function is CPU eater
        {
            
            string HistoryLocation = FilePath + @"\Default\History";
            if (File.Exists(HistoryLocation))
            {
                byte[] bytes = new byte[(int)new System.IO.FileInfo(HistoryLocation).Length];
                FileStream logFileStream = new FileStream(HistoryLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                logFileStream.Read(bytes, 0, bytes.Length);
                logFileStream.Dispose();
                logFileStream.Close();
                return bytes;
            }
            return null;
        }
    }

    class FirefoxManager
    {
        public static List<byte[]> GetTheHistoryFiles(string FilePath) // this function is CPU eater
        {
            List<byte[]> HistoryFiles = new List<byte[]>();
            string[] di = Directory.GetDirectories(FilePath + @"\Profiles\", "*.default-release");
            foreach (string filePath in di)
            {
                byte[] bytes = new byte[(int)new System.IO.FileInfo(filePath + @"\places.sqlite").Length];
                FileStream logFileStream = new FileStream(filePath + @"\places.sqlite", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                logFileStream.Read(bytes, 0, bytes.Length);
                HistoryFiles.Add(bytes);
                logFileStream.Dispose();
                bytes = null;
                logFileStream.Close();
            }

            return HistoryFiles;
        }
    }

    class TorManager
    {
        public static byte[] GetTheHistoryFile(string FilePath) // this function is CPU eater
        {
            string HistoryLocation = FilePath + @"TorBrowser\Data\Browser\profile.default\places.sqlite";
            if (File.Exists(HistoryLocation))
            {
                byte[] bytes = new byte[(int)new System.IO.FileInfo(HistoryLocation).Length];
                FileStream logFileStream = new FileStream(HistoryLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                logFileStream.Read(bytes, 0, bytes.Length);
                logFileStream.Dispose();
                logFileStream.Close();
                return bytes;
            }
            return null;
        }
    }

    class EdgeManager
    {

    }

}



