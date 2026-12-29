using System.Collections.Generic;

namespace AlarmSholat.Models.Data
{
    internal static class HaditsData
    {
        public static void AddAll(List<QuranVerse> list)
        {
            const string C = ReminderCategories.Hadits;
            const string T1 = ReminderThemes.Calm;
            const string T2 = ReminderThemes.Gratitude;
            const string T3 = ReminderThemes.Istighfar;
            const string T4 = ReminderThemes.GoodDeeds;

            // =========================================================
            // PENENANG HATI (25 Hadits)
            // =========================================================
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "عَجَبًا لِأَمْرِ الْمُؤْمِنِ إِنَّ أَمْرَهُ كُلَّهُ خَيْرٌ",
                "Sungguh menakjubkan urusan seorang mukmin. Sesungguhnya seluruh urusannya adalah kebaikan."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "إِنَّمَا الصَّبْرُ عِنْدَ الصَّدْمَةِ الْأُولَى",
                "Sesungguhnya kesabaran yang sejati itu ada pada benturan (musibah) pertama."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "مَا يُصِيبُ الْمُسْلِمَ مِنْ نَصَبٍ وَلَا وَصَبٍ وَلَا هَمٍّ إِلَّا كَفَّرَ اللَّهُ بِهَا مِنْ خَطَايَاهُ",
                "Tidaklah seorang muslim tertimpa kelelahan, sakit, atau kegelisahan, melainkan Allah menghapus sebagian kesalahannya dengan itu."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "لَا تَغْضَبْ",
                "Janganlah engkau marah (diucapkan Nabi berulang kali sebagai nasihat utama)."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "لَيْسَ الشَّدِيدُ بِالصُّرَعَةِ إِنَّمَا الشَّدِيدُ الَّذِي يَمْلِكُ نَفْسَهُ عِنْدَ الْغَضَبِ",
                "Orang kuat bukanlah yang pandai bergulat, melainkan orang yang mampu menahan dirinya saat marah."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "احْفَظِ اللَّهَ يَحْفَظْكَ احْفَظِ اللَّهَ تَجِدْهُ تُجَاهَكَ",
                "Jagalah (perintah) Allah, niscaya Allah menjagamu. Jagalah Allah, niscaya engkau mendapati-Nya di hadapanmu."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "وَاعْلَمْ أَنَّ النَّصْرَ مَعَ الصَّبْرِ وَأَنَّ الْفَرَجَ مَعَ الْكَرْبِ",
                "Ketahuilah bahwa pertolongan bersama kesabaran dan kelapangan datang bersama kesempitan."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "إِنَّ الدُّنْيَا حُلْوَةٌ خَضِرَةٌ وَإِنَّ اللَّهَ مُسْتَخْلِفُكُمْ فِيهَا",
                "Sesungguhnya dunia itu manis dan hijau, dan Allah menjadikan kalian pengelola di dalamnya."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "إِنَّ رَحْمَتِي سَبَقَتْ غَضَبِي",
                "Dalam hadits qudsi: Sesungguhnya rahmat-Ku mendahului murka-Ku."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "أَنَا عِنْدَ ظَنِّ عَبْدِي بِي",
                "Dalam hadits qudsi: Aku sesuai dengan prasangka hamba-Ku kepada-Ku."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "إِنَّ اللَّهَ رَفِيقٌ يُحِبُّ الرِّفْقَ فِي الْأَمْرِ كُلِّهِ",
                "Sesungguhnya Allah Mahalembut dan menyukai kelembutan dalam segala urusan."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "يَسِّرُوا وَلَا تُعَسِّرُوا وَبَشِّرُوا وَلَا تُنَفِّرُوا",
                "Permudahlah dan jangan mempersulit; berilah kabar gembira dan jangan membuat orang lari."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "الصَّلَاةُ نُورٌ وَالصَّبْرُ ضِيَاءٌ",
                "Sholat adalah cahaya dan kesabaran adalah sinar yang menerangi."));
            list.Add(new QuranVerse(C, T1, "HR. Ahmad",
                "رِضَا الرَّبِّ فِي رِضَا الْوَالِدِ",
                "Keridaan Allah berada pada keridaan orang tua."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "لَيْسَ الْغِنَى عَنْ كَثْرَةِ الْعَرَضِ وَلَٰكِنَّ الْغِنَى غِنَى النَّفْسِ",
                "Kekayaan bukanlah karena banyaknya harta, melainkan kekayaan hati yang merasa cukup."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "لَوْ أَنَّكُمْ تَتَوَكَّلُونَ عَلَى اللَّهِ حَقَّ تَوَكُّلِهِ لَرَزَقَكُمْ كَمَا يَرْزُقُ الطَّيْرَ",
                "Seandainya kalian bertawakal kepada Allah dengan sebenar-benarnya, niscaya Dia memberi rezeki sebagaimana burung diberi rezeki."));
            list.Add(new QuranVerse(C, T1, "HR. Ibnu Majah",
                "أَرِحْنَا بِهَا يَا بِلَالُ",
                "Wahai Bilal, tenangkanlah hati kami dengan sholat (iqamah)."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari",
                "مَنْ يُرِدِ اللَّهُ بِهِ خَيْرًا يُصِبْ مِنْهُ",
                "Barang siapa yang Allah kehendaki kebaikan padanya, maka Allah mengujinya dengan musibah."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "الرَّاحِمُونَ يَرْحَمُهُمُ الرَّحْمَٰنُ",
                "Orang-orang yang penyayang akan disayangi oleh Zat Yang Maha Penyayang."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "الدُّعَاءُ مُخُّ الْعِبَادَةِ",
                "Doa adalah inti (saripati) dari ibadah."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "إِنَّ اللَّهَ لَا يَنْظُرُ إِلَىٰ صُوَرِكُمْ وَأَمْوَالِكُمْ وَلَٰكِنْ يَنْظُرُ إِلَىٰ قُلُوبِكُمْ وَأَعْمَالِكُمْ",
                "Allah tidak memandang rupa dan harta kalian, tetapi Dia memandang hati dan amal kalian."));
            list.Add(new QuranVerse(C, T1, "HR. Muslim",
                "قُلْ آمَنْتُ بِاللَّهِ ثُمَّ اسْتَقِمْ",
                "Katakanlah: Aku beriman kepada Allah, kemudian istiqamahlah."));
            list.Add(new QuranVerse(C, T1, "HR. Abu Dawud",
                "إِنَّ مِنْ أَحَبِّ أَيَّامِكُمْ يَوْمَ الْجُمُعَةِ",
                "Sesungguhnya hari yang paling utama bagi kalian adalah hari Jumat."));
            list.Add(new QuranVerse(C, T1, "HR. Bukhari & Muslim",
                "الْمُؤْمِنُ لِلْمُؤْمِنِ كَالْبُنْيَانِ يَشُدُّ بَعْضُهُ بَعْضًا",
                "Seorang mukmin bagi mukmin lainnya seperti bangunan yang saling menguatkan."));
            list.Add(new QuranVerse(C, T1, "HR. Tirmidzi",
                "مِنْ حُسْنِ إِسْلَامِ الْمَرْءِ تَرْكُهُ مَا لَا يَعْنِيهِ",
                "Di antara tanda kebaikan Islam seseorang adalah meninggalkan hal yang tidak bermanfaat baginya."));

