using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using AlarmSholat.Services;
using AlarmSholat.UI;

namespace AlarmSholat.Setup
{
    public class SetupForm : Form
    {
        private const string EmbeddedExeResource = "AlarmSholatSetup.AlarmSholat.exe";
        private const string AppDisplayName = "Alarm Sholat";
        private const string AppVersion = "1.2.0";
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string UninstallKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\AlarmSholat";

        private readonly UiScale _ui;
        private readonly string _installDir;
        private readonly string _targetExePath;
        private readonly string _uninstallExePath;

        private readonly Color _bgColor = Color.FromArgb(240, 247, 252);
        private readonly Color _cardColor = Color.White;
        private readonly Color _navyText = Color.FromArgb(15, 41, 66);
        private readonly Color _mutedText = Color.FromArgb(71, 85, 105);
        private readonly Color _emerald = Color.FromArgb(5, 150, 105);
        private readonly Color _oceanBlue = Color.FromArgb(2, 132, 199);
        private readonly Color _borderColor = Color.FromArgb(203, 213, 225);

        private CheckBox _chkAutoStart;
        private CheckBox _chkDesktopShortcut;
        private CheckBox _chkStartMenuShortcut;
        private CheckBox _chkLaunchAfter;
        private Label _lblStatus;
        private ProgressBar _progressBar;
        private Button _btnInstall;
        private Button _btnCancel;
        private Icon _appIcon;

        public SetupForm() : this(0f)
        {
        }

        public SetupForm(float overrideDpiScale)
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _installDir = Path.Combine(Path.Combine(localAppData, "Programs"), "AlarmSholat");
            _targetExePath = Path.Combine(_installDir, "AlarmSholat.exe");
            _uninstallExePath = Path.Combine(_installDir, "Uninstall.exe");

            AutoScaleMode = AutoScaleMode.None;
            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);
            _appIcon = IconHelper.CreateAppIcon();

            Text = "Instalasi Alarm Sholat";
            Icon = _appIcon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgColor;
            ForeColor = _navyText;
            Font = _ui.CreateFont(9f, FontStyle.Regular);
            ClientSize = _ui.Size(492, 416);

