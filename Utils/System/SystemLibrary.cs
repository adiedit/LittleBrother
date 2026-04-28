using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Management;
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
                key.SetValue(fileName, filePath + "\\" + fileName);
            }
            catch
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
                key.SetValue(fileName, filePath + "\\" + fileName);
            }
        }

        public static string RunCommandOnCMD(string command)
        {
            string output = ""; 
            Process process = new Process();
            // Create a new Process object.
            // Set the StartInfo.FileName property to the path of the CMD executable.
            process.StartInfo.FileName = "cmd.exe";
            // Set the StartInfo.Arguments property to the CMD command that you want to execute.
            process.StartInfo.Arguments = $"/c {command}";
            process.StartInfo.UseShellExecute = false;
            //Set output of program to be written to process output stream
            process.StartInfo.RedirectStandardOutput = true;
            // Start the process.
            process.Start();
            // Read the output of the process.
            output = process.StandardOutput.ReadToEnd();
            // Wait for the process to finish.
            process.WaitForExit();
            // Display the output of the process.
            return output;
        }

        public static void RunAnyApplication(string Name, string arguments = "")
        {
            Process process = new Process();
            process.StartInfo.FileName = Name;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;

            process.StartInfo.RedirectStandardOutput = true;
            process.Start();
        }
        public static string getCpuID()
        {
            ManagementClass management = new ManagementClass("win32_processor");
            ManagementObjectCollection managementObjectCollection = management.GetInstances();

            foreach (var managementObject in managementObjectCollection)
            {
                var cpuid = managementObject.Properties["processorID"].Value.ToString();
                return cpuid;
            }

            return "";
        }
    }
}

