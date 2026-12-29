using System.Collections.Generic;

namespace AlarmSholat.Models.Data
{
    internal static class DzikirData
    {
        public static void AddAll(List<QuranVerse> list)
        {
            const string C = ReminderCategories.Dzikir;
            const string T1 = ReminderThemes.Calm;
            const string T2 = ReminderThemes.Gratitude;
            const string T3 = ReminderThemes.Istighfar;
            const string T4 = ReminderThemes.GoodDeeds;

            // =========================================================
            // PENENANG HATI (25 Dzikir & Doa)
            // =========================================================
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "لَا حَوْلَ وَلَا قُوَّةَ إِلَّا بِاللَّهِ",
                "Tiada daya dan tiada upaya kecuali dengan pertolongan Allah (perbendaharaan surga)."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "اللَّهُمَّ إِنِّي أَعُوذُ بِكَ مِنَ الْهَمِّ وَالْحَزَنِ",
                "Ya Allah, aku berlindung kepada-Mu dari kegelisahan dan kesedihan."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "حَسْبُنَا اللَّهُ وَنِعْمَ الْوَكِيلُ",
                "Cukuplah Allah menjadi penolong kami, dan Allah adalah sebaik-baik pelindung."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "يَا حَيُّ يَا قَيُّومُ بِرَحْمَتِكَ أَسْتَغِيثُ",
                "Wahai Zat Yang Mahahidup lagi Mahamandiri, dengan rahmat-Mu aku memohon pertolongan."));
            list.Add(new QuranVerse(C, T1, "HR. Ibnu Hibban",
                "اللَّهُمَّ لَا سَهْلَ إِلَّا مَا جَعَلْتَهُ سَهْلًا وَأَنْتَ تَجْعَلُ الْحَزْنَ إِذَا شِئْتَ سَهْلًا",
                "Ya Allah, tidak ada kemudahan kecuali yang Engkau jadikan mudah, dan Engkau menjadikan kesedihan mudah jika Engkau kehendaki."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "اللَّهُمَّ أَنْتَ السَّلَامُ وَمِنْكَ السَّلَامُ تَبَارَكْتَ يَا ذَا الْجَلَالِ وَالْإِكْرَامِ",
                "Ya Allah, Engkau adalah sumber keselamatan dan dari-Mu datang keselamatan. Mahasuci Engkau wahai Pemilik keagungan dan kemuliaan."));
            list.Add(new QuranVerse(C, T1, "HR. Abu Dawud",
                "حَسْبِيَ اللَّهُ لَا إِلَٰهَ إِلَّا هُوَ ۖ عَلَيْهِ تَوَكَّلْتُ وَهُوَ رَبُّ الْعَرْشِ الْعَظِيمِ",
                "Cukuplah Allah bagiku, tiada Tuhan selain Dia. Kepada-Nya aku bertawakal, dan Dialah Tuhan Pemilik 'Arsy yang agung."));
            list.Add(new QuranVerse(C, T1, "HR. Abu Dawud & Tirmidzi",
                "بِسْمِ اللَّهِ الَّذِي لَا يَضُرُّ مَعَ اسْمِهِ شَيْءٌ فِي الْأَرْضِ وَلَا فِي السَّمَاءِ وَهُوَ السَّمِيعُ الْعَلِيمُ",
                "Dengan nama Allah yang bersama nama-Nya tidak ada sesuatu pun di bumi dan langit yang membahayakan. Dia Maha Mendengar lagi Maha Mengetahui."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "أَعُوذُ بِكَلِمَاتِ اللَّهِ التَّامَّاتِ مِنْ شَرِّ مَا خَلَقَ",
                "Aku berlindung dengan kalimat-kalimat Allah yang sempurna dari kejahatan segala makhluk-Nya."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "يَا مُقَلِّبَ الْقُلُوبِ ثَبِّتْ قَلْبِي عَلَىٰ دِينِكَ",
                "Wahai Zat yang membolak-balikkan hati, teguhkanlah hatiku di atas agama-Mu."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "اللَّهُمَّ مُصَرِّفَ الْقُلُوبِ صَرِّفْ قُلُوبَنَا عَلَىٰ طَاعَتِكَ",
                "Ya Allah, Pengarah segala hati, arahkanlah hati kami untuk senantiasa taat kepada-Mu."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "لَا إِلَٰهَ إِلَّا اللَّهُ الْعَظِيمُ الْحَلِيمُ",
                "Tiada Tuhan selain Allah Yang Mahaagung lagi Maha Penyantun."));
            list.Add(new QuranVerse(C, T1, "HR. Ahmad",
                "اللَّهُمَّ اجْعَلِ الْقُرْآنَ رَبِيعَ قَلْبِي وَنُورَ صَدْرِي وَجَلَاءَ حُزْنِي وَذَهَابَ هَمِّي",
                "Ya Allah, jadikanlah Al-Qur'an sebagai penyejuk hatiku, cahaya dadaku, pelipur kesedihanku, dan penghilang kegelisahanku."));
            list.Add(new QuranVerse(C, T1, "HR. Abu Dawud",
                "اللَّهُمَّ رَحْمَتَكَ أَرْجُو فَلَا تَكِلْنِي إِلَىٰ نَفْسِي طَرْفَةَ عَيْنٍ",
                "Ya Allah, hanya rahmat-Mu yang aku harapkan. Jangan Engkau serahkan urusanku kepada diriku sendiri walau sekejap mata."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "اللَّهُمَّ إِنِّي أَعُوذُ بِكَ مِنَ الْعَجْزِ وَالْكَسَلِ وَالْجُبْنِ وَالْبُخْلِ",
                "Ya Allah, aku berlindung kepada-Mu dari rasa lemah, malas, pengecut, dan sifat kikir."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "اللَّهُمَّ أَصْلِحْ لِي دِينِي الَّذِي هُوَ عِصْمَةُ أَمْرِي وَأَصْلِحْ لِي دُنْيَايَ",
                "Ya Allah, perbaikilah agamaku yang menjadi pelindung urusanku, dan perbaikilah duniaku tempat aku hidup."));
            list.Add(new QuranVerse(C, T1, "HR. Nasa'i",
                "اللَّهُمَّ بِعِلْمِكَ الْغَيْبَ وَقُدْرَتِكَ عَلَى الْخَلْقِ أَحْيِنِي مَا عَلِمْتَ الْحَيَاةَ خَيْرًا لِي",
                "Ya Allah, dengan ilmu dan kekuasaan-Mu, hidupkanlah aku selama hidup itu baik bagiku."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "اللَّهُمَّ اقْسِمْ لَنَا مِنْ خَشْيَتِكَ مَا تَحُولُ بِهِ بَيْنَنَا وَبَيْنَ مَعَاصِيكَ",
                "Ya Allah, anugerahkanlah kepada kami rasa takut kepada-Mu yang menghalangi kami dari bermaksiat kepada-Mu."));
            list.Add(new QuranVerse(C, T1, "HR. Abu Dawud",
                "اللَّهُمَّ عَافِنِي فِي بَدَنِي اللَّهُمَّ عَافِنِي فِي سَمْعِي اللَّهُمَّ عَافِنِي فِي بَصَرِي",
                "Ya Allah, sehatkanlah badanku, sehatkanlah pendengaranku, dan sehatkanlah penglihatanku."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "إِذَا اسْتَيْقَظْتَ فَقُلِ الْحَمْدُ لِلَّهِ الَّذِي عَافَانِي فِي جَسَدِي وَرَدَّ عَلَيَّ رُوحِي",
                "Segala puji bagi Allah yang telah memberikan kesehatan pada tubuhku dan mengembalikan ruhku."));
            list.Add(new QuranVerse(C, T1, "Al-Ma'tsurat",
                "اللَّهُمَّ إِنَّا نَسْأَلُكَ قَلْبًا سَلِيمًا وَلِسَانًا صَادِقًا",
                "Ya Allah, kami memohon kepada-Mu hati yang bersih (tenang) dan lisan yang jujur."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "سُبْحَانَ اللَّهِ وَالْحَمْدُ لِلَّهِ وَلَا إِلَٰهَ إِلَّا اللَّهُ وَاللَّهُ أَكْبَرُ",
                "Mahasuci Allah, segala puji bagi Allah, tiada Tuhan selain Allah, dan Allah Mahabesar."));
            list.Add(new QuranVerse(C, T1, "QS. Ali 'Imran: 8",
                "رَبَّنَا لَا تُزِغْ قُلُوبَنَا بَعْدَ إِذْ هَدَيْتَنَا وَهَبْ لَنَا مِنْ لَدُنْكَ رَحْمَةً",
                "Ya Tuhan kami, janganlah Engkau condongkan hati kami kepada kesesatan setelah Engkau beri petunjuk, dan karuniakan rahmat-Mu."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "اللَّهُمَّ قَنِّعْنِي بِمَا رَزَقْتَنِي وَبَارِكْ لِي فِيهِ",
                "Ya Allah, jadikanlah aku merasa cukup dengan rezeki yang Engkau berikan, dan berkahilah ia bagiku."));
            list.Add(new QuranVerse(C, T1, "Hisnul Muslim",
                "تَوَكَّلْتُ عَلَى الْحَيِّ الَّذِي لَا يَمُوتُ",
                "Aku bertawakal kepada Allah Zat Yang Mahahidup dan tidak pernah mati."));

