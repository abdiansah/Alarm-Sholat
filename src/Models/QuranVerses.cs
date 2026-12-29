using System;
using System.Collections.Generic;
using AlarmSholat.Models.Data;

namespace AlarmSholat.Models
{
    public static class ReminderCategories
    {
        public const string All = "Semua";
        public const string Ayat = "Ayat";
        public const string Hadits = "Hadits";
        public const string Dzikir = "Dzikir";

        public static string Normalize(string value)
        {
            if (string.Equals(value, Ayat, StringComparison.OrdinalIgnoreCase)) return Ayat;
            if (string.Equals(value, Hadits, StringComparison.OrdinalIgnoreCase)) return Hadits;
            if (string.Equals(value, Dzikir, StringComparison.OrdinalIgnoreCase)) return Dzikir;
            return All;
        }
    }

    public static class ReminderThemes
    {
        public const string All = "Semua";
        public const string Calm = "Penenang Hati";
        public const string Gratitude = "Syukur";
        public const string Istighfar = "Istighfar";
        public const string GoodDeeds = "Semangat Beramal";

        public static string Normalize(string value)
        {
            if (string.Equals(value, Calm, StringComparison.OrdinalIgnoreCase)) return Calm;
            if (string.Equals(value, Gratitude, StringComparison.OrdinalIgnoreCase)) return Gratitude;
            if (string.Equals(value, Istighfar, StringComparison.OrdinalIgnoreCase)) return Istighfar;
            if (string.Equals(value, GoodDeeds, StringComparison.OrdinalIgnoreCase)) return GoodDeeds;
            return All;
        }
    }

    public class QuranVerse
    {
        private string _transliteration;

        public string Category { get; set; }
        public string Theme { get; set; }
        public string Reference { get; set; }
        public string Arabic { get; set; }
        public string Translation { get; set; }

        public string Transliteration
        {
            get
            {
                if (string.IsNullOrEmpty(_transliteration))
                {
                    _transliteration = AlarmSholat.Services.ArabicTransliterator.Transliterate(Arabic);
                }
                return _transliteration;
            }
            set { _transliteration = value; }
        }

        public QuranVerse(string category, string theme, string reference, string arabic, string translation)
        {
            Category = category;
            Theme = theme;
            Reference = reference;
            Arabic = arabic;
            Translation = translation;
        }

        public QuranVerse(string reference, string arabic, string translation)
            : this(ReminderCategories.Ayat, ReminderThemes.Calm, reference, arabic, translation)
        {
        }
    }

    public static class QuranVerseCatalog
    {
        private static List<QuranVerse> _allItems;
        private static readonly Random _random = new Random();

        public static List<QuranVerse> GetAll()
        {
            if (_allItems != null)
            {
                return _allItems;
            }

            List<QuranVerse> list = new List<QuranVerse>(340);
            AyatData.AddAll(list);
            HaditsData.AddAll(list);
            DzikirData.AddAll(list);
            _allItems = list;
            return _allItems;
        }

        public static List<QuranVerse> GetFiltered(string categoryFilter, string themeFilter)
        {
            List<QuranVerse> all = GetAll();
            string cat = ReminderCategories.Normalize(categoryFilter);
            string thm = ReminderThemes.Normalize(themeFilter);

            bool filterCat = !string.Equals(cat, ReminderCategories.All, StringComparison.OrdinalIgnoreCase);
            bool filterThm = !string.Equals(thm, ReminderThemes.All, StringComparison.OrdinalIgnoreCase);

            if (!filterCat && !filterThm)
            {
                return all;
            }

            List<QuranVerse> result = new List<QuranVerse>();
            for (int i = 0; i < all.Count; i++)
            {
                QuranVerse item = all[i];
                if (filterCat && !string.Equals(item.Category, cat, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (filterThm && !string.Equals(item.Theme, thm, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                result.Add(item);
            }

            if (result.Count == 0)
            {
                return all;
            }
            return result;
        }

        public static string GetCategoryDisplayName(string category)
        {
            if (string.Equals(category, ReminderCategories.Hadits, StringComparison.OrdinalIgnoreCase))
            {
                return "HADITS PENDEK";
            }
            if (string.Equals(category, ReminderCategories.Dzikir, StringComparison.OrdinalIgnoreCase))
            {
                return "DZIKIR & DOA";
            }
            return "AYAT AL-QUR'AN";
        }

        public static QuranVerse GetByIndex(int index)
        {
            return GetByIndex(GetAll(), index);
        }

        public static QuranVerse GetByIndex(List<QuranVerse> list, int index)
        {
            if (list == null || list.Count == 0)
            {
                list = GetAll();
            }
            int safe = index % list.Count;
            if (safe < 0) safe += list.Count;
            return list[safe];
        }

        public static int GetNextIndex(int currentIndex)
        {
            return GetNextIndex(GetAll(), currentIndex);
        }

        public static int GetNextIndex(List<QuranVerse> list, int currentIndex)
        {
            if (list == null || list.Count == 0)
            {
                list = GetAll();
            }
            return (currentIndex + 1) % list.Count;
        }

        public static int GetRandomIndex(int excludeIndex)
        {
            return GetRandomIndex(GetAll(), excludeIndex);
        }

        public static int GetRandomIndex(List<QuranVerse> list, int excludeIndex)
        {
            if (list == null || list.Count <= 1) return 0;
            int idx = _random.Next(list.Count);
            if (idx == excludeIndex)
            {
                idx = (idx + 1) % list.Count;
            }
            return idx;
        }
    }
}
