using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Define your list of packages and variables in C#
        List<string> packages = new List<string> { "7zip.7zip", "Git.Git", "Notepad++.Notepad++" };
        string source = "winget";

        foreach (string pkg in packages)
        {
            // Construct the PowerShell command using C# string interpolation
            string psCommand = $"winget install --id {pkg} --source {source} --silent --accept-package-agreements --accept-source-agreements";

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "pwsh.exe", // Use "powershell.exe" for Windows PowerShell 5.1
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCommand}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(startInfo))
            {
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                
                Console.WriteLine($"Installed {pkg} (Exit Code: {process.ExitCode})");
            }
        }
    }
}