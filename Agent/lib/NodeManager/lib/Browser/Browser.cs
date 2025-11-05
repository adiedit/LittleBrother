using Microsoft.Win32;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using UsingProtobuf;

namespace Browser
{
    public class BrowserManager
    {
        private string[] InstalledBrowsers;
        private List<byte[]> MessageList;
        public BrowserManager(List<byte[]> messageList)
        {
            InstalledBrowsers = GetAllBrowsers();
            MessageList = messageList;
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
    
}
