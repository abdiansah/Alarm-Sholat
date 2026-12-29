using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AlarmSholat.Models;
using AlarmSholat.Services;
using AlarmSholat.Setup;
using AlarmSholat.UI;

namespace AlarmSholat.Tests
{
    internal static class PrayerTimeTests
    {
        private static int _failures = 0;
        private static int _passed = 0;

        private static void Assert(bool condition, string message)
        {
            if (condition)
            {
                _passed++;
            }
            else
            {
                _failures++;
                Console.WriteLine("FAIL: " + message);
            }
        }

        private static void AssertRange(TimeSpan actual, TimeSpan min, TimeSpan max, string label)
        {
            bool ok = actual >= min && actual <= max;
            if (!ok)
            {
                _failures++;
                Console.WriteLine(string.Format("FAIL: {0} = {1:hh\\:mm}, expected {2:hh\\:mm}..{3:hh\\:mm}", label, actual, min, max));
            }
            else
            {
                _passed++;
            }
        }

        private static void AssertAscending(PrayerSchedule s, string context)
        {
            Assert(s.Subuh < s.Terbit, context + ": Subuh < Terbit");
            Assert(s.Terbit < s.Dzuhur, context + ": Terbit < Dzuhur");
            Assert(s.Dzuhur < s.Ashar, context + ": Dzuhur < Ashar");
            Assert(s.Ashar < s.Maghrib, context + ": Ashar < Maghrib");
            Assert(s.Maghrib < s.Isya, context + ": Maghrib < Isya");
        }

        private static void AuditButtonsOnly(Control parent, string formName, List<string> issues)
        {
            Button btn = parent as Button;
            if (btn != null && !string.IsNullOrEmpty(btn.Text) && btn.Visible)
            {
                Size measured = TextRenderer.MeasureText(btn.Text, btn.Font);
                if (measured.Width > btn.ClientSize.Width + 2)
                {
                    issues.Add(string.Format("{0} Button '{1}' width overflow: text={2}px > avail={3}px", formName, btn.Text, measured.Width, btn.ClientSize.Width));
                }
            }
            for (int i = 0; i < parent.Controls.Count; i++)
            {
                AuditButtonsOnly(parent.Controls[i], formName, issues);
            }
        }

        private static void AuditTextFitRecursive(Control parent, string formName, List<string> issues)
        {
            for (int i = 0; i < parent.Controls.Count; i++)
            {
                Control c = parent.Controls[i];
                if (!c.Visible) continue;

                Label lbl = c as Label;
                if (lbl != null && !string.IsNullOrEmpty(lbl.Text))
                {
                    // Skip known wrapping multi-line description labels
                    bool isMultiLine = lbl.Text.Length > 48;
                    if (!isMultiLine)
                    {
                        Size measured = TextRenderer.MeasureText(lbl.Text, lbl.Font);
                        int availW = lbl.ClientSize.Width - lbl.Padding.Horizontal;
                        int availH = lbl.ClientSize.Height - lbl.Padding.Vertical;
                        if (measured.Width > availW + 4)
                        {
                            issues.Add(string.Format("{0} Label '{1}' width overflow: text={2}px > avail={3}px", formName, lbl.Text, measured.Width, availW));
                        }
                        if (measured.Height > availH + 4)
                        {
                            issues.Add(string.Format("{0} Label '{1}' height overflow: text={2}px > avail={3}px", formName, lbl.Text, measured.Height, availH));
                        }
                    }
                }

                Button btn = c as Button;
                if (btn != null && !string.IsNullOrEmpty(btn.Text))
                {
                    Size measured = TextRenderer.MeasureText(btn.Text, btn.Font);
                    if (measured.Width > btn.ClientSize.Width + 2)
                    {
                        issues.Add(string.Format("{0} Button '{1}' width overflow: text={2}px > avail={3}px", formName, btn.Text, measured.Width, btn.ClientSize.Width));
                    }
                    if (measured.Height > btn.ClientSize.Height + 2)
                    {
                        issues.Add(string.Format("{0} Button '{1}' height overflow: text={2}px > avail={3}px", formName, btn.Text, measured.Height, btn.ClientSize.Height));
                    }
                }

                CheckBox chk = c as CheckBox;
                if (chk != null && !string.IsNullOrEmpty(chk.Text))
                {
                    Size measured = TextRenderer.MeasureText(chk.Text, chk.Font);
                    // Account for checkbox box (~18px + padding)
                    if (measured.Width + 16 > chk.ClientSize.Width + 4)
                    {
                        issues.Add(string.Format("{0} CheckBox '{1}' width overflow: text+box={2}px > avail={3}px", formName, chk.Text, measured.Width + 16, chk.ClientSize.Width));
                    }
                }

                if (c.HasChildren)
                {
                    AuditTextFitRecursive(c, formName, issues);
                }
            }
        }

