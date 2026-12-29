using System;
using System.Collections.Generic;
using System.Globalization;

namespace AlarmSholat.Services
{
    public class PrayerEntry
    {
        public string Name { get; set; }
        public TimeSpan Time { get; set; }
        public bool IsObligatory { get; set; }

        public PrayerEntry(string name, TimeSpan time, bool isObligatory)
        {
            Name = name;
            Time = time;
            IsObligatory = isObligatory;
        }
    }

    public class NextPrayerInfo
    {
        public string Name { get; set; }
        public DateTime Time { get; set; }
        public TimeSpan Remaining { get; set; }
        public bool IsTomorrow { get; set; }
    }

    public class PrayerSchedule
    {
        public DateTime Date { get; set; }
        public TimeSpan Imsak { get; set; }
        public TimeSpan Subuh { get; set; }
        public TimeSpan Terbit { get; set; }
        public TimeSpan Dhuha { get; set; }
        public TimeSpan Dzuhur { get; set; }
        public TimeSpan Ashar { get; set; }
        public TimeSpan Maghrib { get; set; }
        public TimeSpan Isya { get; set; }

        public List<PrayerEntry> GetObligatoryEntries()
        {
            List<PrayerEntry> list = new List<PrayerEntry>();
            list.Add(new PrayerEntry("Subuh", Subuh, true));
            list.Add(new PrayerEntry("Dzuhur", Dzuhur, true));
            list.Add(new PrayerEntry("Ashar", Ashar, true));
            list.Add(new PrayerEntry("Maghrib", Maghrib, true));
            list.Add(new PrayerEntry("Isya", Isya, true));
            return list;
        }

        public NextPrayerInfo GetNextPrayer(DateTime now)
        {
            List<PrayerEntry> list = GetObligatoryEntries();
            DateTime baseDate = Date.Date;

            for (int i = 0; i < list.Count; i++)
            {
                DateTime prayerDateTime = baseDate.Add(list[i].Time);
                if (prayerDateTime > now)
                {
                    NextPrayerInfo info = new NextPrayerInfo();
                    info.Name = list[i].Name;
                    info.Time = prayerDateTime;
                    info.Remaining = prayerDateTime - now;
                    info.IsTomorrow = false;
                    return info;
                }
            }

            // All today's prayers passed; next is tomorrow's Subuh (approx same time)
            DateTime tomorrowSubuh = baseDate.AddDays(1).Add(Subuh);
            NextPrayerInfo next = new NextPrayerInfo();
            next.Name = "Subuh";
            next.Time = tomorrowSubuh;
            next.Remaining = tomorrowSubuh - now;
            if (next.Remaining < TimeSpan.Zero)
            {
                next.Remaining = TimeSpan.Zero;
            }
            next.IsTomorrow = true;
            return next;
        }

        public static string FormatTooltip(string nextName, DateTime nextTime, TimeSpan remaining, string cityLabel)
        {
            string remText;
            if (remaining.TotalHours >= 1.0)
            {
                remText = string.Format("{0}j {1:D2}m", (int)remaining.TotalHours, remaining.Minutes);
            }
            else
            {
                remText = string.Format("{0}m {1:D2}d", Math.Max(0, (int)remaining.TotalMinutes), Math.Max(0, remaining.Seconds));
            }

            string text = string.Format("{0} {1:HH\\:mm} ({2}) - {3}", nextName, nextTime, remText, cityLabel);
            if (text.Length > 63)
            {
                text = text.Substring(0, 60) + "...";
            }
            return text;
        }
    }

