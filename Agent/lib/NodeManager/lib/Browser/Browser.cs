using Microsoft.Win32;

namespace Browser
{
    public class BrowserManager
    {
        private string[] InstalledBrowsers;
        public BrowserManager()
        {
            InstalledBrowsers = GetAllBrowsers();
        }

        public static string[] GetAllBrowsers() {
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
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i].Contains("Firefox"))
                {
                    Browsers[Browsers.Length - 1] = "Firefox";
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }
                if (browserNames[i] == "Microsoft Edge")
                {
                    Browsers[Browsers.Length - 1] = browserNames[i];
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
                    Array.Resize<string>(ref Browsers, Browsers.Length + 1);
                }

            }

            Array.Resize<string>(ref Browsers, Browsers.Length - 1);
            return Browsers;
        }
    }
    class ChromeManager
    {

    }

    class FirefoxManager
    {

    }

    class EdgeManager
    {

    }

    class OperaManager
    {

    }
}