        private static void RenderFormSnapshot(Form form, string outputPath)
        {
            try
            {
                string dir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                    bmp.Save(outputPath, ImageFormat.Png);
                }
                Console.WriteLine("Rendered: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Render warning (" + outputPath + "): " + ex.Message);
            }
        }

        private static void RunDpiLayoutAudit(float scale, string scratchDir, bool saveSnapshots)
        {
            AppSettings oganSettings = new AppSettings();
            oganSettings.CityName = "Kab. Ogan Ilir";

            string tag = string.Format("{0}pct", (int)Math.Round(scale * 100));

            using (MainForm main = new MainForm(false, scale, oganSettings))
            {
                main.StartPosition = FormStartPosition.Manual;
                main.Location = new Point(-3000, -3000);
                main.Show();
                main.PerformLayout();
                Application.DoEvents();

                List<string> mainIssues = main.AuditCanvasTextFit();
                for (int i = 0; i < mainIssues.Count; i++) Console.WriteLine("LAYOUT ISSUE: " + mainIssues[i]);
                Assert(mainIssues.Count == 0, "MainForm@" + tag + " zero canvas text-fit issues (found " + mainIssues.Count + ")");

                if (saveSnapshots && Math.Abs(scale - 1.5f) < 0.01f)
                {
                    RenderFormSnapshot(main, Path.Combine(scratchDir, "main_v4_150.png"));
                }
                main.Close();
            }

            using (AudioService audio = new AudioService())
            using (SettingsForm settings = new SettingsForm(oganSettings, audio, scale))
            {
                settings.StartPosition = FormStartPosition.Manual;
                settings.Location = new Point(-3000, -3000);
                settings.Show();
                settings.PerformLayout();
                Application.DoEvents();

                List<string> settingsIssues = new List<string>();
                AuditTextFitRecursive(settings, "SettingsForm@" + tag, settingsIssues);
                for (int i = 0; i < settingsIssues.Count; i++) Console.WriteLine("LAYOUT ISSUE: " + settingsIssues[i]);
                Assert(settingsIssues.Count == 0, "SettingsForm@" + tag + " zero text-fit issues (found " + settingsIssues.Count + ")");

                if (saveSnapshots && Math.Abs(scale - 1.5f) < 0.01f)
                {
                    RenderFormSnapshot(settings, Path.Combine(scratchDir, "settings_taj_150.png"));
                }
                settings.Close();
            }

            using (AudioService audio = new AudioService())
            using (AlarmPopupForm popup = new AlarmPopupForm("Waktu Sholat Subuh", "Telah masuk waktu Subuh untuk Kab. Ogan Ilir (04:26)", false, audio, scale))
            {
                popup.Location = new Point(-3000, -3000);
                popup.Show();
                popup.PerformLayout();
                Application.DoEvents();

                List<string> popupIssues = new List<string>();
                AuditTextFitRecursive(popup, "AlarmPopupForm@" + tag, popupIssues);
                for (int i = 0; i < popupIssues.Count; i++) Console.WriteLine("LAYOUT ISSUE: " + popupIssues[i]);
                Assert(popupIssues.Count == 0, "AlarmPopupForm@" + tag + " zero text-fit issues (found " + popupIssues.Count + ")");
                if (saveSnapshots && Math.Abs(scale - 1.5f) < 0.01f)
                {
                    RenderFormSnapshot(popup, Path.Combine(scratchDir, "popup_v4_150.png"));
                }
                popup.Close();
            }

            // Render 3 category snapshots at 150% DPI
            if (saveSnapshots && Math.Abs(scale - 1.5f) < 0.01f)
            {
                string[,] samples = new string[,]
                {
                    { ReminderCategories.Ayat, ReminderThemes.Calm, "verse_ayat_150.png" },
                    { ReminderCategories.Hadits, ReminderThemes.GoodDeeds, "verse_hadits_150.png" },
                    { ReminderCategories.Dzikir, ReminderThemes.Istighfar, "verse_dzikir_150.png" }
                };
                for (int sIdx = 0; sIdx < samples.GetLength(0); sIdx++)
                {
                    using (VersePopupForm v = new VersePopupForm(samples[sIdx, 0], samples[sIdx, 1], 0, scale))
                    {
                        v.ShowInstantForTest();
                        v.Location = new Point(-3000, -3000);
                        v.Show();
                        v.PerformLayout();
                        Application.DoEvents();
                        List<string> vi = new List<string>();
                        for (int ci = 0; ci < v.Controls.Count; ci++) AuditButtonsOnly(v.Controls[ci], "VersePopup@" + samples[sIdx, 0], vi);
                        Assert(vi.Count == 0, "VersePopup@" + samples[sIdx, 0] + " zero button overflow");
                        RenderFormSnapshot(v, Path.Combine(scratchDir, samples[sIdx, 2]));
                        v.Close();
                    }
                }

                // Also render the longest Arabic item in the 300-item catalog
                List<QuranVerse> all = QuranVerseCatalog.GetAll();
                int longestIdx = 0;
                for (int li = 1; li < all.Count; li++)
                {
                    if (all[li].Arabic.Length > all[longestIdx].Arabic.Length)
                    {
                        longestIdx = li;
                    }
                }
                using (VersePopupForm vLong = new VersePopupForm(ReminderCategories.All, ReminderThemes.All, longestIdx, scale))
                {
                    vLong.ShowInstantForTest();
                    vLong.Location = new Point(-3000, -3000);
                    vLong.Show();
                    vLong.PerformLayout();
                    Application.DoEvents();
                    RenderFormSnapshot(vLong, Path.Combine(scratchDir, "verse_long_150.png"));
                    vLong.Close();
                }
            }

            using (SetupForm setup = new SetupForm(scale))
            {
                setup.StartPosition = FormStartPosition.Manual;
                setup.Location = new Point(-3000, -3000);
                setup.Show();
                setup.PerformLayout();
                Application.DoEvents();

                List<string> setupIssues = new List<string>();
                AuditTextFitRecursive(setup, "SetupForm@" + tag, setupIssues);
                for (int i = 0; i < setupIssues.Count; i++) Console.WriteLine("LAYOUT ISSUE: " + setupIssues[i]);
                Assert(setupIssues.Count == 0, "SetupForm@" + tag + " zero text-fit issues (found " + setupIssues.Count + ")");

                if (saveSnapshots && Math.Abs(scale - 1.5f) < 0.01f)
                {
                    RenderFormSnapshot(setup, Path.Combine(scratchDir, "setup_150.png"));
                }
                setup.Close();
            }
        }

