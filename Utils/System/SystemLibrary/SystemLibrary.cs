using System;
using System.Diagnostics;
using System.Reflection;

namespace SystemLibrary
{
    public class SystemInfo
    {
        public string GetOSVersion()
        {
            return Environment.OSVersion.ToString();
        }

        public string GetFullDirectory()
        {
            return Process.GetCurrentProcess().MainModule.FileName;
        }

        public string GetApplicationName()
        {
            return Process.GetCurrentProcess().ProcessName ?? "UnknownApplication";
        }
    }

}