    public class CalculationMethodOption
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }

        public CalculationMethodOption(string key, string displayName)
        {
            Key = key;
            DisplayName = displayName;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public static class PrayerTimeCalculator
    {
        private class MethodParams
        {
            public double FajrAngle;
            public double IshaValue;
            public bool IshaIsMinutes;

            public MethodParams(double fajrAngle, double ishaValue, bool ishaIsMinutes)
            {
                FajrAngle = fajrAngle;
                IshaValue = ishaValue;
                IshaIsMinutes = ishaIsMinutes;
            }
        }

        private class SunPos
        {
            public double Declination;
            public double Equation;
        }

        private static readonly string[] IndonesianDays = new string[]
        {
            "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu"
        };

        private static readonly string[] IndonesianMonths = new string[]
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static readonly string[] HijriMonths = new string[]
        {
            "Muharram", "Safar", "Rabiul Awal", "Rabiul Akhir",
            "Jumadil Awal", "Jumadil Akhir", "Rajab", "Syaban",
            "Ramadan", "Syawal", "Zulkaidah", "Zulhijjah"
        };

        public static List<CalculationMethodOption> GetMethodOptions()
        {
            List<CalculationMethodOption> list = new List<CalculationMethodOption>();
            list.Add(new CalculationMethodOption("Kemenag", "Kemenag RI (20° / 18°)"));
            list.Add(new CalculationMethodOption("MUIS", "MUIS Singapura (20° / 18°)"));
            list.Add(new CalculationMethodOption("JAKIM", "JAKIM Malaysia (20° / 18°)"));
            list.Add(new CalculationMethodOption("MWL", "Muslim World League (18° / 17°)"));
            list.Add(new CalculationMethodOption("UmmAlQura", "Umm al-Qura Makkah (18.5° / 90 mnt)"));
            list.Add(new CalculationMethodOption("ISNA", "ISNA Amerika Utara (15° / 15°)"));
            list.Add(new CalculationMethodOption("Egyptian", "Egyptian Authority (19.5° / 17.5°)"));
            return list;
        }

        public static string GetMethodShortName(string key)
        {
            switch (key)
            {
                case "Kemenag": return "Kemenag RI";
                case "MUIS": return "MUIS";
                case "JAKIM": return "JAKIM";
                case "MWL": return "MWL";
                case "UmmAlQura": return "Umm al-Qura";
                case "ISNA": return "ISNA";
                case "Egyptian": return "Mesir";
                default: return "Kemenag RI";
            }
        }

        private static MethodParams GetMethodParams(string method)
        {
            switch (method)
            {
                case "Kemenag":
                case "MUIS":
                case "JAKIM":
                    return new MethodParams(20.0, 18.0, false);
                case "MWL":
                    return new MethodParams(18.0, 17.0, false);
                case "UmmAlQura":
                    return new MethodParams(18.5, 90.0, true);
                case "ISNA":
                    return new MethodParams(15.0, 15.0, false);
                case "Egyptian":
                    return new MethodParams(19.5, 17.5, false);
                default:
                    return new MethodParams(20.0, 18.0, false);
            }
        }

        public static PrayerSchedule Calculate(
            DateTime date,
            double latitude,
            double longitude,
            double timezoneOffset,
            string method,
            string asrMethod,
            int ihtiyatMinutes)
        {
            MethodParams mp = GetMethodParams(method);
            double asrFactor = string.Equals(asrMethod, "Hanafi", StringComparison.OrdinalIgnoreCase) ? 2.0 : 1.0;

            double jDate = ToJulianDate(date.Year, date.Month, date.Day) - longitude / (15.0 * 24.0);

            // Initial day fractions (standard PrayTimes seed values)
            double fajr = 5.0 / 24.0;
            double sunrise = 6.0 / 24.0;
            double dhuhr = 12.0 / 24.0;
            double asr = 13.0 / 24.0;
            double sunset = 18.0 / 24.0;
            double isha = 18.0 / 24.0;

            // Two iterations for astronomical accuracy
            for (int iter = 0; iter < 2; iter++)
            {
                fajr = SunAngleTime(jDate, latitude, mp.FajrAngle, fajr, true);
                sunrise = SunAngleTime(jDate, latitude, 0.833, sunrise, true);
                dhuhr = MidDay(jDate, dhuhr);
                asr = AsrTime(jDate, latitude, asrFactor, asr);
                sunset = SunAngleTime(jDate, latitude, 0.833, sunset, false);
                if (!mp.IshaIsMinutes)
                {
                    isha = SunAngleTime(jDate, latitude, mp.IshaValue, isha, false);
                }
            }

            // Convert day fraction to local hours
            double offset = timezoneOffset - longitude / 15.0;
            double subuhHours = fajr * 24.0 + offset;
            double terbitHours = sunrise * 24.0 + offset;
            double dzuhurHours = dhuhr * 24.0 + offset;
            double asharHours = asr * 24.0 + offset;
            double maghribHours = sunset * 24.0 + offset;
            double isyaHours;
            if (mp.IshaIsMinutes)
            {
                isyaHours = maghribHours + (mp.IshaValue / 60.0);
            }
            else
            {
                isyaHours = isha * 24.0 + offset;
            }

            // Apply ihtiyat to the 5 obligatory prayers (in minutes)
            double ihtiyatHours = ihtiyatMinutes / 60.0;
            subuhHours += ihtiyatHours;
            dzuhurHours += ihtiyatHours;
            asharHours += ihtiyatHours;
            maghribHours += ihtiyatHours;
            isyaHours += ihtiyatHours;

            PrayerSchedule schedule = new PrayerSchedule();
            schedule.Date = date.Date;
            schedule.Subuh = HoursToRoundedTimeSpan(subuhHours);
            TimeSpan imsak = schedule.Subuh - TimeSpan.FromMinutes(10);
            if (imsak < TimeSpan.Zero) imsak = TimeSpan.Zero;
            schedule.Imsak = imsak;
            schedule.Terbit = HoursToRoundedTimeSpan(terbitHours);
            schedule.Dhuha = schedule.Terbit + TimeSpan.FromMinutes(15);
            schedule.Dzuhur = HoursToRoundedTimeSpan(dzuhurHours);
            schedule.Ashar = HoursToRoundedTimeSpan(asharHours);
            schedule.Maghrib = HoursToRoundedTimeSpan(maghribHours);
            schedule.Isya = HoursToRoundedTimeSpan(isyaHours);
            return schedule;
        }

        private static TimeSpan HoursToRoundedTimeSpan(double hours)
        {
            double normalized = FixHour(hours);
            int totalMinutes = (int)Math.Round(normalized * 60.0, MidpointRounding.AwayFromZero);
            if (totalMinutes >= 24 * 60)
            {
                totalMinutes -= 24 * 60;
            }
            if (totalMinutes < 0)
            {
                totalMinutes = 0;
            }
            return TimeSpan.FromMinutes(totalMinutes);
        }

        private static double ToJulianDate(int year, int month, int day)
        {
            if (month <= 2)
            {
                year -= 1;
                month += 12;
            }
            double a = Math.Floor(year / 100.0);
            double b = 2.0 - a + Math.Floor(a / 4.0);
            return Math.Floor(365.25 * (year + 4716)) + Math.Floor(30.6001 * (month + 1)) + day + b - 1524.5;
        }

        private static SunPos SunPosition(double jd)
        {
            double d = jd - 2451545.0;
            double g = FixAngle(357.529 + 0.98560028 * d);
            double q = FixAngle(280.459 + 0.98564736 * d);
            double l = FixAngle(q + 1.915 * DSin(g) + 0.020 * DSin(2.0 * g));
            double e = 23.439 - 0.00000036 * d;

            double ra = DArctan2(DCos(e) * DSin(l), DCos(l)) / 15.0;
            ra = FixHour(ra);

            double eqt = q / 15.0 - ra;
            double decl = DAsin(DSin(e) * DSin(l));

            SunPos pos = new SunPos();
            pos.Declination = decl;
            pos.Equation = eqt;
            return pos;
        }

        private static double MidDay(double jDate, double timeFraction)
        {
            double eqt = SunPosition(jDate + timeFraction).Equation;
            return FixHour(12.0 - eqt) / 24.0;
        }

        private static double SunAngleTime(double jDate, double lat, double angle, double timeFraction, bool ccw)
        {
            double decl = SunPosition(jDate + timeFraction).Declination;
            double noonHours = MidDay(jDate, timeFraction) * 24.0;
            double cosVal = (-DSin(angle) - DSin(decl) * DSin(lat)) / (DCos(decl) * DCos(lat));
            cosVal = Clamp(cosVal, -1.0, 1.0);
            double t = DAcos(cosVal) / 15.0;
            double resultHours = noonHours + (ccw ? -t : t);
            return resultHours / 24.0;
        }

        private static double AsrTime(double jDate, double lat, double factor, double timeFraction)
        {
            double decl = SunPosition(jDate + timeFraction).Declination;
            double alt = DArccot(factor + DTan(Math.Abs(lat - decl)));
            double cosVal = (DSin(alt) - DSin(decl) * DSin(lat)) / (DCos(decl) * DCos(lat));
            cosVal = Clamp(cosVal, -1.0, 1.0);
            double noonHours = MidDay(jDate, timeFraction) * 24.0;
            double t = DAcos(cosVal) / 15.0;
            return (noonHours + t) / 24.0;
        }

        private static double Clamp(double val, double min, double max)
        {
            if (double.IsNaN(val)) return 0.0;
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }

        private static double DegToRad(double d) { return d * Math.PI / 180.0; }
        private static double RadToDeg(double r) { return r * 180.0 / Math.PI; }
        private static double DSin(double d) { return Math.Sin(DegToRad(d)); }
        private static double DCos(double d) { return Math.Cos(DegToRad(d)); }
        private static double DTan(double d) { return Math.Tan(DegToRad(d)); }
        private static double DAsin(double x) { return RadToDeg(Math.Asin(Clamp(x, -1.0, 1.0))); }
        private static double DAcos(double x) { return RadToDeg(Math.Acos(Clamp(x, -1.0, 1.0))); }
        private static double DArctan2(double y, double x) { return RadToDeg(Math.Atan2(y, x)); }
        private static double DArccot(double x) { return RadToDeg(Math.Atan(1.0 / x)); }

        private static double FixAngle(double a)
        {
            double res = a - 360.0 * Math.Floor(a / 360.0);
            return res < 0.0 ? res + 360.0 : res;
        }

        private static double FixHour(double h)
        {
            double res = h - 24.0 * Math.Floor(h / 24.0);
            return res < 0.0 ? res + 24.0 : res;
        }

        public static string FormatIndonesianDate(DateTime date)
        {
            string dayName = IndonesianDays[(int)date.DayOfWeek];
            string monthName = IndonesianMonths[date.Month - 1];
            return string.Format("{0}, {1} {2} {3}", dayName, date.Day, monthName, date.Year);
        }

        public static string FormatHijriDate(DateTime date)
        {
            try
            {
                UmAlQuraCalendar um = new UmAlQuraCalendar();
                int day = um.GetDayOfMonth(date);
                int month = um.GetMonth(date);
                int year = um.GetYear(date);
                return string.Format("{0} {1} {2} H", day, HijriMonths[month - 1], year);
            }
            catch
            {
                try
                {
                    HijriCalendar hc = new HijriCalendar();
                    int day = hc.GetDayOfMonth(date);
                    int month = hc.GetMonth(date);
                    int year = hc.GetYear(date);
                    return string.Format("{0} {1} {2} H", day, HijriMonths[month - 1], year);
                }
                catch
                {
                    return "";
                }
            }
        }
    }
}