        [STAThread]
        private static int Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Console.WriteLine("=== Alarm Sholat Unit & DPI Layout Tests ===");

            // 1. Jakarta 2026-12-19 (Kemenag RI, ihtiyat +2)
            DateTime date = new DateTime(2026, 12, 19);
            PrayerSchedule jkt = PrayerTimeCalculator.Calculate(date, -6.2088, 106.8456, 7.0, "Kemenag", "Syafii", 2);
            Console.WriteLine(string.Format(
                "Jakarta (2026-12-19, Kemenag +2): Subuh={0:hh\\:mm}, Terbit={1:hh\\:mm}, Dzuhur={2:hh\\:mm}, Ashar={3:hh\\:mm}, Maghrib={4:hh\\:mm}, Isya={5:hh\\:mm}",
                jkt.Subuh, jkt.Terbit, jkt.Dzuhur, jkt.Ashar, jkt.Maghrib, jkt.Isya));

            AssertRange(jkt.Subuh, TimeSpan.FromMinutes(4 * 60 + 5), TimeSpan.FromMinutes(4 * 60 + 20), "Jakarta Subuh");
            AssertRange(jkt.Terbit, TimeSpan.FromMinutes(5 * 60 + 25), TimeSpan.FromMinutes(5 * 60 + 45), "Jakarta Terbit");
            AssertRange(jkt.Dzuhur, TimeSpan.FromMinutes(11 * 60 + 50), TimeSpan.FromMinutes(12 * 60 + 5), "Jakarta Dzuhur");
            AssertRange(jkt.Ashar, TimeSpan.FromMinutes(15 * 60 + 15), TimeSpan.FromMinutes(15 * 60 + 35), "Jakarta Ashar");
            AssertRange(jkt.Maghrib, TimeSpan.FromMinutes(18 * 60 + 0), TimeSpan.FromMinutes(18 * 60 + 20), "Jakarta Maghrib");
            AssertRange(jkt.Isya, TimeSpan.FromMinutes(19 * 60 + 15), TimeSpan.FromMinutes(19 * 60 + 35), "Jakarta Isya");
            AssertAscending(jkt, "Jakarta 2026-12-19");
            Assert(jkt.Imsak == jkt.Subuh - TimeSpan.FromMinutes(10), "Jakarta Imsak == Subuh - 10 min");
            Assert(jkt.Dhuha == jkt.Terbit + TimeSpan.FromMinutes(15), "Jakarta Dhuha == Terbit + 15 min");

