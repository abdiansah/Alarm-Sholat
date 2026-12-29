using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using AlarmSholat.Models;
using AlarmSholat.Services;

namespace AlarmSholat.UI
{
    public class SettingsForm : Form
    {
        // Palette: Clean White, Emerald Green & Sky/Ocean Blue
        private readonly Color _bgDark = Color.FromArgb(240, 247, 252);
        private readonly Color _cardDark = Color.White;
        private readonly Color _inputDark = Color.FromArgb(248, 252, 255);
        private readonly Color _textPrimary = Color.FromArgb(15, 41, 66);
        private readonly Color _textMuted = Color.FromArgb(71, 85, 105);
        private readonly Color _emerald = Color.FromArgb(5, 150, 105);
        private readonly Color _emeraldLight = Color.FromArgb(4, 120, 87);
        private readonly Color _amber = Color.FromArgb(2, 132, 199);
        private readonly Color _borderSlate = Color.FromArgb(203, 213, 225);

        private readonly UiScale _ui;
        private readonly AppSettings _workingCopy;
        private readonly AudioService _audioService;
        private bool _suppressListSelection;
        private string _selectedCityName;

        // Tab 1: Lokasi & Jadwal
        private ComboBox _cmbProvince;
        private TextBox _txtSearchCity;
        private ListBox _lstCities;
        private Label _lblSelectedCityInfo;
        private TextBox _txtOnlineQuery;
        private Button _btnSearchOnline;
        private Label _lblOnlineStatus;
        private CheckBox _chkCustomCoords;
        private TextBox _txtCustomName;
        private NumericUpDown _numLat;
        private NumericUpDown _numLon;
        private NumericUpDown _numTz;
        private ComboBox _cmbMethod;
        private ComboBox _cmbAsr;
        private NumericUpDown _numIhtiyat;

        // Tab 2: Alarm & Suara
        private CheckBox _chkSubuh;
        private CheckBox _chkDzuhur;
        private CheckBox _chkAshar;
        private CheckBox _chkMaghrib;
        private CheckBox _chkIsya;
        private ComboBox _cmbPreReminder;
        private RadioButton _radBuiltIn;
        private RadioButton _radCustomAudio;
        private TextBox _txtAudioPath;
        private Button _btnBrowseAudio;
        private TextBox _txtSubuhAudioPath;
        private Button _btnBrowseSubuhAudio;
        private TrackBar _trkVolume;
        private Label _lblVolumeValue;
        private Button _btnTestSound;
        private CheckBox _chkShowPopup;
        private CheckBox _chkVerseReminder;
        private ComboBox _cmbVerseInterval;
        private ComboBox _cmbReminderCategory;
        private ComboBox _cmbReminderTheme;
        private Button _btnTestVerse;
        private CheckBox _chkFridayReminder;

        // Tab 3: Sistem
        private CheckBox _chkAutoStart;
        private CheckBox _chkStartMinimized;

        public AppSettings ResultSettings
        {
            get { return _workingCopy; }
        }

        public SettingsForm(AppSettings currentSettings, AudioService audioService)
            : this(currentSettings, audioService, 0f)
        {
        }

        public SettingsForm(AppSettings currentSettings, AudioService audioService, float overrideDpiScale)
        {
            _workingCopy = currentSettings.Clone();
            _audioService = audioService;
            _selectedCityName = _workingCopy.CityName;

            AutoScaleMode = AutoScaleMode.None;
            _ui = overrideDpiScale > 0f ? new UiScale(overrideDpiScale) : UiScale.FromControl(this);

            Text = "Pengaturan - Alarm Sholat";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = _bgDark;
            ForeColor = _textPrimary;
            Font = _ui.CreateFont(9f, FontStyle.Regular);
            ClientSize = _ui.Size(560, 620);
            ShowInTaskbar = false;

            BuildUI();
            LoadValuesIntoUI();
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
            root.BackColor = _bgDark;
            root.Padding = _ui.Padding(14, 12, 14, 12);
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowCount = 2;
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(46)));
            Controls.Add(root);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.Font = _ui.CreateFont(9f, FontStyle.Regular);
            tabs.Margin = new Padding(0);
            root.Controls.Add(tabs, 0, 0);

            TabPage tabLocation = new TabPage("Lokasi & Jadwal");
            tabLocation.BackColor = _cardDark;
            tabLocation.ForeColor = _textPrimary;
            tabLocation.Padding = _ui.Padding(12);
            BuildLocationTab(tabLocation);
            tabs.TabPages.Add(tabLocation);

            TabPage tabAlarm = new TabPage("Alarm & Suara");
            tabAlarm.BackColor = _cardDark;
            tabAlarm.ForeColor = _textPrimary;
            tabAlarm.Padding = _ui.Padding(12);
            BuildAlarmTab(tabAlarm);
            tabs.TabPages.Add(tabAlarm);

            TabPage tabSystem = new TabPage("Sistem");
            tabSystem.BackColor = _cardDark;
            tabSystem.ForeColor = _textPrimary;
            tabSystem.Padding = _ui.Padding(12);
            BuildSystemTab(tabSystem);
            tabs.TabPages.Add(tabSystem);