            // =========================================================
            // SYUKUR (25 Hadits)
            // =========================================================
            list.Add(new QuranVerse(C, T2, "HR. Abu Dawud & Tirmidzi",
                "مَنْ لَا يَشْكُرُ النَّاسَ لَا يَشْكُرُ اللَّهَ",
                "Barang siapa tidak berterima kasih kepada manusia, maka ia tidak bersyukur kepada Allah."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "انْظُرُوا إِلَىٰ مَنْ أَسْفَلَ مِنْكُمْ وَلَا تَنْظُرُوا إِلَىٰ مَنْ هُوَ فَوْقَكُمْ",
                "Lihatlah orang yang berada di bawah kalian dan jangan melihat yang di atas kalian, agar kalian tidak meremehkan nikmat Allah."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "قَدْ أَفْلَحَ مَنْ أَسْلَمَ وَرُزِقَ كَفَافًا وَقَنَّعَهُ اللَّهُ بِمَا آتَاهُ",
                "Sungguh beruntung orang yang masuk Islam, diberi rezeki cukup, dan hatinya merasa puas dengan apa yang Allah berikan."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "مَنْ أَصْبَحَ مِنْكُمْ آمِنًا فِي سِرْبِهِ مُعَافًى فِي جَسَدِهِ عِنْدَهُ قُوتُ يَوْمِهِ فَكَأَنَّمَا حِيزَتْ لَهُ الدُّنْيَا",
                "Siapa yang bangun pagi dengan rasa aman, badan sehat, dan memiliki makanan hari itu, seakan seluruh dunia diberikan kepadanya."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "نِعْمَتَانِ مَغْبُونٌ فِيهِمَا كَثِيرٌ مِنَ النَّاسِ الصِّحَّةُ وَالْفَرَاغُ",
                "Dua nikmat yang sering dilalaikan banyak manusia: kesehatan dan waktu luang."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "إِنَّ اللَّهَ لَيَرْضَىٰ عَنِ الْعَبْدِ أَنْ يَأْكُلَ الْأَكْلَةَ فَيَحْمَدَهُ عَلَيْهَا",
                "Sesungguhnya Allah rida kepada hamba yang ketika menyantap makanan lalu memuji-Nya atas nikmat itu."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "الْحَمْدُ لِلَّهِ تَمْلَأُ الْمِيزَانَ",
                "Ucapan Alhamdulillah itu memenuhi timbangan amal kebaikan."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "أَفْضَلُ الذِّكْرِ لَا إِلَٰهَ إِلَّا اللَّهُ وَأَفْضَلُ الدُّعَاءِ الْحَمْدُ لِلَّهِ",
                "Dzikir terbaik adalah La ilaha illallah, dan doa terbaik adalah Alhamdulillah."));
            list.Add(new QuranVerse(C, T2, "HR. Ibnu Majah",
                "كُلَّمَا أَنْعَمَ اللَّهُ عَلَىٰ عَبْدٍ نِعْمَةً فَقَالَ الْحَمْدُ لِلَّهِ كَانَ الَّذِي أَعْطَىٰ أَفْضَلَ مِمَّا أَخَذَ",
                "Setiap kali Allah memberi nikmat lalu hamba mengucap Alhamdulillah, maka pujian itu lebih utama dari nikmat yang diterima."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari & Muslim",
                "ارْضَ بِمَا قَسَمَ اللَّهُ لَكَ تَكُنْ أَغْنَى النَّاسِ",
                "Ridalah dengan bagian yang Allah tetapkan untukmu, niscaya engkau menjadi manusia paling kaya."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "تَبَسُّمُكَ فِي وَجْهِ أَخِيكَ لَكَ صَدَقَةٌ",
                "Senyummu di hadapan saudaramu adalah sedekah."));
            list.Add(new QuranVerse(C, T2, "HR. Abu Dawud",
                "مَنْ صَنَعَ إِلَيْكُمْ مَعْرُوفًا فَكَافِئُوهُ",
                "Barang siapa berbuat baik kepada kalian, maka balaslah kebaikannya (atau doakanlah)."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "جَزَاكَ اللَّهُ خَيْرًا فَقَدْ أَبْلَغَ فِي الثَّنَاءِ",
                "Mengucapkan Jazakallahu khairan sungguh merupakan ungkapan terima kasih yang paling sempurna."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "كَلِمَتَانِ خَفِيفَتَانِ عَلَى اللِّسَانِ ثَقِيلَتَانِ فِي الْمِيزَانِ سُبْحَانَ اللَّهِ وَبِحَمْدِهِ سُبْحَانَ اللَّهِ الْعَظِيمِ",
                "Dua kalimat ringan di lisan, berat di timbangan: Subhanallahi wa bihamdih, Subhanallahil 'azhim."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "الطُّهُورُ شَطْرُ الْإِيمَانِ",
                "Kesucian (bersuci) adalah separuh dari iman."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "إِنَّ اللَّهَ طَيِّبٌ لَا يَقْبَلُ إِلَّا طَيِّبًا",
                "Sesungguhnya Allah Mahabaik dan tidak menerima kecuali yang baik (halal)."));
            list.Add(new QuranVerse(C, T2, "HR. Ahmad",
                "التَّحَدُّثُ بِنِعْمَةِ اللَّهِ شُكْرٌ وَتَرْكُهَا كُفْرٌ",
                "Menceritakan nikmat Allah (dengan rendah hati) adalah bentuk syukur, sedangkan melupakannya adalah kufur nikmat."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "مَا أَكَلَ أَحَدٌ طَعَامًا قَطُّ خَيْرًا مِنْ أَنْ يَأْكُلَ مِنْ عَمَلِ يَدِهِ",
                "Tidak ada makanan yang lebih baik daripada makanan hasil usaha tangan sendiri."));
            list.Add(new QuranVerse(C, T2, "HR. Tirmidzi",
                "مَا قَلَّ وَكَفَىٰ خَيْرٌ مِمَّا كَثُرَ وَأَلْهَىٰ",
                "Sesuatu yang sedikit tetapi mencukupi lebih baik daripada yang banyak tetapi melalaikan."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "الْيَدُ الْعُلْيَا خَيْرٌ مِنَ الْيَدِ السُّفْلَىٰ",
                "Tangan di atas (yang memberi) lebih baik daripada tangan di bawah (yang meminta)."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari & Muslim",
                "مَنْ يُرِدِ اللَّهُ بِهِ خَيْرًا يُفَقِّهْهُ فِي الدِّينِ",
                "Barang siapa yang Allah kehendaki kebaikan padanya, maka Allah memahamkannya dalam agama."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "خَيْرُ النَّاسِ أَنْفَعُهُمْ لِلنَّاسِ",
                "Sebaik-baik manusia adalah yang paling bermanfaat bagi manusia lainnya."));
            list.Add(new QuranVerse(C, T2, "HR. Muslim",
                "إِنَّ فِي كُلِّ كَبِدٍ رَطْبَةٍ أَجْرًا",
                "Dalam setiap kebaikan kepada makhluk yang bernyawa terdapat pahala."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari",
                "بَلِّغُوا عَنِّي وَلَوْ آيَةً",
                "Sampaikanlah dariku walau hanya satu ayat."));
            list.Add(new QuranVerse(C, T2, "HR. Bukhari & Muslim",
                "مَنْ أَحَبَّ لِقَاءَ اللَّهِ أَحَبَّ اللَّهُ لِقَاءَهُ",
                "Barang siapa mencintai pertemuan dengan Allah, maka Allah mencintai pertemuan dengannya."));

