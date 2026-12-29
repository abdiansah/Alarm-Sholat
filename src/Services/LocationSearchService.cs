using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace AlarmSholat.Services
{
    public class LocationSearchResult
    {
        public string DisplayName { get; set; }
        public string ShortName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double TimezoneOffset { get; set; }

        public override string ToString()
        {
            return string.Format("{0} ({1:F4}, {2:F4} • UTC+{3})", ShortName, Latitude, Longitude, (int)TimezoneOffset);
        }
    }

    public static class LocationSearchService
    {
        [DataContract]
        private class NominatimDto
        {
            [DataMember(Name = "display_name")]
            public string DisplayName { get; set; }

            [DataMember(Name = "name")]
            public string Name { get; set; }

            [DataMember(Name = "lat")]
            public string Lat { get; set; }

            [DataMember(Name = "lon")]
            public string Lon { get; set; }
        }

        public static List<LocationSearchResult> SearchIndonesia(string query)
        {
            if (string.IsNullOrEmpty(query) || query.Trim().Length == 0)
            {
                return new List<LocationSearchResult>();
            }

            try
            {
                // Ensure TLS 1.2 on .NET Framework 4.x
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | (SecurityProtocolType)3072;
            }
            catch { }

            string encoded = Uri.EscapeDataString(query.Trim());
            string url = string.Format("https://nominatim.openstreetmap.org/search?format=json&countrycodes=id&limit=6&q={0}", encoded);

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = "AlarmSholatWin11/1.1 (Windows Desktop Prayer Alarm)";
            req.Accept = "application/json";
            req.Timeout = 8000;
            req.ReadWriteTimeout = 8000;

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream stream = resp.GetResponseStream())
            {
                if (stream == null)
                {
                    return new List<LocationSearchResult>();
                }

                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(NominatimDto[]));
                NominatimDto[] items = serializer.ReadObject(stream) as NominatimDto[];
                List<LocationSearchResult> results = new List<LocationSearchResult>();
                if (items == null)
                {
                    return results;
                }

                for (int i = 0; i < items.Length; i++)
                {
                    NominatimDto item = items[i];
                    if (item == null) continue;

                    double lat;
                    double lon;
                    if (!double.TryParse(item.Lat, NumberStyles.Float, CultureInfo.InvariantCulture, out lat)) continue;
                    if (!double.TryParse(item.Lon, NumberStyles.Float, CultureInfo.InvariantCulture, out lon)) continue;

                    string display = item.DisplayName ?? "";
                    string shortName = item.Name;
                    if (string.IsNullOrEmpty(shortName))
                    {
                        int comma = display.IndexOf(',');
                        shortName = comma > 0 ? display.Substring(0, comma).Trim() : display;
                    }

                    LocationSearchResult r = new LocationSearchResult();
                    r.DisplayName = display;
                    r.ShortName = shortName;
                    r.Latitude = lat;
                    r.Longitude = lon;
                    r.TimezoneOffset = InferIndonesiaTimezone(lon);
                    results.Add(r);
                }

                return results;
            }
        }

        private static double InferIndonesiaTimezone(double longitude)
        {
            if (longitude < 115.0) return 7.0;  // WIB
            if (longitude < 127.0) return 8.0;  // WITA
            return 9.0;                         // WIT
        }
    }
}
