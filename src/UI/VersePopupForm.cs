using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlarmSholat.Models;
using AlarmSholat.Services;

namespace AlarmSholat.UI
{
    public class VersePopupForm : Form
    {
        private readonly Color _bgColor = Color.FromArgb(248, 252, 255);
        private readonly Color _accentEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color _accentBlue = Color.FromArgb(2, 132, 199);
        private readonly Color _accentTeal = Color.FromArgb(13, 148, 136);
        private readonly Color _arabicBg = Color.FromArgb(240, 253, 244);
        private readonly Color _arabicBorder = Color.FromArgb(187, 247, 208);
        private readonly Color _arabicText = Color.FromArgb(6, 78, 59);
        private readonly Color _translationText = Color.FromArgb(30, 41, 59);

        private readonly UiScale _ui;
        private readonly ReminderDeck _deck;
        private readonly string _categoryFilter;
        private readonly string _themeFilter;
        private readonly List<QuranVerse> _items;
        private Timer _autoCloseTimer;
        private Timer _fadeTimer;
        private Timer _copyFeedbackTimer;

        private int _currentIndex;
        private QuranVerse _currentItem;
        private Color _stripeTopColor;
        private Color _stripeBottomColor;
        private bool _fadingIn;
        private bool _fadingOut;
        private bool _hoverPaused;

        private Label _lblBadge;
        private Label _lblReference;
        private Label _lblArabic;
        private Label _lblTransliteration;
        private Label _lblTranslation;
        private Font _arabicFontCurrent;
        private Font _translitFontCurrent;
        private Font _translationFontCurrent;
        private Button _btnCopy;
        private Button _btnNext;
        private Button _btnClose;

        public int CurrentVerseIndex
        {
            get { return _currentIndex; }
        }

        public VersePopupForm(int startIndex)
            : this(ReminderCategories.All, ReminderThemes.All, startIndex, 0f)
        {
        }

        public VersePopupForm(int startIndex, float overrideDpiScale)
            : this(ReminderCategories.All, ReminderThemes.All, startIndex, overrideDpiScale)
        {
        }

        public VersePopupForm(ReminderDeck deck, string categoryFilter, string themeFilter, float overrideDpiScale)
        {
            _deck = deck;
            _categoryFilter = categoryFilter;
            _themeFilter = themeFilter;
            _items = QuranVerseCatalog.GetFiltered(categoryFilter, themeFilter);
            _currentItem = _deck != null ? _deck.NextItem(_categoryFilter, _themeFilter) : QuranVerseCatalog.GetByIndex(_items, 0);
            _currentIndex = 0;
            _stripeTopColor = _accentBlue;
            _stripeBottomColor = _accentEmerald;

            AutoScaleMode = AutoScaleMode.None;
            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = _bgColor;
            ClientSize = _ui.Size(492, 340);

            BuildUI();
            DisplayItem(_currentItem);
            InitializePopupLifecycle();
        }

        public VersePopupForm(string categoryFilter, string themeFilter, int startIndex, float overrideDpiScale)
        {
            _deck = null;
            _categoryFilter = categoryFilter;
            _themeFilter = themeFilter;
            _items = QuranVerseCatalog.GetFiltered(categoryFilter, themeFilter);
            _currentIndex = _items.Count > 0 ? (Math.Abs(startIndex) % _items.Count) : 0;
            _currentItem = QuranVerseCatalog.GetByIndex(_items, _currentIndex);
            _stripeTopColor = _accentBlue;
            _stripeBottomColor = _accentEmerald;

            AutoScaleMode = AutoScaleMode.None;
            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = _bgColor;
            ClientSize = _ui.Size(492, 340);

            BuildUI();
            DisplayItem(_currentItem);
            InitializePopupLifecycle();
        }

