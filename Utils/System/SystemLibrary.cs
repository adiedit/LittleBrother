using Microsoft.Win32;
using System;
using System.Reflection;

namespace SystemLibrary
{
	public class SystemInfo
	{
		public static string GetOSVersion()
		{
			return Environment.OSVersion.ToString();
		}

		public static string GetFullDirectory()
		{ 
			return Assembly.GetExecutingAssembly().Location;
        }
    }
	public class SystemFunctions 
    {
        public static void SetBasicPersistance(string filePath, string fileName)
        {
            try
            {
                RegistryKey key = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
                key.SetValue(fileName, filePath);
            }
            catch
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
                key.SetValue(fileName, filePath);
            }
        }
    }
}
