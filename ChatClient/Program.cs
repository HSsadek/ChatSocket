using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;

namespace ChatClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Try to find and start the ChatServer executable automatically for testing.
            try
            {
                // If a ChatServer process is already running, don't start another one.
                var existing = Process.GetProcessesByName("ChatServer");
                if (existing == null || existing.Length == 0)
                {
                    string serverExe = FindServerExe();
                    if (!string.IsNullOrEmpty(serverExe) && File.Exists(serverExe))
                    {
                        try
                        {
                            var psi = new ProcessStartInfo(serverExe)
                            {
                                UseShellExecute = true,
                            };
                            Process.Start(psi);
                        }
                        catch (Exception ex)
                        {
                            // If server couldn't be started, show a non-blocking warning.
                            MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch
            {
                // Ignore any errors during automatic server start.
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static string FindServerExe()
        {
            // Start searching from the current base directory and walk up a few levels.
            try
            {
                string baseDir = AppContext.BaseDirectory;
                var dir = new DirectoryInfo(baseDir);

                for (int depth = 0; depth < 6 && dir != null; depth++)
                {
                    // Look for any ChatServer.exe under this directory (limit search depth by scanning subfolders).
                    try
                    {
                        var files = Directory.GetFiles(dir.FullName, "ChatServer.exe", SearchOption.AllDirectories);
                        if (files != null && files.Length > 0)
                        {
                            // Prefer the first match
                            return files.OrderBy(f => f).First();
                        }
                    }
                    catch
                    {
                        // ignore permission or other IO errors and continue walking up
                    }

                    dir = dir.Parent;
                }
            }
            catch
            {
                // ignore
            }

            return null;
        }
    }
}