        private void InitializePopupLifecycle()
        {
            PositionBottomRight();
            WireHoverPause(this);

            _autoCloseTimer = new Timer();
            _autoCloseTimer.Interval = 18000;
            _autoCloseTimer.Tick += delegate
            {
                if (!_hoverPaused)
                {
                    _autoCloseTimer.Stop();
                    CloseSmoothly();
                }
            };
            _autoCloseTimer.Start();

            _copyFeedbackTimer = new Timer();
            _copyFeedbackTimer.Interval = 1500;
            _copyFeedbackTimer.Tick += delegate
            {
                _copyFeedbackTimer.Stop();
                if (!IsDisposed && _btnCopy != null)
                {
                    _btnCopy.Text = "Salin";
                }
            };

            Opacity = 0.0;
            _fadingIn = true;
            _fadeTimer = new Timer();
            _fadeTimer.Interval = 15;
            _fadeTimer.Tick += OnFadeTick;
            _fadeTimer.Start();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DwmHelper.ApplyWindows11LightSkyStyle(Handle, _bgColor, Color.FromArgb(15, 41, 66));
            DwmHelper.SetTransitionsDisabled(Handle, true);
        }

        private void BuildUI()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.BackColor = Color.Transparent;
            root.Padding = _ui.Padding(20, 12, 16, 12);
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowCount = 5;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));   // 0: Header badge + reference
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(98)));   // 1: Arabic box
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(62)));   // 2: Transliteration (above translation)
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));         // 3: Translation
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(38)));   // 4: Buttons
            Controls.Add(root);

            // Row 0: Category/Theme Badge + Reference
            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.Margin = new Padding(0);
            header.ColumnCount = 2;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            header.RowCount = 1;
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(header, 0, 0);

            _lblBadge = new Label();
            _lblBadge.Text = "AYAT AL-QUR'AN";
            _lblBadge.Font = _ui.CreateFont(7.8f, FontStyle.Bold);
            _lblBadge.ForeColor = _accentEmerald;
            _lblBadge.Dock = DockStyle.Fill;
            _lblBadge.TextAlign = ContentAlignment.MiddleLeft;
            _lblBadge.AutoEllipsis = true;
            _lblBadge.Margin = new Padding(0);
            _lblBadge.UseMnemonic = false;
            header.Controls.Add(_lblBadge, 0, 0);

            _lblReference = new Label();
            _lblReference.Text = "";
            _lblReference.Font = _ui.CreateFont(8.2f, FontStyle.Bold);
            _lblReference.ForeColor = _accentBlue;
            _lblReference.Dock = DockStyle.Fill;
            _lblReference.TextAlign = ContentAlignment.MiddleRight;
            _lblReference.AutoEllipsis = true;
            _lblReference.Margin = new Padding(0);
            _lblReference.UseMnemonic = false;
            header.Controls.Add(_lblReference, 1, 0);

            // Row 1: Arabic Box
            Panel arabicBox = new Panel();
            arabicBox.Dock = DockStyle.Fill;
            arabicBox.BackColor = _bgColor;
            arabicBox.Margin = _ui.Padding(0, 4, 0, 6);
            arabicBox.Padding = _ui.Padding(12, 6, 12, 6);
            arabicBox.Paint += delegate(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rf = new RectangleF(0.5f, 0.5f, arabicBox.Width - 1.5f, arabicBox.Height - 1.5f);
                using (GraphicsPath path = IconHelper.CreateRoundedRect(rf, _ui.SF(8f)))
                using (SolidBrush br = new SolidBrush(_arabicBg))
                using (Pen pen = new Pen(_arabicBorder, 1f))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }
            };
            root.Controls.Add(arabicBox, 0, 1);

            _lblArabic = new Label();
            _lblArabic.Text = "";
            _lblArabic.RightToLeft = RightToLeft.Yes;
            _arabicFontCurrent = _ui.CreateFont(11.8f, FontStyle.Bold);
            _lblArabic.Font = _arabicFontCurrent;
            _lblArabic.ForeColor = _arabicText;
            _lblArabic.BackColor = _arabicBg;
            _lblArabic.Dock = DockStyle.Fill;
            _lblArabic.TextAlign = ContentAlignment.MiddleCenter;
            _lblArabic.UseMnemonic = false;
            arabicBox.Controls.Add(_lblArabic);

            // Row 2: Transliteration (displayed right above Indonesian translation)
            _lblTransliteration = new Label();
            _lblTransliteration.Text = "";
            _translitFontCurrent = _ui.CreateFont(8.8f, FontStyle.Italic);
            _lblTransliteration.Font = _translitFontCurrent;
            _lblTransliteration.ForeColor = Color.FromArgb(3, 105, 161);
            _lblTransliteration.Dock = DockStyle.Fill;
            _lblTransliteration.TextAlign = ContentAlignment.MiddleLeft;
            _lblTransliteration.Margin = _ui.Padding(0, 2, 0, 2);
            _lblTransliteration.UseMnemonic = false;
            root.Controls.Add(_lblTransliteration, 0, 2);

            // Row 3: Indonesian Translation
            _lblTranslation = new Label();
            _lblTranslation.Text = "";
            _translationFontCurrent = _ui.CreateFont(8.8f, FontStyle.Regular);
            _lblTranslation.Font = _translationFontCurrent;
            _lblTranslation.ForeColor = _translationText;
            _lblTranslation.Dock = DockStyle.Fill;
            _lblTranslation.TextAlign = ContentAlignment.TopLeft;
            _lblTranslation.Margin = _ui.Padding(0, 2, 0, 6);
            _lblTranslation.UseMnemonic = false;
            root.Controls.Add(_lblTranslation, 0, 3);

            // Row 4: Action Buttons
            TableLayoutPanel btnRow = new TableLayoutPanel();
            btnRow.Dock = DockStyle.Fill;
            btnRow.Margin = new Padding(0);
            btnRow.ColumnCount = 4;
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(90)));  // Salin
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(110))); // Berikutnya
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));        // Spacer
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(84)));  // Tutup
            btnRow.RowCount = 1;
            btnRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(btnRow, 0, 4);

            _btnCopy = MakeButton("Salin", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161), Color.FromArgb(125, 211, 252), 1);
            _btnCopy.Margin = _ui.Padding(0, 2, 6, 2);
            _btnCopy.Click += OnCopyClick;
            btnRow.Controls.Add(_btnCopy, 0, 0);

            _btnNext = MakeButton("Berikutnya", _accentEmerald, Color.White, _accentEmerald, 0);
            _btnNext.Margin = _ui.Padding(0, 2, 0, 2);
            _btnNext.Click += OnNextClick;
            btnRow.Controls.Add(_btnNext, 1, 0);

            _btnClose = MakeButton("Tutup", Color.White, Color.FromArgb(15, 41, 66), Color.FromArgb(148, 163, 184), 1);
            _btnClose.Margin = _ui.Padding(0, 2, 0, 2);
            _btnClose.Click += delegate { CloseSmoothly(); };
            btnRow.Controls.Add(_btnClose, 3, 0);
        }

        private Button MakeButton(string text, Color back, Color fore, Color border, int borderSize)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = _ui.CreateFont(8.5f, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = borderSize;
            btn.FlatAppearance.BorderColor = border;
            btn.BackColor = back;
            btn.ForeColor = fore;
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Fill;
            btn.UseMnemonic = false;
            return btn;
        }

        private void DisplayItem(QuranVerse v)
        {
            if (v == null) return;
            _currentItem = v;

            string catTitle = QuranVerseCatalog.GetCategoryDisplayName(v.Category);
            _lblBadge.Text = string.Format("{0} \u2022 {1}", catTitle, v.Theme.ToUpperInvariant());

            if (string.Equals(v.Category, ReminderCategories.Hadits, StringComparison.OrdinalIgnoreCase))
            {
                _lblBadge.ForeColor = _accentBlue;
                _stripeTopColor = Color.FromArgb(3, 105, 161);
                _stripeBottomColor = _accentBlue;
            }
            else if (string.Equals(v.Category, ReminderCategories.Dzikir, StringComparison.OrdinalIgnoreCase))
            {
                _lblBadge.ForeColor = _accentTeal;
                _stripeTopColor = _accentTeal;
                _stripeBottomColor = _accentEmerald;
            }
            else
            {
                _lblBadge.ForeColor = _accentEmerald;
                _stripeTopColor = _accentBlue;
                _stripeBottomColor = _accentEmerald;
            }

            _lblReference.Text = v.Reference;

            // Adaptive Arabic font sizing for short & longer entries
            float arabPt = v.Arabic.Length <= 65 ? 12.2f : (v.Arabic.Length <= 105 ? 10.6f : 9.6f);
            Font oldArab = _arabicFontCurrent;
            _arabicFontCurrent = _ui.CreateFont(arabPt, FontStyle.Bold);
            _lblArabic.Font = _arabicFontCurrent;
            if (oldArab != null) oldArab.Dispose();
            _lblArabic.Text = v.Arabic;

            // Adaptive transliteration font sizing
            string translit = v.Transliteration;
            float translitPt = translit.Length <= 115 ? 8.8f : (translit.Length <= 165 ? 8.1f : 7.6f);
            Font oldTranslit = _translitFontCurrent;
            _translitFontCurrent = _ui.CreateFont(translitPt, FontStyle.Italic);
            _lblTransliteration.Font = _translitFontCurrent;
            if (oldTranslit != null) oldTranslit.Dispose();
            _lblTransliteration.Text = translit;

            // Adaptive translation font sizing
            float transPt = v.Translation.Length <= 135 ? 8.8f : 8.1f;
            Font oldTrans = _translationFontCurrent;
            _translationFontCurrent = _ui.CreateFont(transPt, FontStyle.Regular);
            _lblTranslation.Font = _translationFontCurrent;
            if (oldTrans != null) oldTrans.Dispose();
            _lblTranslation.Text = "\u201C" + v.Translation + "\u201D";

            Invalidate();
        }

        private void OnCopyClick(object sender, EventArgs e)
        {
            try
            {
                QuranVerse v = _currentItem ?? QuranVerseCatalog.GetByIndex(_items, _currentIndex);
                string formatted = v.Arabic + "\r\n" + v.Transliteration + "\r\n\"" + v.Translation + "\" (" + v.Reference + ")";
                Clipboard.SetText(formatted);
                _btnCopy.Text = "Tersalin!";
                _copyFeedbackTimer.Stop();
                _copyFeedbackTimer.Start();
            }
            catch { }
        }

        private void OnNextClick(object sender, EventArgs e)
        {
            if (_deck != null)
            {
                _currentItem = _deck.NextItem(_categoryFilter, _themeFilter);
                DisplayItem(_currentItem);
            }
            else
            {
                _currentIndex = QuranVerseCatalog.GetNextIndex(_items, _currentIndex);
                _currentItem = QuranVerseCatalog.GetByIndex(_items, _currentIndex);
                DisplayItem(_currentItem);
            }
            _autoCloseTimer.Stop();
            _autoCloseTimer.Start();
        }

        private void WireHoverPause(Control ctrl)
        {
            ctrl.MouseEnter += delegate { _hoverPaused = true; };
            ctrl.MouseLeave += delegate
            {
                Point pt = PointToClient(Cursor.Position);
                _hoverPaused = ClientRectangle.Contains(pt);
            };
            for (int i = 0; i < ctrl.Controls.Count; i++)
            {
                WireHoverPause(ctrl.Controls[i]);
            }
        }

        public void ShowInstantForTest()
        {
            _fadingIn = false;
            _fadeTimer.Stop();
            Opacity = 1.0;
        }

        private void CloseSmoothly()
        {
            if (_fadingOut || IsDisposed) return;
            _fadingIn = false;
            _fadingOut = true;
            _autoCloseTimer.Stop();
            _fadeTimer.Start();
        }

        private void OnFadeTick(object sender, EventArgs e)
        {
            if (_fadingIn)
            {
                double next = Opacity + 0.14;
                if (next >= 1.0)
                {
                    Opacity = 1.0;
                    _fadingIn = false;
                    _fadeTimer.Stop();
                }
                else
                {
                    Opacity = next;
                }
            }
            else if (_fadingOut)
            {
                double next = Opacity - 0.16;
                if (next <= 0.02)
                {
                    _fadeTimer.Stop();
                    Opacity = 0.0;
                    base.Close();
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
            using (LinearGradientBrush stripe = new LinearGradientBrush(
                new Rectangle(0, 0, stripeW, Height),
                _stripeTopColor,
                _stripeBottomColor,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(stripe, 0, 0, stripeW, Height);
            }

            using (Pen borderPen = new Pen(Color.FromArgb(145, _stripeBottomColor.R, _stripeBottomColor.G, _stripeBottomColor.B), 1.4f))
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
                if (_fadeTimer != null)
                {
                    _fadeTimer.Stop();
                    _fadeTimer.Dispose();
                }
                if (_copyFeedbackTimer != null)
                {
                    _copyFeedbackTimer.Stop();
                    _copyFeedbackTimer.Dispose();
                }
                if (_arabicFontCurrent != null) _arabicFontCurrent.Dispose();
                if (_translitFontCurrent != null) _translitFontCurrent.Dispose();
                if (_translationFontCurrent != null) _translationFontCurrent.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