            // 2. Kab. Ogan Ilir (Sumatera Selatan) verification
            City oganIlir = IndonesianCities.FindByName("Kab. Ogan Ilir");
            Assert(oganIlir.Name == "Kab. Ogan Ilir", "Found Kab. Ogan Ilir");
            Assert(oganIlir.Province == "Sumatera Selatan", "Kab. Ogan Ilir Province == Sumatera Selatan");
            Assert(oganIlir.TimezoneOffset == 7.0, "Kab. Ogan Ilir UTC+7");
            PrayerSchedule oi = PrayerTimeCalculator.Calculate(date, oganIlir.Latitude, oganIlir.Longitude, oganIlir.TimezoneOffset, "Kemenag", "Syafii", 2);
            Console.WriteLine(string.Format(
                "Kab. Ogan Ilir (2026-12-19, Kemenag +2): Subuh={0:hh\\:mm}, Terbit={1:hh\\:mm}, Dzuhur={2:hh\\:mm}, Ashar={3:hh\\:mm}, Maghrib={4:hh\\:mm}, Isya={5:hh\\:mm}",
                oi.Subuh, oi.Terbit, oi.Dzuhur, oi.Ashar, oi.Maghrib, oi.Isya));
            AssertAscending(oi, "Kab. Ogan Ilir 2026-12-19");
            Assert(oi.Imsak == oi.Subuh - TimeSpan.FromMinutes(10), "Ogan Ilir Imsak == Subuh - 10 min");
            Assert(oi.Dhuha == oi.Terbit + TimeSpan.FromMinutes(15), "Ogan Ilir Dhuha == Terbit + 15 min");

            // Full Islamic reminder library verification (100+ Ayat, 100+ Hadits, 100+ Dzikir)
            List<QuranVerse> allItems = QuranVerseCatalog.GetAll();
            int countAyat = QuranVerseCatalog.GetFiltered(ReminderCategories.Ayat, ReminderThemes.All).Count;
            int countHadits = QuranVerseCatalog.GetFiltered(ReminderCategories.Hadits, ReminderThemes.All).Count;
            int countDzikir = QuranVerseCatalog.GetFiltered(ReminderCategories.Dzikir, ReminderThemes.All).Count;
            Console.WriteLine(string.Format("Library: Total={0} (Ayat={1}, Hadits={2}, Dzikir={3})", allItems.Count, countAyat, countHadits, countDzikir));