            // =========================================================
            // SYUKUR (25 Dzikir & Doa)
            // =========================================================
            list.Add(new QuranVerse(C, T2, "Dzikir Utama",
                "الْحَمْدُ لِلَّهِ حَمْدًا كَثِيرًا طَيِّبًا مُبَارَكًا فِيهِ",
                "Segala puji bagi Allah dengan pujian yang banyak, baik, dan penuh keberkahan."));
            list.Add(new QuranVerse(C, T2, "HR. Abu Dawud",
                "اللَّهُمَّ أَعِنِّي عَلَىٰ ذِكْرِكَ وَشُكْرِكَ وَحُسْنِ عِبَادَتِكَ",
                "Ya Allah, tolonglah aku agar senantiasa mengingat-Mu, bersyukur kepada-Mu, dan memperbaiki ibadah kepada-Mu."));
            list.Add(new QuranVerse(C, T2, "HR. Abu Dawud & Nasa'i",
                "رَضِيتُ بِاللَّهِ رَبًّا وَبِالْإِسْلَامِ دِينًا وَبِمُحَمَّدٍ نَبِيًّا",
                "Aku rida Allah sebagai Tuhanku, Islam sebagai agamaku, dan Muhammad sebagai nabiku."));
            list.Add(new QuranVerse(C, T2, "Dzikir Pagi (HR. Abu Dawud)",
                "اللَّهُمَّ مَا أَصْبَحَ بِي مِنْ نِعْمَةٍ فَمِنْكَ وَحْدَكَ لَا شَرِيكَ لَكَ فَلَكَ الْحَمْدُ وَلَكَ الشُّكْرُ",
                "Ya Allah, nikmat apa pun yang aku terima pagi ini semata dari-Mu saja. Bagi-Mu segala puji dan syukur."));
            list.Add(new QuranVerse(C, T2, "Dzikir Petang (HR. Abu Dawud)",
                "اللَّهُمَّ مَا أَمْسَىٰ بِي مِنْ نِعْمَةٍ فَمِنْكَ وَحْدَكَ لَا شَرِيكَ لَكَ فَلَكَ الْحَمْدُ وَلَكَ الشُّكْرُ",
                "Ya Allah, nikmat apa pun yang aku terima petang ini semata dari-Mu saja. Bagi-Mu segala puji dan syukur."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "الْحَمْدُ لِلَّهِ الَّذِي بِنِعْمَتِهِ تَتِمُّ الصَّالِحَاتُ",
                "Segala puji bagi Allah yang dengan nikmat-Nya segala kebaikan menjadi sempurna."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "الْحَمْدُ لِلَّهِ عَلَىٰ كُلِّ حَالٍ",
                "Segala puji bagi Allah dalam setiap keadaan."));
            list.Add(new QuranVerse(C, T2, "Dzikir Pagi (HR. Muslim)",
                "أَصْبَحْنَا وَأَصْبَحَ الْمُلْكُ لِلَّهِ وَالْحَمْدُ لِلَّهِ",
                "Kami memasuki waktu pagi dan seluruh kerajaan alam milik Allah. Segala puji bagi Allah."));
            list.Add(new QuranVerse(C, T2, "Dzikir Petang (HR. Muslim)",
                "أَمْسَيْنَا وَأَمْسَى الْمُلْكُ لِلَّهِ وَالْحَمْدُ لِلَّهِ",
                "Kami memasuki waktu petang dan seluruh kerajaan alam milik Allah. Segala puji bagi Allah."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "الْحَمْدُ لِلَّهِ الَّذِي أَحْيَانَا بَعْدَ مَا أَمَاتَنَا وَإِلَيْهِ النُّشُورُ",
                "Segala puji bagi Allah yang menghidupkan kami setelah mematikan (tidur) kami, dan kepada-Nya kami dibangkitkan."));
            list.Add(new QuranVerse(C, T2, "Doa Makan (HR. Abu Dawud)",
                "الْحَمْدُ لِلَّهِ الَّذِي أَطْعَمَنَا وَسَقَانَا وَجَعَلَنَا مُسْلِمِينَ",
                "Segala puji bagi Allah yang memberi kami makan dan minum serta menjadikan kami golongan muslimin."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "سُبْحَانَ اللَّهِ وَبِحَمْدِهِ عَدَدَ خَلْقِهِ وَرِضَا نَفْسِهِ وَزِنَةَ عَرْشِهِ وَمِدَادَ كَلِمَاتِهِ",
                "Mahasuci Allah dan segala puji bagi-Nya sebanyak bilangan makhluk-Nya, keridaan-Nya, berat 'Arsy-Nya, dan tinta kalimat-Nya."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari & Muslim",
                "لَا إِلَٰهَ إِلَّا اللَّهُ وَحْدَهُ لَا شَرِيكَ لَهُ لَهُ الْمُلْكُ وَلَهُ الْحَمْدُ وَهُوَ عَلَىٰ كُلِّ شَيْءٍ قَدِيرٌ",
                "Tiada Tuhan selain Allah Yang Maha Esa. Milik-Nya kerajaan dan pujian, dan Dia Mahakuasa atas segala sesuatu."));
            list.Add(new QuranVerse(C, T2, "Doa Syukur",
                "رَبِّ لَكَ الْحَمْدُ كَمَا يَنْبَغِي لِجَلَالِ وَجْهِكَ وَلِعَظِيمِ سُلْطَانِكَ",
                "Ya Tuhanku, bagi-Mu segala puji sebagaimana layaknya keagungan wajah-Mu dan kebesaran kekuasaan-Mu."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "اللَّهُمَّ لَكَ الْحَمْدُ أَنْتَ نُورُ السَّمَاوَاتِ وَالْأَرْضِ وَمَنْ فِيهِنَّ",
                "Ya Allah, bagi-Mu segala puji. Engkau adalah cahaya langit dan bumi beserta seluruh isinya."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "سُبْحَانَ اللَّهِ الْعَظِيمِ وَبِحَمْدِهِ",
                "Mahasuci Allah Yang Mahaagung dan segala puji bagi-Nya."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "اللَّهُمَّ اجْعَلْنِي لَكَ شَكَّارًا لَكَ ذَكَّارًا",
                "Ya Allah, jadikanlah aku hamba yang banyak bersyukur dan banyak mengingat-Mu."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ الْعَفْوَ وَالْعَافِيَةَ فِي دِينِي وَدُنْيَايَ وَأَهْلِي وَمَالِي",
                "Ya Allah, aku memohon ampunan dan keselamatan dalam agama, dunia, keluarga, dan hartaku."));
            list.Add(new QuranVerse(C, T2, "Doa Perjalanan (HR. Muslim)",
                "سُبْحَانَ الَّذِي سَخَّرَ لَنَا هَٰذَا وَمَا كُنَّا لَهُ مُقْرِنِينَ",
                "Mahasuci Allah yang telah menundukkan semua ini bagi kami, padahal kami sebelumnya tidak mampu menguasainya."));
            list.Add(new QuranVerse(C, T2, "Doa Nikmat",
                "اللَّهُمَّ أَدِمْ عَلَيْنَا نِعْمَةَ الْإِيمَانِ وَالْإِسْلَامِ وَالصِّحَّةِ",
                "Ya Allah, kekalkanlah atas kami nikmat iman, Islam, dan kesehatan."));
            list.Add(new QuranVerse(C, T2, "Shalawat Pendek",
                "اللَّهُمَّ صَلِّ وَسَلِّمْ عَلَىٰ نَبِيِّنَا مُحَمَّدٍ",
                "Ya Allah, limpahkanlah shalawat dan salam kepada Nabi kami Muhammad."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "الْحَمْدُ لِلَّهِ الَّذِي كَسَانِي هَٰذَا وَرَزَقَنِيهِ مِنْ غَيْرِ حَوْلٍ مِنِّي وَلَا قُوَّةٍ",
                "Segala puji bagi Allah yang memakaikan dan mengaruniakan ini kepadaku tanpa daya dan kekuatanku."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "تَبَارَكَ الَّذِي بِيَدِهِ الْمُلْكُ وَهُوَ عَلَىٰ كُلِّ شَيْءٍ قَدِيرٌ",
                "Mahasuci Allah yang di tangan-Nya segala kerajaan, dan Dia Mahakuasa atas segala sesuatu."));
            list.Add(new QuranVerse(C, T2, "Al-Ma'tsurat",
                "يَا رَبِّ لَكَ الشُّكْرُ عَلَىٰ نِعْمَةِ الْهِدَايَةِ وَالْقُرْآنِ",
                "Ya Tuhanku, bagi-Mu segala syukur atas nikmat hidayah dan Al-Qur'an."));
            list.Add(new QuranVerse(C, T2, "Dzikir Harian",
                "الْحَمْدُ لِلَّهِ رَبِّ الْعَالَمِينَ حَمْدًا يُوَافِي نِعَمَهُ وَيُكَافِئُ مَزِيدَهُ",
                "Segala puji bagi Allah Tuhan semesta alam dengan pujian yang sebanding nikmat-Nya dan menjamin tambahan karunia-Nya."));

