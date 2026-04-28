using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Forms;
using System.Xml.Linq;
using SystemControl;
using UsingProtobuf;

namespace Browser
{
    public class BrowserManager
    {
        // ── Managed automation instance (replaces CUIAutomation COM object) ──
        // System.Windows.Automation is stateless — no instance needed.
        // We keep a field only so constructor logic stays the same shape.
        private readonly bool _automationReady = true;

        public class FocusChangeHandler
        {
            private readonly BrowserManager _listener;
            private string CurrentURL = "";

            public FocusChangeHandler(BrowserManager listener)
            {
                _listener = listener;
            }

            // Called by Automation.AddAutomationFocusChangedEventHandler
            public void OnAutomationFocusChanged(object sender, AutomationFocusChangedEventArgs e)
            {
                HandleFocusChangedEvent(sender as AutomationElement);
            }

            private void HandleFocusChangedEvent(AutomationElement? element)
            {
                CurrentURL = "";
                if (element == null) return;
                try
                {
                    int pid = element.Current.ProcessId;
                    using Process process = Process.GetProcessById(pid);

                    // Special handling for DuckDuckGo (uses msedgewebview2 as child process)
                    if (process.ProcessName.ToLower() == "msedgewebview2")
                    {
                        IntPtr duckDuckGoHandle = FindDuckDuckGoParentWindow(pid);
                        if (duckDuckGoHandle != IntPtr.Zero)
                        {
                            Console.WriteLine("DuckDuckGo detected - using special handler");
                            CurrentURL = GetDuckDuckGoURL(duckDuckGoHandle);
                            if (!string.IsNullOrEmpty(CurrentURL))
                            {
                                Console.WriteLine("DuckDuckGo URL: " + CurrentURL);
                                return;
                            }
                        }
                    }

                    // Skip child processes with no main window
                    if (process.MainWindowHandle == IntPtr.Zero) return;

                    AutomationElement root = AutomationElement.FromHandle(process.MainWindowHandle);

                    // Find all Edit controls (ControlType.Edit = 50004)
                    var cond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit);
                    AutomationElementCollection edits = root.FindAll(TreeScope.Descendants, cond);

                    foreach (AutomationElement elm in edits)
                    {
                        // Try ValuePattern first
                        if (elm.TryGetCurrentPattern(ValuePattern.Pattern, out object valObj))
                        {
                            string val = ((ValuePattern)valObj).Current.Value;
                            if (!string.IsNullOrEmpty(val))
                            {
                                CurrentURL = val;
                                Console.WriteLine("Current URL: " + CurrentURL);
                            }
                        }
                    }
                }
                catch { Console.WriteLine("Focus handler error"); CurrentURL = ""; }
            }

            public string GetCurrentURL()
            {
                HandleFocusChangedEvent(AutomationElement.FocusedElement);
                return CurrentURL;
            }

