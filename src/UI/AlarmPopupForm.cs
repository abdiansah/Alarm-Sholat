using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlarmSholat.Services;

namespace AlarmSholat.UI
{
    public class AlarmPopupForm : Form
    {
        private readonly Color _bgColor = Color.FromArgb(248, 252, 255);
        private readonly Color _borderAccent;
        private readonly UiScale _ui;
        private readonly AudioService _audioService;
        private readonly Timer _autoCloseTimer;
        private readonly Timer _fadeOutTimer;
        private bool _closingSmoothly;

        public event EventHandler SnoozeRequested;

        public AlarmPopupForm(string title, string subtitle, bool isPreReminder, AudioService audioService)
            : this(title, subtitle, isPreReminder, audioService, 0f)
        {
        }

        public AlarmPopupForm(string title, string subtitle, bool isPreReminder, AudioService audioService, float overrideDpiScale)
        {
            _audioService = audioService;
            _borderAccent = isPreReminder ? Color.FromArgb(2, 132, 199) : Color.FromArgb(5, 150, 105);

            AutoScaleMode = AutoScaleMode.None;
            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = _bgColor;
            ClientSize = _ui.Size(430, 174);

            BuildUI(title, subtitle, isPreReminder);
            PositionBottomRight();

            _autoCloseTimer = new Timer();
            _autoCloseTimer.Interval = 90000;
            _autoCloseTimer.Tick += delegate
            {
                _autoCloseTimer.Stop();
                CloseSmoothly();
            };
            _autoCloseTimer.Start();

            _fadeOutTimer = new Timer();
            _fadeOutTimer.Interval = 15;
            _fadeOutTimer.Tick += delegate
            {
                double next = Opacity - 0.16;
                if (next <= 0.02)
                {
                    _fadeOutTimer.Stop();
                    Opacity = 0.0;
                    base.Close();
                }
                else
                {
                    Opacity = next;
                }
            };
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DwmHelper.ApplyWindows11LightSkyStyle(Handle, Color.FromArgb(248, 252, 255), Color.FromArgb(15, 41, 66));
        }

        private void BuildUI(string title, string subtitle, bool isPreReminder)
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.BackColor = Color.Transparent;
            root.Padding = _ui.Padding(20, 14, 16, 14);
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(20)));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(34)));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(40)));
            Controls.Add(root);

            Label lblBadge = new Label();
            lblBadge.Text = isPreReminder ? "PENGINGAT SHOLAT" : "ALARM ADZAN";
            lblBadge.Font = _ui.CreateFont(8f, FontStyle.Bold);
            lblBadge.ForeColor = _borderAccent;
            lblBadge.Dock = DockStyle.Fill;
            lblBadge.TextAlign = ContentAlignment.MiddleLeft;
            lblBadge.Margin = new Padding(0);
            lblBadge.UseMnemonic = false;
            root.Controls.Add(lblBadge, 0, 0);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = _ui.CreateFont(13f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 41, 66);
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.AutoEllipsis = true;
            lblTitle.Margin = new Padding(0);
            lblTitle.UseMnemonic = false;
            root.Controls.Add(lblTitle, 0, 1);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = subtitle;
            lblSubtitle.Font = _ui.CreateFont(9f, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.TextAlign = ContentAlignment.TopLeft;
            lblSubtitle.Margin = _ui.Padding(0, 2, 0, 4);
            lblSubtitle.UseMnemonic = false;
            root.Controls.Add(lblSubtitle, 0, 2);

            TableLayoutPanel btnRow = new TableLayoutPanel();
            btnRow.Dock = DockStyle.Fill;
            btnRow.Margin = new Padding(0);
            btnRow.ColumnCount = 3;
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, isPreReminder ? 52f : 40f));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, isPreReminder ? 0f : 34f));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, isPreReminder ? 48f : 26f));
            btnRow.RowCount = 1;
            btnRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(btnRow, 0, 3);

            Button btnStopAudio = new Button();
            btnStopAudio.Text = "Matikan Suara";
            btnStopAudio.Font = _ui.CreateFont(8.8f, FontStyle.Bold);
            btnStopAudio.FlatStyle = FlatStyle.Flat;
            btnStopAudio.FlatAppearance.BorderSize = 0;
            btnStopAudio.BackColor = isPreReminder ? Color.FromArgb(2, 132, 199) : Color.FromArgb(220, 38, 38);
            btnStopAudio.ForeColor = Color.White;
            btnStopAudio.Cursor = Cursors.Hand;
            btnStopAudio.Dock = DockStyle.Fill;
            btnStopAudio.Margin = _ui.Padding(0, 2, 6, 2);
            btnStopAudio.UseMnemonic = false;
            btnStopAudio.Click += delegate
            {
                if (_audioService != null)
                {
                    _audioService.Stop();
                }
                CloseSmoothly();
            };
            btnRow.Controls.Add(btnStopAudio, 0, 0);

            if (!isPreReminder)
            {
                Button btnSnooze = new Button();
                btnSnooze.Text = "5 Mnt Lagi";
                btnSnooze.Font = _ui.CreateFont(8.6f, FontStyle.Bold);
                btnSnooze.FlatStyle = FlatStyle.Flat;
                btnSnooze.FlatAppearance.BorderSize = 0;
                btnSnooze.BackColor = Color.FromArgb(2, 132, 199);
                btnSnooze.ForeColor = Color.White;
                btnSnooze.Cursor = Cursors.Hand;
                btnSnooze.Dock = DockStyle.Fill;
                btnSnooze.Margin = _ui.Padding(0, 2, 6, 2);
                btnSnooze.UseMnemonic = false;
                btnSnooze.Click += delegate
                {
                    if (_audioService != null)
                    {
                        _audioService.Stop();
                    }
                    EventHandler handler = SnoozeRequested;
                    if (handler != null)
                    {
                        handler(this, EventArgs.Empty);
                    }
                    CloseSmoothly();
                };
                btnRow.Controls.Add(btnSnooze, 1, 0);
            }

            Button btnClose = new Button();
            btnClose.Text = "Tutup";
            btnClose.Font = _ui.CreateFont(8.8f, FontStyle.Bold);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.BackColor = Color.White;
            btnClose.ForeColor = Color.FromArgb(15, 41, 66);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Fill;
            btnClose.Margin = _ui.Padding(0, 2, 0, 2);
            btnClose.UseMnemonic = false;
            btnClose.Click += delegate { CloseSmoothly(); };
            btnRow.Controls.Add(btnClose, 2, 0);
        }

        private void CloseSmoothly()
        {
            if (_closingSmoothly || IsDisposed) return;
            _closingSmoothly = true;
            _autoCloseTimer.Stop();
            DwmHelper.SetTransitionsDisabled(Handle, true);
            _fadeOutTimer.Start();
        }

        private void PositionBottomRight()
        {
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            int margin = _ui.S(16);
            Location = new Point(area.Right - Width - margin, area.Bottom - Height - margin);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int stripeW = Math.Max(4, _ui.S(5));
            using (SolidBrush stripeBrush = new SolidBrush(_borderAccent))
            {
                g.FillRectangle(stripeBrush, 0, 0, stripeW, Height);
            }

            using (Pen borderPen = new Pen(Color.FromArgb(150, _borderAccent.R, _borderAccent.G, _borderAccent.B), 1.5f))
            {
                g.DrawRectangle(borderPen, 0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_autoCloseTimer != null)
                {
                    _autoCloseTimer.Stop();
                    _autoCloseTimer.Dispose();
                }
                if (_fadeOutTimer != null)
                {
                    _fadeOutTimer.Stop();
                    _fadeOutTimer.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}