            // =========================================================
            // ISTIGHFAR (25 Dzikir & Doa)
            // =========================================================
            list.Add(new QuranVerse(C, T3, "HR. Bukhari (Sayyidul Istighfar)",
                "اللَّهُمَّ أَنْتَ رَبِّي لَا إِلَٰهَ إِلَّا أَنْتَ خَلَقْتَنِي وَأَنَا عَبْدُكَ أَبُوءُ بِذَنْبِي فَاغْفِرْ لِي",
                "Ya Allah, Engkau Tuhanku, tiada Tuhan selain Engkau. Aku mengakui dosaku, maka ampunilah aku (Sayyidul Istighfar)."));
            list.Add(new QuranVerse(C, T3, "Dzikir Utama",
                "أَسْتَغْفِرُ اللَّهَ الْعَظِيمَ وَأَتُوبُ إِلَيْهِ",
                "Aku memohon ampunan kepada Allah Yang Mahaagung dan aku bertobat kepada-Nya."));
            list.Add(new QuranVerse(C, T3, "HR. Abu Dawud & Tirmidzi",
                "أَسْتَغْفِرُ اللَّهَ الْعَظِيمَ الَّذِي لَا إِلَٰهَ إِلَّا هُوَ الْحَيُّ الْقَيُّومُ وَأَتُوبُ إِلَيْهِ",
                "Aku memohon ampun kepada Allah Yang Mahaagung, tiada Tuhan selain Dia Yang Mahahidup lagi Mahamandiri, dan aku bertobat kepada-Nya."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim (Setelah Sholat)",
                "أَسْتَغْفِرُ اللَّهَ (٣×)",
                "Aku memohon ampun kepada Allah (dibaca tiga kali setelah salam sholat)."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi (Kaffaratul Majelis)",
                "سُبْحَانَكَ اللَّهُمَّ وَبِحَمْدِكَ أَشْهَدُ أَنْ لَا إِلَٰهَ إِلَّا أَنْتَ أَسْتَغْفِرُكَ وَأَتُوبُ إِلَيْكَ",
                "Mahasuci Engkau ya Allah dan segala puji bagi-Mu. Aku bersaksi tiada Tuhan selain Engkau, aku memohon ampun dan bertobat kepada-Mu."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi (Lailatul Qadar)",
                "اللَّهُمَّ إِنَّكَ عَفُوٌّ تُحِبُّ الْعَفْوَ فَاعْفُ عَنِّي",
                "Ya Allah, sesungguhnya Engkau Maha Pemaaf dan mencintai maaf, maka maafkanlah aku."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "اللَّهُمَّ اغْفِرْ لِي ذَنْبِي كُلَّهُ دِقَّهُ وَجِلَّهُ وَأَوَّلَهُ وَآخِرَهُ",
                "Ya Allah, ampunilah seluruh dosaku, yang kecil maupun besar, yang awal maupun akhir."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari",
                "اللَّهُمَّ إِنِّي ظَلَمْتُ نَفْسِي ظُلْمًا كَثِيرًا فَاغْفِرْ لِي مَغْفِرَةً مِنْ عِنْدِكَ",
                "Ya Allah, sungguh aku banyak menzalimi diriku sendiri, maka ampunilah aku dengan ampunan dari sisi-Mu."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "رَبِّ اغْفِرْ لِي وَتُبْ عَلَيَّ إِنَّكَ أَنْتَ التَّوَّابُ الرَّحِيمُ",
                "Ya Tuhanku, ampunilah aku dan terimalah tobatku. Sungguh Engkau Maha Penerima tobat lagi Maha Penyayang."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari",
                "اللَّهُمَّ بَاعِدْ بَيْنِي وَبَيْنَ خَطَايَايَ كَمَا بَاعَدْتَ بَيْنَ الْمَشْرِقِ وَالْمَغْرِبِ",
                "Ya Allah, jauhkanlah aku dari kesalahan-kesalahanku sebagaimana Engkau menjauhkan timur dari barat."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari",
                "اللَّهُمَّ نَقِّنِي مِنَ الْخَطَايَا كَمَا يُنَقَّى الثَّوْبُ الْأَبْيَضُ مِنَ الدَّنَسِ",
                "Ya Allah, bersihkanlah aku dari kesalahan sebagaimana baju putih dibersihkan dari kotoran."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "اللَّهُمَّ اغْفِرْ لِي خَطِيئَتِي وَجَهْلِي وَإِسْرَافِي فِي أَمْرِي",
                "Ya Allah, ampunilah kesalahanku, kebodohanku, dan sikap berlebih-lebihanku dalam urusanku."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "اللَّهُمَّ اغْفِرْ لِي مَا قَدَّمْتُ وَمَا أَخَّرْتُ وَمَا أَسْرَرْتُ وَمَا أَعْلَنْتُ",
                "Ya Allah, ampunilah dosaku yang telah lalu maupun yang akan datang, yang tersembunyi maupun yang tampak."));
            list.Add(new QuranVerse(C, T3, "QS. Al-A'raf: 151",
                "رَبِّ اغْفِرْ لِي وَلِأَخِي وَأَدْخِلْنَا فِي رَحْمَتِكَ وَأَنْتَ أَرْحَمُ الرَّاحِمِينَ",
                "Ya Tuhanku, ampunilah aku dan saudaraku, dan masukkan kami ke dalam rahmat-Mu. Engkau Maha Penyayang."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Isra: 24 (Doa Orang Tua)",
                "رَبِّ ارْحَمْهُمَا كَمَا رَبَّيَانِي صَغِيرًا",
                "Ya Tuhanku, sayangilah kedua orang tuaku sebagaimana mereka mendidikku waktu kecil."));
            list.Add(new QuranVerse(C, T3, "QS. Nuh: 28",
                "رَبِّ اغْفِرْ لِي وَلِوَالِدَيَّ وَلِمَنْ دَخَلَ بَيْتِيَ مُؤْمِنًا",
                "Ya Tuhanku, ampunilah aku, ibu bapakku, dan siapa pun yang masuk ke rumahku dengan beriman."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Mu'minun: 109",
                "رَبَّنَا آمَنَّا فَاغْفِرْ لَنَا وَارْحَمْنَا وَأَنْتَ خَيْرُ الرَّاحِمِينَ",
                "Ya Tuhan kami, kami telah beriman, maka ampunilah dan rahmatilah kami. Engkau sebaik-baik penyayang."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Hasyr: 10",
                "رَبَّنَا وَلَا تَجْعَلْ فِي قُلُوبِنَا غِلًّا لِلَّذِينَ آمَنُوا",
                "Ya Tuhan kami, janganlah Engkau jadikan kedengkian dalam hati kami terhadap orang-orang yang beriman."));
            list.Add(new QuranVerse(C, T3, "HR. Abu Dawud",
                "اللَّهُمَّ طَهِّرْ قَلْبِي مِنَ النِّفَاقِ وَعَمَلِي مِنَ الرِّيَاءِ",
                "Ya Allah, bersihkanlah hatiku dari sifat munafik dan amalku dari sifat riya."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "اللَّهُمَّ إِنِّي أَعُوذُ بِكَ مِنْ عِلْمٍ لَا يَنْفَعُ وَمِنْ قَلْبٍ لَا يَخْشَعُ",
                "Ya Allah, aku berlindung kepada-Mu dari ilmu yang tidak bermanfaat dan hati yang tidak khusyuk."));
            list.Add(new QuranVerse(C, T3, "HR. Thabrani",
                "اللَّهُمَّ اغْفِرْ لِلْمُسْلِمِينَ وَالْمُسْلِمَاتِ وَالْمُؤْمِنِينَ وَالْمُؤْمِنَاتِ",
                "Ya Allah, ampunilah seluruh kaum muslimin dan muslimat, mukminin dan mukminat."));
            list.Add(new QuranVerse(C, T3, "Dzikir Taubat",
                "أَسْتَغْفِرُ اللَّهَ رَبِّي مِنْ كُلِّ ذَنْبٍ وَأَتُوبُ إِلَيْهِ",
                "Aku memohon ampunan kepada Allah Tuhanku dari segala dosa dan bertobat kepada-Nya."));
            list.Add(new QuranVerse(C, T3, "HR. Abu Dawud",
                "اللَّهُمَّ إِنِّي أَعُوذُ بِكَ مِنْ زَوَالِ نِعْمَتِكَ وَتَحَوُّلِ عَافِيَتِكَ",
                "Ya Allah, aku berlindung kepada-Mu dari hilangnya nikmat-Mu dan berubahnya kesehatan pemberian-Mu."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Baqarah: 286",
                "رَبَّنَا لَا تُؤَاخِذْنَا إِنْ نَسِينَا أَوْ أَخْطَأْنَا",
                "Ya Tuhan kami, janganlah Engkau hukum kami jika kami lupa atau kami melakukan kesalahan."));
            list.Add(new QuranVerse(C, T3, "QS. Al-Baqarah: 286 (Lanjutan)",
                "وَاعْفُ عَنَّا وَاغْفِرْ لَنَا وَارْحَمْنَا ۚ أَنْتَ مَوْلَانَا",
                "Maafkanlah kami, ampunilah kami, dan rahmatilah kami. Engkaulah pelindung kami."));

