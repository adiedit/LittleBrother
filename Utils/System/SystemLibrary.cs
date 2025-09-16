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

}
