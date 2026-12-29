using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AlarmSholat.Models;
using AlarmSholat.Services;

namespace AlarmSholat.UI
{
    public class MainForm : Form
    {
        private enum ButtonId
        {
            None = -1,
            Settings = 0,
            Test = 1,
            Stop = 2,
            HideTray = 3
        }

        private enum FadeMode
        {
            None = 0,
            FadeIn = 1,
            FadeOutToTray = 2,
            FadeOutToExit = 3
        }

        private class PrayerItemState
        {
            public string Name;
            public TimeSpan Time;
            public bool Enabled;
            public bool IsNext;
            public bool IsPassed;
            public Rectangle CardRect;
            public Rectangle NameRect;
            public Rectangle StatusRect;
            public Rectangle TimeRect;
            public Rectangle ToggleRect;
        }

        private const string BgResourceName = "AlarmSholat.tajmahal_bg.jpg";

        // Palette: Emerald Green, Luminous White & Sky/Ocean Blue
        private readonly Color _captionBlue = Color.FromArgb(72, 146, 202);
        private readonly Color _navyText = Color.FromArgb(15, 41, 66);
        private readonly Color _deepNavy = Color.FromArgb(11, 59, 102);
        private readonly Color _oceanBlue = Color.FromArgb(2, 132, 199);
        private readonly Color _oceanBlueDark = Color.FromArgb(3, 105, 161);
        private readonly Color _emerald = Color.FromArgb(5, 150, 105);
        private readonly Color _emeraldDeep = Color.FromArgb(4, 120, 87);
        private readonly Color _emeraldBright = Color.FromArgb(16, 185, 129);
        private readonly Color _slateMuted = Color.FromArgb(100, 116, 139);
        private readonly Color _dangerRed = Color.FromArgb(220, 38, 38);

        private readonly UiScale _ui;
        private AppSettings _settings;
        private readonly AudioService _audioService;
        private PrayerSchedule _schedule;
        private DateTime _scheduleDate;
        private readonly HashSet<string> _triggeredKeys;
        private readonly bool _startHidden;
        private bool _allowFirstShow;
        private bool _forceExit;
        private bool _shownTrayTip;

        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;
        private ToolStripMenuItem _menuNextHeader;
        private ToolStripMenuItem _menuStopAudio;
        private ToolStripMenuItem _menuMute;
        private ToolStripMenuItem[] _menuPrayerItems;

        private Icon _appIcon;
        private Icon _trayIconImage;
        private Timer _tickTimer;
        private Timer _fadeTimer;
        private FadeMode _fadeMode;
        private AlarmPopupForm _activePopup;
        private VersePopupForm _activeVersePopup;

        // Smart reminder states
        private readonly ReminderDeck _reminderDeck;
        private DateTime _muteUntil;
        private bool _lastMutedState;
        private DateTime _nextVerseAt;
        private DateTime _snoozeAt;
        private string _snoozePrayerName;

        // Cached canvas bitmaps & fonts
        private Bitmap _cachedBgBitmap;
        private Font _fontTitle;
        private Font _fontBadge;
        private Font _fontLocation;
        private Font _fontDate;
        private Font _fontClock;
        private Font _fontNext;
        private Font _fontCountdown;
        private Font _fontPrayerName;
        private Font _fontStatus;
        private Font _fontTime;
        private Font _fontSunrise;
        private Font _fontButton;

        // Layout rectangles (computed once for zero-flicker painting & hit-testing)
        private Rectangle _titleRect;
        private Rectangle _methodPillRect;
        private Rectangle _locationRect;
        private Rectangle _gregorianRect;
        private Rectangle _hijriRect;
        private Rectangle _heroCardRect;
        private Rectangle _heroClockRect;
        private Rectangle _heroNextRect;
        private Rectangle _heroCountdownRect;
        private Rectangle _sunrisePillRect;
        private Rectangle[] _buttonRects;
        private string[] _buttonLabels;

        // Dynamic canvas state
        private readonly PrayerItemState[] _prayerItems;
        private string _methodShortText;
        private string _locationText;
        private string _gregorianText;
        private string _hijriText;
        private string _clockText;
        private string _nextPrayerText;
        private string _countdownText;
        private string _sunriseText;
        private string _lastNextName;
        private bool _lastNextTomorrow;
        private int _lastRenderedSecond;
        private bool _lastAudioPlaying;

        // Interaction state
        private ButtonId _hoveredButton;
        private ButtonId _pressedButton;
        private int _hoveredToggleIndex;

        public MainForm(bool startHidden) : this(startHidden, 0f, null)
        {
        }

        public MainForm(bool startHidden, float overrideDpiScale) : this(startHidden, overrideDpiScale, null)
        {
        }

        public MainForm(bool startHidden, float overrideDpiScale, AppSettings settingsOverride)
        {
            _startHidden = startHidden;
            _allowFirstShow = !startHidden;
            _settings = settingsOverride != null ? settingsOverride.Clone() : AppSettings.Load();
            _audioService = new AudioService();
            _audioService.PlaybackStateChanged += delegate { SafeRefreshAudioState(); };
            _triggeredKeys = new HashSet<string>();

            _hoveredButton = ButtonId.None;
            _pressedButton = ButtonId.None;
            _hoveredToggleIndex = -1;
            _lastRenderedSecond = -1;
            _lastNextName = "";
            _fadeMode = FadeMode.None;
            _muteUntil = DateTime.MinValue;
            _snoozeAt = DateTime.MinValue;
            _snoozePrayerName = "";
            _reminderDeck = new ReminderDeck();

            _buttonRects = new Rectangle[4];
            _buttonLabels = new string[] { "Pengaturan", "Tes Alarm", "Stop Suara", "Ke Tray" };

            string[] names = new string[] { "Subuh", "Dzuhur", "Ashar", "Maghrib", "Isya" };
            _prayerItems = new PrayerItemState[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                PrayerItemState item = new PrayerItemState();
                item.Name = names[i];
                _prayerItems[i] = item;
            }

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            UpdateStyles();
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;

            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);

            _appIcon = IconHelper.CreateAppIcon();
            _trayIconImage = IconHelper.CreateTrayIcon();

            Text = "Alarm Sholat";
            Icon = _appIcon;
            BackColor = Color.FromArgb(62, 132, 188);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true; // Never toggle ShowInTaskbar while visible to avoid ghost shadows
            ClientSize = _ui.Size(456, 588);

            InitFonts();
            ComputeLayoutRects();
            BuildCachedBackground();
            BuildTrayIcon();
            RecalculateSchedule(DateTime.Now.Date);
            UpdateDynamicState(DateTime.Now);
            ScheduleNextVerse(DateTime.Now);

            _tickTimer = new Timer();
            _tickTimer.Interval = 250;
            _tickTimer.Tick += OnTick;
            _tickTimer.Start();

            _fadeTimer = new Timer();
            _fadeTimer.Interval = 15;
            _fadeTimer.Tick += OnFadeTick;