            // =========================================================
            // ISTIGHFAR (25 Hadits)
            // =========================================================
            list.Add(new QuranVerse(C, T3, "HR. Bukhari",
                "وَاللَّهِ إِنِّي لَأَسْتَغْفِرُ اللَّهَ وَأَتُوبُ إِلَيْهِ فِي الْيَوْمِ أَكْثَرَ مِنْ سَبْعِينَ مَرَّةً",
                "Demi Allah, sungguh aku beristighfar dan bertobat kepada Allah lebih dari tujuh puluh kali dalam sehari."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "يَا أَيُّهَا النَّاسُ تُوبُوا إِلَى اللَّهِ فَإِنِّي أَتُوبُ فِي الْيَوْمِ إِلَيْهِ مِائَةَ مَرَّةٍ",
                "Wahai manusia, bertobatlah kepada Allah! Sungguh aku bertobat kepada-Nya seratus kali setiap hari."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi & Ibnu Majah",
                "كُلُّ بَنِي آدَمَ خَطَّاءٌ وَخَيْرُ الْخَطَّائِينَ التَّوَّابُونَ",
                "Setiap anak Adam pasti pernah berbuat salah, dan sebaik-baik orang yang bersalah adalah yang banyak bertobat."));
            list.Add(new QuranVerse(C, T3, "HR. Ibnu Majah",
                "التَّائِبُ مِنَ الذَّنْبِ كَمَنْ لَا ذَنْبَ لَهُ",
                "Orang yang bertobat dari dosa seperti orang yang tidak memiliki dosa."));
            list.Add(new QuranVerse(C, T3, "HR. Abu Dawud & Ibnu Majah",
                "مَنْ لَزِمَ الِاسْتِغْفَارَ جَعَلَ اللَّهُ لَهُ مِنْ كُلِّ هَمٍّ فَرَجًا وَمِنْ كُلِّ ضِيقٍ مَخْرَجًا",
                "Barang siapa rutin beristighfar, Allah menjadikan kelapangan dari setiap kesedihan dan jalan keluar dari setiap kesempitan."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "إِنَّ اللَّهَ يَبْسُطُ يَدَهُ بِاللَّيْلِ لِيَتُوبَ مُسِيءُ النَّهَارِ",
                "Sesungguhnya Allah membentangkan rahmat-Nya di malam hari agar pendosa di siang hari bertobat."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "إِنَّ اللَّهَ يَقْبَلُ تَوْبَةَ الْعَبْدِ مَا لَمْ يُغَرْغِرْ",
                "Sesungguhnya Allah menerima tobat seorang hamba selama nyawa belum sampai di tenggorokan."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "لَلَّهُ أَشَدُّ فَرَحًا بِتَوْبَةِ عَبْدِهِ",
                "Sungguh Allah sangat gembira dengan tobat seorang hamba-Nya."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "وَأَتْبِعِ السَّيِّئَةَ الْحَسَنَةَ تَمْحُهَا",
                "Iringilah perbuatan buruk dengan perbuatan baik, niscaya kebaikan itu akan menghapusnya."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "مَنْ قَالَ سُبْحَانَ اللَّهِ وَبِحَمْدِهِ فِي يَوْمٍ مِائَةَ مَرَّةٍ حُطَّتْ خَطَايَاهُ",
                "Siapa yang mengucap Subhanallahi wa bihamdih 100 kali dalam sehari, dihapus kesalahannya walau sebanyak buih di lautan."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "يَا ابْنَ آدَمَ إِنَّكَ مَا دَعَوْتَنِي وَرَجَوْتَنِي غَفَرْتُ لَكَ عَلَىٰ مَا كَانَ فِيكَ",
                "Wahai anak Adam, selama engkau berdoa dan berharap kepada-Ku, Aku ampuni dosa-dosamu dan Aku tidak peduli seberapa banyak."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "الصَّلَوَاتُ الْخَمْسُ وَالْجُمُعَةُ إِلَى الْجُمُعَةِ كَفَّارَةٌ لِمَا بَيْنَهُنَّ",
                "Sholat lima waktu dan Jumat ke Jumat adalah penghapus dosa di antara keduanya selama dosa besar dijauhi."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "طُوبَىٰ لِمَنْ وَجَدَ فِي صَحِيفَتِهِ اسْتِغْفَارًا كَثِيرًا",
                "Berbahagialah orang yang mendapati istighfar yang banyak dalam catatan amalnya."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "إِنَّ الْعَبْدَ إِذَا أَخْطَأَ خَطِيئَةً نُكِتَتْ فِي قَلْبِهِ نُكْتَةٌ سَوْدَاءُ",
                "Apabila seorang hamba berbuat dosa, muncul satu titik hitam di hatinya; bila ia bertobat dan beristighfar, hatinya kembali bersih."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "مَنْ صَامَ رَمَضَانَ إِيمَانًا وَاحْتِسَابًا غُفِرَ لَهُ مَا تَقَدَّمَ مِنْ ذَنْبِهِ",
                "Barang siapa berpuasa Ramadhan karena iman dan mengharap pahala, diampuni dosa-dosanya yang telah lalu."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "مَنْ تَوَضَّأَ فَأَحْسَنَ الْوُضُوءَ خَرَجَتْ خَطَايَاهُ مِنْ جَسَدِهِ",
                "Barang siapa berwudhu dengan sempurna, keluarlah dosa-dosa kecil dari tubuhnya."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "مَنْ قَامَ رَمَضَانَ إِيمَانًا وَاحْتِسَابًا غُفِرَ لَهُ مَا تَقَدَّمَ مِنْ ذَنْبِهِ",
                "Barang siapa menghidupkan malam Ramadhan karena iman dan mengharap pahala, diampuni dosa-dosanya yang telah lalu."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari & Muslim",
                "مَنْ سَتَرَ مُسْلِمًا سَتَرَهُ اللَّهُ يَوْمَ الْقِيَامَةِ",
                "Barang siapa menutupi aib seorang muslim, Allah akan menutupi aibnya di hari kiamat."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "مَا نَقَصَتْ صَدَقَةٌ مِنْ مَالٍ وَمَا زَادَ اللَّهُ عَبْدًا بِعَفْوٍ إِلَّا عِزًّا",
                "Sedekah tidak mengurangi harta, dan Allah tidak menambah seorang hamba yang pemaaf kecuali kemuliaan."));
            list.Add(new QuranVerse(C, T3, "HR. Abu Dawud",
                "مَنْ قَالَ أَسْتَغْفِرُ اللَّهَ الْعَظِيمَ الَّذِي لَا إِلَٰهَ إِلَّا هُوَ الْحَيُّ الْقَيُّومُ وَأَتُوبُ إِلَيْهِ غُفِرَ لَهُ",
                "Barang siapa membaca istighfar agung ini (Astaghfirullahal 'azhim...), Allah mengampuni dosa-dosanya."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "لَا يَدْخُلُ الْجَنَّةَ مَنْ كَانَ فِي قَلْبِهِ مِثْقَالُ ذَرَّةٍ مِنْ كِبْرٍ",
                "Mari rendahkan hati dan banyak beristighfar: tidak masuk surga orang yang di hatinya ada sebesar biji sawi kesombongan."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "النَّدَمُ تَوْبَةٌ",
                "Penyesalan yang tulus terhadap kesalahan adalah inti dari tobat."));
            list.Add(new QuranVerse(C, T3, "HR. Muslim",
                "وَالَّذِي نَفْسِي بِيَدِهِ لَوْ لَمْ تُذْنِبُوا لَذَهَبَ اللَّهُ بِكُمْ وَلَجَاءَ بِقَوْمٍ يُذْنِبُونَ فَيَسْتَغْفِرُونَ",
                "Allah mencintai hamba yang merasa butuh dan terus memohon ampunan kepada-Nya."));
            list.Add(new QuranVerse(C, T3, "HR. Bukhari",
                "مَنِ اسْتَغْفَرَ لِلْمُؤْمِنِينَ وَالْمُؤْمِنَاتِ كُتِبَ لَهُ بِكُلِّ مُؤْمِنٍ حَسَنَةٌ",
                "Barang siapa memohonkan ampunan bagi mukminin dan mukminat, dicatat baginya satu kebaikan atas setiap mukmin."));
            list.Add(new QuranVerse(C, T3, "HR. Tirmidzi",
                "الدُّعَاءُ بَيْنَ الْأَذَانِ وَالْإِقَامَةِ لَا يُرَدُّ",
                "Doa dan istighfar di antara adzan dan iqamah tidak akan ditolak."));