            Assert(countAyat >= 100, "Ayat count >= 100 (got " + countAyat + ")");
            Assert(countHadits >= 100, "Hadits count >= 100 (got " + countHadits + ")");
            Assert(countDzikir >= 100, "Dzikir count >= 100 (got " + countDzikir + ")");
            Assert(allItems.Count >= 300, "Total reminders >= 300 (got " + allItems.Count + ")");

            string[] cats = new string[] { ReminderCategories.Ayat, ReminderCategories.Hadits, ReminderCategories.Dzikir };
            string[] themes = new string[] { ReminderThemes.Calm, ReminderThemes.Gratitude, ReminderThemes.Istighfar, ReminderThemes.GoodDeeds };
            for (int cIdx = 0; cIdx < cats.Length; cIdx++)
            {
                HashSet<string> seenArabic = new HashSet<string>(StringComparer.Ordinal);
                HashSet<string> seenTrans = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<QuranVerse> catItems = QuranVerseCatalog.GetFiltered(cats[cIdx], ReminderThemes.All);
                for (int i = 0; i < catItems.Count; i++)
                {
                    QuranVerse v = catItems[i];
                    Assert(seenArabic.Add(v.Arabic.Trim()), "Duplicate Arabic in " + cats[cIdx] + ": " + v.Reference);
                    Assert(seenTrans.Add(v.Translation.Trim()), "Duplicate Translation in " + cats[cIdx] + ": " + v.Reference);

                    bool hasArabic = false;
                    for (int ch = 0; ch < v.Arabic.Length; ch++)
                    {
                        if (v.Arabic[ch] >= '\u0600' && v.Arabic[ch] <= '\u06FF')
                        {
                            hasArabic = true;
                            break;
                        }
                    }
                    Assert(hasArabic && !string.IsNullOrEmpty(v.Translation) && !string.IsNullOrEmpty(v.Reference),
                        "Valid fields in " + cats[cIdx] + " " + v.Reference);

                    // Transliteration validation: non-empty & zero leaked Arabic chars
                    string tr = v.Transliteration;
                    bool leakedArabic = false;
                    for (int ch = 0; ch < tr.Length; ch++)
                    {
                        if (tr[ch] >= '\u0600' && tr[ch] <= '\u06FF')
                        {
                            leakedArabic = true;
                            break;
                        }
                    }
                    Assert(!string.IsNullOrEmpty(tr) && tr.Length >= 5 && !leakedArabic,
                        "Valid transliteration in " + cats[cIdx] + " " + v.Reference + " => " + tr);
                }

                for (int tIdx = 0; tIdx < themes.Length; tIdx++)
                {
                    int bucketCount = QuranVerseCatalog.GetFiltered(cats[cIdx], themes[tIdx]).Count;
                    Assert(bucketCount >= 20, string.Format("Bucket {0}/{1} >= 20 (got {2})", cats[cIdx], themes[tIdx], bucketCount));
                }
            }

            // Print sample transliterations for linguistic spot-check
            Console.WriteLine("--- Sample Transliterations ---");
            int[] sampleIdxs = new int[] { 0, 2, 25, 50, 100, 104, 150, 175, 200, 204, 250, 275 };
            for (int si = 0; si < sampleIdxs.Length; si++)
            {
                QuranVerse sv = QuranVerseCatalog.GetByIndex(sampleIdxs[si]);
                Console.WriteLine(string.Format("[{0}] {1}: {2}", sv.Category, sv.Reference, sv.Transliteration));
            }

            // 3. Expanded location database verification
            int totalCities = IndonesianCities.GetAll().Count;
            int totalProvinces = IndonesianCities.GetProvinces().Count;
            int sumselCount = IndonesianCities.Search("Sumatera Selatan", "").Count;
            int oganSearchCount = IndonesianCities.Search("Sumatera Selatan", "Ogan").Count;
            Console.WriteLine(string.Format("Database: {0} kab/kota, {1} provinsi, Sumsel={2}, 'Ogan'={3}", totalCities, totalProvinces, sumselCount, oganSearchCount));
            Assert(totalCities >= 160, "Total cities >= 160 (got " + totalCities + ")");
            Assert(totalProvinces == 38, "Total provinces == 38 (got " + totalProvinces + ")");
            Assert(sumselCount == 17, "Sumatera Selatan has all 17 kab/kota (got " + sumselCount + ")");
            Assert(oganSearchCount >= 5, "Search 'Ogan' in Sumsel >= 5 (got " + oganSearchCount + ")");

