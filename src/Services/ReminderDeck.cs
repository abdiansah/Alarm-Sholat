using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using AlarmSholat.Models;

namespace AlarmSholat.Services
{
    [DataContract]
    public class ReminderDeckState
    {
        [DataMember] public string FilterKey { get; set; }
        [DataMember] public List<int> RemainingIndices { get; set; }
        [DataMember] public int LastShownIndex { get; set; }
        [DataMember] public int CycleCount { get; set; }

        public ReminderDeckState()
        {
            FilterKey = "";
            RemainingIndices = new List<int>();
            LastShownIndex = -1;
            CycleCount = 0;
        }
    }

    /// <summary>
    /// Fisher-Yates shuffle-bag: returns items in random order without repeating
    /// any item until every item in the active filter pool has been shown.
    /// Persists state to disk so progress survives app and Windows restarts.
    /// </summary>
    public class ReminderDeck
    {
        private readonly string _storagePath;
        private readonly Random _random;
        private ReminderDeckState _state;

        public int CycleCount
        {
            get { return _state.CycleCount; }
        }

        public int RemainingCount
        {
            get { return _state.RemainingIndices != null ? _state.RemainingIndices.Count : 0; }
        }

        public ReminderDeck() : this(GetDefaultStoragePath())
        {
        }

        public ReminderDeck(string storageFilePath)
        {
            _storagePath = storageFilePath;
            _random = new Random();
            _state = LoadState(_storagePath);
        }

        public static string GetDefaultStoragePath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "AlarmSholat");
            return Path.Combine(dir, "reminder_deck.json");
        }

        public QuranVerse NextItem(string categoryFilter, string themeFilter)
        {
            string cat = ReminderCategories.Normalize(categoryFilter);
            string thm = ReminderThemes.Normalize(themeFilter);
            string key = cat + "|" + thm;

            List<QuranVerse> pool = QuranVerseCatalog.GetFiltered(cat, thm);
            int count = pool.Count;
            if (count == 0)
            {
                return QuranVerseCatalog.GetByIndex(0);
            }

            bool filterChanged = !string.Equals(_state.FilterKey, key, StringComparison.OrdinalIgnoreCase);
            bool needsRefill = filterChanged || _state.RemainingIndices == null || _state.RemainingIndices.Count == 0 || !AreIndicesValid(_state.RemainingIndices, count);

            if (needsRefill)
            {
                if (filterChanged)
                {
                    _state.LastShownIndex = -1;
                    _state.CycleCount = 0;
                }
                else if (_state.LastShownIndex >= 0 && (_state.RemainingIndices == null || _state.RemainingIndices.Count == 0))
                {
                    // Finished showing every item in this filter -> start a fresh shuffled cycle
                    _state.CycleCount = _state.CycleCount + 1;
                }

                List<int> fresh = new List<int>(count);
                for (int i = 0; i < count; i++)
                {
                    fresh.Add(i);
                }

                // Fisher-Yates shuffle
                for (int i = fresh.Count - 1; i > 0; i--)
                {
                    int j = _random.Next(i + 1);
                    int tmp = fresh[i];
                    fresh[i] = fresh[j];
                    fresh[j] = tmp;
                }

                // Boundary no-repeat guard: don't immediately repeat the last item of previous cycle
                if (fresh.Count > 1 && fresh[0] == _state.LastShownIndex)
                {
                    int swapIdx = fresh.Count - 1;
                    int tmp = fresh[0];
                    fresh[0] = fresh[swapIdx];
                    fresh[swapIdx] = tmp;
                }

                _state.FilterKey = key;
                _state.RemainingIndices = fresh;
            }

            int nextIdx = _state.RemainingIndices[0];
            _state.RemainingIndices.RemoveAt(0);
            _state.LastShownIndex = nextIdx;

            SaveState(_storagePath, _state);
            return pool[nextIdx];
        }

        private static bool AreIndicesValid(List<int> indices, int poolCount)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                if (indices[i] < 0 || indices[i] >= poolCount)
                {
                    return false;
                }
            }
            return true;
        }

        private static ReminderDeckState LoadState(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return new ReminderDeckState();
            }

            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(ReminderDeckState));
                    ReminderDeckState loaded = serializer.ReadObject(fs) as ReminderDeckState;
                    if (loaded == null)
                    {
                        return new ReminderDeckState();
                    }
                    if (loaded.RemainingIndices == null)
                    {
                        loaded.RemainingIndices = new List<int>();
                    }
                    if (loaded.FilterKey == null)
                    {
                        loaded.FilterKey = "";
                    }
                    return loaded;
                }
            }
            catch
            {
                return new ReminderDeckState();
            }
        }

        private static void SaveState(string path, ReminderDeckState state)
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(ReminderDeckState));
                    serializer.WriteObject(fs, state);
                }
            }
            catch { }
        }
    }
}