            // =========================================================
            // SEMANGAT BERAMAL (25 Hadits)
            // =========================================================
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "إِنَّمَا الْأَعْمَالُ بِالنِّيَّاتِ",
                "Sesungguhnya setiap amal perbuatan tergantung pada niatnya."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "أَحَبُّ الْأَعْمَالِ إِلَى اللَّهِ أَدْوَمُهَا وَإِنْ قَلَّ",
                "Amalan yang paling dicintai Allah adalah yang paling konsisten (istiqamah) meskipun sedikit."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari",
                "خَيْرُكُمْ مَنْ تَعَلَّمَ الْقُرْآنَ وَعَلَّمَهُ",
                "Sebaik-baik kalian adalah orang yang belajar Al-Qur'an dan mengajarkannya."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "إِذَا مَاتَ الْإِنْسَانُ انْقَطَعَ عَمَلُهُ إِلَّا مِنْ ثَلَاثَةٍ صَدَقَةٍ جَارِيَةٍ",
                "Bila manusia wafat, terputus amalnya kecuali tiga: sedekah jariyah, ilmu bermanfaat, dan anak saleh yang mendoakannya."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "مَنْ سَلَكَ طَرِيقًا يَلْتَمِسُ فِيهِ عِلْمًا سَهَّلَ اللَّهُ لَهُ بِهِ طَرِيقًا إِلَى الْجَنَّةِ",
                "Siapa yang menempuh jalan untuk menuntut ilmu, Allah memudahkan baginya jalan menuju surga."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "مَنْ دَلَّ عَلَىٰ خَيْرٍ فَلَهُ مِثْلُ أَجْرِ فَاعِلِهِ",
                "Barang siapa menunjukkan kepada kebaikan, baginya pahala seperti pahala orang yang mengerjakannya."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "اتَّقُوا النَّارَ وَلَوْ بِشِقِّ تَمْرَةٍ",
                "Lindungilah dirimu dari api neraka walau dengan bersedekah separuh butir kurma."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "لَا تَحْقِرَنَّ مِنَ الْمَعْرُوفِ شَيْئًا وَلَوْ أَنْ تَلْقَىٰ أَخَاكَ بِوَجْهٍ طَلْقٍ",
                "Jangan sekali-kali meremehkan kebaikan sekecil apa pun, walau hanya menyapa saudaramu dengan wajah berseri."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "الْمُؤْمِنُ الْقَوِيُّ خَيْرٌ وَأَحَبُّ إِلَى اللَّهِ مِنَ الْمُؤْمِنِ الضَّعِيفِ",
                "Mukmin yang kuat lebih baik dan lebih dicintai Allah daripada mukmin yang lemah."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "احْرِصْ عَلَىٰ مَا يَنْفَعُكَ وَاسْتَعِنْ بِاللَّهِ وَلَا تَعْجَزْ",
                "Bersemangatlah pada hal yang bermanfaat bagimu, mintalah pertolongan Allah, dan jangan merasa lemah."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "اغْتَنِمْ خَمْسًا قَبْلَ خَمْسٍ شَبَابَكَ قَبْلَ هَرَمِكَ",
                "Manfaatkan lima perkara sebelum lima perkara: masa mudamu sebelum tuamu, sehatmu sebelum sakitmu."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari",
                "أَيُّ الْعَمَلِ أَحَبُّ إِلَى اللَّهِ؟ قَالَ: الصَّلَاةُ عَلَىٰ وَقْتِهَا",
                "Amalan apa yang paling dicintai Allah? Nabi menjawab: Sholat tepat pada waktunya."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "لَا يُؤْمِنُ أَحَدُكُمْ حَتَّىٰ يُحِبَّ لِأَخِيهِ مَا يُحِبُّ لِنَفْسِهِ",
                "Tidak sempurna iman seseorang hingga ia mencintai bagi saudaranya apa yang ia cintai bagi dirinya sendiri."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "مَنْ كَانَ فِي حَاجَةِ أَخِيهِ كَانَ اللَّهُ فِي حَاجَتِهِ",
                "Barang siapa membantu kebutuhan saudaranya, maka Allah akan membantu kebutuhannya."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "أَكْمَلُ الْمُؤْمِنِينَ إِيمَانًا أَحْسَنُهُمْ خُلُقًا",
                "Mukmin yang paling sempurna imannya adalah yang paling baik akhlaknya."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari",
                "الْكَلِمَةُ الطَّيِّبَةُ صَدَقَةٌ",
                "Ucapan yang baik dan menyejukkan hati adalah sedekah."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "إِنَّ اللَّهَ كَتَبَ الْإِحْسَانَ عَلَىٰ كُلِّ شَيْءٍ",
                "Sesungguhnya Allah mewajibkan berbuat ihsan (sebaik mungkin) dalam segala sesuatu."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "الْمُسْلِمُ مَنْ سَلِمَ الْمُسْلِمُونَ مِنْ لِسَانِهِ وَيَدِهِ",
                "Seorang muslim sejati adalah yang membuat sesama muslim selamat dari lisan dan tangannya."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari",
                "مَنْ بَنَىٰ مَسْجِدًا لِلَّهِ بَنَى اللَّهُ لَهُ بَيْتًا فِي الْجَنَّةِ",
                "Barang siapa membangun masjid karena Allah, Allah membangunkan baginya rumah di surga."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "أَفْشُوا السَّلَامَ وَأَطْعِمُوا الطَّعَامَ وَصَلُّوا بِاللَّيْلِ وَالنَّاسُ نِيَامٌ",
                "Sebarkanlah salam, berilah makan orang lain, dan sholatlah di malam hari saat manusia tertidur."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "السَّاعِي عَلَى الْأَرْمَلَةِ وَالْمِسْكِينِ كَالْمُجَاهِدِ فِي سَبِيلِ اللَّهِ",
                "Orang yang membantu janda dan orang miskin pahalanya seperti pejuang di jalan Allah."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "الْمَرْءُ مَعَ مَنْ أَحَبَّ",
                "Seseorang akan dikumpulkan bersama orang yang ia cintai."));
            list.Add(new QuranVerse(C, T4, "HR. Muslim",
                "بَادِرُوا بِالْأَعْمَالِ الصَّالِحَةِ",
                "Bersegeralah kalian dalam mengerjakan amal-amal saleh sebelum datang berbagai rintangan."));
            list.Add(new QuranVerse(C, T4, "HR. Bukhari & Muslim",
                "مَنْ صَامَ يَوْمًا فِي سَبِيلِ اللَّهِ بَعَّدَ اللَّهُ وَجْهَهُ عَنِ النَّارِ سَبْعِينَ خَرِيفًا",
                "Barang siapa berpuasa satu hari di jalan Allah, Allah menjauhkan wajahnya dari neraka sejauh tujuh puluh tahun."));
            list.Add(new QuranVerse(C, T4, "HR. Tirmidzi",
                "الْبَرَكَةُ مَعَ أَكَابِرِكُمْ",
                "Keberkahan senantiasa hadir bersama orang-orang tua dan orang berilmu di antara kalian."));
        }
    }
}