            if (_startHidden)
            {
                WindowState = FormWindowState.Minimized;
            }
        }

        private void InitFonts()
        {
            _fontTitle = _ui.CreateFont(14.5f, FontStyle.Bold);
            _fontBadge = _ui.CreateFont(8.2f, FontStyle.Bold);
            _fontLocation = _ui.CreateFont(9.2f, FontStyle.Bold);
            _fontDate = _ui.CreateFont(8.4f, FontStyle.Regular);
            _fontClock = _ui.CreateFont(23f, FontStyle.Bold);
            _fontNext = _ui.CreateFont(9.8f, FontStyle.Bold);
            _fontCountdown = _ui.CreateFont(8.9f, FontStyle.Bold);
            _fontPrayerName = _ui.CreateFont(10.5f, FontStyle.Bold);
            _fontStatus = _ui.CreateFont(8.1f, FontStyle.Bold);
            _fontTime = _ui.CreateFont(12f, FontStyle.Bold);
            _fontSunrise = _ui.CreateFont(8.4f, FontStyle.Bold);
            _fontButton = _ui.CreateFont(8.6f, FontStyle.Bold);
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!_allowFirstShow)
            {
                value = false;
                if (!IsHandleCreated)
                {
                    CreateHandle();
                }
            }
            base.SetVisibleCore(value);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DwmHelper.ApplyWindows11LightSkyStyle(Handle, _captionBlue, Color.White);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // No-op: OnPaint renders the entire cached background + glass cards atomically
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_prayerItems != null && ClientSize.Width > 50 && ClientSize.Height > 50)
            {
                ComputeLayoutRects();
                BuildCachedBackground();
            }
        }

        private void ComputeLayoutRects()
        {
            int padX = _ui.S(16);
            int padY = _ui.S(11);
            int w = ClientSize.Width - padX * 2;

            // Compute proportional vertical scale so everything stays visible even on short screens
            float desiredInnerH = _ui.S(564);
            float availInnerH = Math.Max(_ui.S(400), ClientSize.Height - padY * 2);
            float vy = Math.Min(1.0f, availInnerH / desiredInnerH);

            int y = padY;

            // Header block (3 clean rows)
            int badgeW = _ui.S(100);
            int badgeH = Math.Max(_ui.S(20), (int)Math.Round(_ui.S(23) * vy));
            _titleRect = new Rectangle(padX, y, w - badgeW - _ui.S(8), (int)Math.Round(_ui.S(30) * vy) + 6);
            _methodPillRect = new Rectangle(padX + w - badgeW, y + (int)Math.Round(_ui.S(4) * vy), badgeW, badgeH);
            y += (int)Math.Round(_ui.S(30) * vy);

            _locationRect = new Rectangle(padX, y, w, (int)Math.Round(_ui.S(21) * vy));
            y += (int)Math.Round(_ui.S(22) * vy);

            int gregW = (int)(w * 0.58f);
            int dateH = (int)Math.Round(_ui.S(19) * vy);
            _gregorianRect = new Rectangle(padX, y, gregW, dateH);
            _hijriRect = new Rectangle(padX + gregW, y, w - gregW, dateH);
            y += (int)Math.Round(_ui.S(26) * vy);

            // Hero clock card
            int heroH = (int)Math.Round(_ui.S(112) * vy);
            _heroCardRect = new Rectangle(padX, y, w, heroH);
            int heroPadX = _ui.S(14);
            _heroClockRect = new Rectangle(padX + heroPadX, y + (int)Math.Round(heroH * 0.06f), w - heroPadX * 2, (int)Math.Round(heroH * 0.48f));
            _heroNextRect = new Rectangle(padX + heroPadX, y + (int)Math.Round(heroH * 0.54f), w - heroPadX * 2, (int)Math.Round(heroH * 0.21f));
            _heroCountdownRect = new Rectangle(padX + heroPadX, y + (int)Math.Round(heroH * 0.75f), w - heroPadX * 2, (int)Math.Round(heroH * 0.19f));
            y += heroH + (int)Math.Round(_ui.S(12) * vy);

            // 5 Prayer Cards
            int cardH = (int)Math.Round(_ui.S(52) * vy);
            int cardGap = Math.Max(3, (int)Math.Round(_ui.S(7) * vy));
            int toggleW = _ui.S(38);
            int toggleH = Math.Min(cardH - 8, _ui.S(21));

            for (int i = 0; i < _prayerItems.Length; i++)
            {
                PrayerItemState item = _prayerItems[i];
                int cy = y + i * (cardH + cardGap);
                item.CardRect = new Rectangle(padX, cy, w, cardH);

                int innerX = padX + _ui.S(16);
                int innerW = w - _ui.S(30);
                int nameW = (int)(innerW * 0.29f);
                int statusW = (int)(innerW * 0.26f);
                int timeW = (int)(innerW * 0.26f);
                int statusH = Math.Min(cardH - 4, _ui.S(24));

                item.NameRect = new Rectangle(innerX, cy, nameW, cardH);
                item.StatusRect = new Rectangle(innerX + nameW, cy + (cardH - statusH) / 2, statusW, statusH);
                item.TimeRect = new Rectangle(innerX + nameW + statusW, cy, timeW, cardH);
                item.ToggleRect = new Rectangle(
                    padX + w - _ui.S(16) - toggleW,
                    cy + (cardH - toggleH) / 2,
                    toggleW,
                    toggleH);
            }

            y += _prayerItems.Length * cardH + (_prayerItems.Length - 1) * cardGap + (int)Math.Round(_ui.S(11) * vy);

            // Imsak • Terbit • Dhuha capsule
            int sunW = Math.Min(w, _ui.S(348));
            int sunH = Math.Max(_ui.S(20), (int)Math.Round(_ui.S(25) * vy));
            _sunrisePillRect = new Rectangle((ClientSize.Width - sunW) / 2, y, sunW, sunH);
            y += sunH + (int)Math.Round(_ui.S(10) * vy);

            // Bottom 4 Action Buttons
            int btnH = Math.Max(_ui.S(30), ClientSize.Height - padY - y);
            int maxBtnH = _ui.S(38);
            if (btnH > maxBtnH) btnH = maxBtnH;
            int btnGap = _ui.S(6);
            float[] weights = new float[] { 0.27f, 0.24f, 0.26f, 0.23f };
            int availBtnW = w - btnGap * 3;
            int bx = padX;
            for (int b = 0; b < 4; b++)
            {
                int bw = (b == 3) ? (padX + w - bx) : (int)Math.Round(availBtnW * weights[b]);
                _buttonRects[b] = new Rectangle(bx, y, bw, btnH);
                bx += bw + btnGap;
            }
        }

        private void BuildCachedBackground()
        {
            if (_cachedBgBitmap != null)
            {
                _cachedBgBitmap.Dispose();
                _cachedBgBitmap = null;
            }

            int w = Math.Max(1, ClientSize.Width);
            int h = Math.Max(1, ClientSize.Height);
            Bitmap canvas = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(canvas))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                bool drewImage = false;
                try
                {
                    Assembly asm = Assembly.GetExecutingAssembly();
                    using (Stream stream = asm.GetManifestResourceStream(BgResourceName))
                    {
                        if (stream != null)
                        {
                            using (Image img = Image.FromStream(stream))
                            {
                                // Aspect-fill (cover) crop centered on Taj Mahal
                                float scaleX = (float)w / img.Width;
                                float scaleY = (float)h / img.Height;
                                float scale = Math.Max(scaleX, scaleY);
                                float drawW = img.Width * scale;
                                float drawH = img.Height * scale;
                                float drawX = (w - drawW) / 2f;
                                float drawY = (h - drawH) / 2f;
                                g.DrawImage(img, drawX, drawY, drawW, drawH);
                                drewImage = true;
                            }
                        }
                    }
                }
                catch { }

                if (!drewImage)
                {
                    // Graceful green/white/blue fallback gradient
                    using (LinearGradientBrush fb = new LinearGradientBrush(
                        new Rectangle(0, 0, w, h),
                        Color.FromArgb(62, 136, 198),
                        Color.FromArgb(16, 122, 92),
                        LinearGradientMode.Vertical))
                    {
                        ColorBlend cb = new ColorBlend(3);
                        cb.Colors = new Color[]
                        {
                            Color.FromArgb(62, 136, 198),
                            Color.FromArgb(228, 244, 250),
                            Color.FromArgb(16, 122, 92)
                        };
                        cb.Positions = new float[] { 0.0f, 0.56f, 1.0f };
                        fb.InterpolationColors = cb;
                        g.FillRectangle(fb, 0, 0, w, h);
                    }
                }

                // Soft sky-blue readability veil at top for crisp white header text
                int topH = (int)(h * 0.24f);
                using (LinearGradientBrush topVeil = new LinearGradientBrush(
                    new Rectangle(0, 0, w, topH),
                    Color.FromArgb(108, 10, 56, 98),
                    Color.FromArgb(0, 10, 56, 98),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(topVeil, 0, 0, w, topH);
                }

                // Soft emerald-teal readability veil at bottom for sunrise pill & action buttons
                int botY = (int)(h * 0.72f);
                int botH = h - botY;
                using (LinearGradientBrush botVeil = new LinearGradientBrush(
                    new Rectangle(0, botY, w, botH),
                    Color.FromArgb(0, 6, 68, 78),
                    Color.FromArgb(132, 6, 58, 72),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(botVeil, 0, botY, w, botH);
                }
            }

            _cachedBgBitmap = canvas;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 1. Cached Taj Mahal background
            if (_cachedBgBitmap != null)
            {
                g.DrawImageUnscaled(_cachedBgBitmap, 0, 0);
            }

            // 2. Header text with subtle shadow for effortless legibility
            DrawTextWithShadow(g, "Alarm Sholat", _fontTitle, _titleRect, Color.White, Color.FromArgb(115, 7, 36, 66), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Method badge pill (amber-slate when muted)
            bool mutedNow = IsMuted(DateTime.Now);
            Color pillBg = mutedNow ? Color.FromArgb(205, 180, 83, 9) : Color.FromArgb(185, 5, 118, 86);
            Color pillBorder = mutedNow ? Color.FromArgb(215, 254, 240, 138) : Color.FromArgb(190, 209, 250, 229);
            DrawRoundedBox(g, _methodPillRect, _ui.SF(11f), pillBg, pillBorder, 1f);
            TextRenderer.DrawText(g, _methodShortText, _fontBadge, _methodPillRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            DrawTextWithShadow(g, _locationText, _fontLocation, _locationRect, Color.FromArgb(236, 253, 245), Color.FromArgb(115, 7, 36, 66), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            DrawTextWithShadow(g, _gregorianText, _fontDate, _gregorianRect, Color.FromArgb(240, 249, 255), Color.FromArgb(110, 7, 36, 66), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            DrawTextWithShadow(g, _hijriText, _fontDate, _hijriRect, Color.FromArgb(254, 249, 195), Color.FromArgb(120, 7, 36, 66), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // 3. Hero frosted-white glass clock card
            DrawRoundedBox(g, _heroCardRect, _ui.SF(14f), Color.FromArgb(196, 255, 255, 255), Color.FromArgb(235, 255, 255, 255), 1.3f);
            TextRenderer.DrawText(g, _clockText, _fontClock, _heroClockRect, _deepNavy, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, _nextPrayerText, _fontNext, _heroNextRect, _emeraldDeep, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, _countdownText, _fontCountdown, _heroCountdownRect, _oceanBlue, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // 4. Five Prayer Cards
            for (int i = 0; i < _prayerItems.Length; i++)
            {
                DrawPrayerCard(g, _prayerItems[i], i == _hoveredToggleIndex);
            }

            // 5. Sunrise capsule
            DrawRoundedBox(g, _sunrisePillRect, _ui.SF(12f), Color.FromArgb(165, 10, 56, 84), Color.FromArgb(110, 224, 242, 254), 1f);
            TextRenderer.DrawText(g, _sunriseText, _fontSunrise, _sunrisePillRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // 6. Bottom Action Buttons
            DrawActionButtons(g);
        }

        private void DrawPrayerCard(Graphics g, PrayerItemState item, bool hoverToggle)
        {
            float r = _ui.SF(11f);
            string statusText;
            Color nameColor;
            Color timeColor;
            Color statusColor;

            if (item.IsNext)
            {
                DrawRoundedBox(g, item.CardRect, r, Color.FromArgb(224, 5, 130, 88), Color.FromArgb(240, 167, 243, 208), 1.4f);
                nameColor = Color.White;
                timeColor = Color.White;
                statusText = "Berikutnya";
                statusColor = Color.FromArgb(6, 95, 70);

                // Bright mint badge behind "Berikutnya"
                DrawRoundedBox(g, item.StatusRect, _ui.SF(10f), Color.FromArgb(236, 236, 253, 245), Color.Transparent, 0f);
            }
            else if (item.IsPassed)
            {
                DrawRoundedBox(g, item.CardRect, r, Color.FromArgb(182, 248, 252, 255), Color.FromArgb(155, 186, 230, 253), 1f);
                nameColor = Color.FromArgb(71, 85, 105);
                timeColor = Color.FromArgb(100, 116, 139);
                statusText = "Terlewat";
                statusColor = _slateMuted;
            }
            else
            {
                DrawRoundedBox(g, item.CardRect, r, Color.FromArgb(198, 255, 255, 255), Color.FromArgb(205, 186, 230, 253), 1f);
                nameColor = _navyText;
                timeColor = _oceanBlueDark;
                statusText = item.Enabled ? "Aktif" : "Nonaktif";
                statusColor = item.Enabled ? _emerald : _slateMuted;
            }

            TextRenderer.DrawText(g, item.Name, _fontPrayerName, item.NameRect, nameColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, statusText, _fontStatus, item.StatusRect, statusColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, string.Format(CultureInfo.InvariantCulture, "{0:hh\\:mm}", item.Time), _fontTime, item.TimeRect, timeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Pill toggle switch
            DrawToggleSwitch(g, item.ToggleRect, item.Enabled, item.IsNext, hoverToggle);
        }

        private void DrawToggleSwitch(Graphics g, Rectangle rect, bool isOn, bool onActiveCard, bool hovered)
        {
            float radius = rect.Height / 2f;
            Color trackColor;
            Color knobColor = Color.White;

            if (onActiveCard)
            {
                trackColor = isOn
                    ? (hovered ? Color.FromArgb(245, 209, 250, 229) : Color.FromArgb(225, 167, 243, 208))
                    : Color.FromArgb(150, 6, 78, 59);
                knobColor = isOn ? Color.FromArgb(6, 95, 70) : Color.FromArgb(226, 232, 240);
            }
            else
            {
                trackColor = isOn
                    ? (hovered ? _emeraldDeep : _emeraldBright)
                    : (hovered ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225));
            }

            DrawRoundedBox(g, rect, radius, trackColor, Color.Transparent, 0f);

            int pad = _ui.S(3);
            int knobSize = rect.Height - pad * 2;
            int knobX = isOn ? (rect.Right - pad - knobSize) : (rect.Left + pad);
            int knobY = rect.Top + pad;

            using (SolidBrush knobBrush = new SolidBrush(knobColor))
            {
                g.FillEllipse(knobBrush, knobX, knobY, knobSize, knobSize);
            }
        }

        private void DrawActionButtons(Graphics g)
        {
            bool audioPlaying = _lastAudioPlaying;
            for (int i = 0; i < 4; i++)
            {
                ButtonId id = (ButtonId)i;
                bool hovered = (_hoveredButton == id);
                bool pressed = (_pressedButton == id);
                Rectangle rect = _buttonRects[i];
                float r = _ui.SF(9f);

                Color fill;
                Color border;
                Color fore;

                switch (id)
                {
                    case ButtonId.Settings:
                        fill = pressed ? Color.FromArgb(245, 224, 242, 254) : (hovered ? Color.FromArgb(248, 255, 255, 255) : Color.FromArgb(232, 255, 255, 255));
                        border = Color.FromArgb(190, 125, 211, 252);
                        fore = _navyText;
                        break;
                    case ButtonId.Test:
                        fill = pressed ? _oceanBlueDark : (hovered ? Color.FromArgb(240, 14, 165, 233) : Color.FromArgb(230, 2, 132, 199));
                        border = Color.FromArgb(170, 224, 242, 254);
                        fore = Color.White;
                        break;
                    case ButtonId.Stop:
                        if (audioPlaying)
                        {
                            fill = pressed ? Color.FromArgb(245, 185, 28, 28) : (hovered ? Color.FromArgb(245, 239, 68, 68) : Color.FromArgb(235, 220, 38, 38));
                            border = Color.FromArgb(190, 254, 202, 202);
                            fore = Color.White;
                        }
                        else
                        {
                            fill = Color.FromArgb(175, 226, 232, 240);
                            border = Color.FromArgb(130, 203, 213, 225);
                            fore = Color.FromArgb(71, 85, 105);
                        }
                        break;
                    default: // HideTray
                        fill = pressed ? _emeraldDeep : (hovered ? Color.FromArgb(242, 16, 185, 129) : Color.FromArgb(232, 5, 150, 105));
                        border = Color.FromArgb(180, 167, 243, 208);
                        fore = Color.White;
                        break;
                }

                DrawRoundedBox(g, rect, r, fill, border, 1f);
                TextRenderer.DrawText(g, _buttonLabels[i], _fontButton, rect, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private static void DrawRoundedBox(Graphics g, Rectangle rect, float radius, Color fillColor, Color borderColor, float borderWidth)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            RectangleF rf = new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1f, rect.Height - 1f);
            using (GraphicsPath path = IconHelper.CreateRoundedRect(rf, radius))
            {
                if (fillColor.A > 0)
                {
                    using (SolidBrush brush = new SolidBrush(fillColor))
                    {
                        g.FillPath(brush, path);
                    }
                }
                if (borderWidth > 0f && borderColor.A > 0)
                {
                    using (Pen pen = new Pen(borderColor, borderWidth))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        private static void DrawTextWithShadow(Graphics g, string text, Font font, Rectangle rect, Color foreColor, Color shadowColor, TextFormatFlags flags)
        {
            if (string.IsNullOrEmpty(text)) return;
            Rectangle shadowRect = new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height);
            TextRenderer.DrawText(g, text, font, shadowRect, shadowColor, flags);
            TextRenderer.DrawText(g, text, font, rect, foreColor, flags);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            ButtonId newHoverBtn = HitTestButton(e.Location);
            int newHoverToggle = HitTestToggle(e.Location);

            if (newHoverBtn != _hoveredButton || newHoverToggle != _hoveredToggleIndex)
            {
                if (_hoveredButton != ButtonId.None) Invalidate(_buttonRects[(int)_hoveredButton]);
                if (newHoverBtn != ButtonId.None) Invalidate(_buttonRects[(int)newHoverBtn]);
                if (_hoveredToggleIndex >= 0) Invalidate(_prayerItems[_hoveredToggleIndex].CardRect);
                if (newHoverToggle >= 0) Invalidate(_prayerItems[newHoverToggle].CardRect);

                _hoveredButton = newHoverBtn;
                _hoveredToggleIndex = newHoverToggle;
            }

            bool isClickable = (newHoverToggle >= 0) ||
                (newHoverBtn != ButtonId.None && !(newHoverBtn == ButtonId.Stop && !_lastAudioPlaying));
            Cursor = isClickable ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredButton != ButtonId.None)
            {
                Invalidate(_buttonRects[(int)_hoveredButton]);
                _hoveredButton = ButtonId.None;
            }
            if (_hoveredToggleIndex >= 0)
            {
                Invalidate(_prayerItems[_hoveredToggleIndex].CardRect);
                _hoveredToggleIndex = -1;
            }
            _pressedButton = ButtonId.None;
            Cursor = Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            ButtonId hitBtn = HitTestButton(e.Location);
            if (hitBtn != ButtonId.None && !(hitBtn == ButtonId.Stop && !_lastAudioPlaying))
            {
                _pressedButton = hitBtn;
                Invalidate(_buttonRects[(int)hitBtn]);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;

            int toggleIdx = HitTestToggle(e.Location);
            if (toggleIdx >= 0)
            {
                PrayerItemState item = _prayerItems[toggleIdx];
                item.Enabled = !item.Enabled;
                _settings.SetAlarmEnabled(item.Name, item.Enabled);
                _settings.Save();
                Invalidate(item.CardRect);
                return;
            }

            ButtonId hitBtn = HitTestButton(e.Location);
            ButtonId pressed = _pressedButton;
            _pressedButton = ButtonId.None;
            if (pressed != ButtonId.None)
            {
                Invalidate(_buttonRects[(int)pressed]);
            }

            if (hitBtn != ButtonId.None && hitBtn == pressed)
            {
                switch (hitBtn)
                {
                    case ButtonId.Settings:
                        OpenSettings();
                        break;
                    case ButtonId.Test:
                        TriggerTestAlarm();
                        break;
                    case ButtonId.Stop:
                        if (_lastAudioPlaying)
                        {
                            _audioService.Stop();
                            CloseActivePopup();
                            SafeRefreshAudioState();
                        }
                        break;
                    case ButtonId.HideTray:
                        HideToTray();
                        break;
                }
            }
        }

        private ButtonId HitTestButton(Point p)
        {
            for (int i = 0; i < _buttonRects.Length; i++)
            {
                if (_buttonRects[i].Contains(p))
                {
                    return (ButtonId)i;
                }
            }
            return ButtonId.None;
        }

        private int HitTestToggle(Point p)
        {
            for (int i = 0; i < _prayerItems.Length; i++)
            {
                Rectangle hit = Rectangle.Inflate(_prayerItems[i].ToggleRect, _ui.S(6), _ui.S(6));
                if (hit.Contains(p))
                {
                    return i;
                }
            }
            return -1;
        }

        private void BuildTrayIcon()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.BackColor = Color.White;
            _trayMenu.ForeColor = _navyText;
            _trayMenu.ShowImageMargin = false;
            _trayMenu.Font = _ui.CreateFont(9f, FontStyle.Regular);
            _trayMenu.Renderer = new SkyMenuRenderer();

            _menuNextHeader = new ToolStripMenuItem("Berikutnya: -");
            _menuNextHeader.Enabled = false;
            _trayMenu.Items.Add(_menuNextHeader);
            _trayMenu.Items.Add(new ToolStripSeparator());

            _menuPrayerItems = new ToolStripMenuItem[_prayerItems.Length];
            for (int i = 0; i < _prayerItems.Length; i++)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(_prayerItems[i].Name + "  --:--");
                item.Enabled = false;
                _menuPrayerItems[i] = item;
                _trayMenu.Items.Add(item);
            }

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemOpen = new ToolStripMenuItem("Buka Jendela");
            itemOpen.Font = _ui.CreateFont(9f, FontStyle.Bold);
            itemOpen.Click += delegate { RestoreFromTray(); };
            _trayMenu.Items.Add(itemOpen);

            _menuStopAudio = new ToolStripMenuItem("Matikan Suara Adzan");
            _menuStopAudio.Enabled = false;
            _menuStopAudio.Click += delegate
            {
                _audioService.Stop();
                CloseActivePopup();
                SafeRefreshAudioState();
            };
            _trayMenu.Items.Add(_menuStopAudio);

            _menuMute = new ToolStripMenuItem("Mode Hening (1 Jam)");
            _menuMute.Click += delegate { ToggleMuteMode(); };
            _trayMenu.Items.Add(_menuMute);

            ToolStripMenuItem itemVerseNow = new ToolStripMenuItem("Tampilkan Ayat / Hadits / Dzikir");
            itemVerseNow.Click += delegate { ShowVersePopup(); };
            _trayMenu.Items.Add(itemVerseNow);

            ToolStripMenuItem itemTest = new ToolStripMenuItem("Tes Alarm");
            itemTest.Click += delegate { TriggerTestAlarm(); };
            _trayMenu.Items.Add(itemTest);

            ToolStripMenuItem itemSettings = new ToolStripMenuItem("Pengaturan...");
            itemSettings.Click += delegate
            {
                RestoreFromTray();
                OpenSettings();
            };
            _trayMenu.Items.Add(itemSettings);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemExit = new ToolStripMenuItem("Keluar");
            itemExit.Click += delegate { ExitApplication(); };
            _trayMenu.Items.Add(itemExit);

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _trayIconImage;
            _trayIcon.Text = "Alarm Sholat";
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;
            _trayIcon.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (Visible && WindowState != FormWindowState.Minimized && _fadeMode != FadeMode.FadeOutToTray)
                    {
                        HideToTray();
                    }
                    else
                    {
                        RestoreFromTray();
                    }
                }
            };
        }

        private void RecalculateSchedule(DateTime date)
        {
            double lat, lon, tz;
            string label;
            _settings.GetActiveCoordinates(out lat, out lon, out tz, out label);

            _scheduleDate = date.Date;
            _schedule = PrayerTimeCalculator.Calculate(
                _scheduleDate,
                lat,
                lon,
                tz,
                _settings.CalculationMethod,
                _settings.AsrMethod,
                _settings.IhtiyatMinutes);

            _methodShortText = IsMuted(DateTime.Now)
                ? "Hening"
                : PrayerTimeCalculator.GetMethodShortName(_settings.CalculationMethod);
            _locationText = _settings.GetActiveDisplayLocation();
            _gregorianText = PrayerTimeCalculator.FormatIndonesianDate(_scheduleDate);
            _hijriText = PrayerTimeCalculator.FormatHijriDate(_scheduleDate);
            _sunriseText = string.Format(
                CultureInfo.InvariantCulture,
                "Imsak: {0:hh\\:mm}  \u2022  Terbit: {1:hh\\:mm}  \u2022  Dhuha: {2:hh\\:mm}",
                _schedule.Imsak,
                _schedule.Terbit,
                _schedule.Dhuha);

            List<PrayerEntry> entries = _schedule.GetObligatoryEntries();
            for (int i = 0; i < _prayerItems.Length && i < entries.Count; i++)
            {
                _prayerItems[i].Time = entries[i].Time;
                _prayerItems[i].Enabled = _settings.IsAlarmEnabled(entries[i].Name);
                if (_menuPrayerItems != null && i < _menuPrayerItems.Length)
                {
                    _menuPrayerItems[i].Text = string.Format(CultureInfo.InvariantCulture, "{0,-9} {1:hh\\:mm}", entries[i].Name, entries[i].Time);
                }
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            bool needFullRepaint = false;

            if (now.Date != _scheduleDate)
            {
                _triggeredKeys.Clear();
                RecalculateSchedule(now.Date);
                needFullRepaint = true;
            }

            bool audioPlaying = _audioService.IsPlaying();
            if (audioPlaying != _lastAudioPlaying)
            {
                _lastAudioPlaying = audioPlaying;
                if (_menuStopAudio != null) _menuStopAudio.Enabled = audioPlaying;
                if (Visible) Invalidate(_buttonRects[(int)ButtonId.Stop]);
            }

            // Refresh mute status when 1-hour silent mode expires
            bool mutedNow = IsMuted(now);
            if (mutedNow != _lastMutedState)
            {
                _lastMutedState = mutedNow;
                UpdateMuteMenuAndBadge(now);
                if (Visible) Invalidate(_methodPillRect);
            }

            // 5-minute snooze trigger
            if (_snoozeAt != DateTime.MinValue && now >= _snoozeAt)
            {
                string snoozedPrayer = _snoozePrayerName;
                _snoozeAt = DateTime.MinValue;
                _snoozePrayerName = "";
                double lat, lon, tz;
                string cityLabel;
                _settings.GetActiveCoordinates(out lat, out lon, out tz, out cityLabel);
                FireAlarm(snoozedPrayer, now, cityLabel, false);
            }

            // Periodic Quran verse reminder trigger
            if (_settings.EnableVerseReminder && _nextVerseAt != DateTime.MaxValue && now >= _nextVerseAt)
            {
                ScheduleNextVerse(now);
                if (_activePopup == null && _activeVersePopup == null)
                {
                    ShowVersePopup();
                }
            }

            if (now.Second != _lastRenderedSecond || needFullRepaint)
            {
                bool nextChanged = UpdateDynamicState(now);
                CheckAlarms(now);

                if (Visible && WindowState != FormWindowState.Minimized)
                {
                    if (needFullRepaint || nextChanged)
                    {
                        Invalidate();
                    }
                    else
                    {
                        // Surgical repaint: ONLY the frosted clock card repaints each second!
                        Invalidate(_heroCardRect);
                    }
                }
            }
        }

        private bool UpdateDynamicState(DateTime now)
        {
            _lastRenderedSecond = now.Second;
            _clockText = now.ToString("HH\\:mm\\:ss", CultureInfo.InvariantCulture);

            NextPrayerInfo next = _schedule.GetNextPrayer(now);
            string tomorrowTag = next.IsTomorrow ? " (Besok)" : "";
            _nextPrayerText = string.Format(CultureInfo.InvariantCulture, "Berikutnya: {0} {1:HH\\:mm}{2}", next.Name, next.Time, tomorrowTag);

            int remHours = (int)next.Remaining.TotalHours;
            _countdownText = string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1:D2}:{2:D2} lagi", remHours, next.Remaining.Minutes, next.Remaining.Seconds);

            bool nextChanged = (_lastNextName != next.Name) || (_lastNextTomorrow != next.IsTomorrow);
            _lastNextName = next.Name;
            _lastNextTomorrow = next.IsTomorrow;

            for (int i = 0; i < _prayerItems.Length; i++)
            {
                PrayerItemState item = _prayerItems[i];
                DateTime entryTime = _scheduleDate.Add(item.Time);
                bool isNext = !next.IsTomorrow && string.Equals(item.Name, next.Name, StringComparison.OrdinalIgnoreCase);
                bool isPassed = entryTime <= now;
                if (item.IsNext != isNext || item.IsPassed != isPassed)
                {
                    item.IsNext = isNext;
                    item.IsPassed = isPassed;
                    nextChanged = true;
                }
            }

            double lat, lon, tz;
            string cityLabel;
            _settings.GetActiveCoordinates(out lat, out lon, out tz, out cityLabel);
            _trayIcon.Text = PrayerSchedule.FormatTooltip(next.Name, next.Time, next.Remaining, cityLabel);
            _menuNextHeader.Text = string.Format(CultureInfo.InvariantCulture, "Berikutnya: {0} {1:HH\\:mm}{2}", next.Name, next.Time, tomorrowTag);

            return nextChanged;
        }

        private void CheckAlarms(DateTime now)
        {
            double lat, lon, tz;
            string cityLabel;
            _settings.GetActiveCoordinates(out lat, out lon, out tz, out cityLabel);

            string dateStamp = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            for (int i = 0; i < _prayerItems.Length; i++)
            {
                PrayerItemState item = _prayerItems[i];
                if (!_settings.IsAlarmEnabled(item.Name))
                {
                    continue;
                }

                DateTime prayerTime = _scheduleDate.Add(item.Time);

                if (_settings.PreReminderMinutes > 0)
                {
                    DateTime remindTime = prayerTime.AddMinutes(-_settings.PreReminderMinutes);
                    double diffRemind = (now - remindTime).TotalSeconds;
                    if (diffRemind >= 0.0 && diffRemind < 5.0)
                    {
                        string key = string.Format("{0}|{1}|PRE", dateStamp, item.Name);
                        if (_triggeredKeys.Add(key))
                        {
                            FireAlarm(item.Name, prayerTime, cityLabel, true);
                        }
                    }
                }

                double diffAdhan = (now - prayerTime).TotalSeconds;
                if (diffAdhan >= 0.0 && diffAdhan < 5.0)
                {
                    string key = string.Format("{0}|{1}|ADHAN", dateStamp, item.Name);
                    if (_triggeredKeys.Add(key))
                    {
                        FireAlarm(item.Name, prayerTime, cityLabel, false);
                    }
                }
            }

            // Special Friday preparation reminder (30 minutes before Dzuhur)
            if (_settings.EnableFridayReminder && now.DayOfWeek == DayOfWeek.Friday)
            {
                DateTime fridayRemind = _scheduleDate.Add(_schedule.Dzuhur).AddMinutes(-30);
                double diffFri = (now - fridayRemind).TotalSeconds;
                if (diffFri >= 0.0 && diffFri < 5.0)
                {
                    string friKey = string.Format("{0}|JUMAT|REMIND", dateStamp);
                    if (_triggeredKeys.Add(friKey))
                    {
                        FireFridayReminder(cityLabel, _scheduleDate.Add(_schedule.Dzuhur));
                    }
                }
            }
        }

        private bool IsMuted(DateTime now)
        {
            return now < _muteUntil;
        }

        private void ToggleMuteMode()
        {
            DateTime now = DateTime.Now;
            if (IsMuted(now))
            {
                _muteUntil = DateTime.MinValue;
                _trayIcon.ShowBalloonTip(2500, "Mode Hening Dimatikan", "Suara alarm sholat kembali aktif.", ToolTipIcon.Info);
            }
            else
            {
                _muteUntil = now.AddHours(1);
                _audioService.Stop();
                _trayIcon.ShowBalloonTip(
                    3000,
                    "Mode Hening Aktif (1 Jam)",
                    string.Format(CultureInfo.InvariantCulture, "Suara alarm dibisukan s/d {0:HH\\:mm}. Notifikasi popup tetap muncul.", _muteUntil),
                    ToolTipIcon.Info);
            }
            _lastMutedState = IsMuted(now);
            UpdateMuteMenuAndBadge(now);
            if (Visible) Invalidate(_methodPillRect);
            SafeRefreshAudioState();
        }

        private void UpdateMuteMenuAndBadge(DateTime now)
        {
            bool muted = IsMuted(now);
            if (_menuMute != null)
            {
                _menuMute.Text = muted
                    ? string.Format(CultureInfo.InvariantCulture, "Matikan Mode Hening (s/d {0:HH\\:mm})", _muteUntil)
                    : "Mode Hening (1 Jam)";
            }
            _methodShortText = muted
                ? "Hening"
                : PrayerTimeCalculator.GetMethodShortName(_settings.CalculationMethod);
        }

        private void ScheduleNextVerse(DateTime now)
        {
            if (_settings.EnableVerseReminder && _settings.VerseIntervalMinutes > 0)
            {
                _nextVerseAt = now.AddMinutes(_settings.VerseIntervalMinutes);
            }
            else
            {
                _nextVerseAt = DateTime.MaxValue;
            }
        }

        private void ShowVersePopup()
        {
            CloseActiveVersePopup();
            _activeVersePopup = new VersePopupForm(_reminderDeck, _settings.ReminderCategoryFilter, _settings.ReminderThemeFilter, _ui.Factor);
            _activeVersePopup.FormClosed += delegate { _activeVersePopup = null; };
            _activeVersePopup.Show();
        }

        private void CloseActiveVersePopup()
        {
            if (_activeVersePopup != null && !_activeVersePopup.IsDisposed)
            {
                try { _activeVersePopup.Close(); } catch { }
                _activeVersePopup = null;
            }
        }

        private void FireFridayReminder(string cityLabel, DateTime dzuhurTime)
        {
            string title = "Persiapan Sholat Jumat";
            string subtitle = string.Format(
                CultureInfo.InvariantCulture,
                "30 menit menuju waktu Jumat ({0:HH\\:mm}). Jangan lupa baca Surat Al-Kahfi & bersiap ke masjid.",
                dzuhurTime);

            if (!IsMuted(DateTime.Now))
            {
                _audioService.PlayPreReminder(_settings);
            }

            _trayIcon.ShowBalloonTip(7000, title, subtitle, ToolTipIcon.Info);
            if (_settings.ShowPopupOnAlarm)
            {
                ShowAlarmPopup(title, subtitle, true, "Jumat");
            }
            SafeRefreshAudioState();
        }

        private void FireAlarm(string prayerName, DateTime prayerTime, string cityLabel, bool isPreReminder)
        {
            bool muted = IsMuted(DateTime.Now);
            string title;
            string subtitle;
            if (isPreReminder)
            {
                title = string.Format("{0} Menit Menuju {1}", _settings.PreReminderMinutes, prayerName);
                subtitle = string.Format(CultureInfo.InvariantCulture, "{0} \u2022 Pukul {1:HH\\:mm}", cityLabel, prayerTime);
                if (!muted) _audioService.PlayPreReminder(_settings);
            }
            else
            {
                title = string.Format("Waktu Sholat {0}", prayerName);
                subtitle = string.Format(CultureInfo.InvariantCulture, "Telah masuk waktu {0} untuk {1} ({2:HH\\:mm})", prayerName, cityLabel, prayerTime);
                bool isSubuh = string.Equals(prayerName, "Subuh", StringComparison.OrdinalIgnoreCase);
                if (!muted) _audioService.PlayAdhan(_settings, isSubuh);
            }

            _trayIcon.ShowBalloonTip(7000, title, subtitle, ToolTipIcon.Info);

            if (_settings.ShowPopupOnAlarm)
            {
                ShowAlarmPopup(title, subtitle, isPreReminder, prayerName);
            }

            SafeRefreshAudioState();
        }

        private void TriggerTestAlarm()
        {
            double lat, lon, tz;
            string cityLabel;
            _settings.GetActiveCoordinates(out lat, out lon, out tz, out cityLabel);

            string title = "Tes Alarm Sholat";
            string subtitle = string.Format(CultureInfo.InvariantCulture, "Contoh notifikasi & suara untuk {0} ({1:HH\\:mm})", cityLabel, DateTime.Now);
            _audioService.PlayTest(_settings);
            _trayIcon.ShowBalloonTip(4000, title, subtitle, ToolTipIcon.Info);
            if (_settings.ShowPopupOnAlarm)
            {
                ShowAlarmPopup(title, subtitle, false, "Tes");
            }
            SafeRefreshAudioState();
        }

        private void ShowAlarmPopup(string title, string subtitle, bool isPreReminder, string prayerName)
        {
            CloseActivePopup();
            _activePopup = new AlarmPopupForm(title, subtitle, isPreReminder, _audioService, _ui.Factor);
            _activePopup.SnoozeRequested += delegate
            {
                _snoozePrayerName = string.IsNullOrEmpty(prayerName) ? "Sholat" : prayerName;
                _snoozeAt = DateTime.Now.AddMinutes(5);
                _trayIcon.ShowBalloonTip(3000, "Alarm Ditunda", string.Format("Pengingat {0} akan muncul lagi 5 menit lagi.", _snoozePrayerName), ToolTipIcon.Info);
            };
            _activePopup.FormClosed += delegate { _activePopup = null; };
            _activePopup.Show();
        }

        private void CloseActivePopup()
        {
            if (_activePopup != null && !_activePopup.IsDisposed)
            {
                try { _activePopup.Close(); } catch { }
                _activePopup = null;
            }
        }

        private void SafeRefreshAudioState()
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new MethodInvoker(RefreshAudioState)); } catch { }
                return;
            }
            RefreshAudioState();
        }

        private void RefreshAudioState()
        {
            _lastAudioPlaying = _audioService.IsPlaying();
            if (_menuStopAudio != null) _menuStopAudio.Enabled = _lastAudioPlaying;
            if (Visible) Invalidate(_buttonRects[(int)ButtonId.Stop]);
        }

        private void OpenSettings()
        {
            using (SettingsForm dlg = new SettingsForm(_settings, _audioService, _ui.Factor))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _settings = dlg.ResultSettings;
                    RecalculateSchedule(DateTime.Now.Date);
                    UpdateDynamicState(DateTime.Now);
                    ScheduleNextVerse(DateTime.Now);
                    Invalidate();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !_forceExit)
            {
                e.Cancel = true;
                HideToTray();
                if (!_shownTrayTip)
                {
                    _shownTrayTip = true;
                    _trayIcon.ShowBalloonTip(
                        2500,
                        "Alarm Sholat",
                        "Aplikasi tetap berjalan di System Tray untuk mengingatkan waktu sholat.",
                        ToolTipIcon.Info);
                }
                return;
            }

            base.OnFormClosing(e);
        }

        private void HideToTray()
        {
            if (!Visible || _fadeMode == FadeMode.FadeOutToTray || _fadeMode == FadeMode.FadeOutToExit)
            {
                return;
            }

            // Disable DWM hide transition so Windows 11 doesn't leave a ghost drop shadow
            DwmHelper.SetTransitionsDisabled(Handle, true);
            _fadeMode = FadeMode.FadeOutToTray;
            _fadeTimer.Start();
        }

        private void RestoreFromTray()
        {
            _allowFirstShow = true;
            _fadeTimer.Stop();
            DwmHelper.SetTransitionsDisabled(Handle, true);

            Opacity = 0.0;
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            UpdateDynamicState(DateTime.Now);
            Invalidate();
            Activate();
            BringToFront();

            _fadeMode = FadeMode.FadeIn;
            _fadeTimer.Start();
        }

        private void ExitApplication()
        {
            _forceExit = true;
            _tickTimer.Stop();
            _audioService.Stop();
            CloseActivePopup();
            CloseActiveVersePopup();
            _trayIcon.Visible = false;

            if (Visible && Opacity > 0.05)
            {
                DwmHelper.SetTransitionsDisabled(Handle, true);
                _fadeMode = FadeMode.FadeOutToExit;
                _fadeTimer.Start();
            }
            else
            {
                Close();
                Application.Exit();
            }
        }

        private void OnFadeTick(object sender, EventArgs e)
        {
            const double step = 0.16;

            if (_fadeMode == FadeMode.FadeIn)
            {
                double next = Opacity + step;
                if (next >= 1.0)
                {
                    Opacity = 1.0;
                    _fadeTimer.Stop();
                    _fadeMode = FadeMode.None;
                    DwmHelper.SetTransitionsDisabled(Handle, false);
                }
                else
                {
                    Opacity = next;
                }
            }
            else if (_fadeMode == FadeMode.FadeOutToTray)
            {
                double next = Opacity - step;
                if (next <= 0.02)
                {
                    _fadeTimer.Stop();
                    _fadeMode = FadeMode.None;
                    Opacity = 0.0;
                    Hide();
                    Opacity = 1.0;
                }
                else
                {
                    Opacity = next;
                }
            }
            else if (_fadeMode == FadeMode.FadeOutToExit)
            {
                double next = Opacity - step;
                if (next <= 0.02)
                {
                    _fadeTimer.Stop();
                    _fadeMode = FadeMode.None;
                    Opacity = 0.0;
                    Hide();
                    Close();
                    Application.Exit();
                }
                else
                {
                    Opacity = next;
                }
            }
            else
            {
                _fadeTimer.Stop();
            }
        }

        public List<string> AuditCanvasTextFit()
        {
            List<string> issues = new List<string>();
            CheckTextFit("Title", "Alarm Sholat", _fontTitle, _titleRect, issues);
            CheckTextFit("Method", _methodShortText, _fontBadge, _methodPillRect, issues);
            CheckTextFit("Location", _locationText, _fontLocation, _locationRect, issues);
            CheckTextFit("Gregorian", _gregorianText, _fontDate, _gregorianRect, issues);
            CheckTextFit("Hijri", _hijriText, _fontDate, _hijriRect, issues);
            CheckTextFit("Clock", _clockText, _fontClock, _heroClockRect, issues);
            CheckTextFit("Next", _nextPrayerText, _fontNext, _heroNextRect, issues);
            CheckTextFit("Countdown", _countdownText, _fontCountdown, _heroCountdownRect, issues);
            CheckTextFit("Sunrise", _sunriseText, _fontSunrise, _sunrisePillRect, issues);

            for (int i = 0; i < _prayerItems.Length; i++)
            {
                PrayerItemState item = _prayerItems[i];
                string st = item.IsNext ? "Berikutnya" : (item.IsPassed ? "Terlewat" : (item.Enabled ? "Aktif" : "Nonaktif"));
                CheckTextFit(item.Name + ".Name", item.Name, _fontPrayerName, item.NameRect, issues);
                CheckTextFit(item.Name + ".Status", st, _fontStatus, item.StatusRect, issues);
                CheckTextFit(item.Name + ".Time", string.Format(CultureInfo.InvariantCulture, "{0:hh\\:mm}", item.Time), _fontTime, item.TimeRect, issues);
            }

            for (int b = 0; b < _buttonLabels.Length; b++)
            {
                CheckTextFit("Btn." + _buttonLabels[b], _buttonLabels[b], _fontButton, _buttonRects[b], issues);
            }
            return issues;
        }

        private static void CheckTextFit(string id, string text, Font font, Rectangle rect, List<string> issues)
        {
            if (string.IsNullOrEmpty(text)) return;
            Size sz = TextRenderer.MeasureText(text, font);
            if (sz.Width > rect.Width + 2)
            {
                issues.Add(string.Format("MainForm {0} '{1}' width overflow: {2}px > {3}px", id, text, sz.Width, rect.Width));
            }
            if (sz.Height > rect.Height + 2)
            {
                issues.Add(string.Format("MainForm {0} '{1}' height overflow: {2}px > {3}px", id, text, sz.Height, rect.Height));
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_tickTimer != null) _tickTimer.Dispose();
                if (_fadeTimer != null) _fadeTimer.Dispose();
                if (_cachedBgBitmap != null) _cachedBgBitmap.Dispose();
                if (_fontTitle != null) _fontTitle.Dispose();
                if (_fontBadge != null) _fontBadge.Dispose();
                if (_fontLocation != null) _fontLocation.Dispose();
                if (_fontDate != null) _fontDate.Dispose();
                if (_fontClock != null) _fontClock.Dispose();
                if (_fontNext != null) _fontNext.Dispose();
                if (_fontCountdown != null) _fontCountdown.Dispose();
                if (_fontPrayerName != null) _fontPrayerName.Dispose();
                if (_fontStatus != null) _fontStatus.Dispose();
                if (_fontTime != null) _fontTime.Dispose();
                if (_fontSunrise != null) _fontSunrise.Dispose();
                if (_fontButton != null) _fontButton.Dispose();
                if (_trayIcon != null)
                {
                    _trayIcon.Visible = false;
                    _trayIcon.Dispose();
                }
                if (_trayMenu != null) _trayMenu.Dispose();
                if (_audioService != null) _audioService.Dispose();
                if (_appIcon != null) _appIcon.Dispose();
                if (_trayIconImage != null) _trayIconImage.Dispose();
                CloseActivePopup();
                CloseActiveVersePopup();
            }
            base.Dispose(disposing);
        }

        private class SkyColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Color.FromArgb(248, 252, 255); } }
            public override Color MenuBorder { get { return Color.FromArgb(125, 211, 252); } }
            public override Color MenuItemBorder { get { return Color.FromArgb(5, 150, 105); } }
            public override Color MenuItemSelected { get { return Color.FromArgb(209, 250, 229); } }
            public override Color SeparatorDark { get { return Color.FromArgb(203, 213, 225); } }
            public override Color SeparatorLight { get { return Color.White; } }
        }

        private class SkyMenuRenderer : ToolStripProfessionalRenderer
        {
            public SkyMenuRenderer() : base(new SkyColorTable()) { }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (!e.Item.Enabled && e.Item.Text.StartsWith("Berikutnya:"))
                {
                    e.TextColor = Color.FromArgb(4, 120, 87);
                }
                else if (!e.Item.Enabled)
                {
                    e.TextColor = Color.FromArgb(71, 85, 105);
                }
                else
                {
                    e.TextColor = Color.FromArgb(15, 41, 66);
                }
                base.OnRenderItemText(e);
            }
        }
    }
}