            // =========================================================
            // SEMANGAT BERAMAL (25 Dzikir & Doa)
            // =========================================================
            list.Add(new QuranVerse(C, T4, "HR. Ibnu Majah (Setelah Subuh)",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ عِلْمًا نَافِعًا وَرِزْقًا طَيِّبًا وَعَمَلًا مُتَقَبَّلًا",
                "Ya Allah, aku memohon kepada-Mu ilmu yang bermanfaat, rezeki yang halal lagi baik, dan amal yang diterima."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ الْهُدَىٰ وَالتُّقَىٰ وَالْعَفَافَ وَالْغِنَىٰ",
                "Ya Allah, aku memohon kepada-Mu petunjuk, ketakwaan, kesucian diri, dan rasa berkecukupan."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari",
                "اللَّهُمَّ بَارِكْ لِي فِي أُمَّتِي فِي بُكُورِهَا",
                "Ya Allah, berkahilah umatku pada waktu pagi hari mereka (semangat memulai aktivitas pagi)."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "اللَّهُمَّ اكْفِنِي بِحَلَالِكَ عَنْ حَرَامِكَ وَأَغْنِنِي بِفَضْلِكَ عَمَّنْ سِوَاكَ",
                "Ya Allah, cukupilah aku dengan rezeki halal-Mu dari yang haram, dan kayakanlah aku dengan karunia-Mu."));
            list.Add(new QuranVerse(C, T4, "Doa Sebelum Belajar",
                "رَبِّ زِدْنِي عِلْمًا وَارْزُقْنِي فَهْمًا",
                "Ya Tuhanku, tambahkanlah ilmu kepadaku dan karuniakanlah aku pemahaman yang baik."));
            list.Add(new QuranVerse(C, T4, "HR. Ahmad",
                "اللَّهُمَّ انْفَعْنِي بِمَا عَلَّمْتَنِي وَعَلِّمْنِي مَا يَنْفَعُنِي",
                "Ya Allah, berilah manfaat dari ilmu yang Engkau ajarkan kepadaku dan ajarilah aku ilmu yang bermanfaat."));
            list.Add(new QuranVerse(C, T4, "QS. Ibrahim: 40",
                "رَبِّ اجْعَلْنِي مُقِيمَ الصَّلَاةِ وَمِنْ ذُرِّيَّتِي",
                "Ya Tuhanku, jadikanlah aku dan anak cucuku orang-orang yang tetap melaksanakan sholat."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Furqan: 74",
                "رَبَّنَا هَبْ لَنَا مِنْ أَزْوَاجِنَا وَذُرِّيَّاتِنَا قُرَّةَ أَعْيُنٍ وَاجْعَلْنَا لِلْمُتَّقِينَ إِمَامًا",
                "Ya Tuhan kami, anugerahkanlah pasangan dan keturunan sebagai penyejuk hati, dan jadikanlah kami pemimpin bagi orang bertakwa."));
            list.Add(new QuranVerse(C, T4, "QS. As-Saffat: 100",
                "رَبِّ هَبْ لِي مِنَ الصَّالِحِينَ",
                "Ya Tuhanku, anugerahkanlah kepadaku (keturunan dan lingkungan) yang saleh."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "سُبْحَانَ اللَّهِ (٣٣×) الْحَمْدُ لِلَّهِ (٣٣×) اللَّهُ أَكْبَرُ (٣٣×)",
                "Tasbih, tahmid, dan takbir masing-masing 33 kali setelah sholat agar hati bersemangat dan ringan beramal."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "اللَّهُمَّ حَبِّبْ إِلَيْنَا الْإِيمَانَ وَزَيِّنْهُ فِي قُلُوبِنَا",
                "Ya Allah, jadikanlah kami mencintai keimanan dan hiasilah iman itu di dalam hati kami."));
            list.Add(new QuranVerse(C, T4, "HR. Hakim",
                "اللَّهُمَّ اجْعَلْ خَيْرَ عُمْرِي آخِرَهُ وَخَيْرَ عَمَلِي خَوَاتِيمَهُ",
                "Ya Allah, jadikanlah sebaik-baik umurku di akhirnya dan sebaik-baik amalku sebagai penutupnya."));
            list.Add(new QuranVerse(C, T4, "Doa Keikhlasan",
                "اللَّهُمَّ ارْزُقْنِي الْإِخْلَاصَ فِي الْقَوْلِ وَالْعَمَلِ",
                "Ya Allah, karuniakanlah kepadaku keikhlasan dalam setiap perkataan dan perbuatan."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Isra: 80",
                "رَبِّ أَدْخِلْنِي مُدْخَلَ صِدْقٍ وَأَخْرِجْنِي مُخْرَجَ صِدْقٍ",
                "Ya Tuhanku, masukkan aku ke tempat masuk yang benar dan keluarkan aku dengan cara keluar yang benar."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Kahfi: 10",
                "رَبَّنَا آتِنَا مِنْ لَدُنْكَ رَحْمَةً وَهَيِّئْ لَنَا مِنْ أَمْرِنَا رَشَدًا",
                "Ya Tuhan kami, berikanlah rahmat kepada kami dari sisi-Mu dan sempurnakanlah petunjuk yang lurus dalam urusan kami."));
            list.Add(new QuranVerse(C, T4, "HR. Abu Dawud",
                "اللَّهُمَّ أَنْتَ رَبِّي فَأَصْلِحْ لِي شَأْنِي كُلَّهُ",
                "Ya Allah, Engkaulah Tuhanku, perbaikilah seluruh urusanku dengan sempurna."));
            list.Add(new QuranVerse(C, T4, "Doa Masjid (HR. Muslim)",
                "اللَّهُمَّ افْتَحْ لِي أَبْوَابَ رَحْمَتِكَ",
                "Ya Allah, bukakanlah bagiku pintu-pintu rahmat-Mu (doa masuk masjid)."));
            list.Add(new QuranVerse(C, T4, "Doa Keluar Masjid (HR. Muslim)",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ مِنْ فَضْلِكَ",
                "Ya Allah, sesungguhnya aku memohon kepada-Mu sebagian dari karunia-Mu (doa keluar masjid)."));
            list.Add(new QuranVerse(C, T4, "Doa Keluar Rumah (HR. Abu Dawud)",
                "بِسْمِ اللَّهِ تَوَكَّلْتُ عَلَى اللَّهِ لَا حَوْلَ وَلَا قُوَّةَ إِلَّا بِاللَّهِ",
                "Dengan nama Allah, aku bertawakal kepada Allah; tiada daya dan upaya melainkan dengan pertolongan Allah."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ فِعْلَ الْخَيْرَاتِ وَتَرْكَ الْمُنْكَرَاتِ",
                "Ya Allah, aku memohon kepada-Mu kemudahan mengerjakan kebaikan dan meninggalkan kemungkaran."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "اللَّهُمَّ إِنِّي أَسْأَلُكَ حُبَّكَ وَحُبَّ مَنْ يُحِبُّكَ",
                "Ya Allah, aku memohon kepada-Mu cinta-Mu dan cinta kepada orang yang mencintai-Mu."));
            list.Add(new QuranVerse(C, T4, "Doa Bekerja",
                "اللَّهُمَّ يَسِّرْ وَلَا تُعَسِّرْ رَبِّ تَمِّمْ بِالْخَيْرِ",
                "Ya Allah, mudahkanlah dan jangan persulit; ya Tuhanku, sempurnakanlah segala urusan dengan kebaikan."));
            list.Add(new QuranVerse(C, T4, "QS. Al-Baqarah: 127",
                "رَبَّنَا تَقَبَّلْ مِنَّا ۖ إِنَّكَ أَنْتَ السَّمِيعُ الْعَلِيمُ",
                "Ya Tuhan kami, terimalah (amal) dari kami. Sungguh Engkau Maha Mendengar lagi Maha Mengetahui."));
            list.Add(new QuranVerse(C, T4, "QS. Al-A'raf: 89",
                "رَبَّنَا افْتَحْ بَيْنَنَا وَبَيْنَ قَوْمِنَا بِالْحَقِّ وَأَنْتَ خَيْرُ الْفَاتِحِينَ",
                "Ya Tuhan kami, berilah keputusan antara kami dengan kebenaran. Engkau adalah pemberi keputusan terbaik."));
            list.Add(new QuranVerse(C, T4, "Doa Istiqamah",
                "اللَّهُمَّ ثَبِّتْنَا عَلَى الْحَقِّ وَاهْدِنَا صِرَاطَكَ الْمُسْتَقِيمَ",
                "Ya Allah, teguhkanlah kami di atas kebenaran dan tunjukilah kami jalan-Mu yang lurus."));
        }
    }
}