            // Bottom Save/Cancel bar
            TableLayoutPanel btnBar = new TableLayoutPanel();
            btnBar.Dock = DockStyle.Fill;
            btnBar.BackColor = _bgDark;
            btnBar.Margin = _ui.Padding(0, 8, 0, 0);
            btnBar.ColumnCount = 3;
            btnBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            btnBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(116)));
            btnBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(104)));
            btnBar.RowCount = 1;
            btnBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(btnBar, 0, 1);

            Button btnSave = CreateStyledButton("Simpan", _emerald, Color.White);
            btnSave.Font = _ui.CreateFont(9.2f, FontStyle.Bold);
            btnSave.Margin = _ui.Padding(0, 2, 8, 2);
            btnSave.Click += OnSaveClick;
            btnBar.Controls.Add(btnSave, 1, 0);

            Button btnCancel = CreateStyledButton("Batal", _cardDark, _textPrimary);
            btnCancel.FlatAppearance.BorderColor = _borderSlate;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.Margin = _ui.Padding(0, 2, 0, 2);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Click += delegate
            {
                if (_audioService != null) _audioService.Stop();
            };
            btnBar.Controls.Add(btnCancel, 2, 0);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void BuildLocationTab(TabPage page)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.BackColor = _cardDark;
            grid.AutoScroll = true;
            grid.Padding = _ui.Padding(0, 0, 12, 6);
            grid.ColumnCount = 1;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.RowCount = 11;
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(52)));   // 0: Province + Search row
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(116)));  // 1: City ListBox (guaranteed height)
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(22)));   // 2: Selected info
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(10)));   // 3: Spacer/Sep
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(74)));   // 4: Online search
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(10)));   // 5: Spacer/Sep
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(26)));   // 6: Use custom checkbox
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(46)));   // 7: Custom name
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(48)));   // 8: Lat / Lon / UTC
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(10)));   // 9: Spacer/Sep
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(104)));  // 10: Method + Asr + Ihtiyat
            page.Controls.Add(grid);

            // Row 0: Province + Search
            TableLayoutPanel filterRow = new TableLayoutPanel();
            filterRow.Dock = DockStyle.Fill;
            filterRow.Margin = new Padding(0);
            filterRow.ColumnCount = 2;
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            filterRow.RowCount = 2;
            filterRow.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(20)));
            filterRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grid.Controls.Add(filterRow, 0, 0);

            filterRow.Controls.Add(MakeFillLabel("Provinsi:", true), 0, 0);
            filterRow.Controls.Add(MakeFillLabel("Cari Kab/Kota (misal: Ogan Ilir):", true), 1, 0);

            _cmbProvince = new ComboBox();
            _cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbProvince.BackColor = _inputDark;
            _cmbProvince.ForeColor = _textPrimary;
            _cmbProvince.FlatStyle = FlatStyle.Flat;
            _cmbProvince.Dock = DockStyle.Fill;
            _cmbProvince.Margin = _ui.Padding(0, 2, 8, 2);
            _cmbProvince.Items.Add("Semua Provinsi");
            List<string> provinces = IndonesianCities.GetProvinces();
            for (int i = 0; i < provinces.Count; i++)
            {
                _cmbProvince.Items.Add(provinces[i]);
            }
            _cmbProvince.SelectedIndexChanged += delegate { RefreshCityList(); };
            filterRow.Controls.Add(_cmbProvince, 0, 1);

            _txtSearchCity = new TextBox();
            _txtSearchCity.BackColor = _inputDark;
            _txtSearchCity.ForeColor = _textPrimary;
            _txtSearchCity.BorderStyle = BorderStyle.FixedSingle;
            _txtSearchCity.Dock = DockStyle.Fill;
            _txtSearchCity.Margin = _ui.Padding(0, 2, 0, 2);
            _txtSearchCity.TextChanged += delegate { RefreshCityList(); };
            filterRow.Controls.Add(_txtSearchCity, 1, 1);

            // Row 1: City ListBox
            _lstCities = new ListBox();
            _lstCities.BackColor = _inputDark;
            _lstCities.ForeColor = _textPrimary;
            _lstCities.BorderStyle = BorderStyle.FixedSingle;
            _lstCities.Dock = DockStyle.Fill;
            _lstCities.IntegralHeight = false;
            _lstCities.Margin = _ui.Padding(0, 4, 0, 2);
            _lstCities.SelectedIndexChanged += OnCityListSelectionChanged;
            grid.Controls.Add(_lstCities, 0, 1);

            // Row 2: Selected info
            _lblSelectedCityInfo = new Label();
            _lblSelectedCityInfo.Text = "Terpilih: -";
            _lblSelectedCityInfo.Font = _ui.CreateFont(8.2f, FontStyle.Regular);
            _lblSelectedCityInfo.ForeColor = _emeraldLight;
            _lblSelectedCityInfo.Dock = DockStyle.Fill;
            _lblSelectedCityInfo.TextAlign = ContentAlignment.MiddleLeft;
            _lblSelectedCityInfo.AutoEllipsis = true;
            _lblSelectedCityInfo.Margin = new Padding(0);
            _lblSelectedCityInfo.UseMnemonic = false;
            grid.Controls.Add(_lblSelectedCityInfo, 0, 2);

            grid.Controls.Add(MakeSeparator(), 0, 3);

            // Row 4: Online Search (Nominatim OpenStreetMap)
            TableLayoutPanel onlineBox = new TableLayoutPanel();
            onlineBox.Dock = DockStyle.Fill;
            onlineBox.Margin = new Padding(0);
            onlineBox.ColumnCount = 2;
            onlineBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72f));
            onlineBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            onlineBox.RowCount = 3;
            onlineBox.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(20)));
            onlineBox.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(30)));
            onlineBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grid.Controls.Add(onlineBox, 0, 4);

            Label lblOnlineTitle = MakeFillLabel("Cari Lokasi Lain Online (Kecamatan / Desa):", true);
            onlineBox.Controls.Add(lblOnlineTitle, 0, 0);
            onlineBox.SetColumnSpan(lblOnlineTitle, 2);

            _txtOnlineQuery = new TextBox();
            _txtOnlineQuery.BackColor = _inputDark;
            _txtOnlineQuery.ForeColor = _textPrimary;
            _txtOnlineQuery.BorderStyle = BorderStyle.FixedSingle;
            _txtOnlineQuery.Dock = DockStyle.Fill;
            _txtOnlineQuery.Margin = _ui.Padding(0, 2, 8, 2);
            onlineBox.Controls.Add(_txtOnlineQuery, 0, 1);

            _btnSearchOnline = CreateStyledButton("Cari Online", Color.FromArgb(2, 132, 199), Color.White);
            _btnSearchOnline.Font = _ui.CreateFont(8.5f, FontStyle.Bold);
            _btnSearchOnline.Margin = _ui.Padding(0, 1, 0, 2);
            _btnSearchOnline.Click += OnSearchOnlineClick;
            onlineBox.Controls.Add(_btnSearchOnline, 1, 1);

            _lblOnlineStatus = new Label();
            _lblOnlineStatus.Text = "Butuh internet sekali saja; koordinat akan disimpan offline.";
            _lblOnlineStatus.Font = _ui.CreateFont(7.8f, FontStyle.Italic);
            _lblOnlineStatus.ForeColor = _textMuted;
            _lblOnlineStatus.Dock = DockStyle.Fill;
            _lblOnlineStatus.TextAlign = ContentAlignment.MiddleLeft;
            _lblOnlineStatus.AutoEllipsis = true;
            _lblOnlineStatus.Margin = new Padding(0);
            _lblOnlineStatus.UseMnemonic = false;
            onlineBox.Controls.Add(_lblOnlineStatus, 0, 2);
            onlineBox.SetColumnSpan(_lblOnlineStatus, 2);

            grid.Controls.Add(MakeSeparator(), 0, 5);

            // Row 6: Custom Coordinates toggle
            _chkCustomCoords = new CheckBox();
            _chkCustomCoords.Text = "Gunakan koordinat kustom (manual / hasil pencarian online)";
            _chkCustomCoords.ForeColor = _textPrimary;
            _chkCustomCoords.Dock = DockStyle.Fill;
            _chkCustomCoords.Margin = new Padding(0);
            _chkCustomCoords.UseMnemonic = false;
            _chkCustomCoords.CheckedChanged += delegate { UpdateCoordEnabledState(); };
            grid.Controls.Add(_chkCustomCoords, 0, 6);

            // Row 7: Custom Location Name
            TableLayoutPanel customNamePanel = new TableLayoutPanel();
            customNamePanel.Dock = DockStyle.Fill;
            customNamePanel.Margin = new Padding(0);
            customNamePanel.ColumnCount = 1;
            customNamePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            customNamePanel.RowCount = 2;
            customNamePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(19)));
            customNamePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grid.Controls.Add(customNamePanel, 0, 7);

            customNamePanel.Controls.Add(MakeFillLabel("Nama Lokasi Kustom (opsional):", false), 0, 0);
            _txtCustomName = new TextBox();
            _txtCustomName.BackColor = _inputDark;
            _txtCustomName.ForeColor = _textPrimary;
            _txtCustomName.BorderStyle = BorderStyle.FixedSingle;
            _txtCustomName.Dock = DockStyle.Fill;
            _txtCustomName.Margin = _ui.Padding(0, 1, 0, 3);
            customNamePanel.Controls.Add(_txtCustomName, 0, 1);

            // Row 8: Lat / Lon / UTC
            TableLayoutPanel coordRow = new TableLayoutPanel();
            coordRow.Dock = DockStyle.Fill;
            coordRow.Margin = new Padding(0);
            coordRow.ColumnCount = 3;
            coordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            coordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            coordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            coordRow.RowCount = 2;
            coordRow.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(19)));
            coordRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grid.Controls.Add(coordRow, 0, 8);

            coordRow.Controls.Add(MakeFillLabel("Lintang (Lat):", false), 0, 0);
            coordRow.Controls.Add(MakeFillLabel("Bujur (Lon):", false), 1, 0);
            coordRow.Controls.Add(MakeFillLabel("UTC (Jam):", false), 2, 0);

            _numLat = MakeNumeric(-90m, 90m, 4, 0.01m);
            _numLat.Margin = _ui.Padding(0, 1, 8, 2);
            coordRow.Controls.Add(_numLat, 0, 1);

            _numLon = MakeNumeric(-180m, 180m, 4, 0.01m);
            _numLon.Margin = _ui.Padding(0, 1, 8, 2);
            coordRow.Controls.Add(_numLon, 1, 1);

            _numTz = MakeNumeric(-12m, 14m, 1, 0.5m);
            _numTz.Margin = _ui.Padding(0, 1, 0, 2);
            coordRow.Controls.Add(_numTz, 2, 1);

            grid.Controls.Add(MakeSeparator(), 0, 9);

            // Row 10: Method + Asr + Ihtiyat
            TableLayoutPanel calcGrid = new TableLayoutPanel();
            calcGrid.Dock = DockStyle.Fill;
            calcGrid.Margin = new Padding(0);
            calcGrid.ColumnCount = 2;
            calcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            calcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            calcGrid.RowCount = 4;
            calcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(20)));
            calcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(30)));
            calcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(22)));
            calcGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grid.Controls.Add(calcGrid, 0, 10);

            Label lblMethod = MakeFillLabel("Metode Perhitungan:", true);
            calcGrid.Controls.Add(lblMethod, 0, 0);
            calcGrid.SetColumnSpan(lblMethod, 2);

            _cmbMethod = new ComboBox();
            _cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMethod.BackColor = _inputDark;
            _cmbMethod.ForeColor = _textPrimary;
            _cmbMethod.FlatStyle = FlatStyle.Flat;
            _cmbMethod.Dock = DockStyle.Fill;
            _cmbMethod.Margin = _ui.Padding(0, 2, 0, 2);
            List<CalculationMethodOption> methods = PrayerTimeCalculator.GetMethodOptions();
            for (int i = 0; i < methods.Count; i++)
            {
                _cmbMethod.Items.Add(methods[i]);
            }
            calcGrid.Controls.Add(_cmbMethod, 0, 1);
            calcGrid.SetColumnSpan(_cmbMethod, 2);

            calcGrid.Controls.Add(MakeFillLabel("Mazhab Ashar:", true), 0, 2);
            calcGrid.Controls.Add(MakeFillLabel("Ihtiyat (menit):", true), 1, 2);

            _cmbAsr = new ComboBox();
            _cmbAsr.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAsr.BackColor = _inputDark;
            _cmbAsr.ForeColor = _textPrimary;
            _cmbAsr.FlatStyle = FlatStyle.Flat;
            _cmbAsr.Dock = DockStyle.Fill;
            _cmbAsr.Margin = _ui.Padding(0, 2, 10, 2);
            _cmbAsr.Items.Add("Syafi'i (Standar)");
            _cmbAsr.Items.Add("Hanafi");
            calcGrid.Controls.Add(_cmbAsr, 0, 3);

            _numIhtiyat = MakeNumeric(-10m, 15m, 0, 1m);
            _numIhtiyat.Margin = _ui.Padding(0, 2, 0, 2);
            calcGrid.Controls.Add(_numIhtiyat, 1, 3);
        }

        private void BuildAlarmTab(TabPage page)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.BackColor = _cardDark;
            grid.AutoScroll = true;
            grid.Padding = _ui.Padding(0, 0, 12, 6);
            grid.ColumnCount = 1;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.RowCount = 16;
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));  // 0: title
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(34)));  // 1: 5 checkboxes
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(38)));  // 2: pre-reminder
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(12)));  // 3: sep
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));  // 4: audio header
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));  // 5: radio built-in
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(28)));  // 6: radio custom
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(34)));  // 7: audio general
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(34)));  // 8: audio subuh
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(46)));  // 9: volume + test
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(32)));  // 10: popup checkbox
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(12)));  // 11: sep
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));  // 12: islamic reminders header
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(36)));  // 13: verse reminder + interval + test
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(36)));  // 14: category + theme filter
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(32)));  // 15: friday reminder
            page.Controls.Add(grid);

            grid.Controls.Add(MakeFillLabel("Aktifkan Alarm Untuk:", true), 0, 0);

            TableLayoutPanel chkRow = new TableLayoutPanel();
            chkRow.Dock = DockStyle.Fill;
            chkRow.Margin = new Padding(0);
            chkRow.ColumnCount = 5;
            for (int c = 0; c < 5; c++)
            {
                chkRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            }
            chkRow.RowCount = 1;
            chkRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            _chkSubuh = MakeCheckBox("Subuh");
            _chkDzuhur = MakeCheckBox("Dzuhur");
            _chkAshar = MakeCheckBox("Ashar");
            _chkMaghrib = MakeCheckBox("Maghrib");
            _chkIsya = MakeCheckBox("Isya");
            chkRow.Controls.Add(_chkSubuh, 0, 0);
            chkRow.Controls.Add(_chkDzuhur, 1, 0);
            chkRow.Controls.Add(_chkAshar, 2, 0);
            chkRow.Controls.Add(_chkMaghrib, 3, 0);
            chkRow.Controls.Add(_chkIsya, 4, 0);
            grid.Controls.Add(chkRow, 0, 1);

            TableLayoutPanel remindRow = new TableLayoutPanel();
            remindRow.Dock = DockStyle.Fill;
            remindRow.Margin = new Padding(0);
            remindRow.ColumnCount = 2;
            remindRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            remindRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            remindRow.RowCount = 1;
            remindRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            remindRow.Controls.Add(MakeFillLabel("Pengingat Sebelum Adzan:", false), 0, 0);

            _cmbPreReminder = new ComboBox();
            _cmbPreReminder.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbPreReminder.BackColor = _inputDark;
            _cmbPreReminder.ForeColor = _textPrimary;
            _cmbPreReminder.FlatStyle = FlatStyle.Flat;
            _cmbPreReminder.Dock = DockStyle.Fill;
            _cmbPreReminder.Margin = _ui.Padding(0, 6, 0, 4);
            _cmbPreReminder.Items.Add("Mati");
            _cmbPreReminder.Items.Add("5 menit sebelumnya");
            _cmbPreReminder.Items.Add("10 menit sebelumnya");
            _cmbPreReminder.Items.Add("15 menit sebelumnya");
            remindRow.Controls.Add(_cmbPreReminder, 1, 0);
            grid.Controls.Add(remindRow, 0, 2);

            grid.Controls.Add(MakeSeparator(), 0, 3);
            grid.Controls.Add(MakeFillLabel("Suara Alarm:", true), 0, 4);

            _radBuiltIn = new RadioButton();
            _radBuiltIn.Text = "Suara Takbir bawaan (default)";
            _radBuiltIn.ForeColor = _textPrimary;
            _radBuiltIn.Dock = DockStyle.Fill;
            _radBuiltIn.UseMnemonic = false;
            _radBuiltIn.CheckedChanged += delegate { UpdateAudioEnabledState(); };
            grid.Controls.Add(_radBuiltIn, 0, 5);

            _radCustomAudio = new RadioButton();
            _radCustomAudio.Text = "File audio adzan kustom (.mp3 / .wav / .wma)";
            _radCustomAudio.ForeColor = _textPrimary;
            _radCustomAudio.Dock = DockStyle.Fill;
            _radCustomAudio.UseMnemonic = false;
            _radCustomAudio.CheckedChanged += delegate { UpdateAudioEnabledState(); };
            grid.Controls.Add(_radCustomAudio, 0, 6);

            grid.Controls.Add(BuildFilePickerRow("Adzan Umum:", out _txtAudioPath, out _btnBrowseAudio), 0, 7);
            grid.Controls.Add(BuildFilePickerRow("Adzan Subuh:", out _txtSubuhAudioPath, out _btnBrowseSubuhAudio), 0, 8);

            // Volume + Test button row
            TableLayoutPanel volRow = new TableLayoutPanel();
            volRow.Dock = DockStyle.Fill;
            volRow.Margin = _ui.Padding(0, 6, 0, 0);
            volRow.ColumnCount = 4;
            volRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(64)));
            volRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            volRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(52)));
            volRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(102)));
            volRow.RowCount = 1;
            volRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            volRow.Controls.Add(MakeFillLabel("Volume:", false), 0, 0);

            _trkVolume = new TrackBar();
            _trkVolume.Minimum = 0;
            _trkVolume.Maximum = 100;
            _trkVolume.TickFrequency = 20;
            _trkVolume.BackColor = _cardDark;
            _trkVolume.Dock = DockStyle.Fill;
            _trkVolume.Margin = new Padding(0);
            _trkVolume.Scroll += delegate
            {
                _lblVolumeValue.Text = string.Format("{0}%", _trkVolume.Value);
            };
            volRow.Controls.Add(_trkVolume, 1, 0);

            _lblVolumeValue = MakeFillLabel("80%", true);
            _lblVolumeValue.TextAlign = ContentAlignment.MiddleCenter;
            volRow.Controls.Add(_lblVolumeValue, 2, 0);

            _btnTestSound = CreateStyledButton("Tes Suara", Color.FromArgb(2, 132, 199), Color.White);
            _btnTestSound.Font = _ui.CreateFont(8.5f, FontStyle.Bold);
            _btnTestSound.Margin = _ui.Padding(4, 5, 0, 5);
            _btnTestSound.Click += OnTestSoundClick;
            volRow.Controls.Add(_btnTestSound, 3, 0);
            grid.Controls.Add(volRow, 0, 9);

            _chkShowPopup = new CheckBox();
            _chkShowPopup.Text = "Tampilkan popup alarm di sudut kanan bawah layar";
            _chkShowPopup.ForeColor = _textPrimary;
            _chkShowPopup.Dock = DockStyle.Fill;
            _chkShowPopup.Margin = _ui.Padding(0, 2, 0, 0);
            _chkShowPopup.UseMnemonic = false;
            grid.Controls.Add(_chkShowPopup, 0, 10);

            grid.Controls.Add(MakeSeparator(), 0, 11);
            grid.Controls.Add(MakeFillLabel("Pengingat Islami Tambahan:", true), 0, 12);

            TableLayoutPanel verseRow = new TableLayoutPanel();
            verseRow.Dock = DockStyle.Fill;
            verseRow.Margin = new Padding(0);
            verseRow.ColumnCount = 3;
            verseRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            verseRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(112)));
            verseRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(86)));
            verseRow.RowCount = 1;
            verseRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            _chkVerseReminder = new CheckBox();
            _chkVerseReminder.Text = "Ayat / Hadits / Dzikir";
            _chkVerseReminder.ForeColor = _textPrimary;
            _chkVerseReminder.Dock = DockStyle.Fill;
            _chkVerseReminder.UseMnemonic = false;
            _chkVerseReminder.CheckedChanged += delegate
            {
                bool on = _chkVerseReminder.Checked;
                if (_cmbVerseInterval != null) _cmbVerseInterval.Enabled = on;
                if (_cmbReminderCategory != null) _cmbReminderCategory.Enabled = on;
                if (_cmbReminderTheme != null) _cmbReminderTheme.Enabled = on;
            };
            verseRow.Controls.Add(_chkVerseReminder, 0, 0);

            _cmbVerseInterval = new ComboBox();
            _cmbVerseInterval.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbVerseInterval.BackColor = _inputDark;
            _cmbVerseInterval.ForeColor = _textPrimary;
            _cmbVerseInterval.FlatStyle = FlatStyle.Flat;
            _cmbVerseInterval.Dock = DockStyle.Fill;
            _cmbVerseInterval.Margin = _ui.Padding(4, 5, 6, 4);
            _cmbVerseInterval.Items.Add("15 menit");
            _cmbVerseInterval.Items.Add("30 menit");
            _cmbVerseInterval.Items.Add("1 jam");
            _cmbVerseInterval.Items.Add("2 jam");
            verseRow.Controls.Add(_cmbVerseInterval, 1, 0);

            _btnTestVerse = CreateStyledButton("Tes", Color.FromArgb(5, 150, 105), Color.White);
            _btnTestVerse.Font = _ui.CreateFont(8.4f, FontStyle.Bold);
            _btnTestVerse.Margin = _ui.Padding(0, 4, 0, 4);
            _btnTestVerse.Click += delegate
            {
                string cat = _cmbReminderCategory.SelectedItem as string;
                string thm = _cmbReminderTheme.SelectedItem as string;
                VersePopupForm preview = new VersePopupForm(new ReminderDeck(null), cat, thm, _ui.Factor);
                preview.Show();
            };
            verseRow.Controls.Add(_btnTestVerse, 2, 0);
            grid.Controls.Add(verseRow, 0, 13);

            // Row 14: Category & Theme filters
            TableLayoutPanel filterRow = new TableLayoutPanel();
            filterRow.Dock = DockStyle.Fill;
            filterRow.Margin = new Padding(0);
            filterRow.ColumnCount = 4;
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(70)));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(50)));
            filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            filterRow.RowCount = 1;
            filterRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            filterRow.Controls.Add(MakeFillLabel("Kategori:", false), 0, 0);
            _cmbReminderCategory = new ComboBox();
            _cmbReminderCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbReminderCategory.BackColor = _inputDark;
            _cmbReminderCategory.ForeColor = _textPrimary;
            _cmbReminderCategory.FlatStyle = FlatStyle.Flat;
            _cmbReminderCategory.Dock = DockStyle.Fill;
            _cmbReminderCategory.Margin = _ui.Padding(0, 5, 10, 4);
            _cmbReminderCategory.Items.Add(ReminderCategories.All);
            _cmbReminderCategory.Items.Add(ReminderCategories.Ayat);
            _cmbReminderCategory.Items.Add(ReminderCategories.Hadits);
            _cmbReminderCategory.Items.Add(ReminderCategories.Dzikir);
            filterRow.Controls.Add(_cmbReminderCategory, 1, 0);

            filterRow.Controls.Add(MakeFillLabel("Tema:", false), 2, 0);
            _cmbReminderTheme = new ComboBox();
            _cmbReminderTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbReminderTheme.BackColor = _inputDark;
            _cmbReminderTheme.ForeColor = _textPrimary;
            _cmbReminderTheme.FlatStyle = FlatStyle.Flat;
            _cmbReminderTheme.Dock = DockStyle.Fill;
            _cmbReminderTheme.Margin = _ui.Padding(0, 5, 0, 4);
            _cmbReminderTheme.Items.Add(ReminderThemes.All);
            _cmbReminderTheme.Items.Add(ReminderThemes.Calm);
            _cmbReminderTheme.Items.Add(ReminderThemes.Gratitude);
            _cmbReminderTheme.Items.Add(ReminderThemes.Istighfar);
            _cmbReminderTheme.Items.Add(ReminderThemes.GoodDeeds);
            filterRow.Controls.Add(_cmbReminderTheme, 3, 0);
            grid.Controls.Add(filterRow, 0, 14);

            _chkFridayReminder = new CheckBox();
            _chkFridayReminder.Text = "Pengingat khusus Hari Jumat (30 menit sebelum Dzuhur)";
            _chkFridayReminder.ForeColor = _textPrimary;
            _chkFridayReminder.Dock = DockStyle.Fill;
            _chkFridayReminder.UseMnemonic = false;
            grid.Controls.Add(_chkFridayReminder, 0, 15);
        }

        private TableLayoutPanel BuildFilePickerRow(string labelText, out TextBox txtBox, out Button btnBrowse)
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = new Padding(0);
            row.ColumnCount = 3;
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(110)));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(78)));
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label lbl = MakeFillLabel(labelText, false);
            lbl.Padding = _ui.Padding(12, 0, 0, 0);
            row.Controls.Add(lbl, 0, 0);

            TextBox tb = new TextBox();
            tb.BackColor = _inputDark;
            tb.ForeColor = _textPrimary;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Dock = DockStyle.Fill;
            tb.Margin = _ui.Padding(0, 5, 6, 4);
            row.Controls.Add(tb, 1, 0);

            Button btn = CreateStyledButton("Pilih...", Color.FromArgb(224, 242, 254), _textPrimary);
            btn.FlatAppearance.BorderColor = Color.FromArgb(125, 211, 252);
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = _ui.CreateFont(8.5f, FontStyle.Regular);
            btn.Margin = _ui.Padding(0, 4, 0, 4);
            btn.Click += delegate { BrowseAudioFile(tb); };
            row.Controls.Add(btn, 2, 0);

            txtBox = tb;
            btnBrowse = btn;
            return row;
        }

        private void BuildSystemTab(TabPage page)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.BackColor = _cardDark;
            grid.ColumnCount = 1;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.RowCount = 7;
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(32)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(48)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(34)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(14)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(24)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(44)));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            page.Controls.Add(grid);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = "Jalankan otomatis saat Windows 11 menyala";
            _chkAutoStart.ForeColor = _textPrimary;
            _chkAutoStart.Font = _ui.CreateFont(9.5f, FontStyle.Regular);
            _chkAutoStart.Dock = DockStyle.Fill;
            _chkAutoStart.UseMnemonic = false;
            grid.Controls.Add(_chkAutoStart, 0, 0);

            Label lblAutoDesc = new Label();
            lblAutoDesc.Text = "Menambahkan entri startup di HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run dengan mode tersembunyi di System Tray (--minimized).";
            lblAutoDesc.ForeColor = _textMuted;
            lblAutoDesc.Font = _ui.CreateFont(8.2f, FontStyle.Regular);
            lblAutoDesc.Dock = DockStyle.Fill;
            lblAutoDesc.Padding = _ui.Padding(22, 0, 0, 0);
            lblAutoDesc.UseMnemonic = false;
            grid.Controls.Add(lblAutoDesc, 0, 1);

            _chkStartMinimized = new CheckBox();
            _chkStartMinimized.Text = "Mulai tersembunyi di System Tray saat dibuka";
            _chkStartMinimized.ForeColor = _textPrimary;
            _chkStartMinimized.Font = _ui.CreateFont(9.5f, FontStyle.Regular);
            _chkStartMinimized.Dock = DockStyle.Fill;
            _chkStartMinimized.UseMnemonic = false;
            grid.Controls.Add(_chkStartMinimized, 0, 2);

            grid.Controls.Add(MakeSeparator(), 0, 3);
            grid.Controls.Add(MakeFillLabel("Lokasi File Pengaturan:", true), 0, 4);

            Label lblPath = new Label();
            lblPath.Text = AppSettings.GetSettingsFilePath();
            lblPath.ForeColor = _textMuted;
            lblPath.Font = _ui.CreateFont(8.5f, FontStyle.Regular);
            lblPath.Dock = DockStyle.Fill;
            lblPath.UseMnemonic = false;
            grid.Controls.Add(lblPath, 0, 5);

            Label lblTip = new Label();
            lblTip.Text = "Tips: Jika kamu memindahkan AlarmSholat.exe ke folder lain, simpan ulang pengaturan agar lokasi startup otomatis diperbarui.";
            lblTip.ForeColor = _amber;
            lblTip.Font = _ui.CreateFont(8.3f, FontStyle.Regular);
            lblTip.Dock = DockStyle.Top;
            lblTip.Height = _ui.S(52);
            lblTip.Padding = _ui.Padding(0, 8, 0, 0);
            lblTip.UseMnemonic = false;
            grid.Controls.Add(lblTip, 0, 6);
        }

        private void LoadValuesIntoUI()
        {
            City activeCity = IndonesianCities.FindByName(_workingCopy.CityName);
            _selectedCityName = activeCity.Name;

            // Default to "Semua Provinsi" so user can immediately see/search all
            _cmbProvince.SelectedIndex = 0;
            RefreshCityList();

            _chkCustomCoords.Checked = _workingCopy.UseCustomCoordinates;
            _txtCustomName.Text = _workingCopy.CustomLocationName ?? "";
            _numLat.Value = (decimal)Math.Max(-90.0, Math.Min(90.0, _workingCopy.CustomLatitude));
            _numLon.Value = (decimal)Math.Max(-180.0, Math.Min(180.0, _workingCopy.CustomLongitude));
            _numTz.Value = (decimal)Math.Max(-12.0, Math.Min(14.0, _workingCopy.CustomTimezone));

            int methodIndex = 0;
            for (int i = 0; i < _cmbMethod.Items.Count; i++)
            {
                CalculationMethodOption opt = _cmbMethod.Items[i] as CalculationMethodOption;
                if (opt != null && string.Equals(opt.Key, _workingCopy.CalculationMethod, StringComparison.OrdinalIgnoreCase))
                {
                    methodIndex = i;
                    break;
                }
            }
            if (_cmbMethod.Items.Count > 0) _cmbMethod.SelectedIndex = methodIndex;

            _cmbAsr.SelectedIndex = string.Equals(_workingCopy.AsrMethod, "Hanafi", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            _numIhtiyat.Value = _workingCopy.IhtiyatMinutes;

            _chkSubuh.Checked = _workingCopy.AlarmSubuh;
            _chkDzuhur.Checked = _workingCopy.AlarmDzuhur;
            _chkAshar.Checked = _workingCopy.AlarmAshar;
            _chkMaghrib.Checked = _workingCopy.AlarmMaghrib;
            _chkIsya.Checked = _workingCopy.AlarmIsya;

            switch (_workingCopy.PreReminderMinutes)
            {
                case 5: _cmbPreReminder.SelectedIndex = 1; break;
                case 10: _cmbPreReminder.SelectedIndex = 2; break;
                case 15: _cmbPreReminder.SelectedIndex = 3; break;
                default: _cmbPreReminder.SelectedIndex = 0; break;
            }

            _radCustomAudio.Checked = _workingCopy.UseCustomAudio;
            _radBuiltIn.Checked = !_workingCopy.UseCustomAudio;
            _txtAudioPath.Text = _workingCopy.CustomAudioPath ?? "";
            _txtSubuhAudioPath.Text = _workingCopy.CustomSubuhAudioPath ?? "";
            _trkVolume.Value = Math.Max(0, Math.Min(100, _workingCopy.Volume));
            _lblVolumeValue.Text = string.Format("{0}%", _trkVolume.Value);
            _chkShowPopup.Checked = _workingCopy.ShowPopupOnAlarm;
            _chkVerseReminder.Checked = _workingCopy.EnableVerseReminder;
            switch (_workingCopy.VerseIntervalMinutes)
            {
                case 15: _cmbVerseInterval.SelectedIndex = 0; break;
                case 60: _cmbVerseInterval.SelectedIndex = 2; break;
                case 120: _cmbVerseInterval.SelectedIndex = 3; break;
                default: _cmbVerseInterval.SelectedIndex = 1; break;
            }
            _cmbVerseInterval.Enabled = _chkVerseReminder.Checked;
            SelectComboItem(_cmbReminderCategory, _workingCopy.ReminderCategoryFilter);
            SelectComboItem(_cmbReminderTheme, _workingCopy.ReminderThemeFilter);
            _cmbReminderCategory.Enabled = _chkVerseReminder.Checked;
            _cmbReminderTheme.Enabled = _chkVerseReminder.Checked;
            _chkFridayReminder.Checked = _workingCopy.EnableFridayReminder;

            _chkAutoStart.Checked = _workingCopy.AutoStartWindows;
            _chkStartMinimized.Checked = _workingCopy.StartMinimized;

            UpdateCoordEnabledState();
            UpdateAudioEnabledState();
        }

        private void RefreshCityList()
        {
            string province = _cmbProvince.SelectedItem as string;
            string keyword = _txtSearchCity.Text;
            List<City> filtered = IndonesianCities.Search(province, keyword);

            _suppressListSelection = true;
            try
            {
                _lstCities.BeginUpdate();
                _lstCities.Items.Clear();
                int selectedIdx = -1;
                for (int i = 0; i < filtered.Count; i++)
                {
                    _lstCities.Items.Add(filtered[i]);
                    if (selectedIdx < 0 && string.Equals(filtered[i].Name, _selectedCityName, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIdx = i;
                    }
                }
                if (selectedIdx >= 0)
                {
                    _lstCities.SelectedIndex = selectedIdx;
                }
                else if (_lstCities.Items.Count > 0)
                {
                    _lstCities.SelectedIndex = 0;
                    City first = _lstCities.SelectedItem as City;
                    if (first != null && string.IsNullOrEmpty(keyword))
                    {
                        // keep current selected city name only when browsing
                    }
                }
            }
            finally
            {
                _lstCities.EndUpdate();
                _suppressListSelection = false;
            }

            UpdateSelectedCityInfo();
        }

        private void OnCityListSelectionChanged(object sender, EventArgs e)
        {
            if (_suppressListSelection) return;
            City c = _lstCities.SelectedItem as City;
            if (c != null)
            {
                _selectedCityName = c.Name;
                if (_chkCustomCoords.Checked)
                {
                    _chkCustomCoords.Checked = false;
                }
            }
            UpdateSelectedCityInfo();
        }

        private void UpdateSelectedCityInfo()
        {
            City c = _lstCities.SelectedItem as City;
            if (c == null)
            {
                _lblSelectedCityInfo.Text = "Tidak ada lokasi yang cocok. Coba 'Cari Online' di bawah.";
                _lblSelectedCityInfo.ForeColor = _amber;
                return;
            }

            _lblSelectedCityInfo.Text = string.Format(
                "Terpilih: {0} ({1:F4}, {2:F4} \u2022 UTC+{3})",
                c.Name, c.Latitude, c.Longitude, (int)c.TimezoneOffset);
            _lblSelectedCityInfo.ForeColor = _emeraldLight;
        }

        private void OnSearchOnlineClick(object sender, EventArgs e)
        {
            string query = _txtOnlineQuery.Text.Trim();
            if (query.Length < 2)
            {
                _lblOnlineStatus.Text = "Ketik minimal 2 huruf nama kecamatan/desa/kota.";
                _lblOnlineStatus.ForeColor = _amber;
                return;
            }

            _btnSearchOnline.Enabled = false;
            _lblOnlineStatus.Text = "Mencari koordinat online...";
            _lblOnlineStatus.ForeColor = _textMuted;

            ThreadPool.QueueUserWorkItem(delegate
            {
                List<LocationSearchResult> results = null;
                string errorMsg = null;
                try
                {
                    results = LocationSearchService.SearchIndonesia(query);
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                }

                if (IsDisposed) return;
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (IsDisposed) return;
                        _btnSearchOnline.Enabled = true;

                        if (errorMsg != null)
                        {
                            _lblOnlineStatus.Text = "Gagal mencari online (cek koneksi internet).";
                            _lblOnlineStatus.ForeColor = _amber;
                            return;
                        }

                        if (results == null || results.Count == 0)
                        {
                            _lblOnlineStatus.Text = "Lokasi tidak ditemukan. Coba kata kunci lain.";
                            _lblOnlineStatus.ForeColor = _amber;
                            return;
                        }

                        LocationSearchResult chosen = results[0];
                        if (results.Count > 1)
                        {
                            chosen = PickOnlineResultDialog(results);
                            if (chosen == null)
                            {
                                _lblOnlineStatus.Text = "Pemilihan lokasi online dibatalkan.";
                                _lblOnlineStatus.ForeColor = _textMuted;
                                return;
                            }
                        }

                        _chkCustomCoords.Checked = true;
                        _txtCustomName.Text = chosen.ShortName;
                        _numLat.Value = (decimal)Math.Max(-90.0, Math.Min(90.0, chosen.Latitude));
                        _numLon.Value = (decimal)Math.Max(-180.0, Math.Min(180.0, chosen.Longitude));
                        _numTz.Value = (decimal)chosen.TimezoneOffset;
                        _lblOnlineStatus.Text = string.Format("Dipilih: {0} ({1:F4}, {2:F4})", chosen.ShortName, chosen.Latitude, chosen.Longitude);
                        _lblOnlineStatus.ForeColor = _emeraldLight;
                    }));
                }
                catch { }
            });
        }

        private LocationSearchResult PickOnlineResultDialog(List<LocationSearchResult> results)
        {
            using (Form picker = new Form())
            {
                picker.Text = "Pilih Hasil Pencarian Lokasi";
                picker.FormBorderStyle = FormBorderStyle.FixedDialog;
                picker.StartPosition = FormStartPosition.CenterParent;
                picker.MaximizeBox = false;
                picker.MinimizeBox = false;
                picker.BackColor = _bgDark;
                picker.ForeColor = _textPrimary;
                picker.Font = _ui.CreateFont(9f, FontStyle.Regular);
                picker.ClientSize = _ui.Size(460, 260);
                DwmHelper.ApplyWindows11LightSkyStyle(picker.Handle, Color.FromArgb(72, 146, 202), Color.White);

                TableLayoutPanel p = new TableLayoutPanel();
                p.Dock = DockStyle.Fill;
                p.Padding = _ui.Padding(12);
                p.ColumnCount = 1;
                p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                p.RowCount = 2;
                p.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                p.RowStyles.Add(new RowStyle(SizeType.Absolute, _ui.S(42)));
                picker.Controls.Add(p);

                ListBox lb = new ListBox();
                lb.Dock = DockStyle.Fill;
                lb.BackColor = _inputDark;
                lb.ForeColor = _textPrimary;
                lb.BorderStyle = BorderStyle.FixedSingle;
                lb.IntegralHeight = false;
                for (int i = 0; i < results.Count; i++)
                {
                    lb.Items.Add(results[i].DisplayName);
                }
                if (lb.Items.Count > 0) lb.SelectedIndex = 0;
                lb.DoubleClick += delegate { picker.DialogResult = DialogResult.OK; picker.Close(); };
                p.Controls.Add(lb, 0, 0);

                TableLayoutPanel btns = new TableLayoutPanel();
                btns.Dock = DockStyle.Fill;
                btns.Margin = _ui.Padding(0, 6, 0, 0);
                btns.ColumnCount = 3;
                btns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                btns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(110)));
                btns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ui.S(92)));
                btns.RowCount = 1;
                btns.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                p.Controls.Add(btns, 0, 1);

                Button ok = CreateStyledButton("Pilih", _emerald, Color.White);
                ok.Margin = _ui.Padding(0, 2, 6, 2);
                ok.DialogResult = DialogResult.OK;
                btns.Controls.Add(ok, 1, 0);

                Button cancel = CreateStyledButton("Batal", _cardDark, _textPrimary);
                cancel.Margin = _ui.Padding(0, 2, 0, 2);
                cancel.DialogResult = DialogResult.Cancel;
                btns.Controls.Add(cancel, 2, 0);

                picker.AcceptButton = ok;
                picker.CancelButton = cancel;

                if (picker.ShowDialog(this) == DialogResult.OK && lb.SelectedIndex >= 0 && lb.SelectedIndex < results.Count)
                {
                    return results[lb.SelectedIndex];
                }
                return null;
            }
        }

        private void ApplyUIToSettings(AppSettings target)
        {
            City selectedCity = _lstCities.SelectedItem as City;
            if (selectedCity != null)
            {
                target.CityName = selectedCity.Name;
            }
            else if (!string.IsNullOrEmpty(_selectedCityName))
            {
                target.CityName = _selectedCityName;
            }

            target.UseCustomCoordinates = _chkCustomCoords.Checked;
            target.CustomLocationName = _txtCustomName.Text.Trim();
            target.CustomLatitude = (double)_numLat.Value;
            target.CustomLongitude = (double)_numLon.Value;
            target.CustomTimezone = (double)_numTz.Value;

            CalculationMethodOption opt = _cmbMethod.SelectedItem as CalculationMethodOption;
            if (opt != null) target.CalculationMethod = opt.Key;

            target.AsrMethod = _cmbAsr.SelectedIndex == 1 ? "Hanafi" : "Syafii";
            target.IhtiyatMinutes = (int)_numIhtiyat.Value;

            target.AlarmSubuh = _chkSubuh.Checked;
            target.AlarmDzuhur = _chkDzuhur.Checked;
            target.AlarmAshar = _chkAshar.Checked;
            target.AlarmMaghrib = _chkMaghrib.Checked;
            target.AlarmIsya = _chkIsya.Checked;

            switch (_cmbPreReminder.SelectedIndex)
            {
                case 1: target.PreReminderMinutes = 5; break;
                case 2: target.PreReminderMinutes = 10; break;
                case 3: target.PreReminderMinutes = 15; break;
                default: target.PreReminderMinutes = 0; break;
            }

            target.UseCustomAudio = _radCustomAudio.Checked;
            target.CustomAudioPath = _txtAudioPath.Text.Trim();
            target.CustomSubuhAudioPath = _txtSubuhAudioPath.Text.Trim();
            target.Volume = _trkVolume.Value;
            target.ShowPopupOnAlarm = _chkShowPopup.Checked;
            target.EnableVerseReminder = _chkVerseReminder.Checked;
            switch (_cmbVerseInterval.SelectedIndex)
            {
                case 0: target.VerseIntervalMinutes = 15; break;
                case 2: target.VerseIntervalMinutes = 60; break;
                case 3: target.VerseIntervalMinutes = 120; break;
                default: target.VerseIntervalMinutes = 30; break;
            }
            target.EnableFridayReminder = _chkFridayReminder.Checked;
            target.ReminderCategoryFilter = _cmbReminderCategory.SelectedItem as string ?? ReminderCategories.All;
            target.ReminderThemeFilter = _cmbReminderTheme.SelectedItem as string ?? ReminderThemes.All;
            target.VerseSettingsInitialized = true;

            target.AutoStartWindows = _chkAutoStart.Checked;
            target.StartMinimized = _chkStartMinimized.Checked;
        }

        private void UpdateCoordEnabledState()
        {
            bool custom = _chkCustomCoords.Checked;
            _txtCustomName.Enabled = custom;
            _numLat.Enabled = custom;
            _numLon.Enabled = custom;
            _numTz.Enabled = custom;
        }

        private void UpdateAudioEnabledState()
        {
            bool custom = _radCustomAudio.Checked;
            _txtAudioPath.Enabled = custom;
            _btnBrowseAudio.Enabled = custom;
            _txtSubuhAudioPath.Enabled = custom;
            _btnBrowseSubuhAudio.Enabled = custom;
        }

        private void BrowseAudioFile(TextBox targetBox)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Pilih File Audio Adzan";
                dlg.Filter = "File Audio (*.mp3;*.wav;*.wma)|*.mp3;*.wav;*.wma|Semua File (*.*)|*.*";
                if (!string.IsNullOrEmpty(targetBox.Text) && File.Exists(targetBox.Text))
                {
                    dlg.InitialDirectory = Path.GetDirectoryName(targetBox.Text);
                }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    targetBox.Text = dlg.FileName;
                }
            }
        }

        private void OnTestSoundClick(object sender, EventArgs e)
        {
            if (_audioService == null) return;
            if (_audioService.IsPlaying())
            {
                _audioService.Stop();
                return;
            }

            AppSettings preview = _workingCopy.Clone();
            ApplyUIToSettings(preview);
            _audioService.PlayTest(preview);
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            if (_radCustomAudio.Checked)
            {
                string p = _txtAudioPath.Text.Trim();
                if (!string.IsNullOrEmpty(p) && !File.Exists(p))
                {
                    MessageBox.Show(this, "File audio adzan umum tidak ditemukan:\n" + p, "Periksa File Audio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string ps = _txtSubuhAudioPath.Text.Trim();
                if (!string.IsNullOrEmpty(ps) && !File.Exists(ps))
                {
                    MessageBox.Show(this, "File audio adzan Subuh tidak ditemukan:\n" + ps, "Periksa File Audio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (_audioService != null)
            {
                _audioService.Stop();
            }

            ApplyUIToSettings(_workingCopy);
            _workingCopy.Save();
            AppSettings.ApplyAutoStartRegistry(_workingCopy.AutoStartWindows);

            DialogResult = DialogResult.OK;
            Close();
        }

        private static void SelectComboItem(ComboBox cmb, string value)
        {
            if (cmb == null || cmb.Items.Count == 0) return;
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                if (string.Equals(cmb.Items[i] as string, value, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
            cmb.SelectedIndex = 0;
        }

        private Label MakeFillLabel(string text, bool bold)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.ForeColor = bold ? _textPrimary : _textMuted;
            lbl.Font = _ui.CreateFont(8.8f, bold ? FontStyle.Bold : FontStyle.Regular);
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Margin = new Padding(0);
            lbl.UseMnemonic = false;
            return lbl;
        }

        private Panel MakeSeparator()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.Margin = _ui.Padding(0, 4, 0, 4);
            p.BackColor = _borderSlate;
            p.MaximumSize = new Size(0, 1);
            return p;
        }

        private CheckBox MakeCheckBox(string text)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.ForeColor = _textPrimary;
            chk.Dock = DockStyle.Fill;
            chk.Margin = new Padding(0);
            chk.UseMnemonic = false;
            return chk;
        }

        private NumericUpDown MakeNumeric(decimal min, decimal max, int decimals, decimal increment)
        {
            NumericUpDown num = new NumericUpDown();
            num.BackColor = _inputDark;
            num.ForeColor = _textPrimary;
            num.Minimum = min;
            num.Maximum = max;
            num.DecimalPlaces = decimals;
            num.Increment = increment;
            num.Dock = DockStyle.Fill;
            return num;
        }

        private Button CreateStyledButton(string text, Color back, Color fore)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.BackColor = back;
            btn.ForeColor = fore;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.UseMnemonic = false;
            return btn;
        }
    }
}
