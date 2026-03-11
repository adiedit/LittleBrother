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
using UIAutomationClient;
using UsingProtobuf;
using TreeScope = UIAutomationClient.TreeScope;

namespace Browser
{
    public class BrowserManager
    {
        private readonly CUIAutomation _automation;
        public class FocusChangeHandler : IUIAutomationFocusChangedEventHandler
        {
            private readonly BrowserManager _listener;
            private string CurrentURL = "";
            public FocusChangeHandler(BrowserManager listener)
            {
                _listener = listener;
            }
            public void HandleFocusChangedEvent(IUIAutomationElement element)
            {
                CurrentURL = "";
                if (element != null)
                {
                    try
                    {
                        using (Process process = Process.GetProcessById(element.CurrentProcessId))
                        {

                            // Special handling for DuckDuckGo (uses msedgewebview2 as child process)
                            if (process.ProcessName.ToLower() == "msedgewebview2")
                            {
                                IntPtr duckDuckGoHandle = FindDuckDuckGoParentWindow(element.CurrentProcessId);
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

                            // Skip if MainWindowHandle is 0 (child processes)
                            if (process.MainWindowHandle == IntPtr.Zero)
                            {
                                return;
                            }

                            IUIAutomationElement elm = this._listener._automation.ElementFromHandle(process.MainWindowHandle);
                            IUIAutomationCondition Cond = this._listener._automation.CreatePropertyCondition(30003, 50004);
                            IUIAutomationElementArray elm2 = elm.FindAll(TreeScope.TreeScope_Descendants, Cond);
                            for (int i = 0; i < elm2.Length; i++)
                            {
                                IUIAutomationElement elm3 = elm2.GetElement(i);
                                int controlType = elm3.CurrentControlType;
                                Console.WriteLine("ControlType: " + controlType);

                                bool supportsValue =
                                    elm3.GetCurrentPattern(10002) != null;
                                bool supportsText = 
                                    elm3.GetCurrentPattern(10014) != null;

                                Console.WriteLine($"ValuePattern: {supportsValue}, TextPattern: {supportsText}");
                                IUIAutomationValuePattern val = (IUIAutomationValuePattern)elm3.GetCurrentPattern(10002);
                                if (val != null)
                                {
                                    if (!string.IsNullOrEmpty(val.CurrentValue))
                                    {
                                        CurrentURL = val.CurrentValue;
                                        Console.WriteLine("Current URL: " + CurrentURL);
                                        //return;
                                    }
                                }
                            }
                            return;
                        }
                    }
                    catch { Console.WriteLine("HAHAHA"); CurrentURL = ""; }
                }
            }

            public string GetCurrentURL()
            {
                HandleFocusChangedEvent(_listener._automation.GetFocusedElement());
                return CurrentURL;
            }

            private string GetDuckDuckGoURL(IntPtr windowHandle)
            {
                try
                {
                    IUIAutomationElement rootElement = this._listener._automation.ElementFromHandle(windowHandle);

                    // Strategy 1: Try TextPattern on Edit controls
                    IUIAutomationCondition editCondition = this._listener._automation.CreatePropertyCondition(30003, 50004); // Edit control
                    IUIAutomationElementArray editElements = rootElement.FindAll(TreeScope.TreeScope_Descendants, editCondition);

                    for (int i = 0; i < editElements.Length; i++)
                    {
                        IUIAutomationElement editElm = editElements.GetElement(i);
                        try
                        {
                            // Try TextPattern (10014)
                            IUIAutomationTextPattern textPattern = (IUIAutomationTextPattern)editElm.GetCurrentPattern(10014);
                            if (textPattern != null)
                            {
                                IUIAutomationTextRange textRange = textPattern.DocumentRange;
                                string text = textRange.GetText(-1);
                                if (!string.IsNullOrEmpty(text) && (text.StartsWith("http") || text.StartsWith("about:") || text.Contains(".")))
                                {
                                    Console.WriteLine("Found via TextPattern: " + text);
                                    return text;
                                }
                            }
                        }
                        catch { }

                        try
                        {
                            // Try ValuePattern as fallback
                            IUIAutomationValuePattern valuePattern = (IUIAutomationValuePattern)editElm.GetCurrentPattern(10002);
                            if (valuePattern != null)
                            {
                                string value = valuePattern.CurrentValue;
                                if (!string.IsNullOrEmpty(value) && (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                                {
                                    Console.WriteLine("Found via ValuePattern: " + value);
                                    return value;
                                }
                            }
                        }
                        catch { }
                    }

                    // Strategy 2: Search within ToolBar
                    IUIAutomationCondition toolbarCondition = this._listener._automation.CreatePropertyCondition(30003, 50034); // ToolBar control
                    IUIAutomationElement toolbar = rootElement.FindFirst(TreeScope.TreeScope_Descendants, toolbarCondition);
                    if (toolbar != null)
                    {
                        IUIAutomationElementArray toolbarEdits = toolbar.FindAll(TreeScope.TreeScope_Descendants, editCondition);
                        for (int i = 0; i < toolbarEdits.Length; i++)
                        {
                            IUIAutomationElement editElm = toolbarEdits.GetElement(i);
                            try
                            {
                                IUIAutomationTextPattern textPattern = (IUIAutomationTextPattern)editElm.GetCurrentPattern(10014);
                                if (textPattern != null)
                                {
                                    string text = textPattern.DocumentRange.GetText(-1);
                                    if (!string.IsNullOrEmpty(text) && (text.StartsWith("http") || text.StartsWith("about:") || text.Contains(".")))
                                    {
                                        Console.WriteLine("Found in toolbar via TextPattern: " + text);
                                        return text;
                                    }
                                }
                            }
                            catch { }

                            try
                            {
                                IUIAutomationValuePattern valuePattern = (IUIAutomationValuePattern)editElm.GetCurrentPattern(10002);
                                if (valuePattern != null)
                                {
                                    string value = valuePattern.CurrentValue;
                                    if (!string.IsNullOrEmpty(value) && (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                                    {
                                        Console.WriteLine("Found in toolbar via ValuePattern: " + value);
                                        return value;
                                    }
                                }
                            }
                            catch { }
                        }
                    }

                    // Strategy 3: Try Document control (like Chrome when active)
                    IUIAutomationCondition docCondition = this._listener._automation.CreatePropertyCondition(30003, 50030); // Document control
                    IUIAutomationElement docElement = rootElement.FindFirst(TreeScope.TreeScope_Descendants, docCondition);
                    if (docElement != null)
                    {
                        try
                        {
                            IUIAutomationValuePattern valuePattern = (IUIAutomationValuePattern)docElement.GetCurrentPattern(10002);
                            if (valuePattern != null)
                            {
                                string value = valuePattern.CurrentValue;
                                if (!string.IsNullOrEmpty(value) && (value.StartsWith("http") || value.StartsWith("about:") || value.Contains(".")))
                                {
                                    Console.WriteLine("Found via Document control: " + value);
                                    return value;
                                }
                            }
                        }
                        catch { }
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
                    if (!IsWindowVisible(hWnd))
                        return true;

                    StringBuilder sb = new StringBuilder(256);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    string windowTitle = sb.ToString();

                    // Check if window title contains DuckDuckGo
                    if (windowTitle.Contains("DuckDuckGo"))
                    {
                        Console.WriteLine("Found DuckDuckGo window: " + windowTitle);
                        foundHandle = hWnd;
                        return false; // Stop enumeration
                    }

                    return true; // Continue enumeration
                }, IntPtr.Zero);

                return foundHandle;
            }
        }

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        static extern bool IsWindowVisible(IntPtr hWnd);

        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);



        private string[] InstalledBrowsers;
        private List<ProtobufMessage> MessageList;
        private static FocusChangeHandler focusChangeHandler;
        public static string[] GlobalBrowserProgramNames = { "chrome", "firefox", "vivaldi", "opera", "yandex", "tor", "brave", "duckduckgo" }; // add Duckduckgo
        public static string[] GlobalBrowserTabName = { "Google", "Firefox", "Vivaldi", "Opera", "Yandex", "Tor", "Brave", "Edge", "DuckDuckGo" };
        public static string[] GlobalBrowserNewTabName = { "New Tab", "New Incognito Tab", "Private Window Introduction", "New Fire Tab" };
        public BrowserManager(List<List<ProtobufMessage>> ListmessageList)
        {
            Thread.Sleep(200);
            _automation = new CUIAutomation();
            this.MessageList = new List<ProtobufMessage>();
            ListmessageList.Add(this.MessageList);
            focusChangeHandler = new FocusChangeHandler(this);
            InstalledBrowsers = GetAllBrowsers();
            _automation.AddFocusChangedEventHandler(null, focusChangeHandler);
        }
        public BrowserManager(List<ProtobufMessage> messageList)
        {
            Thread.Sleep(200);
            _automation = new CUIAutomation();
            this.MessageList = new List<ProtobufMessage>();
            MessageList = messageList;
            focusChangeHandler = new FocusChangeHandler(this);
            InstalledBrowsers = GetAllBrowsers();
            _automation.AddFocusChangedEventHandler(null, focusChangeHandler);
        }
        public bool CompareBrowserCurrentSite(string url)
        {
            string CurrentBrowser = "";
            if (BrowserIsFocusedCurrentSite(out CurrentBrowser))
            {
                try
                {
                    string currentUrl = focusChangeHandler.GetCurrentURL();
                    //Console.WriteLine("Browser: " + currentUrl);
                    if (!string.IsNullOrEmpty(currentUrl))
                    {
                        if (currentUrl.Contains("http"))
                            currentUrl = currentUrl.Split("//")[1];
                        if (currentUrl.Contains("/"))
                            currentUrl = currentUrl.Split("/")[0];
                        switch (CurrentBrowser)
                        {
                            case "Tor":
                                if (currentUrl == "www.torproject.com")
                                    return false;
                                else
                                    if (currentUrl.Contains(url))
                                    return true;
                                return false;
                            case "Google":
                            case "Brave":
                            case "Edge":
                            case "Vivaldi":
                            case "DuckDuckGo":
                            case "Opera":
                            case "Yandex":
                                Console.WriteLine(currentUrl);
                                if (currentUrl.Contains(url))
                                    return true;
                                return false;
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
            IntPtr handle;
            StringBuilder Buff = new StringBuilder(nChars);
            CurrentBrowser = "";
            handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string[] ProgramHeader = Buff.ToString().Split(" - ");
                string ProgramName = ProgramHeader[ProgramHeader.Length - 1];

                foreach (string newtab in GlobalBrowserNewTabName)
                {
                    if (ProgramHeader[0].Contains(newtab))
                    {
                        return false;
                    }
                }

                foreach (string browser in GlobalBrowserTabName)
                {
                    if (ProgramName.Contains(browser))
                    {
                        CurrentBrowser = browser;
                        return true;
                    }
                }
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
                                if (currentUrl.Contains("www.torproject.com"))
                                    if (currentUrl.Contains(url))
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
                                if (currentUrl.Contains(url))
                                    return true;
                            return false;
                        default:
                            return false;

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
                    Process[] processess = Process.GetProcessesByName(browser);
                    foreach (Process process in processess)
                    {
                        if (!string.IsNullOrEmpty(process.MainWindowTitle))
                        {
                            if (process.MainWindowTitle.Contains("Private Window Introduction") || process.MainWindowTitle.Contains("New Incognito Tab") || process.MainWindowTitle.Contains("Private browsing") || process.MainWindowTitle.Contains("[InPrivate]") || process.MainWindowTitle.Contains("Fire Window"))
                            {
                                if (process.MainWindowTitle.Contains("-"))
                                {
                                    if (process.MainWindowTitle == "Fire Window")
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

        public static bool BrowserIsFocused()
        {
            const int nChars = 256;
            IntPtr handle;
            StringBuilder Buff = new StringBuilder(nChars);

            handle = GetForegroundWindow();
            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                string[] ProgramHeader = Buff.ToString().Split(" - ");
                string ProgramName = ProgramHeader[ProgramHeader.Length - 1];
                if (ProgramName.Contains("Google") || ProgramName.Contains("Brave") || ProgramName.Contains("Vivaldi") || ProgramName.Contains("Firefox") || ProgramName.Contains("Tor")
                || ProgramName.Contains("Edge") || ProgramName.Contains("Opera") || ProgramName.Contains("DuckDuckGo"))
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
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
                        break;
                    case "Brave":
                        HistoryLocation = localPath + @"Google\User Data";
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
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
                    case "DuckDuckGo":
                        HistoryLocation = localPath + @"Packages\";
                        string[] di = Directory.GetDirectories(HistoryLocation, "DuckDuckGo.*");
                        HistoryLocation = di[0] + @"\LocalState\EBWebView";
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
                        break;

                    case "Tor":
                        RegistryKey TorKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Tor Project\Firefox\DllPrefetchExperiment");
                        string[] names = TorKey.GetValueNames();
                        HistoryLocation = names[1];
                        HistoryLocation = HistoryLocation.Remove(HistoryLocation.Length - 11);
                        MSG.SetBrowserName(InstalledBrowsers[i]);
                        MSG.SetUserProfile("TorUser");
                        MSG.SetHistoryFile(TorManager.GetTheHistoryFile(HistoryLocation));
                        MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });
                        break;
                    case "Vivaldi":
                        HistoryLocation = localPath + @"Vivaldi\User Data";
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
                        break;
                    case "Microsoft Edge":
                        HistoryLocation = localPath + @"\Microsoft\Edge\User Data";
                        if (File.Exists(HistoryLocation))
                        {
                            ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
                        }
                        //EdgeManager.GetTheHistoryFile(FilePath);
                        break;
                    case "Opera":
                        HistoryLocation = RoamingPath + @"\Opera Software\Opera Stable";
                        ChromeManager.PutHistoryFilesToList(MSG, InstalledBrowsers[i], HistoryLocation, MessageList);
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

            browserKeys = Registry.ClassesRoot.OpenSubKey(@"Extensions\ContractId\Windows.AppService\PackageId\");
            browserNames = browserKeys.GetSubKeyNames();
            for (int i = 0; i < browserNames.Length; i++)
            {
                if (browserNames[i].Contains("DuckDuckGo"))
                {
                    Browsers[Browsers.Length - 1] = "DuckDuckGo";
                    Console.WriteLine("Found DuckDuckGo Browser");
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }

            }
            Array.Resize<string>(ref Browsers, Browsers.Length - 1);
            return Browsers;
        }
    }
    class ChromeManager
    {
        public static void PutHistoryFilesToList(HistoryDumpOutputt MSG, string BrowserName, string HistoryLocation, List<ProtobufMessage> MessageList)
        {
            MSG.SetBrowserName(BrowserName);
            MSG.SetUserProfile("Default");
            MSG.SetHistoryFile(ChromeManager.GetTheChromiumTypeHistoryFile(HistoryLocation + @"\Default"));
            MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });

            try
            {
                int i = 1;
                while (true)
                {
                    string profile = "Profile " + i;
                    Console.WriteLine(HistoryLocation + @"\" + profile);
                    if (File.Exists(HistoryLocation + @"\" + profile + @"\History"))
                    {
                        MSG.SetUserProfile(profile);
                        MSG.SetHistoryFile(GetTheChromiumTypeHistoryFile(HistoryLocation + @"\" + profile));
                        MessageList.Add(new ProtobufMessage { ProtobufType = "HistoryDumpOutput", ProtobufData = MSG.ToByteArray() });
                        i++;
                    }
                    else
                        break;
                }
            }
            catch { return; }
        }

        public static byte[] GetTheChromiumTypeHistoryFile(string FilePath) // this function is CPU eater
        {

            string HistoryLocation = FilePath + @"\History";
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
