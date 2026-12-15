using System;
using System.Diagnostics;
using System.IO;

namespace DisasterRescueGUI
{
    // This class sends one command to the existing C++ backend.
    internal static class BackendService
    {
        public static string Execute(string command)
        {
            string projectRoot = FindProjectRoot();

            string backendPath = Path.Combine(
                projectRoot,
                "DisasterRescueGUI",
                "DisasterBackend.exe"
            );

            if (!File.Exists(backendPath))
            {
                throw new FileNotFoundException(
                    "C++ backend executable was not found. Please compile main.cpp first.",
                    backendPath
                );
            }

            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = backendPath;
            startInfo.WorkingDirectory = projectRoot;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardInput = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;

            using (Process process = Process.Start(startInfo))
            {
                if (process == null)
                {
                    throw new Exception("Could not start the C++ backend.");
                }

                process.StandardInput.WriteLine(command);
                process.StandardInput.Close();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        string.IsNullOrWhiteSpace(error)
                            ? "C++ backend returned an error."
                            : error
                    );
                }

                return output.Trim();
            }
        }

        private static string FindProjectRoot()
        {
            DirectoryInfo folder = new DirectoryInfo(AppContext.BaseDirectory);

            while (folder != null)
            {
                string mainFile = Path.Combine(folder.FullName, "main.cpp");

                if (File.Exists(mainFile))
                {
                    return folder.FullName;
                }

                folder = folder.Parent;
            }

            throw new DirectoryNotFoundException(
                "Project root was not found. Keep main.cpp beside the DisasterRescueGUI folder."
            );
        }
    }
}