            // Backwards compatibility lookup
            Assert(IndonesianCities.FindByName("Palembang").Name == "Kota Palembang", "Partial match Palembang -> Kota Palembang");
            Assert(IndonesianCities.FindByName("Jakarta").TimezoneOffset == 7.0, "Jakarta UTC+7");
            Assert(IndonesianCities.FindByName("Makassar").TimezoneOffset == 8.0, "Makassar UTC+8");
            Assert(IndonesianCities.FindByName("Jayapura").TimezoneOffset == 9.0, "Jayapura UTC+9");

            // 4. Other dates & all methods
            PrayerSchedule jktJun = PrayerTimeCalculator.Calculate(new DateTime(2026, 6, 21), -6.2088, 106.8456, 7.0, "Kemenag", "Syafii", 2);
            AssertAscending(jktJun, "Jakarta 2026-06-21");

            string[] methods = new string[] { "Kemenag", "MUIS", "JAKIM", "MWL", "UmmAlQura", "ISNA", "Egyptian" };
            for (int i = 0; i < methods.Length; i++)
            {
                PrayerSchedule syafii = PrayerTimeCalculator.Calculate(date, -6.2088, 106.8456, 7.0, methods[i], "Syafii", 2);
                PrayerSchedule hanafi = PrayerTimeCalculator.Calculate(date, -6.2088, 106.8456, 7.0, methods[i], "Hanafi", 2);
                AssertAscending(syafii, "Method " + methods[i] + " Syafii");
                AssertAscending(hanafi, "Method " + methods[i] + " Hanafi");
                Assert(syafii.Ashar < hanafi.Ashar, "Method " + methods[i] + ": Syafii Ashar < Hanafi Ashar");
            }

            // 5. Indonesian & Hijri date formatting
            string idDate = PrayerTimeCalculator.FormatIndonesianDate(date);
            string hijri = PrayerTimeCalculator.FormatHijriDate(date);
            Assert(idDate == "Sabtu, 19 Desember 2026", "Indonesian Gregorian date format");
            Assert(!string.IsNullOrEmpty(hijri) && hijri.EndsWith(" H"), "Hijri date format non-empty");

            // 6. Default embedded takbir.mp3 & built-in reminder chime WAV synthesis
            string takbirPath = AudioService.EnsureDefaultTakbirFile();
            Assert(!string.IsNullOrEmpty(takbirPath) && File.Exists(takbirPath), "Default takbir.mp3 extracted");
            if (!string.IsNullOrEmpty(takbirPath) && File.Exists(takbirPath))
            {
                long takbirLen = new FileInfo(takbirPath).Length;
                Console.WriteLine(string.Format("Default takbir.mp3: {0} ({1} bytes)", takbirPath, takbirLen));
                Assert(takbirLen == 50116L, "Default takbir.mp3 exact size == 50116 (got " + takbirLen + ")");
            }
            byte[] adhanWav = AudioService.SynthesizeChimeWav(false, 80);
            byte[] remindWav = AudioService.SynthesizeChimeWav(true, 60);
            Assert(adhanWav.Length > 1000 && Encoding.ASCII.GetString(adhanWav, 0, 4) == "RIFF" && Encoding.ASCII.GetString(adhanWav, 8, 4) == "WAVE", "Adhan WAV valid");
            Assert(remindWav.Length > 1000 && Encoding.ASCII.GetString(remindWav, 0, 4) == "RIFF" && Encoding.ASCII.GetString(remindWav, 8, 4) == "WAVE", "Reminder WAV valid");

