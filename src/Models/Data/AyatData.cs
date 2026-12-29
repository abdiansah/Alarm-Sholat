using System.Collections.Generic;

namespace AlarmSholat.Models.Data
{
    internal static class AyatData
    {
        public static void AddAll(List<QuranVerse> list)
        {
            const string C = ReminderCategories.Ayat;
            const string T1 = ReminderThemes.Calm;
            const string T2 = ReminderThemes.Gratitude;
            const string T3 = ReminderThemes.Istighfar;
            const string T4 = ReminderThemes.GoodDeeds;

            // =========================================================
            // PENENANG HATI (25 Ayat)
            // =========================================================
            list.Add(new QuranVerse(C, T1, "QS. Ar-Ra'd: 28",
                "أَلَا بِذِكْرِ اللَّهِ تَطْمَئِنُّ الْقُلُوبُ",
                "Ingatlah, hanya dengan mengingat Allah hati menjadi tenteram."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 286",
                "لَا يُكَلِّفُ اللَّهُ نَفْسًا إِلَّا وُسْعَهَا",
                "Allah tidak membebani seseorang melainkan sesuai dengan kesanggupannya."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Insyirah: 5-6",
                "فَإِنَّ مَعَ الْعُسْرِ يُسْرًا ۝ إِنَّ مَعَ الْعُسْرِ يُسْرًا",
                "Maka sesungguhnya bersama kesulitan ada kemudahan. Sesungguhnya bersama kesulitan ada kemudahan."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 153",
                "يَا أَيُّهَا الَّذِينَ آمَنُوا اسْتَعِينُوا بِالصَّبْرِ وَالصَّلَاةِ ۚ إِنَّ اللَّهَ مَعَ الصَّابِرِينَ",
                "Wahai orang-orang yang beriman! Mohonlah pertolongan kepada Allah dengan sabar dan sholat. Sungguh, Allah beserta orang-orang yang sabar."));
            list.Add(new QuranVerse(C, T1, "QS. At-Talaq: 2-3",
                "وَمَنْ يَتَّقِ اللَّهَ يَجْعَلْ لَهُ مَخْرَجًا ۝ وَيَرْزُقْهُ مِنْ حَيْثُ لَا يَحْتَسِبُ",
                "Barang siapa bertakwa kepada Allah, niscaya Dia membukakan jalan keluar baginya dan memberinya rezeki dari arah yang tidak disangka-sangkanya."));
            list.Add(new QuranVerse(C, T1, "QS. At-Talaq: 3",
                "وَمَنْ يَتَوَكَّلْ عَلَى اللَّهِ فَهُوَ حَسْبُهُ",
                "Dan barang siapa bertawakal kepada Allah, niscaya Allah akan mencukupkan (keperluan)nya."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 186",
                "وَإِذَا سَأَلَكَ عِبَادِي عَنِّي فَإِنِّي قَرِيبٌ ۖ أُجِيبُ دَعْوَةَ الدَّاعِ إِذَا دَعَانِ",
                "Dan apabila hamba-hamba-Ku bertanya kepadamu tentang Aku, maka sesungguhnya Aku dekat. Aku kabulkan permohonan orang yang berdoa apabila dia berdoa kepada-Ku."));
            list.Add(new QuranVerse(C, T1, "QS. Ali 'Imran: 173",
                "حَسْبُنَا اللَّهُ وَنِعْمَ الْوَكِيلُ",
                "Cukuplah Allah (menjadi penolong) bagi kami dan Dia sebaik-baik pelindung."));
            list.Add(new QuranVerse(C, T1, "QS. Ad-Duha: 3",
                "مَا وَدَّعَكَ رَبُّكَ وَمَا قَلَىٰ",
                "Tuhanmu tidak meninggalkan engkau dan tidak (pula) membencimu."));
            list.Add(new QuranVerse(C, T1, "QS. Taha: 25-26",
                "رَبِّ اشْرَحْ لِي صَدْرِي ۝ وَيَسِّرْ لِي أَمْرِي",
                "Ya Tuhanku, lapangkanlah dadaku, dan mudahkanlah untukku urusanku."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Hadid: 4",
                "وَهُوَ مَعَكُمْ أَيْنَ مَا كُنْتُمْ",
                "Dan Dia bersama kamu di mana saja kamu berada."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 45",
                "وَاسْتَعِينُوا بِالصَّبْرِ وَالصَّلَاةِ ۚ وَإِنَّهَا لَكَبِيرَةٌ إِلَّا عَلَى الْخَاشِعِينَ",
                "Dan mohonlah pertolongan dengan sabar dan sholat. Dan sungguh, itu sangat berat, kecuali bagi orang-orang yang khusyuk."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 156",
                "إِنَّا لِلَّهِ وَإِنَّا إِلَيْهِ رَاجِعُونَ",
                "Sesungguhnya kami milik Allah dan kepada-Nyalah kami kembali."));
            list.Add(new QuranVerse(C, T1, "QS. At-Taubah: 40",
                "لَا تَحْزَنْ إِنَّ اللَّهَ مَعَنَا",
                "Jangan engkau bersedih, sesungguhnya Allah bersama kita."));
            list.Add(new QuranVerse(C, T1, "QS. At-Taubah: 51",
                "قُلْ لَنْ يُصِيبَنَا إِلَّا مَا كَتَبَ اللَّهُ لَنَا هُوَ مَوْلَانَا",
                "Katakanlah: Tidak akan menimpa kami melainkan apa yang telah ditetapkan Allah bagi kami. Dialah pelindung kami."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Baqarah: 216",
                "وَعَسَىٰ أَنْ تَكْرَهُوا شَيْئًا وَهُوَ خَيْرٌ لَكُمْ",
                "Boleh jadi kamu tidak menyenangi sesuatu, padahal itu baik bagimu."));
            list.Add(new QuranVerse(C, T1, "QS. Yunus: 62",
                "أَلَا إِنَّ أَوْلِيَاءَ اللَّهِ لَا خَوْفٌ عَلَيْهِمْ وَلَا هُمْ يَحْزَنُونَ",
                "Ingatlah, sesungguhnya wali-wali Allah itu tidak ada rasa takut pada mereka dan mereka tidak bersedih hati."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Anfal: 2",
                "إِنَّمَا الْمُؤْمِنُونَ الَّذِينَ إِذَا ذُكِرَ اللَّهُ وَجِلَتْ قُلُوبُهُمْ",
                "Sesungguhnya orang-orang yang beriman adalah mereka yang apabila disebut nama Allah gemetar hatinya."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Fath: 4",
                "هُوَ الَّذِي أَنْزَلَ السَّكِينَةَ فِي قُلُوبِ الْمُؤْمِنِينَ",
                "Dialah yang telah menurunkan ketenangan ke dalam hati orang-orang mukmin."));
            list.Add(new QuranVerse(C, T1, "QS. Asy-Syu'ara: 62",
                "قَالَ كَلَّا ۖ إِنَّ مَعِيَ رَبِّي سَيَهْدِينِ",
                "Dia menjawab: Sekali-kali tidak! Sesungguhnya Tuhanku bersamaku, Dia akan memberi petunjuk kepadaku."));
            list.Add(new QuranVerse(C, T1, "QS. Asy-Syu'ara: 80",
                "وَإِذَا مَرِضْتُ فَهُوَ يَشْفِينِ",
                "Dan apabila aku sakit, Dialah yang menyembuhkan aku."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Anbiya: 87",
                "لَا إِلَٰهَ إِلَّا أَنْتَ سُبْحَانَكَ إِنِّي كُنْتُ مِنَ الظَّالِمِينَ",
                "Tidak ada tuhan selain Engkau, Mahasuci Engkau. Sungguh, aku termasuk orang-orang yang zalim."));
            list.Add(new QuranVerse(C, T1, "QS. Ali 'Imran: 139",
                "وَلَا تَهِنُوا وَلَا تَحْزَنُوا وَأَنْتُمُ الْأَعْلَوْنَ إِنْ كُنْتُمْ مُؤْمِنِينَ",
                "Dan janganlah kamu (merasa) lemah, dan jangan pula bersedih hati, sebab kamu paling tinggi derajatnya jika kamu orang beriman."));
            list.Add(new QuranVerse(C, T1, "QS. Yusuf: 86",
                "إِنَّمَا أَشْكُو بَثِّي وَحُزْنِي إِلَى اللَّهِ",
                "Hanya kepada Allah aku mengadukan kesusahan dan kesedihanku."));
            list.Add(new QuranVerse(C, T1, "QS. Al-Hijr: 97-98",
                "فَسَبِّحْ بِحَمْدِ رَبِّكَ وَكُنْ مِنَ السَّاجِدِينَ",
                "Maka bertasbihlah dengan memuji Tuhanmu dan jadilah engkau di antara orang-orang yang bersujud."));

            // =========================================================
            // SYUKUR (25 Ayat)
            // =========================================================
            list.Add(new QuranVerse(C, T2, "QS. Al-Baqarah: 152",
                "فَاذْكُرُونِي أَذْكُرْكُمْ وَاشْكُرُوا لِي وَلَا تَكْفُرُونِ",
                "Maka ingatlah kepada-Ku, Aku pun akan ingat kepadamu. Bersyukurlah kepada-Ku, dan janganlah kamu ingkar kepada-Ku."));
            list.Add(new QuranVerse(C, T2, "QS. Ibrahim: 7",
                "لَئِنْ شَكَرْتُمْ لَأَزِيدَنَّكُمْ",
                "Sesungguhnya jika kamu bersyukur, niscaya Aku akan menambah (nikmat) kepadamu."));
            list.Add(new QuranVerse(C, T2, "QS. Luqman: 12",
                "وَمَنْ يَشْكُرْ فَإِنَّمَا يَشْكُرُ لِنَفْسِهِ",
                "Dan barang siapa bersyukur (kepada Allah), maka sesungguhnya dia bersyukur untuk dirinya sendiri."));
            list.Add(new QuranVerse(C, T2, "QS. An-Nahl: 18",
                "وَإِنْ تَعُدُّوا نِعْمَةَ اللَّهِ لَا تُحْصُوهَا ۗ إِنَّ اللَّهَ لَغَفُورٌ رَحِيمٌ",
                "Dan jika kamu menghitung nikmat Allah, niscaya kamu tidak akan mampu menghitungnya. Sungguh, Allah Maha Pengampun, Maha Penyayang."));
            list.Add(new QuranVerse(C, T2, "QS. An-Nahl: 114",
                "وَاشْكُرُوا نِعْمَتَ اللَّهِ إِنْ كُنْتُمْ إِيَّاهُ تَعْبُدُونَ",
                "Dan syukurilah nikmat Allah, jika kamu hanya menyembah kepada-Nya."));
            list.Add(new QuranVerse(C, T2, "QS. Ar-Rahman: 13",
                "فَبِأَيِّ آلَاءِ رَبِّكُمَا تُكَذِّبَانِ",
                "Maka nikmat Tuhanmu yang manakah yang kamu dustakan?"));
            list.Add(new QuranVerse(C, T2, "QS. Ad-Duha: 11",
                "وَأَمَّا بِنِعْمَةِ رَبِّكَ فَحَدِّثْ",
                "Dan terhadap nikmat Tuhanmu, hendaklah engkau nyatakan (dengan bersyukur)."));
            list.Add(new QuranVerse(C, T2, "QS. An-Naml: 19",
                "رَبِّ أَوْزِعْنِي أَنْ أَشْكُرَ نِعْمَتَكَ الَّتِي أَنْعَمْتَ عَلَيَّ وَعَلَىٰ وَالِدَيَّ",
                "Ya Tuhanku, anugerahkanlah aku ilham untuk tetap mensyukuri nikmat-Mu yang telah Engkau anugerahkan kepadaku dan kepada kedua orang tuaku."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Baqarah: 172",
                "كُلُوا مِنْ طَيِّبَاتِ مَا رَزَقْنَاكُمْ وَاشْكُرُوا لِلَّهِ",
                "Makanlah dari rezeki yang baik yang Kami berikan kepada kamu dan bersyukurlah kepada Allah."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Baqarah: 201",
                "رَبَّنَا آتِنَا فِي الدُّنْيَا حَسَنَةً وَفِي الْآخِرَةِ حَسَنَةً وَقِنَا عَذَابَ النَّارِ",
                "Ya Tuhan kami, berilah kami kebaikan di dunia dan kebaikan di akhirat, dan lindungilah kami dari azab neraka."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Mulk: 23",
                "قُلْ هُوَ الَّذِي أَنْشَأَكُمْ وَجَعَلَ لَكُمُ السَّمْعَ وَالْأَبْصَارَ وَالْأَفْئِدَةَ ۖ قَلِيلًا مَا تَشْكُرُونَ",
                "Katakanlah: Dialah yang menciptakan kamu dan menjadikan pendengaran, penglihatan, dan hati nurani bagi kamu. (Tetapi) sedikit sekali kamu bersyukur."));
            list.Add(new QuranVerse(C, T2, "QS. An-Nahl: 78",
                "وَجَعَلَ لَكُمُ السَّمْعَ وَالْأَبْصَارَ وَالْأَفْئِدَةَ ۙ لَعَلَّكُمْ تَشْكُرُونَ",
                "Dan Dia memberimu pendengaran, penglihatan, dan hati nurani agar kamu bersyukur."));
            list.Add(new QuranVerse(C, T2, "QS. Saba: 13",
                "اعْمَلُوا آلَ دَاوُودَ شُكْرًا ۚ وَقَلِيلٌ مِنْ عِبَادِيَ الشَّكُورُ",
                "Bekerjalah wahai keluarga Dawud untuk bersyukur (kepada Allah). Dan sedikit sekali dari hamba-hamba-Ku yang bersyukur."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Kautsar: 1-2",
                "إِنَّا أَعْطَيْنَاكَ الْكَوْثَرَ ۝ فَصَلِّ لِرَبِّكَ وَانْحَرْ",
                "Sungguh, Kami telah memberimu (Muhammad) nikmat yang banyak. Maka laksanakanlah sholat karena Tuhanmu, dan berkurbanlah."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Insan: 3",
                "إِنَّا هَدَيْنَاهُ السَّبِيلَ إِمَّا شَاكِرًا وَإِمَّا كَفُورًا",
                "Sungguh, Kami telah menunjukkan kepadanya jalan yang lurus; ada yang bersyukur dan ada pula yang kufur."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Ankabut: 17",
                "فَابْتَغُوا عِنْدَ اللَّهِ الرِّزْقَ وَاعْبُدُوهُ وَاشْكُرُوا لَهُ",
                "Maka mintalah rezeki di sisi Allah, dan sembahlah Dia serta bersyukurlah kepada-Nya."));
            list.Add(new QuranVerse(C, T2, "QS. Az-Zumar: 7",
                "وَإِنْ تَشْكُرُوا يَرْضَهُ لَكُمْ",
                "Dan jika kamu bersyukur, Dia meridai kesyukuranmu itu."));
            list.Add(new QuranVerse(C, T2, "QS. An-Nisa: 147",
                "مَا يَفْعَلُ اللَّهُ بِعَذَابِكُمْ إِنْ شَكَرْتُمْ وَآمَنْتُمْ",
                "Allah tidak akan menyiksamu jika kamu bersyukur dan beriman."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Qasas: 73",
                "وَمِنْ رَحْمَتِهِ جَعَلَ لَكُمُ اللَّيْلَ وَالنَّهَارَ لِتَسْكُنُوا فِيهِ وَلِتَبْتَغُوا مِنْ فَضْلِهِ وَلَعَلَّكُمْ تَشْكُرُونَ",
                "Dan karena rahmat-Nya, Dia jadikan untukmu malam dan siang agar kamu beristirahat pada malam hari dan mencari karunia-Nya serta agar kamu bersyukur."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Ahqaf: 15",
                "رَبِّ أَوْزِعْنِي أَنْ أَشْكُرَ نِعْمَتَكَ الَّتِي أَنْعَمْتَ عَلَيَّ وَأَنْ أَعْمَلَ صَالِحًا تَرْضَاهُ",
                "Ya Tuhanku, tunjukilah aku untuk mensyukuri nikmat-Mu yang telah Engkau berikan kepadaku dan agar aku beramal saleh yang Engkau ridai."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Fatihah: 2",
                "الْحَمْدُ لِلَّهِ رَبِّ الْعَالَمِينَ",
                "Segala puji bagi Allah, Tuhan seluruh alam."));
            list.Add(new QuranVerse(C, T2, "QS. An-Naml: 40",
                "هَٰذَا مِنْ فَضْلِ رَبِّي لِيَبْلُوَنِي أَأَشْكُرُ أَمْ أَكْفُرُ",
                "Ini termasuk karunia Tuhanku untuk mengujiku apakah aku bersyukur atau mengingkari (nikmat-Nya)."));
            list.Add(new QuranVerse(C, T2, "QS. Ali 'Imran: 145",
                "وَسَنَجْزِي الشَّاكِرِينَ",
                "Dan Kami akan memberi balasan kepada orang-orang yang bersyukur."));
            list.Add(new QuranVerse(C, T2, "QS. Asy-Syura: 28",
                "وَهُوَ الَّذِي يُنَزِّلُ الْغَيْثَ مِنْ بَعْدِ مَا قَنَطُوا وَيَنْشُرُ رَحْمَتَهُ",
                "Dan Dialah yang menurunkan hujan setelah mereka berputus asa dan menyebarkan rahmat-Nya."));
            list.Add(new QuranVerse(C, T2, "QS. Al-Jatsiyah: 12",
                "وَلِتَبْتَغُوا مِنْ فَضْلِهِ وَلَعَلَّكُمْ تَشْكُرُونَ",
                "Dan agar kamu mencari sebagian karunia-Nya dan mudah-mudahan kamu bersyukur."));

            // =========================================================
            // ISTIGHFAR (25 Ayat)
            // =========================================================
            list.Add(new QuranVerse(C, T3, "QS. Az-Zumar: 53",
                "لَا تَقْنَطُوا مِنْ رَحْمَةِ اللَّهِ ۚ إِنَّ اللَّهَ يَغْفِرُ الذُّنُوبَ جَمِيعًا",
                "Janganlah kamu berputus asa dari rahmat Allah. Sesungguhnya Allah mengampuni dosa-dosa semuanya."));
            list.Add(new QuranVerse(C, T3, "QS. Nuh: 10",
                "اسْتَغْفِرُوا رَبَّكُمْ إِنَّهُ كَانَ غَفَّارًا",
                "Mohonlah ampunan kepada Tuhanmu, sungguh, Dia Maha Pengampun."));
            list.Add(new QuranVerse(C, T3, "QS. Hud: 3",
                "وَأَنِ اسْتَغْفِرُوا رَبَّكُمْ ثُمَّ تُوبُوا إِلَيْهِ يُمَتِّعْكُمْ مَتَاعًا حَسَنًا",
                "Dan hendaklah kamu memohon ampunan kepada Tuhanmu dan bertobat kepada-Nya, niscaya Dia akan memberimu kenikmatan yang baik."));
            list.Add(new QuranVerse(C, T3, "QS. Hud: 52",
                "وَيَا قَوْمِ اسْتَغْفِرُوا رَبَّكُمْ ثُمَّ تُوبُوا إِلَيْهِ يُرْسِلِ السَّمَاءَ عَلَيْكُمْ مِدْرَارًا",
                "Wahai kaumku! Mohonlah ampunan kepada Tuhanmu lalu bertobatlah kepada-Nya, niscaya Dia menurunkan hujan yang sangat deras kepadamu."));
            list.Add(new QuranVerse(C, T3, "QS. Hud: 90",
                "وَاسْتَغْفِرُوا رَبَّكُمْ ثُمَّ تُوبُوا إِلَيْهِ ۚ إِنَّ رَبِّي رَحِيمٌ وَدُودٌ",
                "Dan mohonlah ampunan kepada Tuhanmu kemudian bertobatlah kepada-Nya. Sungguh, Tuhanku Maha Penyayang, Maha Pengasih."));
            list.Add(new QuranVerse(C, T3, "QS. Ali 'Imran: 135",
                "وَمَنْ يَغْفِرُ الذُّنُوبَ إِلَّا اللَّهُ",
                "Dan siapa lagi yang dapat mengampuni dosa-dosa selain Allah?"));
            list.Add(new QuranVerse(C, T3, "QS. Ali 'Imran: 16",
                "رَبَّنَا إِنَّنَا آمَنَّا فَاغْفِرْ لَنَا ذُنُوبَنَا وَقِنَا عَذَابَ النَّارِ",
                "Ya Tuhan kami, kami benar-benar beriman, maka ampunilah dosa-dosa kami dan lindungilah kami dari azab neraka."));
            list.Add(new QuranVerse(C, T3, "QS. Ali 'Imran: 193",
                "رَبَّنَا فَاغْفِرْ لَنَا ذُنُوبَنَا وَكَفِّرْ عَنَّا سَيِّئَاتِنَا وَتَوَفَّنَا مَعَ الْأَبْرَارِ",
                "Ya Tuhan kami, ampunilah dosa-dosa kami, hapuslah kesalahan-kesalahan kami, dan wafatkanlah kami beserta orang-orang yang berbakti."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Baqarah: 222",
                "إِنَّ اللَّهَ يُحِبُّ التَّوَّابِينَ وَيُحِبُّ الْمُتَطَهِّرِينَ",
                "Sungguh, Allah menyukai orang yang bertobat dan menyukai orang yang menyucikan diri."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Baqarah: 285",
                "غُفْرَانَكَ رَبَّنَا وَإِلَيْكَ الْمَصِيرُ",
                "Ampunilah kami ya Tuhan kami, dan kepada-Mu tempat kembali."));
            list.Add(new QuranVerse(C, T3, "QS. An-Nisa: 110",
                "وَمَنْ يَعْمَلْ سُوءًا أَوْ يَظْلِمْ نَفْسَهُ ثُمَّ يَسْتَغْفِرِ اللَّهَ يَجِدِ اللَّهَ غَفُورًا رَحِيمًا",
                "Barang siapa berbuat kejahatan atau menganiaya dirinya sendiri, kemudian memohon ampunan kepada Allah, niscaya dia mendapati Allah Maha Pengampun, Maha Penyayang."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Anfal: 33",
                "وَمَا كَانَ اللَّهُ مُعَذِّبَهُمْ وَهُمْ يَسْتَغْفِرُونَ",
                "Dan tidaklah Allah akan mengazab mereka, sedang mereka memohon ampunan."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Muzzammil: 20",
                "وَاسْتَغْفِرُوا اللَّهَ ۖ إِنَّ اللَّهَ غَفُورٌ رَحِيمٌ",
                "Dan mohonlah ampunan kepada Allah; sungguh, Allah Maha Pengampun, Maha Penyayang."));
            list.Add(new QuranVerse(C, T3, "QS. Al-A'raf: 23",
                "رَبَّنَا ظَلَمْنَا أَنْفُسَنَا وَإِنْ لَمْ تَغْفِرْ لَنَا وَتَرْحَمْنَا لَنَكُونَنَّ مِنَ الْخَاسِرِينَ",
                "Ya Tuhan kami, kami telah menzalimi diri kami sendiri. Jika Engkau tidak mengampuni kami dan memberi rahmat kepada kami, niscaya kami termasuk orang-orang yang rugi."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Mu'minun: 118",
                "رَبِّ اغْفِرْ وَارْحَمْ وَأَنْتَ خَيْرُ الرَّاحِمِينَ",
                "Ya Tuhanku, berilah ampunan dan berilah rahmat, dan Engkau adalah pemberi rahmat yang terbaik."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Qasas: 16",
                "رَبِّ إِنِّي ظَلَمْتُ نَفْسِي فَاغْفِرْ لِي",
                "Ya Tuhanku, sesungguhnya aku telah menzalimi diriku sendiri, maka ampunilah aku."));
            list.Add(new QuranVerse(C, T3, "QS. Ibrahim: 41",
                "رَبَّنَا اغْفِرْ لِي وَلِوَالِدَيَّ وَلِلْمُؤْمِنِينَ يَوْمَ يَقُومُ الْحِسَابُ",
                "Ya Tuhan kami, ampunilah aku dan kedua ibu bapakku serta semua orang yang beriman pada hari perhitungan."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Hasyr: 10",
                "رَبَّنَا اغْفِرْ لَنَا وَلِإِخْوَانِنَا الَّذِينَ سَبَقُونَا بِالْإِيمَانِ",
                "Ya Tuhan kami, ampunilah kami dan saudara-saudara kami yang telah beriman lebih dahulu dari kami."));
            list.Add(new QuranVerse(C, T3, "QS. At-Tahrim: 8",
                "يَا أَيُّهَا الَّذِينَ آمَنُوا تُوبُوا إِلَى اللَّهِ تَوْبَةً نَصُوحًا",
                "Wahai orang-orang yang beriman! Bertobatlah kepada Allah dengan tobat yang semurni-murninya (tobat nasuha)."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Furqan: 70",
                "إِلَّا مَنْ تَابَ وَآمَنَ وَعَمِلَ عَمَلًا صَالِحًا فَأُولَٰئِكَ يُبَدِّلُ اللَّهُ سَيِّئَاتِهِمْ حَسَنَاتٍ",
                "Kecuali orang-orang yang bertobat, beriman, dan mengerjakan kebajikan; maka kejahatan mereka diganti Allah dengan kebaikan."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Hijr: 49",
                "نَبِّئْ عِبَادِي أَنِّي أَنَا الْغَفُورُ الرَّحِيمُ",
                "Kabarkanlah kepada hamba-hamba-Ku, bahwa Akulah Yang Maha Pengampun, Maha Penyayang."));
            list.Add(new QuranVerse(C, T3, "QS. Taha: 82",
                "وَإِنِّي لَغَفَّارٌ لِمَنْ تَابَ وَآمَنَ وَعَمِلَ صَالِحًا ثُمَّ اهْتَدَىٰ",
                "Dan sungguh, Aku Maha Pengampun bagi yang bertobat, beriman, dan berbuat kebajikan, kemudian tetap dalam petunjuk."));
            list.Add(new QuranVerse(C, T3, "QS. An-Nasr: 3",
                "فَسَبِّحْ بِحَمْدِ رَبِّكَ وَاسْتَغْفِرْهُ ۚ إِنَّهُ كَانَ تَوَّابًا",
                "Maka bertasbihlah dengan memuji Tuhanmu dan mohonlah ampunan kepada-Nya. Sungguh, Dia Maha Penerima tobat."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Buruj: 14",
                "وَهُوَ الْغَفُورُ الْوَدُودُ",
                "Dan Dialah Yang Maha Pengampun lagi Maha Pengasih."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Baqarah: 199",
                "وَاسْتَغْفِرُوا اللَّهَ ۚ إِنَّ اللَّهَ غَفُورٌ رَحِيمٌ",
                "Dan mohonlah ampunan kepada Allah. Sungguh, Allah Maha Pengampun, Maha Penyayang."));

            // =========================================================
            // SEMANGAT BERAMAL (25 Ayat)
            // =========================================================
            list.Add(new QuranVerse(C, T4, "QS. Al-Ankabut: 45",
                "إِنَّ الصَّلَاةَ تَنْهَىٰ عَنِ الْفَحْشَاءِ وَالْمُنْكَرِ",
                "Sesungguhnya sholat itu mencegah dari perbuatan keji dan mungkar."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Asr: 1-3",
                "وَالْعَصْرِ ۝ إِنَّ الْإِنْسَانَ لَفِي خُسْرٍ ۝ إِلَّا الَّذِينَ آمَنُوا وَعَمِلُوا الصَّالِحَاتِ",
                "Demi masa, sungguh manusia berada dalam kerugian, kecuali orang-orang yang beriman dan mengerjakan kebajikan."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Isra: 7",
                "إِنْ أَحْسَنْتُمْ أَحْسَنْتُمْ لِأَنْفُسِكُمْ",
                "Jika kamu berbuat baik, (berarti) kamu berbuat baik bagi dirimu sendiri."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Jumu'ah: 9",
                "يَا أَيُّهَا الَّذِينَ آمَنُوا إِذَا نُودِيَ لِلصَّلَاةِ مِنْ يَوْمِ الْجُمُعَةِ فَاسْعَوْا إِلَىٰ ذِكْرِ اللَّهِ",
                "Wahai orang-orang yang beriman! Apabila telah diseru untuk melaksanakan sholat pada hari Jumat, maka segeralah kamu mengingat Allah."));
            list.Add(new QuranVerse(C, T4, "QS. Luqman: 17",
                "يَا بُنَيَّ أَقِمِ الصَّلَاةَ وَأْمُرْ بِالْمَعْرُوفِ وَانْهَ عَنِ الْمُنْكَرِ وَاصْبِرْ عَلَىٰ مَا أَصَابَكَ",
                "Wahai anakku! Laksanakanlah sholat, suruhlah berbuat yang makruf, cegahlah dari yang mungkar, dan bersabarlah terhadap apa yang menimpamu."));
            list.Add(new QuranVerse(C, T4, "QS. Taha: 114",
                "رَبِّ زِدْنِي عِلْمًا",
                "Ya Tuhanku, tambahkanlah ilmu kepadaku."));
            list.Add(new QuranVerse(C, T4, "QS. Ghafir: 60",
                "ادْعُونِي أَسْتَجِبْ لَكُمْ",
                "Berdoalah kepada-Ku, niscaya akan Aku perkenankan bagimu."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Baqarah: 148",
                "فَاسْتَبِقُوا الْخَيْرَاتِ",
                "Maka berlomba-lombalah kamu dalam kebaikan."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Baqarah: 261",
                "مَثَلُ الَّذِينَ يُنْفِقُونَ أَمْوَالَهُمْ فِي سَبِيلِ اللَّهِ كَمَثَلِ حَبَّةٍ أَنْبَتَتْ سَبْعَ سَنَابِلَ",
                "Perumpamaan orang yang menginfakkan hartanya di jalan Allah seperti sebutir biji yang menumbuhkan tujuh tangkai."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Maidah: 2",
                "وَتَعَاوَنُوا عَلَى الْبِرِّ وَالتَّقْوَىٰ",
                "Dan tolong-menolonglah kamu dalam (mengerjakan) kebajikan dan takwa."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Kahfi: 30",
                "إِنَّا لَا نُضِيعُ أَجْرَ مَنْ أَحْسَنَ عَمَلًا",
                "Sungguh, Kami tidak akan menyia-nyiakan pahala orang yang mengerjakan perbuatan baik."));
            list.Add(new QuranVerse(C, T4, "QS. An-Nahl: 97",
                "مَنْ عَمِلَ صَالِحًا مِنْ ذَكَرٍ أَوْ أُنْثَىٰ وَهُوَ مُؤْمِنٌ فَلَنُحْيِيَنَّهُ حَيَاةً طَيِّبَةً",
                "Barang siapa mengerjakan kebajikan, baik laki-laki maupun perempuan dalam keadaan beriman, pasti akan Kami berikan kepadanya kehidupan yang baik."));
            list.Add(new QuranVerse(C, T4, "QS. Az-Zalzalah: 7",
                "فَمَنْ يَعْمَلْ مِثْقَالَ ذَرَّةٍ خَيْرًا يَرَهُ",
                "Maka barang siapa mengerjakan kebaikan seberat zarrah, niscaya dia akan melihat (balasan)nya."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Mulk: 2",
                "لِيَبْلُوَكُمْ أَيُّكُمْ أَحْسَنُ عَمَلًا",
                "Untuk menguji kamu, siapa di antara kamu yang lebih baik amalnya."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Ankabut: 69",
                "وَالَّذِينَ جَاهَدُوا فِينَا لَنَهْدِيَنَّهُمْ سُبُلَنَا",
                "Dan orang-orang yang berjihad untuk (mencari keridaan) Kami, Kami akan tunjukkan kepada mereka jalan-jalan Kami."));
            list.Add(new QuranVerse(C, T4, "QS. Ali 'Imran: 133",
                "وَسَارِعُوا إِلَىٰ مَغْفِرَةٍ مِنْ رَبِّكُمْ وَجَنَّةٍ عَرْضُهَا السَّمَاوَاتُ وَالْأَرْضُ",
                "Dan bersegeralah kamu mencari ampunan dari Tuhanmu dan mendapatkan surga yang luasnya seluas langit dan bumi."));
            list.Add(new QuranVerse(C, T4, "QS. Ali 'Imran: 134",
                "وَالْكَاظِمِينَ الْغَيْظَ وَالْعَافِينَ عَنِ النَّاسِ ۗ وَاللَّهُ يُحِبُّ الْمُحْسِنِينَ",
                "Orang-orang yang menahan amarahnya dan memaafkan kesalahan orang lain. Dan Allah mencintai orang-orang yang berbuat kebaikan."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Hujurat: 13",
                "إِنَّ أَكْرَمَكُمْ عِنْدَ اللَّهِ أَتْقَاكُمْ",
                "Sungguh, yang paling mulia di antara kamu di sisi Allah ialah orang yang paling bertakwa."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Baqarah: 195",
                "وَأَحْسِنُوا ۛ إِنَّ اللَّهَ يُحِبُّ الْمُحْسِنِينَ",
                "Dan berbuat baiklah. Sungguh, Allah menyukai orang-orang yang berbuat baik."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Baqarah: 197",
                "وَتَزَوَّدُوا فَإِنَّ خَيْرَ الزَّادِ التَّقْوَىٰ",
                "Bawalah bekal, karena sesungguhnya sebaik-baik bekal adalah takwa."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Insyirah: 7-8",
                "فَإِذَا فَرَغْتَ فَانْصَبْ ۝ وَإِلَىٰ رَبِّكَ فَارْغَبْ",
                "Maka apabila engkau telah selesai (dari suatu urusan), tetaplah bekerja keras (untuk urusan yang lain), dan hanya kepada Tuhanmulah engkau berharap."));
            list.Add(new QuranVerse(C, T4, "QS. At-Taubah: 105",
                "وَقُلِ اعْمَلُوا فَسَيَرَى اللَّهُ عَمَلَكُمْ وَرَسُولُهُ وَالْمُؤْمِنُونَ",
                "Dan katakanlah: Bekerjalah kamu, maka Allah akan melihat pekerjaanmu, begitu juga Rasul-Nya dan orang-orang mukmin."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Qasas: 77",
                "وَأَحْسِنْ كَمَا أَحْسَنَ اللَّهُ إِلَيْكَ",
                "Dan berbuat baiklah (kepada orang lain) sebagaimana Allah telah berbuat baik kepadamu."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Hadid: 21",
                "سَابِقُوا إِلَىٰ مَغْفِرَةٍ مِنْ رَبِّكُمْ",
                "Berlomba-lombalah kamu untuk mendapatkan ampunan dari Tuhanmu."));
            list.Add(new QuranVerse(C, T4, "QS. Fathir: 29",
                "إِنَّ الَّذِينَ يَتْلُونَ كِتَابَ اللَّهِ وَأَقَامُوا الصَّلَاةَ وَأَنْفَقُوا مِمَّا رَزَقْنَاهُمْ",
                "Sesungguhnya orang-orang yang selalu membaca Kitab Allah, melaksanakan sholat, dan menginfakkan sebagian rezeki yang Kami anugerahkan kepada mereka."));
        }
    }
}
