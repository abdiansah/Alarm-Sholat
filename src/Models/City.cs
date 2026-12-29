using System;
using System.Collections.Generic;

namespace AlarmSholat.Models
{
    public class City
    {
        public string Name { get; set; }
        public string Province { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double TimezoneOffset { get; set; }

        public City(string name, string province, double latitude, double longitude, double timezoneOffset)
        {
            Name = name;
            Province = province;
            Latitude = latitude;
            Longitude = longitude;
            TimezoneOffset = timezoneOffset;
        }

        public override string ToString()
        {
            int tz = (int)TimezoneOffset;
            string sign = tz >= 0 ? "+" : "";
            return string.Format("{0} \u2014 {1} (UTC{2}{3})", Name, Province, sign, tz);
        }
    }

    public static class IndonesianCities
    {
        private static List<City> _cities;
        private static List<string> _provinces;

        public static List<City> GetAll()
        {
            if (_cities != null)
            {
                return _cities;
            }

            List<City> list = new List<City>
            {
                // === ACEH (UTC+7) ===
                new City("Kota Banda Aceh", "Aceh", 5.5483, 95.3238, 7.0),
                new City("Kota Sabang", "Aceh", 5.8936, 95.3214, 7.0),
                new City("Kota Lhokseumawe", "Aceh", 5.1801, 97.1507, 7.0),
                new City("Kota Langsa", "Aceh", 4.4683, 97.9683, 7.0),
                new City("Kab. Aceh Besar", "Aceh", 5.4529, 95.4778, 7.0),
                new City("Kab. Pidie", "Aceh", 5.3831, 95.9553, 7.0),
                new City("Kab. Aceh Barat", "Aceh", 4.1450, 96.1286, 7.0),

                // === SUMATERA UTARA (UTC+7) ===
                new City("Kota Medan", "Sumatera Utara", 3.5952, 98.6722, 7.0),
                new City("Kota Binjai", "Sumatera Utara", 3.6001, 98.4854, 7.0),
                new City("Kota Tebing Tinggi", "Sumatera Utara", 3.3285, 99.1625, 7.0),
                new City("Kota Pematangsiantar", "Sumatera Utara", 2.9595, 99.0687, 7.0),
                new City("Kota Tanjungbalai", "Sumatera Utara", 2.9667, 99.8000, 7.0),
                new City("Kota Padangsidimpuan", "Sumatera Utara", 1.3774, 99.2720, 7.0),
                new City("Kota Sibolga", "Sumatera Utara", 1.7427, 98.7792, 7.0),
                new City("Kab. Deli Serdang", "Sumatera Utara", 3.5515, 98.8673, 7.0),
                new City("Kab. Langkat", "Sumatera Utara", 3.7333, 98.4500, 7.0),
                new City("Kab. Asahan", "Sumatera Utara", 2.9833, 99.6167, 7.0),

                // === SUMATERA BARAT (UTC+7) ===
                new City("Kota Padang", "Sumatera Barat", -0.9471, 100.4172, 7.0),
                new City("Kota Bukittinggi", "Sumatera Barat", -0.3056, 100.3692, 7.0),
                new City("Kota Payakumbuh", "Sumatera Barat", -0.2159, 100.6328, 7.0),
                new City("Kota Padang Panjang", "Sumatera Barat", -0.4616, 100.4000, 7.0),
                new City("Kota Pariaman", "Sumatera Barat", -0.6256, 100.1205, 7.0),
                new City("Kota Solok", "Sumatera Barat", -0.7999, 100.6540, 7.0),
                new City("Kab. Agam", "Sumatera Barat", -0.2167, 100.0333, 7.0),

                // === RIAU (UTC+7) ===
                new City("Kota Pekanbaru", "Riau", 0.5071, 101.4478, 7.0),
                new City("Kota Dumai", "Riau", 1.6671, 101.4432, 7.0),
                new City("Kab. Kampar", "Riau", 0.3333, 101.0167, 7.0),
                new City("Kab. Siak", "Riau", 0.7963, 102.0449, 7.0),
                new City("Kab. Bengkalis", "Riau", 1.4667, 102.1167, 7.0),
                new City("Kab. Indragiri Hulu", "Riau", -0.3711, 102.5489, 7.0),
                new City("Kab. Indragiri Hilir", "Riau", -0.3183, 103.1603, 7.0),

                // === KEPULAUAN RIAU (UTC+7) ===
                new City("Kota Tanjungpinang", "Kepulauan Riau", 0.9167, 104.4500, 7.0),
                new City("Kota Batam", "Kepulauan Riau", 1.0456, 104.0305, 7.0),
                new City("Kab. Bintan", "Kepulauan Riau", 1.0667, 104.5333, 7.0),
                new City("Kab. Karimun", "Kepulauan Riau", 1.0167, 103.4167, 7.0),
                new City("Kab. Natuna", "Kepulauan Riau", 3.9457, 108.3886, 7.0),

                // === JAMBI (UTC+7) ===
                new City("Kota Jambi", "Jambi", -1.6101, 103.6131, 7.0),
                new City("Kota Sungai Penuh", "Jambi", -2.0628, 101.3917, 7.0),
                new City("Kab. Muaro Jambi", "Jambi", -1.4833, 103.6500, 7.0),
                new City("Kab. Batanghari", "Jambi", -1.7167, 103.2667, 7.0),
                new City("Kab. Bungo", "Jambi", -1.4914, 102.1194, 7.0),
                new City("Kab. Merangin", "Jambi", -2.0667, 102.2667, 7.0),

                // === SUMATERA SELATAN (ALL 17 KAB/KOTA, UTC+7) ===
                new City("Kota Palembang", "Sumatera Selatan", -2.9761, 104.7754, 7.0),
                new City("Kab. Ogan Ilir", "Sumatera Selatan", -3.2414, 104.6458, 7.0),
                new City("Kab. Ogan Komering Ilir", "Sumatera Selatan", -3.3892, 104.8286, 7.0),
                new City("Kab. Ogan Komering Ulu", "Sumatera Selatan", -4.1292, 104.1670, 7.0),
                new City("Kab. Ogan Komering Ulu Timur", "Sumatera Selatan", -4.3242, 104.3547, 7.0),
                new City("Kab. Ogan Komering Ulu Selatan", "Sumatera Selatan", -4.5333, 104.0725, 7.0),
                new City("Kab. Muara Enim", "Sumatera Selatan", -3.6531, 103.7745, 7.0),
                new City("Kab. Penukal Abab Lematang Ilir (PALI)", "Sumatera Selatan", -3.2981, 103.8542, 7.0),
                new City("Kab. Lahat", "Sumatera Selatan", -3.7864, 103.5428, 7.0),
                new City("Kab. Empat Lawang", "Sumatera Selatan", -3.6003, 103.0914, 7.0),
                new City("Kab. Musi Rawas", "Sumatera Selatan", -3.1783, 103.1181, 7.0),
                new City("Kab. Musi Rawas Utara", "Sumatera Selatan", -2.7356, 102.8781, 7.0),
                new City("Kab. Musi Banyuasin", "Sumatera Selatan", -2.8833, 103.8414, 7.0),
                new City("Kab. Banyuasin", "Sumatera Selatan", -2.8856, 104.3822, 7.0),
                new City("Kota Prabumulih", "Sumatera Selatan", -3.4328, 104.2356, 7.0),
                new City("Kota Pagar Alam", "Sumatera Selatan", -4.0206, 103.2478, 7.0),
                new City("Kota Lubuklinggau", "Sumatera Selatan", -3.2967, 102.8617, 7.0),

                // === KEPULAUAN BANGKA BELITUNG (UTC+7) ===
                new City("Kota Pangkalpinang", "Kepulauan Bangka Belitung", -2.1316, 106.1169, 7.0),
                new City("Kab. Bangka", "Kepulauan Bangka Belitung", -1.8667, 106.1167, 7.0),
                new City("Kab. Bangka Tengah", "Kepulauan Bangka Belitung", -2.4958, 106.4125, 7.0),
                new City("Kab. Bangka Selatan", "Kepulauan Bangka Belitung", -3.0000, 106.4500, 7.0),
                new City("Kab. Belitung", "Kepulauan Bangka Belitung", -2.7419, 107.6347, 7.0),

                // === BENGKULU (UTC+7) ===
                new City("Kota Bengkulu", "Bengkulu", -3.7928, 102.2608, 7.0),
                new City("Kab. Rejang Lebong", "Bengkulu", -3.4686, 102.5214, 7.0),
                new City("Kab. Bengkulu Utara", "Bengkulu", -3.4333, 102.1833, 7.0),
                new City("Kab. Mukomuko", "Bengkulu", -2.5736, 101.1194, 7.0),
                new City("Kab. Seluma", "Bengkulu", -4.0667, 102.5500, 7.0),

                // === LAMPUNG (UTC+7) ===
                new City("Kota Bandar Lampung", "Lampung", -5.3971, 105.2668, 7.0),
                new City("Kota Metro", "Lampung", -5.1131, 105.3067, 7.0),
                new City("Kab. Lampung Selatan", "Lampung", -5.7294, 105.5881, 7.0),
                new City("Kab. Lampung Tengah", "Lampung", -4.9711, 105.2119, 7.0),
                new City("Kab. Lampung Timur", "Lampung", -5.0667, 105.5167, 7.0),
                new City("Kab. Lampung Utara", "Lampung", -4.8167, 104.8833, 7.0),
                new City("Kab. Pringsewu", "Lampung", -5.3578, 104.9742, 7.0),
                new City("Kab. Pesawaran", "Lampung", -5.3778, 105.0750, 7.0),

                // === DKI JAKARTA (UTC+7) ===
                new City("Jakarta", "DKI Jakarta", -6.2088, 106.8456, 7.0),
                new City("Kota Jakarta Pusat", "DKI Jakarta", -6.1805, 106.8284, 7.0),
                new City("Kota Jakarta Selatan", "DKI Jakarta", -6.2615, 106.8106, 7.0),
                new City("Kota Jakarta Timur", "DKI Jakarta", -6.2250, 106.9004, 7.0),
                new City("Kota Jakarta Barat", "DKI Jakarta", -6.1683, 106.7588, 7.0),
                new City("Kota Jakarta Utara", "DKI Jakarta", -6.1384, 106.8640, 7.0),
                new City("Kab. Kepulauan Seribu", "DKI Jakarta", -5.7448, 106.6143, 7.0),

                // === BANTEN (UTC+7) ===
                new City("Kota Serang", "Banten", -6.1200, 106.1503, 7.0),
                new City("Kota Cilegon", "Banten", -6.0025, 106.0111, 7.0),
                new City("Kota Tangerang", "Banten", -6.1783, 106.6319, 7.0),
                new City("Kota Tangerang Selatan", "Banten", -6.2886, 106.7179, 7.0),
                new City("Kab. Tangerang", "Banten", -6.2667, 106.4833, 7.0),
                new City("Kab. Pandeglang", "Banten", -6.3089, 106.1067, 7.0),
                new City("Kab. Lebak", "Banten", -6.3578, 106.2500, 7.0),

                // === JAWA BARAT (UTC+7) ===
                new City("Kota Bandung", "Jawa Barat", -6.9175, 107.6191, 7.0),
                new City("Kota Bekasi", "Jawa Barat", -6.2383, 106.9756, 7.0),
                new City("Kota Bogor", "Jawa Barat", -6.5971, 106.8060, 7.0),
                new City("Kota Depok", "Jawa Barat", -6.4025, 106.7942, 7.0),
                new City("Kota Cimahi", "Jawa Barat", -6.8722, 107.5425, 7.0),
                new City("Kota Cirebon", "Jawa Barat", -6.7320, 108.5523, 7.0),
                new City("Kota Sukabumi", "Jawa Barat", -6.9277, 106.9300, 7.0),
                new City("Kota Tasikmalaya", "Jawa Barat", -7.3274, 108.2207, 7.0),
                new City("Kab. Bandung", "Jawa Barat", -7.0226, 107.5280, 7.0),
                new City("Kab. Bekasi", "Jawa Barat", -6.3649, 107.1714, 7.0),
                new City("Kab. Bogor", "Jawa Barat", -6.4797, 106.8249, 7.0),
                new City("Kab. Karawang", "Jawa Barat", -6.3227, 107.3376, 7.0),
                new City("Kab. Purwakarta", "Jawa Barat", -6.5569, 107.4422, 7.0),
                new City("Kab. Garut", "Jawa Barat", -7.2279, 107.9087, 7.0),
                new City("Kab. Cianjur", "Jawa Barat", -6.8167, 107.1333, 7.0),
                new City("Kab. Sumedang", "Jawa Barat", -6.8586, 107.9167, 7.0),
                new City("Kab. Indramayu", "Jawa Barat", -6.3264, 108.3200, 7.0),
                new City("Kab. Subang", "Jawa Barat", -6.5716, 107.7587, 7.0),

                // === JAWA TENGAH (UTC+7) ===
                new City("Kota Semarang", "Jawa Tengah", -6.9667, 110.4167, 7.0),
                new City("Kota Surakarta (Solo)", "Jawa Tengah", -7.5755, 110.8243, 7.0),
                new City("Kota Magelang", "Jawa Tengah", -7.4797, 110.2177, 7.0),
                new City("Kota Salatiga", "Jawa Tengah", -7.3305, 110.5084, 7.0),
                new City("Kota Pekalongan", "Jawa Tengah", -6.8898, 109.6746, 7.0),
                new City("Kota Tegal", "Jawa Tengah", -6.8797, 109.1256, 7.0),
                new City("Kab. Banyumas (Purwokerto)", "Jawa Tengah", -7.4243, 109.2396, 7.0),
                new City("Kab. Cilacap", "Jawa Tengah", -7.7279, 109.0096, 7.0),
                new City("Kab. Klaten", "Jawa Tengah", -7.7058, 110.6064, 7.0),
                new City("Kab. Kudus", "Jawa Tengah", -6.8048, 110.8405, 7.0),
                new City("Kab. Jepara", "Jawa Tengah", -6.5888, 110.6684, 7.0),
                new City("Kab. Kebumen", "Jawa Tengah", -7.6689, 109.6517, 7.0),
                new City("Kab. Sukoharjo", "Jawa Tengah", -7.6819, 110.8414, 7.0),
                new City("Kab. Brebes", "Jawa Tengah", -6.8706, 109.0369, 7.0),

                // === DI YOGYAKARTA (UTC+7) ===
                new City("Kota Yogyakarta", "DI Yogyakarta", -7.7956, 110.3695, 7.0),
                new City("Kab. Sleman", "DI Yogyakarta", -7.7167, 110.3556, 7.0),
                new City("Kab. Bantul", "DI Yogyakarta", -7.8881, 110.3289, 7.0),
                new City("Kab. Kulon Progo", "DI Yogyakarta", -7.8567, 110.1600, 7.0),
                new City("Kab. Gunungkidul", "DI Yogyakarta", -7.9667, 110.6000, 7.0),

                // === JAWA TIMUR (UTC+7) ===
                new City("Kota Surabaya", "Jawa Timur", -7.2575, 112.7521, 7.0),
                new City("Kota Malang", "Jawa Timur", -7.9666, 112.6326, 7.0),
                new City("Kota Kediri", "Jawa Timur", -7.8480, 112.0178, 7.0),
                new City("Kota Madiun", "Jawa Timur", -7.6298, 111.5239, 7.0),
                new City("Kota Blitar", "Jawa Timur", -8.0954, 112.1609, 7.0),
                new City("Kota Pasuruan", "Jawa Timur", -7.6453, 112.9075, 7.0),
                new City("Kota Probolinggo", "Jawa Timur", -7.7543, 113.2159, 7.0),
                new City("Kota Batu", "Jawa Timur", -7.8671, 112.5239, 7.0),
                new City("Kab. Sidoarjo", "Jawa Timur", -7.4478, 112.7183, 7.0),
                new City("Kab. Gresik", "Jawa Timur", -7.1567, 112.6556, 7.0),
                new City("Kab. Mojokerto", "Jawa Timur", -7.4705, 112.4340, 7.0),
                new City("Kab. Jember", "Jawa Timur", -8.1724, 113.7000, 7.0),
                new City("Kab. Banyuwangi", "Jawa Timur", -8.2192, 114.3691, 7.0),
                new City("Kab. Lamongan", "Jawa Timur", -7.1167, 112.4167, 7.0),
                new City("Kab. Tuban", "Jawa Timur", -6.8976, 112.0649, 7.0),
                new City("Kab. Bojonegoro", "Jawa Timur", -7.1502, 111.8817, 7.0),
                new City("Kab. Bangkalan", "Jawa Timur", -7.0456, 112.7351, 7.0),
                new City("Kab. Pamekasan", "Jawa Timur", -7.1568, 113.4746, 7.0),

                // === BALI (UTC+8) ===
                new City("Kota Denpasar", "Bali", -8.6705, 115.2126, 8.0),
                new City("Kab. Badung", "Bali", -8.5819, 115.1771, 8.0),
                new City("Kab. Gianyar", "Bali", -8.5441, 115.3255, 8.0),
                new City("Kab. Tabanan", "Bali", -8.5413, 115.1252, 8.0),
                new City("Kab. Buleleng (Singaraja)", "Bali", -8.1120, 115.0882, 8.0),

                // === NUSA TENGGARA BARAT (UTC+8) ===
                new City("Kota Mataram", "Nusa Tenggara Barat", -8.5833, 116.1167, 8.0),
                new City("Kota Bima", "Nusa Tenggara Barat", -8.4547, 118.7267, 8.0),
                new City("Kab. Lombok Barat", "Nusa Tenggara Barat", -8.6833, 116.1167, 8.0),
                new City("Kab. Lombok Tengah", "Nusa Tenggara Barat", -8.7056, 116.2719, 8.0),
                new City("Kab. Lombok Timur", "Nusa Tenggara Barat", -8.6500, 116.5333, 8.0),
                new City("Kab. Sumbawa", "Nusa Tenggara Barat", -8.4932, 117.4202, 8.0),

                // === NUSA TENGGARA TIMUR (UTC+8) ===
                new City("Kota Kupang", "Nusa Tenggara Timur", -10.1772, 123.6070, 8.0),
                new City("Kab. Manggarai Barat (Labuan Bajo)", "Nusa Tenggara Timur", -8.4964, 119.8877, 8.0),
                new City("Kab. Ende", "Nusa Tenggara Timur", -8.8432, 121.6623, 8.0),
                new City("Kab. Sikka (Maumere)", "Nusa Tenggara Timur", -8.6199, 122.2121, 8.0),

                // === KALIMANTAN BARAT (UTC+7) ===
                new City("Kota Pontianak", "Kalimantan Barat", -0.0263, 109.3425, 7.0),
                new City("Kota Singkawang", "Kalimantan Barat", 0.9092, 108.9846, 7.0),
                new City("Kab. Kubu Raya", "Kalimantan Barat", -0.1167, 109.4000, 7.0),
                new City("Kab. Ketapang", "Kalimantan Barat", -1.8500, 109.9667, 7.0),
                new City("Kab. Sintang", "Kalimantan Barat", 0.0833, 111.5000, 7.0),

                // === KALIMANTAN TENGAH (UTC+7) ===
                new City("Kota Palangka Raya", "Kalimantan Tengah", -2.2083, 113.9167, 7.0),
                new City("Kab. Kotawaringin Timur (Sampit)", "Kalimantan Tengah", -2.5333, 112.9500, 7.0),
                new City("Kab. Kotawaringin Barat (Pangkalan Bun)", "Kalimantan Tengah", -2.6833, 111.6167, 7.0),
                new City("Kab. Kapuas", "Kalimantan Tengah", -3.0000, 114.3833, 7.0),

                // === KALIMANTAN SELATAN (UTC+8) ===
                new City("Kota Banjarmasin", "Kalimantan Selatan", -3.3194, 114.5908, 8.0),
                new City("Kota Banjarbaru", "Kalimantan Selatan", -3.4400, 114.8300, 8.0),
                new City("Kab. Banjar (Martapura)", "Kalimantan Selatan", -3.4167, 114.8500, 8.0),
                new City("Kab. Hulu Sungai Selatan", "Kalimantan Selatan", -2.7833, 115.2667, 8.0),
                new City("Kab. Tabalong", "Kalimantan Selatan", -2.1667, 115.3833, 8.0),

                // === KALIMANTAN TIMUR (UTC+8) ===
                new City("Kota Samarinda", "Kalimantan Timur", -0.5022, 117.1536, 8.0),
                new City("Kota Balikpapan", "Kalimantan Timur", -1.2379, 116.8529, 8.0),
                new City("Kota Bontang", "Kalimantan Timur", 0.1333, 117.5000, 8.0),
                new City("Kab. Kutai Kartanegara", "Kalimantan Timur", -0.4167, 116.9833, 8.0),
                new City("Kab. Berau", "Kalimantan Timur", 2.1500, 117.5000, 8.0),
                new City("Kab. Penajam Paser Utara (IKN)", "Kalimantan Timur", -1.2389, 116.7744, 8.0),

                // === KALIMANTAN UTARA (UTC+8) ===
                new City("Kab. Bulungan (Tanjung Selor)", "Kalimantan Utara", 2.8375, 117.3653, 8.0),
                new City("Kota Tarakan", "Kalimantan Utara", 3.3274, 117.5785, 8.0),
                new City("Kab. Nunukan", "Kalimantan Utara", 4.1333, 117.6667, 8.0),

                // === SULAWESI UTARA (UTC+8) ===
                new City("Kota Manado", "Sulawesi Utara", 1.4748, 124.8421, 8.0),
                new City("Kota Bitung", "Sulawesi Utara", 1.4404, 125.1217, 8.0),
                new City("Kota Tomohon", "Sulawesi Utara", 1.3236, 124.8392, 8.0),
                new City("Kota Kotamobagu", "Sulawesi Utara", 0.7333, 124.3167, 8.0),

                // === GORONTALO (UTC+8) ===
                new City("Kota Gorontalo", "Gorontalo", 0.5435, 123.0568, 8.0),
                new City("Kab. Gorontalo", "Gorontalo", 0.6167, 122.9833, 8.0),
                new City("Kab. Bone Bolango", "Gorontalo", 0.5500, 123.1667, 8.0),

                // === SULAWESI TENGAH (UTC+8) ===
                new City("Kota Palu", "Sulawesi Tengah", -0.8917, 119.8707, 8.0),
                new City("Kab. Donggala", "Sulawesi Tengah", -0.6667, 119.7500, 8.0),
                new City("Kab. Poso", "Sulawesi Tengah", -1.3959, 120.7524, 8.0),
                new City("Kab. Banggai (Luwuk)", "Sulawesi Tengah", -0.9516, 122.7875, 8.0),

                // === SULAWESI BARAT (UTC+8) ===
                new City("Kab. Mamuju", "Sulawesi Barat", -2.6767, 118.8861, 8.0),
                new City("Kab. Polewali Mandar", "Sulawesi Barat", -3.4325, 119.3436, 8.0),
                new City("Kab. Majene", "Sulawesi Barat", -3.5403, 118.9708, 8.0),

                // === SULAWESI SELATAN (UTC+8) ===
                new City("Kota Makassar", "Sulawesi Selatan", -5.1477, 119.4327, 8.0),
                new City("Kota Parepare", "Sulawesi Selatan", -4.0135, 119.6255, 8.0),
                new City("Kota Palopo", "Sulawesi Selatan", -2.9925, 120.1969, 8.0),
                new City("Kab. Gowa", "Sulawesi Selatan", -5.2167, 119.4667, 8.0),
                new City("Kab. Maros", "Sulawesi Selatan", -5.0044, 119.5731, 8.0),
                new City("Kab. Bone (Watampone)", "Sulawesi Selatan", -4.5386, 120.3279, 8.0),
                new City("Kab. Bulukumba", "Sulawesi Selatan", -5.5553, 120.1972, 8.0),

                // === SULAWESI TENGGARA (UTC+8) ===
                new City("Kota Kendari", "Sulawesi Tenggara", -3.9985, 122.5130, 8.0),
                new City("Kota Baubau", "Sulawesi Tenggara", -5.4633, 122.6012, 8.0),
                new City("Kab. Kolaka", "Sulawesi Tenggara", -4.0519, 121.6022, 8.0),
                new City("Kab. Konawe", "Sulawesi Tenggara", -3.8667, 122.0500, 8.0),

                // === MALUKU (UTC+9) ===
                new City("Kota Ambon", "Maluku", -3.6954, 128.1814, 9.0),
                new City("Kota Tual", "Maluku", -5.6290, 132.7480, 9.0),
                new City("Kab. Maluku Tengah", "Maluku", -3.3000, 128.9667, 9.0),

                // === MALUKU UTARA (UTC+9) ===
                new City("Kota Ternate", "Maluku Utara", 0.7893, 127.3636, 9.0),
                new City("Kota Tidore Kepulauan (Sofifi)", "Maluku Utara", 0.7367, 127.5586, 9.0),
                new City("Kab. Halmahera Utara", "Maluku Utara", 1.7333, 128.0000, 9.0),

                // === PAPUA (UTC+9) ===
                new City("Kota Jayapura", "Papua", -2.5916, 140.6690, 9.0),
                new City("Kab. Jayapura (Sentani)", "Papua", -2.5667, 140.5167, 9.0),
                new City("Kab. Biak Numfor", "Papua", -1.1767, 136.0820, 9.0),

                // === PAPUA BARAT (UTC+9) ===
                new City("Kab. Manokwari", "Papua Barat", -0.8615, 134.0620, 9.0),
                new City("Kab. Fakfak", "Papua Barat", -2.9333, 132.3000, 9.0),

                // === PAPUA BARAT DAYA (UTC+9) ===
                new City("Kota Sorong", "Papua Barat Daya", -0.8762, 131.2558, 9.0),
                new City("Kab. Raja Ampat", "Papua Barat Daya", -0.4333, 130.8167, 9.0),

                // === PAPUA TENGAH (UTC+9) ===
                new City("Kab. Nabire", "Papua Tengah", -3.3667, 135.4833, 9.0),
                new City("Kab. Mimika (Timika)", "Papua Tengah", -4.5468, 136.8837, 9.0),

                // === PAPUA PEGUNUNGAN (UTC+9) ===
                new City("Kab. Jayawijaya (Wamena)", "Papua Pegunungan", -4.0992, 138.9436, 9.0),

                // === PAPUA SELATAN (UTC+9) ===
                new City("Kab. Merauke", "Papua Selatan", -8.4932, 140.4018, 9.0)
            };

            list.Sort(delegate(City a, City b)
            {
                int p = string.Compare(a.Province, b.Province, StringComparison.OrdinalIgnoreCase);
                if (p != 0) return p;
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            _cities = list;
            return _cities;
        }

        public static List<string> GetProvinces()
        {
            if (_provinces != null)
            {
                return _provinces;
            }

            List<City> all = GetAll();
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> provs = new List<string>();
            for (int i = 0; i < all.Count; i++)
            {
                if (set.Add(all[i].Province))
                {
                    provs.Add(all[i].Province);
                }
            }
            provs.Sort(StringComparer.OrdinalIgnoreCase);
            _provinces = provs;
            return _provinces;
        }

        public static List<City> Search(string provinceFilter, string keyword)
        {
            List<City> all = GetAll();
            List<City> result = new List<City>();

            bool filterProvince = !string.IsNullOrEmpty(provinceFilter) &&
                !string.Equals(provinceFilter, "Semua Provinsi", StringComparison.OrdinalIgnoreCase);
            string kw = keyword == null ? "" : keyword.Trim();

            for (int i = 0; i < all.Count; i++)
            {
                City c = all[i];
                if (filterProvince && !string.Equals(c.Province, provinceFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (kw.Length > 0)
                {
                    bool matchName = c.Name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0;
                    bool matchProv = c.Province.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!matchName && !matchProv)
                    {
                        continue;
                    }
                }
                result.Add(c);
            }
            return result;
        }

        public static City FindByName(string name)
        {
            List<City> all = GetAll();
            if (!string.IsNullOrEmpty(name))
            {
                string trimmed = name.Trim();
                // Exact match first
                for (int i = 0; i < all.Count; i++)
                {
                    if (string.Equals(all[i].Name, trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        return all[i];
                    }
                }
                // Fallback partial match (backwards compatibility: "Palembang" -> "Kota Palembang")
                for (int i = 0; i < all.Count; i++)
                {
                    if (all[i].Name.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return all[i];
                    }
                }
            }
            return FindByName("Jakarta") ?? all[0];
        }
    }
}
