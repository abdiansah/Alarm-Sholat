using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using AlarmSholat.Models;
using AlarmSholat.UI;

namespace AlarmSholat
{
    internal static class Program
    {
        private const string MutexName = @"Local\AlarmSholat_SingleInstance";

        [STAThread]
        private static void Main(string[] args)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "Alarm Sholat sudah berjalan di System Tray.\nKlik ikon bulan sabit di dekat jam Windows untuk membukanya.",
                        "Alarm Sholat",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                bool argMinimized = false;
                if (args != null)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (string.Equals(args[i], "--minimized", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(args[i], "-minimized", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(args[i], "/minimized", StringComparison.OrdinalIgnoreCase))
                        {
                            argMinimized = true;
                            break;
                        }
                    }
                }

                string settingsPath = AppSettings.GetSettingsFilePath();
                bool isFirstRun = !File.Exists(settingsPath);
                AppSettings settings = AppSettings.Load();

                if (isFirstRun || !settings.StartupInitialized)
                {
                    settings.AutoStartWindows = true;
                    settings.StartupInitialized = true;
                    try { settings.Save(); } catch { }
                    AppSettings.ApplyAutoStartRegistry(true);
                }
                else if (settings.AutoStartWindows)
                {
                    // Keep Startup path synced automatically if executable is moved/upgraded
                    AppSettings.ApplyAutoStartRegistry(true);
                }

                bool startHidden = argMinimized || settings.StartMinimized;

                Application.Run(new MainForm(startHidden));
                GC.KeepAlive(mutex);
            }
        }
    }
}