            private string GetDuckDuckGoURL(IntPtr windowHandle)
            {
                try
                {
                    AutomationElement root = AutomationElement.FromHandle(windowHandle);
                    var editCond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit);
                    AutomationElementCollection edits = root.FindAll(TreeScope.Descendants, editCond);

                    foreach (AutomationElement elm in edits)
                    {
                        // Try TextPattern
                        if (elm.TryGetCurrentPattern(TextPattern.Pattern, out object textObj))
                        {
                            string text = ((TextPattern)textObj).DocumentRange.GetText(-1);
                            if (!string.IsNullOrEmpty(text) &&
                                (text.StartsWith("http") || text.StartsWith("about:") || text.Contains(".")))
                            {
                                Console.WriteLine("Found via TextPattern: " + text);
                                return text;
                            }
                        }
                        // Try ValuePattern
                        if (elm.TryGetCurrentPattern(ValuePattern.Pattern, out object valObj))
                        {
                            string value = ((ValuePattern)valObj).Current.Value;
                            if (!string.IsNullOrEmpty(value) &&
                                (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                            {
                                Console.WriteLine("Found via ValuePattern: " + value);
                                return value;
                            }
                        }
                    }

                    // Strategy 2: Search within ToolBar
                    var toolbarCond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.ToolBar);
                    AutomationElement? toolbar = root.FindFirst(TreeScope.Descendants, toolbarCond);
                    if (toolbar != null)
                    {
                        AutomationElementCollection toolbarEdits = toolbar.FindAll(TreeScope.Descendants, editCond);
                        foreach (AutomationElement elm in toolbarEdits)
                        {
                            if (elm.TryGetCurrentPattern(TextPattern.Pattern, out object textObj))
                            {
                                string text = ((TextPattern)textObj).DocumentRange.GetText(-1);
                                if (!string.IsNullOrEmpty(text) &&
                                    (text.StartsWith("http") || text.StartsWith("about:") || text.Contains(".")))
                                {
                                    Console.WriteLine("Found in toolbar via TextPattern: " + text);
                                    return text;
                                }
                            }
                            if (elm.TryGetCurrentPattern(ValuePattern.Pattern, out object valObj))
                            {
                                string value = ((ValuePattern)valObj).Current.Value;
                                if (!string.IsNullOrEmpty(value) &&
                                    (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                                {
                                    Console.WriteLine("Found in toolbar via ValuePattern: " + value);
                                    return value;
                                }
                            }
                        }
                    }

                    // Strategy 3: Document control
                    var docCond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document);
                    AutomationElement? doc = root.FindFirst(TreeScope.Descendants, docCond);
                    if (doc != null && doc.TryGetCurrentPattern(ValuePattern.Pattern, out object docVal))
                    {
                        string value = ((ValuePattern)docVal).Current.Value;
                        if (!string.IsNullOrEmpty(value) &&
                            (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                        {
                            Console.WriteLine("Found via Document control: " + value);
                            return value;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("DuckDuckGo handler error: " + ex.Message);
                }
                return "";
            }

            private IntPtr FindDuckDuckGoParentWindow(int childProcessId)
            {
                IntPtr foundHandle = IntPtr.Zero;
                EnumWindows((hWnd, lParam) =>
                {
                    if (!IsWindowVisible(hWnd)) return true;
                    StringBuilder sb = new StringBuilder(256);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    if (sb.ToString().Contains("DuckDuckGo"))
                    {
                        Console.WriteLine("Found DuckDuckGo window: " + sb);
                        foundHandle = hWnd;
                        return false;
                    }
                    return true;
                }, IntPtr.Zero);
                return foundHandle;
            }
        }

        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hWnd);
        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        private string[] InstalledBrowsers;
        private List<ProtobufMessage> MessageList;
        private static FocusChangeHandler focusChangeHandler = null!;

        public static string[] GlobalBrowserProgramNames = { "chrome", "firefox", "vivaldi", "opera", "yandex", "tor", "brave", "duckduckgo" };
        public static string[] GlobalBrowserTabName = { "Google", "Firefox", "Vivaldi", "Opera", "Yandex", "Tor", "Brave", "Edge", "DuckDuckGo" };
        public static string[] GlobalBrowserNewTabName = { "New Tab", "New Incognito Tab", "Private Window Introduction", "New Fire Tab" };

        public BrowserManager(List<List<ProtobufMessage>> ListmessageList)
        {
            Thread.Sleep(200);
            this.MessageList = new List<ProtobufMessage>();
            ListmessageList.Add(this.MessageList);
            focusChangeHandler = new FocusChangeHandler(this);
            InstalledBrowsers = GetAllBrowsers();
            Automation.AddAutomationFocusChangedEventHandler(focusChangeHandler.OnAutomationFocusChanged);
        }

        public BrowserManager(List<ProtobufMessage> messageList)
        {
            Thread.Sleep(200);
            this.MessageList = new List<ProtobufMessage>();
            MessageList = messageList;
            focusChangeHandler = new FocusChangeHandler(this);
            InstalledBrowsers = GetAllBrowsers();
            Automation.AddAutomationFocusChangedEventHandler(focusChangeHandler.OnAutomationFocusChanged);
        }

        public bool CompareBrowserCurrentSite(string url)
        {
            string CurrentBrowser = "";
            if (BrowserIsFocusedCurrentSite(out CurrentBrowser))
            {
                try
                {
                    string currentUrl = focusChangeHandler.GetCurrentURL();
                    if (!string.IsNullOrEmpty(currentUrl))
                    {
                        if (currentUrl.Contains("http"))
                            currentUrl = currentUrl.Split("//")[1];
                        if (currentUrl.Contains("/"))
                            currentUrl = currentUrl.Split("/")[0];
                        switch (CurrentBrowser)
                        {
                            case "Tor":
                                if (currentUrl == "www.torproject.com") return false;
                                return currentUrl.Contains(url);
                            case "Google":
                            case "Brave":
                            case "Edge":
                            case "Vivaldi":
                            case "DuckDuckGo":
                            case "Opera":
                            case "Yandex":
                                Console.WriteLine(currentUrl);
                                return currentUrl.Contains(url);
                            default:
                                return false;
                        }
                    }
                }
                catch { return false; }
            }
            return false;
        }

        public static bool BrowserIsFocusedCurrentSite(out string CurrentBrowser)
        {
            const int nChars = 256;
            StringBuilder Buff = new StringBuilder(nChars);
            CurrentBrowser = "";
            IntPtr handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string[] ProgramHeader = Buff.ToString().Split(" - ");
                string ProgramName = ProgramHeader[ProgramHeader.Length - 1];
                foreach (string newtab in GlobalBrowserNewTabName)
                    if (ProgramHeader[0].Contains(newtab)) return false;
                foreach (string browser in GlobalBrowserTabName)
                    if (ProgramName.Contains(browser)) { CurrentBrowser = browser; return true; }
            }
            return false;
        }

        public static bool CompareBrowserCurrentSite(string[] urls)
        {
            string CurrentBrowser;
            if (BrowserIsFocusedCurrentSite(out CurrentBrowser))
            {
                string currentUrl = focusChangeHandler.GetCurrentURL().Split("/")[0];
                Console.WriteLine("Browser: " + CurrentBrowser);
                if (!string.IsNullOrEmpty(currentUrl))
                {
                    switch (CurrentBrowser)
                    {
                        case "Tor":
                            foreach (string url in urls)
                                if (currentUrl.Contains("www.torproject.com") && currentUrl.Contains(url))
                                    return true;
                            return false;
                        case "Google":
                        case "Brave":
                        case "Edge":
                        case "Vivaldi":
                        case "DuckDuckGo":
                        case "Opera":
                        case "Yandex":
                            foreach (string url in urls)
                                if (currentUrl.Contains(url)) return true;
                            return false;
                        default: return false;
                    }
                }
            }
            return false;
        }

        public static bool BrowserIsInPrivateMode()
        {
            string[] ChromiumStyleBrowsers = { "chrome", "brave", "msedge", "opera", "vivaldi", "duckduckgo" };
            try
            {
                foreach (string browser in ChromiumStyleBrowsers)
                {
                    foreach (Process process in Process.GetProcessesByName(browser))
                    {
                        if (!string.IsNullOrEmpty(process.MainWindowTitle))
                        {
                            if (process.MainWindowTitle.Contains("Private Window Introduction") ||
                                process.MainWindowTitle.Contains("New Incognito Tab") ||
                                process.MainWindowTitle.Contains("Private browsing") ||
                                process.MainWindowTitle.Contains("[InPrivate]") ||
                                process.MainWindowTitle.Contains("Fire Window"))
                            {
                                if (process.MainWindowTitle.Contains("-"))
                                {
                                    if (process.MainWindowTitle == "Fire Window") return true;
                                    string[] ProcessTitles = process.MainWindowTitle.Split(" - ");
                                    if (ProcessTitles[ProcessTitles.Length - 2] == "[InPrivate]") return true;
                                    string TitleStart = ProcessTitles[0];
                                    if (TitleStart == "New Incognito Tab" ||
                                        TitleStart == "Private Window Introduction" ||
                                        TitleStart == "Private browsing") return true;
                                }
                                else return true;
                            }
                            Win32Native.Retrieve(process, out string commandArg);
                            if (!string.IsNullOrEmpty(commandArg) && commandArg.Contains("--incognito"))
                                return true;
                        }
                    }
                }
                foreach (Process process in Process.GetProcessesByName("firefox"))
                {
                    if (process.MainWindowTitle.Contains("Private"))
                    {
                        if (process.MainWindowTitle.Contains("-"))
                        {
                            string[] ProcessTitles = process.MainWindowTitle.Split("-");
                            if (ProcessTitles[ProcessTitles.Length - 1].Contains("Private")) return true;
                        }
                        else return true;
                    }
                }
            }
            catch { return false; }
            return false;
        }

        public static bool BrowserIsFocused()
        {
            const int nChars = 256;
            StringBuilder Buff = new StringBuilder(nChars);
            IntPtr handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string[] ProgramHeader = Buff.ToString().Split(" - ");
                string ProgramName = ProgramHeader[ProgramHeader.Length - 1];
                return ProgramName.Contains("Google") || ProgramName.Contains("Brave") ||
                       ProgramName.Contains("Vivaldi") || ProgramName.Contains("Firefox") ||
                       ProgramName.Contains("Tor") || ProgramName.Contains("Edge") ||
                       ProgramName.Contains("Opera") || ProgramName.Contains("DuckDuckGo");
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
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], localPath + @"Google\Chrome\User Data", MessageList);
                        break;
                    case "Brave":
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], localPath + @"Google\User Data", MessageList);
                        break;
                    case "Firefox":
                        List<byte[]> files = FirefoxManager.GetTheHistoryFiles(RoamingPath + @"\Mozilla\Firefox");
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("FirefoxUser");
                        foreach (byte[] file in files)
                        {
                            MSG.SetHistoryFile(file);
                            protobufMessage.ProtobufData = MSG.ToByteArray();
                            MessageList.Add(protobufMessage);
                        }
                        Thread.Sleep(1000);
                        break;
                    case "DuckDuckGo":
                        string[] di = Directory.GetDirectories(localPath + @"Packages\", "DuckDuckGo.*");
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], di[0] + @"\LocalState\EBWebView", MessageList);
                        break;
                    case "Tor":
                        RegistryKey? TorKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Tor Project\Firefox\DllPrefetchExperiment");
                        if (TorKey != null)
                        {
                            string[] names = TorKey.GetValueNames();
                            string HistoryLocation = names[1].Remove(names[1].Length - 11);
                            MSG.SetBrowserName(InstalledBrowsers[i]);
                            MSG.SetUserProfile("TorUser");
                            MSG.SetHistoryFile(TorManager.GetTheHistoryFile(HistoryLocation));
                            MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });
                        }
                        break;
                    case "Vivaldi":
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], localPath + @"Vivaldi\User Data", MessageList);
                        break;
                    case "Microsoft Edge":
                        string edgePath = localPath + @"\Microsoft\Edge\User Data";
                        if (File.Exists(edgePath))
                            ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], edgePath, MessageList);
                        break;
                    case "Opera":
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], RoamingPath + @"\Opera Software\Opera Stable", MessageList);
                        Thread.Sleep(1000);
                        break;
                }
            }
            return new ProtobufMessage { ProtobufType = "null", ProtobufData = null };
        }

        public static string[] GetAllBrowsers()
        {
            string[] Browsers = new string[1];
            RegistryKey? browserKeys = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Clients\StartMenuInternet")
                                    ?? Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Clients\StartMenuInternet");
            if (browserKeys != null)
            {
                string[] browserNames = browserKeys.GetSubKeyNames();
                foreach (string name in browserNames)
                {
                    string? match = name switch
                    {
                        "Google Chrome" => "Google Chrome",
                        "Brave" => "Brave",
                        "Microsoft Edge" => "Microsoft Edge",
                        "IEXPLORE.EXE" => "IE",
                        _ when name.Contains("Firefox") => "Firefox",
                        _ => null
                    };
                    if (match != null) { Browsers[Browsers.Length - 1] = match; Array.Resize(ref Browsers, Browsers.Length + 1); Console.WriteLine($"Found {match}"); }
                }
            }

            browserKeys = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Clients\StartMenuInternet");
            if (browserKeys != null)
            {
                foreach (string name in browserKeys.GetSubKeyNames())
                {
                    string? match = name switch
                    {
                        _ when name.Contains("Opera") => "Opera",
                        _ when name.Contains("Vivaldi") => "Vivaldi",
                        _ when name.Contains("Yandex") => "Yandex",
                        _ => null
                    };
                    if (match != null) { Browsers[Browsers.Length - 1] = match; Array.Resize(ref Browsers, Browsers.Length + 1); Console.WriteLine($"Found {match}"); }
                }
            }

            browserKeys = Registry.CurrentUser.OpenSubKey(@"SOFTWARE");
            if (browserKeys != null)
                foreach (string name in browserKeys.GetSubKeyNames())
                    if (name == "Tor Project") { Browsers[Browsers.Length - 1] = "Tor"; Array.Resize(ref Browsers, Browsers.Length + 1); Console.WriteLine("Found Tor Browser"); }

            browserKeys = Registry.ClassesRoot.OpenSubKey(@"Extensions\ContractId\Windows.AppService\PackageId\");
            if (browserKeys != null)
                foreach (string name in browserKeys.GetSubKeyNames())
                    if (name.Contains("DuckDuckGo")) { Browsers[Browsers.Length - 1] = "DuckDuckGo"; Array.Resize(ref Browsers, Browsers.Length + 1); Console.WriteLine("Found DuckDuckGo Browser"); }

            Array.Resize(ref Browsers, Browsers.Length - 1);
            return Browsers;
        }
    }

    class ChromeManager
    {
        public static void PutHistoryFilesToList(HistoryDumpOutputt MSG, string BrowserName, string HistoryLocation, List<ProtobufMessage> MessageList)
        {
            MSG.SetBrowserName(BrowserName);
            MSG.SetUserProfile("Default");
            MSG.SetHistoryFile(GetTheChromiumTypeHistoryFile(HistoryLocation + @"\Default"));
            MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });
            try
            {
                int i = 1;
                while (true)
                {
                    string profile = "Profile " + i;
                    if (File.Exists(HistoryLocation + @"\" + profile + @"\History"))
                    {
                        MSG.SetUserProfile(profile);
                        MSG.SetHistoryFile(GetTheChromiumTypeHistoryFile(HistoryLocation + @"\" + profile));
                        MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });
                        i++;
                    }
                    else break;
                }
            }
            catch { return; }
        }

        public static byte[]? GetTheChromiumTypeHistoryFile(string FilePath)
        {
            string HistoryLocation = FilePath + @"\History";
            if (!File.Exists(HistoryLocation)) return null;
            byte[] bytes = new byte[(int)new FileInfo(HistoryLocation).Length];
            using FileStream fs = new FileStream(HistoryLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            fs.Read(bytes, 0, bytes.Length);
            return bytes;
        }
    }

    class FirefoxManager
    {
        public static List<byte[]> GetTheHistoryFiles(string FilePath)
        {
            List<byte[]> HistoryFiles = new List<byte[]>();
            string[] di = Directory.GetDirectories(FilePath + @"\Profiles\", "*.default-release");
            foreach (string filePath in di)
            {
                byte[] bytes = new byte[(int)new FileInfo(filePath + @"\places.sqlite").Length];
                using FileStream fs = new FileStream(filePath + @"\places.sqlite", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                fs.Read(bytes, 0, bytes.Length);
                HistoryFiles.Add(bytes);
            }
            return HistoryFiles;
        }
    }

    class TorManager
    {
        public static byte[]? GetTheHistoryFile(string FilePath)
        {
            string HistoryLocation = FilePath + @"TorBrowser\Data\Browser\profile.default\places.sqlite";
            if (!File.Exists(HistoryLocation)) return null;
            byte[] bytes = new byte[(int)new FileInfo(HistoryLocation).Length];
            using FileStream fs = new FileStream(HistoryLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            fs.Read(bytes, 0, bytes.Length);
            return bytes;
        }
    }

    class EdgeManager { }
}