using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AlarmSholat.Models
{
    [DataContract]
    public class AppSettings
    {
        private const string AutoStartRunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AutoStartValueName = "AlarmSholat";

        [DataMember] public string CityName { get; set; }
        [DataMember] public bool UseCustomCoordinates { get; set; }
        [DataMember] public string CustomLocationName { get; set; }
        [DataMember] public double CustomLatitude { get; set; }
        [DataMember] public double CustomLongitude { get; set; }
        [DataMember] public double CustomTimezone { get; set; }

        [DataMember] public string CalculationMethod { get; set; }
        [DataMember] public string AsrMethod { get; set; }
        [DataMember] public int IhtiyatMinutes { get; set; }

        [DataMember] public bool AlarmSubuh { get; set; }
        [DataMember] public bool AlarmDzuhur { get; set; }
        [DataMember] public bool AlarmAshar { get; set; }
        [DataMember] public bool AlarmMaghrib { get; set; }
        [DataMember] public bool AlarmIsya { get; set; }

        [DataMember] public int PreReminderMinutes { get; set; }

        [DataMember] public bool UseCustomAudio { get; set; }
        [DataMember] public string CustomAudioPath { get; set; }
        [DataMember] public string CustomSubuhAudioPath { get; set; }
        [DataMember] public int Volume { get; set; }

        [DataMember] public bool ShowPopupOnAlarm { get; set; }
        [DataMember] public bool StartMinimized { get; set; }
        [DataMember] public bool AutoStartWindows { get; set; }
        [DataMember] public bool StartupInitialized { get; set; }

        [DataMember] public bool EnableVerseReminder { get; set; }
        [DataMember] public int VerseIntervalMinutes { get; set; }
        [DataMember] public bool EnableFridayReminder { get; set; }
        [DataMember] public bool VerseSettingsInitialized { get; set; }
        [DataMember] public string ReminderCategoryFilter { get; set; }
        [DataMember] public string ReminderThemeFilter { get; set; }

        public AppSettings()
        {
            CityName = "Jakarta";
            UseCustomCoordinates = false;
            CustomLocationName = "";
            CustomLatitude = -6.2088;
            CustomLongitude = 106.8456;
            CustomTimezone = 7.0;

            CalculationMethod = "Kemenag";
            AsrMethod = "Syafii";
            IhtiyatMinutes = 2;

            AlarmSubuh = true;
            AlarmDzuhur = true;
            AlarmAshar = true;
            AlarmMaghrib = true;
            AlarmIsya = true;

            PreReminderMinutes = 5;

            UseCustomAudio = false;
            CustomAudioPath = "";
            CustomSubuhAudioPath = "";
            Volume = 80;

            ShowPopupOnAlarm = true;
            StartMinimized = false;
            AutoStartWindows = true;
            StartupInitialized = false;

            EnableVerseReminder = true;
            VerseIntervalMinutes = 30;
            EnableFridayReminder = true;
            VerseSettingsInitialized = true;
            ReminderCategoryFilter = "Semua";
            ReminderThemeFilter = "Semua";
        }

        public static string GetSettingsFilePath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "AlarmSholat");
            return Path.Combine(dir, "settings.json");
        }

        public static AppSettings Load()
        {
            return LoadFromPath(GetSettingsFilePath());
        }

        public static AppSettings LoadFromPath(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new AppSettings();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(AppSettings));
                    AppSettings loaded = serializer.ReadObject(fs) as AppSettings;
                    if (loaded == null)
                    {
                        return new AppSettings();
                    }
                    loaded.Normalize();
                    return loaded;
                }
            }
            catch
            {
                return new AppSettings();
            }
        }

        public void Save()
        {
            SaveToPath(GetSettingsFilePath());
        }

        public void SaveToPath(string filePath)
        {
            Normalize();
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(AppSettings));
                serializer.WriteObject(fs, this);
            }
        }

        public void Normalize()
        {
            if (string.IsNullOrEmpty(CityName)) CityName = "Jakarta";
            if (CustomLocationName == null) CustomLocationName = "";
            if (string.IsNullOrEmpty(CalculationMethod)) CalculationMethod = "Kemenag";
            if (string.IsNullOrEmpty(AsrMethod)) AsrMethod = "Syafii";
            if (CustomAudioPath == null) CustomAudioPath = "";
            if (CustomSubuhAudioPath == null) CustomSubuhAudioPath = "";
            if (Volume < 0) Volume = 0;
            if (Volume > 100) Volume = 100;
            if (IhtiyatMinutes < -10) IhtiyatMinutes = -10;
            if (IhtiyatMinutes > 15) IhtiyatMinutes = 15;
            if (PreReminderMinutes != 0 && PreReminderMinutes != 5 && PreReminderMinutes != 10 && PreReminderMinutes != 15)
            {
                PreReminderMinutes = 5;
            }
            if (!VerseSettingsInitialized)
            {
                // One-time migration for existing settings.json files without verse/Friday keys
                EnableVerseReminder = true;
                VerseIntervalMinutes = 30;
                EnableFridayReminder = true;
                VerseSettingsInitialized = true;
            }
            if (VerseIntervalMinutes != 15 && VerseIntervalMinutes != 30 && VerseIntervalMinutes != 60 && VerseIntervalMinutes != 120)
            {
                VerseIntervalMinutes = 30;
            }
            ReminderCategoryFilter = ReminderCategories.Normalize(ReminderCategoryFilter);
            ReminderThemeFilter = ReminderThemes.Normalize(ReminderThemeFilter);
            if (CustomLatitude < -90.0) CustomLatitude = -90.0;
            if (CustomLatitude > 90.0) CustomLatitude = 90.0;
            if (CustomLongitude < -180.0) CustomLongitude = -180.0;
            if (CustomLongitude > 180.0) CustomLongitude = 180.0;
            if (CustomTimezone < -12.0) CustomTimezone = -12.0;
            if (CustomTimezone > 14.0) CustomTimezone = 14.0;
        }

        public AppSettings Clone()
        {
            AppSettings copy = new AppSettings();
            copy.CityName = this.CityName;
            copy.UseCustomCoordinates = this.UseCustomCoordinates;
            copy.CustomLocationName = this.CustomLocationName;
            copy.CustomLatitude = this.CustomLatitude;
            copy.CustomLongitude = this.CustomLongitude;
            copy.CustomTimezone = this.CustomTimezone;
            copy.CalculationMethod = this.CalculationMethod;
            copy.AsrMethod = this.AsrMethod;
            copy.IhtiyatMinutes = this.IhtiyatMinutes;
            copy.AlarmSubuh = this.AlarmSubuh;
            copy.AlarmDzuhur = this.AlarmDzuhur;
            copy.AlarmAshar = this.AlarmAshar;
            copy.AlarmMaghrib = this.AlarmMaghrib;
            copy.AlarmIsya = this.AlarmIsya;
            copy.PreReminderMinutes = this.PreReminderMinutes;
            copy.UseCustomAudio = this.UseCustomAudio;
            copy.CustomAudioPath = this.CustomAudioPath;
            copy.CustomSubuhAudioPath = this.CustomSubuhAudioPath;
            copy.Volume = this.Volume;
            copy.ShowPopupOnAlarm = this.ShowPopupOnAlarm;
            copy.StartMinimized = this.StartMinimized;
            copy.AutoStartWindows = this.AutoStartWindows;
            copy.StartupInitialized = this.StartupInitialized;
            copy.EnableVerseReminder = this.EnableVerseReminder;
            copy.VerseIntervalMinutes = this.VerseIntervalMinutes;
            copy.EnableFridayReminder = this.EnableFridayReminder;
            copy.VerseSettingsInitialized = this.VerseSettingsInitialized;
            copy.ReminderCategoryFilter = this.ReminderCategoryFilter;
            copy.ReminderThemeFilter = this.ReminderThemeFilter;
            return copy;
        }

        public void GetActiveCoordinates(out double lat, out double lon, out double tz, out string label)
        {
            if (UseCustomCoordinates)
            {
                lat = CustomLatitude;
                lon = CustomLongitude;
                tz = CustomTimezone;
                if (!string.IsNullOrEmpty(CustomLocationName))
                {
                    label = CustomLocationName.Trim();
                }
                else
                {
                    label = string.Format("Kustom ({0:F2}, {1:F2})", lat, lon);
                }
                return;
            }

            City city = IndonesianCities.FindByName(CityName);
            lat = city.Latitude;
            lon = city.Longitude;
            tz = city.TimezoneOffset;
            label = city.Name;
        }

        public string GetActiveDisplayLocation()
        {
            if (UseCustomCoordinates)
            {
                if (!string.IsNullOrEmpty(CustomLocationName))
                {
                    return CustomLocationName.Trim();
                }
                return string.Format("Koordinat Kustom ({0:F2}, {1:F2})", CustomLatitude, CustomLongitude);
            }

            City city = IndonesianCities.FindByName(CityName);
            if (string.Equals(city.Name, city.Province, StringComparison.OrdinalIgnoreCase))
            {
                return city.Name;
            }
            return string.Format("{0}, {1}", city.Name, city.Province);
        }

        public bool IsAlarmEnabled(string prayerName)
        {
            switch (prayerName)
            {
                case "Subuh": return AlarmSubuh;
                case "Dzuhur": return AlarmDzuhur;
                case "Ashar": return AlarmAshar;
                case "Maghrib": return AlarmMaghrib;
                case "Isya": return AlarmIsya;
                default: return false;
            }
        }

        public void SetAlarmEnabled(string prayerName, bool enabled)
        {
            switch (prayerName)
            {
                case "Subuh": AlarmSubuh = enabled; break;
                case "Dzuhur": AlarmDzuhur = enabled; break;
                case "Ashar": AlarmAshar = enabled; break;
                case "Maghrib": AlarmMaghrib = enabled; break;
                case "Isya": AlarmIsya = enabled; break;
            }
        }

        public static bool ApplyAutoStartRegistry(bool enable)
        {
            return ApplyAutoStartRegistryForPath(enable, Application.ExecutablePath);
        }

        public static bool ApplyAutoStartRegistryForPath(bool enable, string exePath)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AutoStartRunKeyPath, true))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    if (enable)
                    {
                        string command = string.Format("\"{0}\" --minimized", exePath);
                        key.SetValue(AutoStartValueName, command);
                    }
                    else
                    {
                        if (key.GetValue(AutoStartValueName) != null)
                        {
                            key.DeleteValue(AutoStartValueName, false);
                        }
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
