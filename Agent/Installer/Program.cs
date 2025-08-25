using Microsoft.Win32;
using SystemLibrary;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    private static void SetStartup(string AppName,string path)
    {
        RegistryKey rk = Registry.LocalMachine.OpenSubKey
            ("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            
            rk.SetValue(AppName, path);
    }

    private static void Main(string[] args)
    {
        SystemInfo sysInfo = new SystemInfo();
        sysInfo.GetApplicationName();
        Console.WriteLine($"{sysInfo.GetApplicationName()}\n{sysInfo.GetFullDirectory()}");
        Console.WriteLine("Hello, World!");
    }
}