            // 7. Settings defaults & JSON round-trip (including CustomLocationName & StartupInitialized)
            AppSettings defaultSettings = new AppSettings();
            Assert(defaultSettings.AutoStartWindows == true, "Default AutoStartWindows == true");
            Assert(defaultSettings.StartupInitialized == false, "Default StartupInitialized == false");
            Assert(defaultSettings.EnableVerseReminder == true, "Default EnableVerseReminder == true");
            Assert(defaultSettings.VerseIntervalMinutes == 30, "Default VerseIntervalMinutes == 30");
            Assert(defaultSettings.EnableFridayReminder == true, "Default EnableFridayReminder == true");
            Assert(defaultSettings.VerseSettingsInitialized == true, "Default VerseSettingsInitialized == true");
            Assert(defaultSettings.ReminderCategoryFilter == "Semua", "Default ReminderCategoryFilter == Semua");
            Assert(defaultSettings.ReminderThemeFilter == "Semua", "Default ReminderThemeFilter == Semua");

            string tempFile = Path.Combine(Path.GetTempPath(), "alarmsholat_test_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                AppSettings s = new AppSettings();
                s.CityName = "Kab. Ogan Ilir";
                s.UseCustomCoordinates = true;
                s.CustomLocationName = "Indralaya Utara, Ogan Ilir";
                s.CustomLatitude = -3.2200;
                s.CustomLongitude = 104.6500;
                s.CustomTimezone = 7.0;
                s.CalculationMethod = "Kemenag";
                s.AsrMethod = "Syafii";
                s.IhtiyatMinutes = 2;
                s.AutoStartWindows = false;
                s.StartupInitialized = true;
                s.ReminderCategoryFilter = "Hadits";
                s.ReminderThemeFilter = "Syukur";
                s.SaveToPath(tempFile);

                AppSettings loaded = AppSettings.LoadFromPath(tempFile);
                Assert(loaded.CityName == "Kab. Ogan Ilir", "JSON CityName");
                Assert(loaded.CustomLocationName == "Indralaya Utara, Ogan Ilir", "JSON CustomLocationName");
                Assert(loaded.AutoStartWindows == false, "JSON AutoStartWindows");
                Assert(loaded.StartupInitialized == true, "JSON StartupInitialized");
                Assert(loaded.ReminderCategoryFilter == "Hadits", "JSON ReminderCategoryFilter");
                Assert(loaded.ReminderThemeFilter == "Syukur", "JSON ReminderThemeFilter");
                double lat, lon, tz;
                string label;
                loaded.GetActiveCoordinates(out lat, out lon, out tz, out label);
                Assert(label == "Indralaya Utara, Ogan Ilir", "GetActiveCoordinates returns CustomLocationName");
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }

            // 8. Tray tooltip <= 63 chars
            string tipLong = PrayerSchedule.FormatTooltip("Maghrib", date.AddHours(18).AddMinutes(8), TimeSpan.FromHours(11), "Kustom Dengan Nama Kota Yang Sangat Panjang Sekali Melebihi Batas 63 Karakter");
            Assert(tipLong.Length <= 63, "Long tooltip <= 63 chars");