            BuildUI();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DwmHelper.ApplyWindows11LightSkyStyle(Handle, Color.FromArgb(72, 146, 202), Color.White);
        }

        private void BuildUI()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.BackColor = _bgColor;
            root.Margin = new Padding(0);
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(86)));   // Header banner
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));         // Options card
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(58)));   // Action bar
            Controls.Add(root);

            // Header Banner (Sky-Blue -> Emerald Gradient)
            Panel banner = new Panel();
            banner.Dock = DockStyle.Fill;
            banner.Margin = new Padding(0);
            banner.Paint += delegate(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                using (LinearGradientBrush br = new LinearGradientBrush(
                    banner.ClientRectangle,
                    Color.FromArgb(2, 132, 199),
                    Color.FromArgb(5, 150, 105),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(br, banner.ClientRectangle);
                }
            };
            root.Controls.Add(banner, 0, 0);

            TableLayoutPanel bannerGrid = new TableLayoutPanel();
            bannerGrid.Dock = DockStyle.Fill;
            bannerGrid.BackColor = Color.Transparent;
            bannerGrid.Padding = _ui.Padding(20, 14, 20, 12);
            bannerGrid.ColumnCount = 1;
            bannerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            bannerGrid.RowCount = 2;
            bannerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
            bannerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
            banner.Controls.Add(bannerGrid);

            Label lblTitle = new Label();
            lblTitle.Text = "Instalasi Alarm Sholat";
            lblTitle.Font = _ui.CreateFont(14.5f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.BottomLeft;
            lblTitle.Margin = new Padding(0);
            lblTitle.UseMnemonic = false;
            bannerGrid.Controls.Add(lblTitle, 0, 0);

            Label lblSub = new Label();
            lblSub.Text = "Pengingat Waktu Sholat untuk Windows 11 (System Tray) \u2022 v" + AppVersion;
            lblSub.Font = _ui.CreateFont(8.5f, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(236, 253, 245);
            lblSub.BackColor = Color.Transparent;
            lblSub.Dock = DockStyle.Fill;
            lblSub.TextAlign = ContentAlignment.TopLeft;
            lblSub.Margin = _ui.Padding(0, 2, 0, 0);
            lblSub.UseMnemonic = false;
            bannerGrid.Controls.Add(lblSub, 0, 1);

            // Body Card
            Panel bodyCard = new Panel();
            bodyCard.Dock = DockStyle.Fill;
            bodyCard.BackColor = _cardColor;
            bodyCard.Margin = _ui.Padding(16, 14, 16, 8);
            bodyCard.Padding = _ui.Padding(16, 12, 16, 12);
            bodyCard.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(_borderColor, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, bodyCard.Width - 1, bodyCard.Height - 1);
                }
            };
            root.Controls.Add(bodyCard, 0, 1);

            TableLayoutPanel opts = new TableLayoutPanel();
            opts.Dock = DockStyle.Fill;
            opts.BackColor = _cardColor;
            opts.ColumnCount = 1;
            opts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            opts.RowCount = 8;
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(20)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(26)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));
            opts.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));
            opts.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            bodyCard.Controls.Add(opts);

            Label lblLocTitle = new Label();
            lblLocTitle.Text = "Lokasi instalasi (tanpa perlu izin Administrator):";
            lblLocTitle.Font = _ui.CreateFont(8.5f, FontStyle.Bold);
            lblLocTitle.ForeColor = _navyText;
            lblLocTitle.Dock = DockStyle.Fill;
            lblLocTitle.TextAlign = ContentAlignment.BottomLeft;
            lblLocTitle.Margin = new Padding(0);
            lblLocTitle.UseMnemonic = false;
            opts.Controls.Add(lblLocTitle, 0, 0);

            Label lblLocPath = new Label();
            lblLocPath.Text = _installDir;
            lblLocPath.Font = _ui.CreateFont(8.2f, FontStyle.Regular);
            lblLocPath.ForeColor = _oceanBlue;
            lblLocPath.Dock = DockStyle.Fill;
            lblLocPath.TextAlign = ContentAlignment.MiddleLeft;
            lblLocPath.AutoEllipsis = true;
            lblLocPath.Margin = _ui.Padding(0, 0, 0, 4);
            lblLocPath.UseMnemonic = false;
            opts.Controls.Add(lblLocPath, 0, 1);

            _chkAutoStart = MakeOption("Jalankan otomatis saat Windows 11 menyala (Startup)", true);
            _chkDesktopShortcut = MakeOption("Buat shortcut di Desktop", true);
            _chkStartMenuShortcut = MakeOption("Buat shortcut di Start Menu", true);
            _chkLaunchAfter = MakeOption("Jalankan Alarm Sholat setelah instalasi selesai", true);

            opts.Controls.Add(_chkAutoStart, 0, 2);
            opts.Controls.Add(_chkDesktopShortcut, 0, 3);
            opts.Controls.Add(_chkStartMenuShortcut, 0, 4);
            opts.Controls.Add(_chkLaunchAfter, 0, 5);

            _lblStatus = new Label();
            _lblStatus.Text = "Siap dipasang. Suara default sudah memakai takbir.mp3.";
            _lblStatus.Font = _ui.CreateFont(8.2f, FontStyle.Italic);
            _lblStatus.ForeColor = _mutedText;
            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.TextAlign = ContentAlignment.BottomLeft;
            _lblStatus.Margin = _ui.Padding(0, 4, 0, 2);
            _lblStatus.UseMnemonic = false;
            opts.Controls.Add(_lblStatus, 0, 6);

            _progressBar = new ProgressBar();
            _progressBar.Dock = DockStyle.Top;
            _progressBar.Height = _ui.S(14);
            _progressBar.Minimum = 0;
            _progressBar.Maximum = 100;
            _progressBar.Value = 0;
            _progressBar.Margin = _ui.Padding(0, 4, 0, 0);
            opts.Controls.Add(_progressBar, 0, 7);

            // Bottom Action Bar
            TableLayoutPanel bar = new TableLayoutPanel();
            bar.Dock = DockStyle.Fill;
            bar.BackColor = _bgColor;
            bar.Padding = _ui.Padding(16, 4, 16, 14);
            bar.ColumnCount = 3;
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(148)));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(102)));
            bar.RowCount = 1;
            bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(bar, 0, 2);

            _btnInstall = new Button();
            _btnInstall.Text = "Install Sekarang";
            _btnInstall.Font = _ui.CreateFont(9.2f, FontStyle.Bold);
            _btnInstall.BackColor = _emerald;
            _btnInstall.ForeColor = Color.White;
            _btnInstall.FlatStyle = FlatStyle.Flat;
            _btnInstall.FlatAppearance.BorderSize = 0;
            _btnInstall.Cursor = Cursors.Hand;
            _btnInstall.Dock = DockStyle.Fill;
            _btnInstall.Margin = _ui.Padding(0, 2, 8, 2);
            _btnInstall.UseMnemonic = false;
            _btnInstall.Click += OnInstallClick;
            bar.Controls.Add(_btnInstall, 1, 0);

            _btnCancel = new Button();
            _btnCancel.Text = "Batal";
            _btnCancel.Font = _ui.CreateFont(9f, FontStyle.Regular);
            _btnCancel.BackColor = Color.White;
            _btnCancel.ForeColor = _navyText;
            _btnCancel.FlatStyle = FlatStyle.Flat;
            _btnCancel.FlatAppearance.BorderColor = _borderColor;
            _btnCancel.FlatAppearance.BorderSize = 1;
            _btnCancel.Cursor = Cursors.Hand;
            _btnCancel.Dock = DockStyle.Fill;
            _btnCancel.Margin = _ui.Padding(0, 2, 0, 2);
            _btnCancel.UseMnemonic = false;
            _btnCancel.Click += delegate { Close(); };
            bar.Controls.Add(_btnCancel, 2, 0);

            AcceptButton = _btnInstall;
            CancelButton = _btnCancel;
        }

        private CheckBox MakeOption(string text, bool isChecked)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Checked = isChecked;
            chk.ForeColor = _navyText;
            chk.Font = _ui.CreateFont(8.8f, FontStyle.Regular);
            chk.Dock = DockStyle.Fill;
            chk.Margin = new Padding(0);
            chk.UseMnemonic = false;
            return chk;
        }

        private void OnInstallClick(object sender, EventArgs e)
        {
            _btnInstall.Enabled = false;
            _btnCancel.Enabled = false;
            _chkAutoStart.Enabled = false;
            _chkDesktopShortcut.Enabled = false;
            _chkStartMenuShortcut.Enabled = false;
            _chkLaunchAfter.Enabled = false;

            bool wantAutoStart = _chkAutoStart.Checked;
            bool wantDesktop = _chkDesktopShortcut.Checked;
            bool wantStartMenu = _chkStartMenuShortcut.Checked;
            bool wantLaunch = _chkLaunchAfter.Checked;

            try
            {
                SetProgress(15, "Menutup aplikasi Alarm Sholat yang sedang berjalan...");
                StopRunningApp();

                SetProgress(35, "Menyalin file aplikasi ke " + _installDir + "...");
                if (!Directory.Exists(_installDir))
                {
                    Directory.CreateDirectory(_installDir);
                }

                long exeSizeBytes = ExtractEmbeddedApp(_targetExePath);

                // Copy self as Uninstall.exe if running from outside install dir
                string currentExe = Application.ExecutablePath;
                if (!string.Equals(Path.GetFullPath(currentExe), Path.GetFullPath(_uninstallExePath), StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(currentExe, _uninstallExePath, true);
                }

                SetProgress(60, "Membuat shortcut...");
                if (wantDesktop)
                {
                    string desktopDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    CreateShortcut(Path.Combine(desktopDir, AppDisplayName + ".lnk"), _targetExePath, _installDir, "Pengingat & Alarm Waktu Sholat");
                }
                if (wantStartMenu)
                {
                    string startPrograms = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                    CreateShortcut(Path.Combine(startPrograms, AppDisplayName + ".lnk"), _targetExePath, _installDir, "Pengingat & Alarm Waktu Sholat");
                }

                SetProgress(80, "Mengatur Startup Windows 11 & daftar Aplikasi...");
                ApplyStartupPreference(wantAutoStart, _targetExePath);
                RegisterUninstaller(_installDir, _targetExePath, _uninstallExePath, exeSizeBytes);

                SetProgress(100, "Instalasi selesai!");

                MessageBox.Show(
                    this,
                    "Alarm Sholat berhasil dipasang!\n\nLokasi: " + _installDir +
                    (wantAutoStart ? "\nStartup otomatis Windows 11: AKTIF" : "\nStartup otomatis Windows 11: Nonaktif") +
                    "\n\nAplikasi dapat dihapus kapan saja melalui Windows Settings \u2192 Apps.",
                    "Instalasi Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (wantLaunch && File.Exists(_targetExePath))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = _targetExePath;
                    psi.WorkingDirectory = _installDir;
                    Process.Start(psi);
                }

                Close();
            }
            catch (Exception ex)
            {
                _btnInstall.Enabled = true;
                _btnCancel.Enabled = true;
                _chkAutoStart.Enabled = true;
                _chkDesktopShortcut.Enabled = true;
                _chkStartMenuShortcut.Enabled = true;
                _chkLaunchAfter.Enabled = true;
                SetProgress(0, "Gagal memasang: " + ex.Message);
                MessageBox.Show(
                    this,
                    "Terjadi kesalahan saat instalasi:\n" + ex.Message,
                    "Instalasi Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetProgress(int value, string status)
        {
            _progressBar.Value = Math.Max(0, Math.Min(100, value));
            _lblStatus.Text = status;
            Application.DoEvents();
        }

        private static long ExtractEmbeddedApp(string destinationPath)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream stream = asm.GetManifestResourceStream(EmbeddedExeResource))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("Resource AlarmSholat.exe tidak ditemukan di dalam installer.");
                }

                using (FileStream fs = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[16384];
                    int read;
                    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        fs.Write(buffer, 0, read);
                    }
                }
                return stream.Length;
            }
        }

        private static void ApplyStartupPreference(bool enable, string exePath)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
            {
                if (key != null)
                {
                    if (enable)
                    {
                        key.SetValue("AlarmSholat", string.Format("\"{0}\" --minimized", exePath));
                    }
                    else if (key.GetValue("AlarmSholat") != null)
                    {
                        key.DeleteValue("AlarmSholat", false);
                    }
                }
            }

            // If user explicitly unchecked Startup during install, mark settings.json so first run respects it
            if (!enable)
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string settingsDir = Path.Combine(appData, "AlarmSholat");
                string settingsFile = Path.Combine(settingsDir, "settings.json");
                if (!Directory.Exists(settingsDir))
                {
                    Directory.CreateDirectory(settingsDir);
                }
                if (!File.Exists(settingsFile))
                {
                    File.WriteAllText(settingsFile, "{\"AutoStartWindows\":false,\"StartupInitialized\":true}");
                }
            }
        }

        private static void RegisterUninstaller(string installDir, string exePath, string uninstallPath, long exeSizeBytes)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(UninstallKeyPath))
            {
                if (key == null) return;
                key.SetValue("DisplayName", AppDisplayName);
                key.SetValue("DisplayVersion", AppVersion);
                key.SetValue("Publisher", AppDisplayName);
                key.SetValue("DisplayIcon", exePath + ",0");
                key.SetValue("InstallLocation", installDir);
                key.SetValue("UninstallString", string.Format("\"{0}\" --uninstall", uninstallPath));
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                int sizeKb = (int)Math.Max(1, exeSizeBytes / 1024L);
                key.SetValue("EstimatedSize", sizeKb, RegistryValueKind.DWord);
            }
        }

        public static void CreateShortcut(string lnkPath, string targetPath, string workingDir, string description)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object shortcut = null;
            try
            {
                shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });
                scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
                scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath + ",0" });
                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null) Marshal.FinalReleaseComObject(shortcut);
                if (shell != null) Marshal.FinalReleaseComObject(shell);
            }
        }

        public static void StopRunningApp()
        {
            Process[] procs = Process.GetProcessesByName("AlarmSholat");
            for (int i = 0; i < procs.Length; i++)
            {
                try
                {
                    if (!procs[i].HasExited)
                    {
                        procs[i].CloseMainWindow();
                        if (!procs[i].WaitForExit(800))
                        {
                            procs[i].Kill();
                            procs[i].WaitForExit(1000);
                        }
                    }
                }
                catch { }
                finally
                {
                    try { procs[i].Dispose(); } catch { }
                }
            }
        }

        public static void RunUninstall()
        {
            DialogResult confirm = MessageBox.Show(
                "Apakah kamu yakin ingin menghapus aplikasi Alarm Sholat dari komputer ini?\n\nPengaturan kota & jadwal yang tersimpan akan tetap aman di AppData.",
                "Hapus Alarm Sholat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                StopRunningApp();

                // Remove Startup registry
                using (RegistryKey runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (runKey != null && runKey.GetValue("AlarmSholat") != null)
                    {
                        runKey.DeleteValue("AlarmSholat", false);
                    }
                }

                // Remove Uninstall registry
                try { Registry.CurrentUser.DeleteSubKeyTree(UninstallKeyPath, false); } catch { }

                // Remove shortcuts
                string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), AppDisplayName + ".lnk");
                if (File.Exists(desktopLnk)) File.Delete(desktopLnk);

                string startLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), AppDisplayName + ".lnk");
                if (File.Exists(startLnk)) File.Delete(startLnk);

                // Remove extracted default takbir cache
                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string takbirCache = Path.Combine(Path.Combine(localAppData, "AlarmSholat"), "takbir.mp3");
                if (File.Exists(takbirCache)) File.Delete(takbirCache);

                // Remove app exe & schedule folder removal after uninstaller exits
                string installDir = Path.Combine(Path.Combine(localAppData, "Programs"), "AlarmSholat");
                string exePath = Path.Combine(installDir, "AlarmSholat.exe");
                if (File.Exists(exePath)) File.Delete(exePath);

                if (Directory.Exists(installDir))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "cmd.exe";
                    psi.Arguments = string.Format("/c ping 127.0.0.1 -n 3 > nul & rmdir /s /q \"{0}\"", installDir);
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    psi.CreateNoWindow = true;
                    Process.Start(psi);
                }

                MessageBox.Show(
                    "Alarm Sholat berhasil dihapus.",
                    "Uninstall Selesai",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat menghapus aplikasi:\n" + ex.Message,
                    "Uninstall Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _appIcon != null)
            {
                _appIcon.Dispose();
                _appIcon = null;
            }
            base.Dispose(disposing);
        }
    }

#if !TEST_BUILD
    internal static class SetupProgram
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool uninstallMode = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--uninstall", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(args[i], "/uninstall", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(args[i], "-uninstall", StringComparison.OrdinalIgnoreCase))
                    {
                        uninstallMode = true;
                        break;
                    }
                }
            }

            if (uninstallMode)
            {
                SetupForm.RunUninstall();
                return;
            }

            Application.Run(new SetupForm());
        }
    }
#endif
}