            // 8.5 Shuffle-Bag (random without replacement + persistence + boundary guard + filter)
            {
                ReminderDeck memDeck = new ReminderDeck(null);
                HashSet<string> cycle1 = new HashSet<string>(StringComparer.Ordinal);
                bool anyOutOfOrder = false;
                string lastItemKey = "";
                for (int i = 0; i < allItems.Count; i++)
                {
                    QuranVerse v = memDeck.NextItem(ReminderCategories.All, ReminderThemes.All);
                    string k = v.Category + "|" + v.Reference + "|" + v.Arabic;
                    cycle1.Add(k);
                    if (i < allItems.Count && v.Arabic != allItems[i].Arabic)
                    {
                        anyOutOfOrder = true;
                    }
                    lastItemKey = k;
                }
                Assert(cycle1.Count == allItems.Count, "Shuffle-bag cycle 1 yields all 300 distinct items (got " + cycle1.Count + ")");
                Assert(memDeck.RemainingCount == 0, "Shuffle-bag remaining == 0 after full cycle");
                Assert(anyOutOfOrder, "Shuffle-bag order is shuffled (not sequential)");

                // Cycle rollover & boundary no-repeat guard
                QuranVerse firstOfCycle2 = memDeck.NextItem(ReminderCategories.All, ReminderThemes.All);
                string firstCycle2Key = firstOfCycle2.Category + "|" + firstOfCycle2.Reference + "|" + firstOfCycle2.Arabic;
                Assert(memDeck.CycleCount == 1, "Shuffle-bag increments CycleCount to 1 on rollover");
                Assert(firstCycle2Key != lastItemKey, "Shuffle-bag boundary guard prevents immediate repeat across cycles");

                HashSet<string> cycle2 = new HashSet<string>(StringComparer.Ordinal);
                cycle2.Add(firstCycle2Key);
                for (int i = 1; i < allItems.Count; i++)
                {
                    QuranVerse v = memDeck.NextItem(ReminderCategories.All, ReminderThemes.All);
                    cycle2.Add(v.Category + "|" + v.Reference + "|" + v.Arabic);
                }
                Assert(cycle2.Count == allItems.Count, "Shuffle-bag cycle 2 yields all 300 distinct items (got " + cycle2.Count + ")");

                // Persistence across simulated app restart
                string deckTemp = Path.Combine(Path.GetTempPath(), "alarmsholat_deck_" + Guid.NewGuid().ToString("N") + ".json");
                try
                {
                    HashSet<string> acrossRestart = new HashSet<string>(StringComparer.Ordinal);
                    ReminderDeck d1 = new ReminderDeck(deckTemp);
                    for (int i = 0; i < 15; i++)
                    {
                        QuranVerse v = d1.NextItem(ReminderCategories.All, ReminderThemes.All);
                        acrossRestart.Add(v.Category + "|" + v.Reference + "|" + v.Arabic);
                    }
                    Assert(acrossRestart.Count == 15, "Deck 1 drew 15 unique items");

                    // Simulate restart by creating a new ReminderDeck pointing to the same JSON file
                    ReminderDeck d2 = new ReminderDeck(deckTemp);
                    Assert(d2.RemainingCount == allItems.Count - 15, "Deck 2 loaded remaining count == " + (allItems.Count - 15));
                    for (int i = 0; i < allItems.Count - 15; i++)
                    {
                        QuranVerse v = d2.NextItem(ReminderCategories.All, ReminderThemes.All);
                        acrossRestart.Add(v.Category + "|" + v.Reference + "|" + v.Arabic);
                    }
                    Assert(acrossRestart.Count == allItems.Count, "Union across restart yields all 300 distinct items (got " + acrossRestart.Count + ")");
                }
                finally
                {
                    if (File.Exists(deckTemp)) File.Delete(deckTemp);
                }

                // Filtered shuffle-bag (Ayat / Istighfar = 25 items)
                ReminderDeck filtDeck = new ReminderDeck(null);
                HashSet<string> filtSet = new HashSet<string>(StringComparer.Ordinal);
                bool allMatchFilter = true;
                for (int i = 0; i < 25; i++)
                {
                    QuranVerse v = filtDeck.NextItem(ReminderCategories.Ayat, ReminderThemes.Istighfar);
                    filtSet.Add(v.Reference + "|" + v.Arabic);
                    if (v.Category != ReminderCategories.Ayat || v.Theme != ReminderThemes.Istighfar)
                    {
                        allMatchFilter = false;
                    }
                }
                Assert(filtSet.Count == 25 && allMatchFilter, "Filtered shuffle-bag yields all 25 unique Ayat/Istighfar items");
            }

            // 9. Automated DPI Layout & Text-Fit Audit + Screenshot renders
            string scratchDir = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\scratch";
            RunDpiLayoutAudit(1.0f, scratchDir, true);
            RunDpiLayoutAudit(1.5f, scratchDir, true);

            Console.WriteLine(string.Format("Results: {0} passed, {1} failed", _passed, _failures));
            if (_failures == 0)
            {
                Console.WriteLine("ALL TESTS PASSED");
                return 0;
            }
            return 1;
        }
    }
}
