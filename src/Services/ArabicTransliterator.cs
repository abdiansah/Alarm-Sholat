using System;
using System.Collections.Generic;
using System.Text;

namespace AlarmSholat.Services
{
    public static class ArabicTransliterator
    {
        private const char FATHATAN = '\u064B';
        private const char DAMMATAN = '\u064C';
        private const char KASRATAN = '\u064D';
        private const char FATHA = '\u064E';
        private const char DAMMA = '\u064F';
        private const char KASRA = '\u0650';
        private const char SHADDA = '\u0651';
        private const char SUKUN = '\u0652';
        private const char MADDAH = '\u0653';
        private const char DAGGER_ALIF = '\u0670';
        private const char ALIF_WASL = '\u0671';
        private const char TATWEEL = '\u0640';
        private const char VERSE_END = '\u06DD';

        private static readonly Dictionary<string, string> ExactWords = BuildExactWordMap();

        private static Dictionary<string, string> BuildExactWordMap()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.Ordinal);
            // Lafzhul Jalalah & Allahumma
            map["اللَّهُ"] = "Allāhu";
            map["اللَّهِ"] = "Allāhi";
            map["اللَّهَ"] = "Allāha";
            map["اللهُ"] = "Allāhu";
            map["اللهِ"] = "Allāhi";
            map["اللهَ"] = "Allāha";
            map["لِلَّهِ"] = "lillāhi";
            map["بِاللَّهِ"] = "billāhi";
            map["وَاللَّهِ"] = "wallāhi";
            map["تَاللَّهِ"] = "tallāhi";
            map["فَاللَّهُ"] = "fallāhu";
            map["وَاللَّهُ"] = "wallāhu";
            map["اللَّهُمَّ"] = "Allāhumma";
            // Common Ottoman / irregular spellings
            map["أُولَئِكَ"] = "ulā'ika";
            map["أُولَٰئِكَ"] = "ulā'ika";
            map["هَٰذَا"] = "hādzā";
            map["هٰذَا"] = "hādzā";
            map["ذَٰلِكَ"] = "dzālika";
            map["ذٰلِكَ"] = "dzālika";
            map["لَٰكِنَّ"] = "lākinna";
            map["لَٰكِنْ"] = "lākin";
            map["وَلَٰكِنَّ"] = "walākinna";
            map["وَلَٰكِنْ"] = "walākin";
            map["إِلَٰهَ"] = "ilāha";
            map["إِلَٰهٌ"] = "ilāhun";
            map["إِلَٰهُ"] = "ilāhu";
            map["لِإِلَٰهِ"] = "li'ilāhi";
            map["مِائَةَ"] = "mi'ata";
            map["مِائَةِ"] = "mi'ati";
            map["أَنَا"] = "ana";
            map["وَأَنَا"] = "wa ana";
            map["طُوبَىٰ"] = "thūbā";
            map["عَلَىٰ"] = "'alā";
            map["إِلَىٰ"] = "ilā";
            map["حَتَّىٰ"] = "hattā";
            map["مَتَىٰ"] = "matā";
            map["بَلَىٰ"] = "balā";
            map["الرَّحْمَٰنُ"] = "ar-rahmānu";
            map["الرَّحْمَٰنِ"] = "ar-rahmāni";
            map["الرَّحْمَٰنَ"] = "ar-rahmāna";
            map["الصَّلَاةُ"] = "ash-shalātu";
            map["الصَّلَاةِ"] = "ash-shalāti";
            map["الصَّلَاةَ"] = "ash-shalāta";
            map["بِالصَّلَاةِ"] = "bish-shalāti";
            map["وَالصَّلَاةِ"] = "wash-shalāti";
            map["وَبِالصَّلَاةِ"] = "wa bish-shalāti";
            map["الصَّلَوَاتُ"] = "ash-shalawātu";
            map["الصَّلَوَاتِ"] = "ash-shalawāti";
            map["الْحَيَاةُ"] = "al-hayātu";
            map["الْحَيَاةِ"] = "al-hayāti";
            map["الْحَيَاةَ"] = "al-hayāta";
            map["حَيَاةً"] = "hayātan";
            map["الزَّكَاةَ"] = "az-zakāta";
            map["الزَّكَاةِ"] = "az-zakāti";
            map["يَا"] = "yā";
            map["أَيُّهَا"] = "ayyuhā";
            map["وَلَوْ"] = "walau";
            map["أَوْ"] = "au";
            map["فَإِنَّ"] = "fa'inna";
            map["إِنَّ"] = "inna";
            map["أَنَّ"] = "anna";
            map["وَإِنَّ"] = "wa inna";
            map["وَأَنَّ"] = "wa anna";
            map["بِإِذْنِ"] = "bi'idzni";
            map["إِذَا"] = "idzā";
            map["مِمَّا"] = "mimmā";
            map["عَمَّا"] = "'ammā";
            map["فِيمَا"] = "fīmā";
            map["بِمَا"] = "bimā";
            map["لِمَا"] = "limā";
            map["كَمَا"] = "kamā";
            map["سُبْحَانَ"] = "subhāna";
            map["أَسْتَغْفِرُ"] = "astaghfiru";
            map["وَأَسْتَغْفِرُ"] = "wa astaghfiru";
            map["لَأَسْتَغْفِرُ"] = "la'astaghfiru";
            map["إِسْلَامِ"] = "islāmi";
            map["وَبِالْإِسْلَامِ"] = "wa bil-islāmi";
            map["الْإِسْلَامُ"] = "al-islāmu";
            map["الْإِيمَانِ"] = "al-īmāni";
            map["الْإِيمَانَ"] = "al-īmāna";
            map["بِالْإِيمَانِ"] = "bil-īmāni";
            map["الْإِنْسَانَ"] = "al-insāna";
            map["الْإِنْسَانُ"] = "al-insānu";
            map["الْإِحْسَانَ"] = "al-ihsāna";
            map["الْإِخْلَاصَ"] = "al-ikhlāsha";
            map["الْإِكْرَامِ"] = "al-ikrāmi";
            map["الْآخِرَةِ"] = "al-ākhirati";
            map["الْآيَةِ"] = "al-āyati";
            map["الْأَعْمَالُ"] = "al-a'mālu";
            map["الْأَعْمَالِ"] = "al-a'māli";
            map["بِالْأَعْمَالِ"] = "bil-a'māli";
            map["قَطُّ"] = "qaththu";
            map["ذَرَّةٍ"] = "dzarratin";
            map["النَّاسُ"] = "an-nāsu";
            map["النَّاسِ"] = "an-nāsi";
            map["النَّاسَ"] = "an-nāsa";
            map["الْقُرْآنَ"] = "al-qur'āna";
            map["الْقُرْآنِ"] = "al-qur'āni";
            map["الدُّنْيَا"] = "ad-dunyā";
            map["وَالدُّنْيَا"] = "wad-dunyā";
            map["وَدُنْيَايَ"] = "wa dunyāya";
            map["دُنْيَايَ"] = "dunyāya";
            map["الْعَالَمِينَ"] = "al-'ālamīna";
            map["الصَّالِحَاتُ"] = "ash-shālihātu";
            map["الصَّالِحَاتِ"] = "ash-shālihāti";
            map["رَزَقْنَاهُمْ"] = "razaqnāhum";
            map["رَزَقْنَاكُمْ"] = "razaqnākum";
            map["بِنِعْمَتِكَ"] = "bini'matika";
            map["بِنِعْمَتِهِ"] = "bini'matihi";
            map["وَامْسِي"] = "wamsi";
            map["أَمْسَىٰ"] = "amsā";
            map["أَفْلَحَ"] = "aflaha";
            map["بَرَكَةً"] = "barakatan";
            map["فَبِأَيِّ"] = "fabi'ayyi";
            map["آلَاءِ"] = "ālā'i";
            map["وَقَنَاعَةً"] = "wa qanā'atan";
            map["تَابَ"] = "tāba";
            map["آمَنَ"] = "āmana";
            map["آمَنُوا"] = "āmanū";
            map["آمَنَّا"] = "āmannā";
            map["آتِنَا"] = "ātinā";
            map["آتَاهُ"] = "ātāhu";
            map["آدَمَ"] = "ādama";
            map["آخِرَهُ"] = "ākhirahu";
            map["آخِرَهُ"] = "ākhirahu";
            map["وَالْعَصْرِ"] = "wal-'ashri";
            map["وَقَاراً"] = "waqāran";
            map["لَآيَاتٍ"] = "la'āyātin";
            map["سَارِعُوا"] = "sāri'ū";
            map["وَسَارِعُوا"] = "wa sāri'ū";
            map["اسْتَغْفِرُوا"] = "istaghfirū";
            map["وَاسْتَغْفِرُوا"] = "wastaghfirū";
            map["وَاسْتَغْفِرْهُ"] = "wastaghfirhu";
            map["اسْتَعِينُوا"] = "ista'īnū";
            map["وَاسْتَعِينُوا"] = "wasta'īnū";
            map["اسْتَقِمْ"] = "istaqim";
            map["اشْرَحْ"] = "isyrah";
            map["اعْمَلُوا"] = "i'malū";
            map["اعْمَلْ"] = "i'mal";
            map["وَاعْلَمْ"] = "wa'lam";
            map["ادْعُونِي"] = "ud'ūnī";
            map["انْصَبْ"] = "inshab";
            map["فَانْصَبْ"] = "fanshab";
            map["افْتَحْ"] = "iftah";
            map["ارْحَمْ"] = "irham";
            map["ارْحَمْهُمَا"] = "irhamhumā";
            map["ارْزُقْنِي"] = "urzuqnī";
            map["وَارْزُقْنِي"] = "warzuqnī";
            map["احْرِصْ"] = "ihrish";
            map["احْفَظِ"] = "ihfazhi";
            map["احْفَظْ"] = "ihfazh";
            map["اتَّقُوا"] = "ittaqū";
            map["اغْتَنِمْ"] = "ightanim";
            map["انْظُرُوا"] = "unzhurū";
            map["اقْسِمْ"] = "iqsim";
            map["ارْضَ"] = "irdha";
            map["أُبِوءُ"] = "abū'u";
            map["أَبُوءُ"] = "abū'u";
            map["نَبِّئْ"] = "nabbi'";
            map["مُصَرِّفَ"] = "musharrifa";
            map["الْأَبْرَارِ"] = "al-abrāri";
            map["الَّذِي"] = "alladzī";
            map["الَّذِينَ"] = "alladzīna";
            map["الَّتِي"] = "allatī";
            map["وَأَتُوبُ"] = "wa atūbu";
            map["وَأَنْتَ"] = "wa anta";
            map["وَعَمَلًا"] = "wa 'amalan";
            map["وَرِزْقًا"] = "wa rizqan";
            map["وَمَنْ"] = "wa man";
            map["وَأَتْبِعِ"] = "wa atbi'i";
            map["وَأَقَامُوا"] = "wa aqāmū";
            map["وَأَنْفَقُوا"] = "wa anfaqū";
            map["وَأَحْسِنْ"] = "wa ahsin";
            map["وَأَحْسِنُوا"] = "wa ahsinū";
            map["وَأَمَّا"] = "wa ammā";
            map["وَأَوْلِيَاءُ"] = "wa auliyā'u";
            map["بِالنِّيَّاتِ"] = "bin-niyyāti";
            map["الْخَاسِرِينَ"] = "al-khāsirīna";
            map["الظَّالِمِينَ"] = "azh-zhālimīna";
            map["الصَّابِرِينَ"] = "ash-shābirīna";
            map["الْمُحْسِنِينَ"] = "al-muhsinīna";
            map["الْمُؤْمِنِينَ"] = "al-mu'minīna";
            map["الْمُؤْمِنُونَ"] = "al-mu'minūna";
            map["الْمُؤْمِنَاتِ"] = "al-mu'mināti";
            map["الْمُسْلِمِينَ"] = "al-muslimīna";
            map["الْمُسْلِمُونَ"] = "al-muslimūna";
            map["الْمُسْلِمَاتِ"] = "al-muslimāti";
            map["الْخَاشِعِينَ"] = "al-khāsyi'īna";
            map["التَّوَّابِينَ"] = "at-tawwābīna";
            map["التَّوَّابُونَ"] = "at-tawwābūna";
            map["الْمُتَطَهِّرِينَ"] = "al-mutathahhirīna";
            map["الشَّاكِرِينَ"] = "asy-syākirīna";
            map["الرَّاحِمِينَ"] = "ar-rāhimīna";
            map["الْفَاتِحِينَ"] = "al-fātihīna";
            map["السَّاجِدِينَ"] = "as-sājidīna";
            map["وَالْعَافِينَ"] = "wal-'āfīna";
            map["مُقْرِنِينَ"] = "muqrinīna";
            map["بِمُحَمَّدٍ"] = "bi Muhammadin";
            map["مُحَمَّدٍ"] = "Muhammadin";
            map["دَاوُودَ"] = "Dāwūda";
            map["بِلَالُ"] = "Bilālu";
            map["بُنَيَّ"] = "bunayya";
            map["مُؤْمِنًا"] = "mu'minan";
            map["وَهُوَ"] = "wa huwa";
            map["هُوَ"] = "huwa";
            map["فَهُوَ"] = "fa huwa";
            map["وَهَبْ"] = "wahab";
            map["وَإِذَا"] = "wa idzā";
            map["وَإِنْ"] = "wa in";
            map["وَإِلَيْكَ"] = "wa ilaika";
            map["وَإِلَيْهِ"] = "wa ilaihi";
            map["وَمَا"] = "wa mā";
            map["وَمَنْ"] = "wa man";
            map["وَمِنْ"] = "wa min";
            map["فَمَنْ"] = "faman";
            map["فَإِنَّ"] = "fa'inna";
            map["فَإِذَا"] = "fa'idzā";
            map["فَاعْفُ"] = "fa'fu";
            map["فَاغْفِرْ"] = "faghfir";
            map["فَاسْتَبِقُوا"] = "fastabiqū";
            map["فَاسْعَوْا"] = "fas'au";
            map["فَاذْكُرُونِي"] = "fadzkurūnī";
            map["وَاشْكُرُوا"] = "wasykurū";
            map["فَصَلِّ"] = "fashalli";
            map["فَسَبِّحْ"] = "fasabbih";
            map["وَصَلُّوا"] = "wa shallū";
            map["وَتَعَاوَنُوا"] = "wa ta'āwanū";
            map["وَتَزَوَّدُوا"] = "wa tazawwadū";
            map["وَالْعَصْرِ"] = "wal-'ashri";
            map["بِالصَّبْرِ"] = "bish-shabri";
            map["بِحَمْدِ"] = "bihamdi";
            map["وَبِحَمْدِهِ"] = "wa bihamdih";
            map["وَبِحَمْدِكَ"] = "wa bihamdika";
            map["لَا"] = "lā";
            map["إِلَّا"] = "illā";
            map["فَلَا"] = "falā";
            map["وَلَا"] = "walā";
            map["كَلَّا"] = "kallā";
            map["أَلَا"] = "alā";
            map["مَا"] = "mā";
            map["لَنَا"] = "lanā";
            map["مِنَّا"] = "minnā";
            map["عَنَّا"] = "'annā";
            map["فِينَا"] = "fīnā";
            map["مَعَنَا"] = "ma'anā";
            map["رَبَّنَا"] = "rabbanā";
            map["رَبِّ"] = "rabbi";
            map["رَبِّي"] = "rabbī";
            map["رَبُّكَ"] = "rabbuka";
            map["رَبِّكَ"] = "rabbika";
            map["رَبَّكُمْ"] = "rabbakum";
            map["رَبِّكُمْ"] = "rabbikum";
            map["رَبِّكُمَا"] = "rabbikumā";
            map["مَوْلَانَا"] = "maulānā";
            map["إِيَّاهُ"] = "iyyāhu";
            map["فِيهِ"] = "fīhi";
            map["فِيهَا"] = "fīhā";
            map["فِيهِنَّ"] = "fīhinna";
            map["بِهِ"] = "bihi";
            map["بِهَا"] = "bihā";
            map["بِكَ"] = "bika";
            map["مِنْ"] = "min";
            map["مِنْكَ"] = "minka";
            map["مِنْهُ"] = "minhu";
            map["مِنْكُمْ"] = "minkum";
            map["مِنَ"] = "mina";
            map["عَنْ"] = "'an";
            map["عَنِ"] = "'ani";
            map["عَنِّي"] = "'annī";
            map["عَلَيْهِ"] = "'alaihi";
            map["عَلَيْهِمْ"] = "'alaihim";
            map["عَلَيْكَ"] = "'alaika";
            map["عَلَيْكُمْ"] = "'alaikum";
            map["عَلَيْنَا"] = "'alainā";
            map["عَلَيَّ"] = "'alayya";
            map["فِي"] = "fī";
            map["إِلَيْكَ"] = "ilaika";
            map["إِلَيْهِ"] = "ilaihi";
            map["إِلَيْنَا"] = "ilainā";
            map["بَعْدَ"] = "ba'da";
            map["بَعْدِ"] = "ba'di";
            map["قَبْلَ"] = "qabla";
            map["بَيْنَ"] = "baina";
            map["بَيْنَهُنَّ"] = "bainahunna";
            map["بَيْنَنَا"] = "bainanā";
            map["عِنْدَ"] = "'inda";
            map["عِنْدِكَ"] = "'indika";
            map["عِنْدَهُ"] = "'indahu";
            map["مَعَ"] = "ma'a";
            map["مَعِيَ"] = "ma'iya";
            map["مَعَكُمْ"] = "ma'akum";
            map["كُلِّ"] = "kulli";
            map["كُلَّ"] = "kulla";
            map["كُلُّ"] = "kullu";
            map["كُلَّهُ"] = "kullahu";
            map["لَكَ"] = "laka";
            map["لِي"] = "lī";
            map["لَهُ"] = "lahu";
            map["لَهَا"] = "lahā";
            map["لَكُمْ"] = "lakum";
            map["لَهُمْ"] = "lahum";
            map["شَيْءٍ"] = "syai'in";
            map["شَيْءٌ"] = "syai'un";
            map["شَيْئًا"] = "syai'an";
            map["قَلِيلًا"] = "qalīlan";
            map["كَثِيرًا"] = "katsīran";
            map["قَالَ"] = "qāla";
            map["قُلْ"] = "qul";
            map["وَقُلِ"] = "wa quli";
            map["ثُمَّ"] = "tsumma";
            map["أَمْ"] = "am";
            map["إِمَّا"] = "immā";
            map["إِنْ"] = "in";
            map["أَنْ"] = "an";
            map["لَنْ"] = "lan";
            map["لَمْ"] = "lam";
            map["قَدْ"] = "qad";
            map["فَقَدْ"] = "faqad";
            map["كَانَ"] = "kāna";
            map["كُنْتَ"] = "kunta";
            map["كُنْتُمْ"] = "kuntum";
            map["كُنَّا"] = "kunnā";
            map["تَكُنْ"] = "takun";
            map["وَكُنْ"] = "wakun";
            map["هُمْ"] = "hum";
            map["أَنْتَ"] = "anta";
            map["أَنْتُمْ"] = "antum";
            map["أَنْتُمُ"] = "antumu";
            map["يَوْمَ"] = "yauma";
            map["يَوْمًا"] = "yauman";
            map["يَوْمٍ"] = "yaumin";
            map["يَوْمِ"] = "yaumi";
            map["يَوْمِهِ"] = "yaumihi";
            map["الْيَوْمِ"] = "al-yaumi";
            map["الْيَوْمَ"] = "al-yauma";
            map["الْعَظِيمِ"] = "al-'azhīmi";
            map["الْعَظِيمَ"] = "al-'azhīma";
            map["الْعَظِيمُ"] = "al-'azhīmu";
            map["الْكَرِيمِ"] = "al-karīmi";
            map["الْحَكِيمُ"] = "al-hakīmu";
            map["الْعَلِيمُ"] = "al-'alīmu";
            map["السَّمِيعُ"] = "as-samī'u";
            map["الْحَلِيمُ"] = "al-halīmu";
            map["الْغَفُورُ"] = "al-ghafūru";
            map["الرَّحِيمُ"] = "ar-rahīmu";
            map["الرَّحِيمِ"] = "ar-rahīmi";
            map["الْوَدُودُ"] = "al-wadūdu";
            map["الْقَيُّومُ"] = "al-qayyūmu";
            map["الْحَيُّ"] = "al-hayyu";
            map["الْحَيِّ"] = "al-hayyi";
            map["الْمَلِكُ"] = "al-maliku";
            map["الْمُلْكُ"] = "al-mulku";
            map["الْحَمْدُ"] = "al-hamdu";
            map["وَالْحَمْدُ"] = "wal-hamdu";
            map["أَكْبَرُ"] = "akbaru";
            map["الْجَنَّةِ"] = "al-jannati";
            map["الْجَنَّةَ"] = "al-jannata";
            map["النَّارِ"] = "an-nāri";
            map["النَّارَ"] = "an-nāra";
            map["السَّمَاءِ"] = "as-samā'i";
            map["السَّمَاءَ"] = "as-samā'a";
            map["السَّمَاوَاتُ"] = "as-samāwātu";
            map["السَّمَاوَاتِ"] = "as-samāwāti";
            map["الْأَرْضِ"] = "al-ardhi";
            map["الْأَرْضُ"] = "al-ardhu";
            map["الْقَلْبِ"] = "al-qalbi";
            map["الْقُلُوبُ"] = "al-qulūbu";
            map["الْقُلُوبِ"] = "al-qulūbi";
            map["اللَّيْلِ"] = "al-laili";
            map["بِاللَّيْلِ"] = "bil-laili";
            map["النَّهَارِ"] = "an-nahāri";
            map["وَالنَّهَارَ"] = "wan-nahāra";
            map["الْعَبْدُ"] = "al-'abdu";
            map["الْعَبْدِ"] = "al-'abdi";
            map["الْحَاجَةِ"] = "al-hājati";
            map["الدُّعَاءُ"] = "ad-du'ā'u";
            map["الدُّعَاءِ"] = "ad-du'ā'i";
            map["الذِّكْرِ"] = "adz-dzikri";
            map["بِذِكْرِ"] = "bidzikri";
            map["الْقُرْآنُ"] = "al-qur'ānu";
            map["بِالْخَيْرِ"] = "bil-khairi";
            map["الْخَيْرِ"] = "al-khairi";
            map["الْخَيْرَاتِ"] = "al-khairāti";
            map["خَيْرٌ"] = "khairun";
            map["خَيْرًا"] = "khairan";
            map["خَيْرُ"] = "khairu";
            map["خَيْرَ"] = "khaira";
            map["خَيْرُكُمْ"] = "khairukum";
            map["تَرْضَاهُ"] = "tardhāhu";
            map["وَتَمَّ"] = "wa tamma";
            map["يَمُوتُ"] = "yamūtu";
            map["عِيسَى"] = "'Īsā";
            map["مُوسَى"] = "Mūsā";
            return map;
        }

        public static string Transliterate(string arabic)
        {
            if (string.IsNullOrEmpty(arabic))
            {
                return "";
            }

            // Normalize digits, markers, tatweel, and waqf marks
            StringBuilder cleaned = new StringBuilder(arabic.Length);
            for (int i = 0; i < arabic.Length; i++)
            {
                char ch = arabic[i];
                if (ch >= '\u0660' && ch <= '\u0669')
                {
                    cleaned.Append((char)('0' + (ch - '\u0660')));
                }
                else if (ch == '×')
                {
                    cleaned.Append('x');
                }
                else if (ch == VERSE_END)
                {
                    cleaned.Append(" \u2022 ");
                }
                else if (ch == TATWEEL || (ch >= '\u06D6' && ch <= '\u06DC') || (ch >= '\u06DF' && ch <= '\u06E4') || (ch >= '\u06E7' && ch <= '\u06ED'))
                {
                    // Strip ornamental/waqf marks
                }
                else if (ch == '؟')
                {
                    cleaned.Append('?');
                }
                else if (ch == '،')
                {
                    cleaned.Append(',');
                }
                else if (ch == '؛')
                {
                    cleaned.Append(';');
                }
                else if (ch == 'ـ')
                {
                    // skip
                }
                else
                {
                    cleaned.Append(ch);
                }
            }

            string[] tokens = cleaned.ToString().Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> outTokens = new List<string>(tokens.Length);
            string prevWord = "";

            for (int i = 0; i < tokens.Length; i++)
            {
                string raw = tokens[i];
                if (raw == "\u2022" || raw == ":" || raw == "-" || raw == "...")
                {
                    outTokens.Add(raw);
                    prevWord = "";
                    continue;
                }

                // Preserve surrounding non-Arabic punctuation (e.g. (33x) or ?)
                int start = 0;
                int end = raw.Length - 1;
                StringBuilder lead = new StringBuilder();
                StringBuilder trail = new StringBuilder();
                while (start <= end && !IsArabicChar(raw[start]))
                {
                    lead.Append(raw[start]);
                    start++;
                }
                while (end >= start && !IsArabicChar(raw[end]))
                {
                    trail.Insert(0, raw[end]);
                    end--;
                }

                if (start > end)
                {
                    outTokens.Add(raw);
                    prevWord = "";
                    continue;
                }

                string core = raw.Substring(start, end - start + 1);
                string latin = TransliterateWord(core);

                // Cross-word Hamzatul Washl elision for smooth Indonesian reading
                if (prevWord.Length > 0 && EndsWithShortVowel(prevWord))
                {
                    if (latin.StartsWith("al-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("ar-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("as-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("ash-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("asy-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("at-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("ats-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("ath-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("ad-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("adz-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("adh-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("az-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("azh-", StringComparison.OrdinalIgnoreCase) ||
                        latin.StartsWith("an-", StringComparison.OrdinalIgnoreCase))
                    {
                        // Keep hyphenated form readable after previous vowel (e.g., "Innamal-a'mālu" -> "Innama al-a'mālu" stays super readable for beginners!)
                    }
                    else if (string.Equals(latin, "Allāhu", StringComparison.Ordinal) ||
                             string.Equals(latin, "Allāhi", StringComparison.Ordinal) ||
                             string.Equals(latin, "Allāha", StringComparison.Ordinal))
                    {
                        // Keep "Allāhi" capitalized & clear for beginners
                    }
                }

                // Cleanup stray leading apostrophe (hamzah) on standalone words
                if (latin.StartsWith("'") && latin.Length > 1)
                {
                    char second = char.ToLowerInvariant(latin[1]);
                    if (second == 'a' || second == 'i' || second == 'u' || second == 'ā' || second == 'ī' || second == 'ū')
                    {
                        // Keep ' for 'ain only; check original first letter
                        if (core[0] != 'ع')
                        {
                            latin = latin.Substring(1);
                        }
                    }
                }

                string combined = lead.ToString() + latin + trail.ToString();
                outTokens.Add(combined);
                prevWord = latin;
            }

            string joined = string.Join(" ", outTokens.ToArray());
            // Strip any stray leftover Arabic unicode characters (safety guarantee)
            StringBuilder finalSb = new StringBuilder(joined.Length);
            for (int i = 0; i < joined.Length; i++)
            {
                char ch = joined[i];
                if (ch >= '\u0600' && ch <= '\u06FF')
                {
                    continue;
                }
                finalSb.Append(ch);
            }

            string result = CollapseSpaces(finalSb.ToString());
            return CapitalizeFirstLetter(result);
        }

        private static string TransliterateWord(string word)
        {
            string normalized = word.Replace(ALIF_WASL, 'ا');
            string exact;
            if (ExactWords.TryGetValue(normalized, out exact))
            {
                return exact;
            }

            // Try without trailing/leading subtle variation (dagger alif position)
            StringBuilder sb = new StringBuilder(normalized.Length * 2);
            int idx = 0;
            int len = normalized.Length;

            // Optional prefix (و / ف / ب / ل / ك) before ال
            string prefixOut = "";
            if (len >= 4)
            {
                char p0 = normalized[0];
                if ((p0 == 'و' || p0 == 'ف' || p0 == 'ب' || p0 == 'ل' || p0 == 'ك') &&
                    (normalized[1] == FATHA || normalized[1] == KASRA))
                {
                    if (normalized[2] == 'ا' && normalized[3] == 'ل')
                    {
                        if (p0 == 'و') prefixOut = "wal-";
                        else if (p0 == 'ف') prefixOut = "fal-";
                        else if (p0 == 'ب') prefixOut = "bil-";
                        else if (p0 == 'ل') prefixOut = "lil-";
                        else if (p0 == 'ك') prefixOut = "kal-";
                        idx = 4;
                    }
                    else if (p0 == 'ل' && normalized[1] == KASRA && normalized[2] == 'ل')
                    {
                        // lil- with sun letter assimilation handled below
                        prefixOut = "li";
                        idx = 2;
                    }
                }
            }

            // Check definite article ال
            if (prefixOut.Length > 0 && prefixOut.EndsWith("-"))
            {
                // Skip optional sukun on lam
                if (idx < len && normalized[idx] == SUKUN) idx++;
                // Check sun letter assimilation
                if (idx < len && IsSunLetter(normalized[idx]))
                {
                    string sun = ConsonantToLatin(normalized[idx]);
                    string basePrefix = prefixOut.Substring(0, prefixOut.Length - 2); // wa, fa, bi, li, ka
                    sb.Append(basePrefix);
                    if (sun == "sy") sb.Append("sy-");
                    else if (sun == "sh") sb.Append("sh-");
                    else if (sun == "ts") sb.Append("ts-");
                    else if (sun == "dz") sb.Append("dz-");
                    else if (sun == "dh") sb.Append("dh-");
                    else if (sun == "th") sb.Append("th-");
                    else if (sun == "zh") sb.Append("zh-");
                    else sb.Append(sun + "-");
                }
                else
                {
                    sb.Append(prefixOut);
                }
            }
            else if (len >= 3 && normalized[0] == 'ا' && normalized[1] == 'ل')
            {
                idx = 2;
                if (idx < len && normalized[idx] == SUKUN) idx++;
                if (idx < len && IsSunLetter(normalized[idx]))
                {
                    string sun = ConsonantToLatin(normalized[idx]);
                    sb.Append("a" + sun + "-");
                }
                else
                {
                    sb.Append("al-");
                }
            }
            else if (len >= 3 && (normalized[0] == 'و' || normalized[0] == 'ف') && normalized[1] == FATHA && normalized[2] == 'ا' && (len == 3 || !IsDiacritic(normalized[3])))
            {
                // Hamzatul washl after wa/fa (e.g., فَاذْكُرُوا, وَاشْكُرُوا)
                sb.Append(normalized[0] == 'و' ? "wa" : "fa");
                idx = 3;
            }
            else if (prefixOut == "li")
            {
                sb.Append("li");
            }

            // Track last vowel for lengthening
            char lastVowel = '\0';
            bool skipSunShadda = (sb.Length > 0 && sb[sb.Length - 1] == '-' && idx < len && IsSunLetter(normalized[idx]));

            while (idx < len)
            {
                char ch = normalized[idx];

                if (ch == SUKUN || ch == SHADDA || ch == FATHA || ch == DAMMA || ch == KASRA ||
                    ch == FATHATAN || ch == DAMMATAN || ch == KASRATAN || ch == DAGGER_ALIF || ch == MADDAH)
                {
                    if (ch == FATHA) { sb.Append('a'); lastVowel = 'a'; }
                    else if (ch == DAMMA) { sb.Append('u'); lastVowel = 'u'; }
                    else if (ch == KASRA) { sb.Append('i'); lastVowel = 'i'; }
                    else if (ch == FATHATAN) { sb.Append("an"); lastVowel = 'n'; }
                    else if (ch == DAMMATAN) { sb.Append("un"); lastVowel = 'n'; }
                    else if (ch == KASRATAN) { sb.Append("in"); lastVowel = 'n'; }
                    else if (ch == DAGGER_ALIF) { LengthenLastVowel(sb, 'ā'); lastVowel = 'ā'; }
                    idx++;
                    continue;
                }

                // Read diacritics attached to this consonant
                bool hasShadda = false;
                bool hasSukun = false;
                bool hasDaggerAlif = false;
                bool hasMaddah = false;
                char vowel = '\0';
                int j = idx + 1;
                while (j < len && IsDiacritic(normalized[j]))
                {
                    char d = normalized[j];
                    if (d == SHADDA) hasShadda = true;
                    else if (d == SUKUN) hasSukun = true;
                    else if (d == DAGGER_ALIF) hasDaggerAlif = true;
                    else if (d == MADDAH) hasMaddah = true;
                    else vowel = d;
                    j++;
                }

                // Alif / Maddah / Alif Maqsurah
                if (ch == 'آ')
                {
                    sb.Append("ā");
                    lastVowel = 'ā';
                    idx = j;
                    continue;
                }

                if (ch == 'ا')
                {
                    if (vowel == '\0' && !hasShadda && !hasSukun && !hasDaggerAlif)
                    {
                        // Silent alif after tanwin fatha
                        if (lastVowel == 'n')
                        {
                            idx = j;
                            continue;
                        }
                        // Silent alif fariqah after plural waw (ـوا)
                        if (idx > 0 && normalized[idx - 1] == 'و' && (j == len || normalized[j] == ' '))
                        {
                            idx = j;
                            continue;
                        }
                        // Long a after fathah
                        if (lastVowel == 'a')
                        {
                            LengthenLastVowel(sb, 'ā');
                            lastVowel = 'ā';
                            idx = j;
                            continue;
                        }
                        // Initial alif with no vowel
                        if (sb.Length == 0)
                        {
                            sb.Append('a');
                            lastVowel = 'a';
                            idx = j;
                            continue;
                        }
                    }
                    else
                    {
                        sb.Append(VowelToLatin(vowel, hasDaggerAlif));
                        lastVowel = (vowel == FATHA || hasDaggerAlif) ? 'a' : (vowel == DAMMA ? 'u' : (vowel == KASRA ? 'i' : 'n'));
                        idx = j;
                        continue;
                    }
                }

                if (ch == 'ى')
                {
                    if (lastVowel == 'a' || hasDaggerAlif)
                    {
                        LengthenLastVowel(sb, 'ā');
                    }
                    else
                    {
                        sb.Append('ā');
                    }
                    lastVowel = 'ā';
                    idx = j;
                    continue;
                }

                // Waw as long vowel (ū) or diphthong (au)
                if (ch == 'و' && !hasShadda && vowel == '\0' && !hasDaggerAlif)
                {
                    if (hasSukun && lastVowel == 'a')
                    {
                        ReplaceLastChar(sb, "au");
                        lastVowel = 'u';
                        idx = j;
                        continue;
                    }
                    if (!hasSukun && lastVowel == 'u')
                    {
                        // Check if followed by silent alif fariqah
                        LengthenLastVowel(sb, 'ū');
                        lastVowel = 'ū';
                        idx = j;
                        continue;
                    }
                }

                // Ya as long vowel (ī) or diphthong (ai)
                if (ch == 'ي' && !hasShadda && vowel == '\0' && !hasDaggerAlif)
                {
                    if (hasSukun && lastVowel == 'a')
                    {
                        ReplaceLastChar(sb, "ai");
                        lastVowel = 'i';
                        idx = j;
                        continue;
                    }
                    if (!hasSukun && lastVowel == 'i')
                    {
                        LengthenLastVowel(sb, 'ī');
                        lastVowel = 'ī';
                        idx = j;
                        continue;
                    }
                }

                // Ta Marbutah
                if (ch == 'ة')
                {
                    if (j >= len && vowel == '\0')
                    {
                        sb.Append('h');
                        lastVowel = '\0';
                    }
                    else
                    {
                        sb.Append('t');
                        AppendVowel(sb, vowel, hasDaggerAlif, ref lastVowel);
                    }
                    idx = j;
                    continue;
                }

                // Regular consonant
                string cons = ConsonantToLatin(ch);
                if (ch == 'أ' || ch == 'إ' || ch == 'ؤ' || ch == 'ئ' || ch == 'ء')
                {
                    if (sb.Length == 0 || sb[sb.Length - 1] == '-')
                    {
                        cons = "";
                    }
                    else
                    {
                        cons = "'";
                    }
                }

                if (hasShadda && !skipSunShadda && cons.Length > 0 && cons != "'")
                {
                    if (cons.Length == 1)
                    {
                        sb.Append(cons);
                        sb.Append(cons);
                    }
                    else
                    {
                        sb.Append(cons);
                        sb.Append(cons);
                    }
                }
                else
                {
                    sb.Append(cons);
                }

                skipSunShadda = false;
                if (hasMaddah && vowel == '\0')
                {
                    sb.Append('ā');
                    lastVowel = 'ā';
                }
                else
                {
                    AppendVowel(sb, vowel, hasDaggerAlif, ref lastVowel);
                }

                idx = j;
            }

            // Friendly cleanup of awkward double digraphs from shaddah
            string w = sb.ToString();
            w = w.Replace("sysy", "sy");
            w = w.Replace("shsh", "sh");
            w = w.Replace("tsts", "ts");
            w = w.Replace("khkh", "kh");
            w = w.Replace("dzdz", "dz");
            w = w.Replace("dhdh", "dh");
            w = w.Replace("thth", "th");
            w = w.Replace("zhzh", "zh");
            w = w.Replace("ghgh", "gh");
            w = w.Replace("aā", "ā");
            w = w.Replace("iī", "ī");
            w = w.Replace("uū", "ū");
            w = w.Replace("''", "'");
            return w;
        }

        private static void AppendVowel(StringBuilder sb, char vowel, bool hasDaggerAlif, ref char lastVowel)
        {
            if (hasDaggerAlif)
            {
                sb.Append('ā');
                lastVowel = 'ā';
                return;
            }
            if (vowel == FATHA) { sb.Append('a'); lastVowel = 'a'; }
            else if (vowel == DAMMA) { sb.Append('u'); lastVowel = 'u'; }
            else if (vowel == KASRA) { sb.Append('i'); lastVowel = 'i'; }
            else if (vowel == FATHATAN) { sb.Append("an"); lastVowel = 'n'; }
            else if (vowel == DAMMATAN) { sb.Append("un"); lastVowel = 'n'; }
            else if (vowel == KASRATAN) { sb.Append("in"); lastVowel = 'n'; }
            else { lastVowel = '\0'; }
        }

        private static string VowelToLatin(char vowel, bool hasDaggerAlif)
        {
            if (hasDaggerAlif) return "ā";
            if (vowel == FATHA) return "a";
            if (vowel == DAMMA) return "u";
            if (vowel == KASRA) return "i";
            if (vowel == FATHATAN) return "an";
            if (vowel == DAMMATAN) return "un";
            if (vowel == KASRATAN) return "in";
            return "";
        }

        private static void LengthenLastVowel(StringBuilder sb, char longVowel)
        {
            if (sb.Length > 0)
            {
                char last = sb[sb.Length - 1];
                if (last == 'a' || last == 'i' || last == 'u')
                {
                    sb[sb.Length - 1] = longVowel;
                    return;
                }
            }
            sb.Append(longVowel);
        }

        private static void ReplaceLastChar(StringBuilder sb, string replacement)
        {
            if (sb.Length > 0)
            {
                sb.Length -= 1;
            }
            sb.Append(replacement);
        }

        private static bool IsArabicChar(char ch)
        {
            return (ch >= '\u0600' && ch <= '\u06FF');
        }

        private static bool IsDiacritic(char ch)
        {
            return (ch >= '\u064B' && ch <= '\u065F') || ch == DAGGER_ALIF;
        }

        private static bool IsSunLetter(char ch)
        {
            switch (ch)
            {
                case 'ت':
                case 'ث':
                case 'د':
                case 'ذ':
                case 'ر':
                case 'ز':
                case 'س':
                case 'ش':
                case 'ص':
                case 'ض':
                case 'ط':
                case 'ظ':
                case 'ل':
                case 'ن':
                    return true;
                default:
                    return false;
            }
        }

        private static string ConsonantToLatin(char ch)
        {
            switch (ch)
            {
                case 'ب': return "b";
                case 'ت': return "t";
                case 'ث': return "ts";
                case 'ج': return "j";
                case 'ح': return "h";
                case 'خ': return "kh";
                case 'د': return "d";
                case 'ذ': return "dz";
                case 'ر': return "r";
                case 'ز': return "z";
                case 'س': return "s";
                case 'ش': return "sy";
                case 'ص': return "sh";
                case 'ض': return "dh";
                case 'ط': return "th";
                case 'ظ': return "zh";
                case 'ع': return "'";
                case 'غ': return "gh";
                case 'ف': return "f";
                case 'ق': return "q";
                case 'ك': return "k";
                case 'ل': return "l";
                case 'م': return "m";
                case 'ن': return "n";
                case 'ه': return "h";
                case 'و': return "w";
                case 'ي': return "y";
                case 'ة': return "h";
                case 'أ':
                case 'إ':
                case 'ؤ':
                case 'ئ':
                case 'ء':
                    return "'";
                default:
                    return "";
            }
        }

        private static bool EndsWithShortVowel(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            char c = char.ToLowerInvariant(s[s.Length - 1]);
            return c == 'a' || c == 'i' || c == 'u';
        }

        private static string CollapseSpaces(string s)
        {
            StringBuilder sb = new StringBuilder(s.Length);
            bool prevSpace = false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == ' ')
                {
                    if (!prevSpace && sb.Length > 0)
                    {
                        sb.Append(' ');
                        prevSpace = true;
                    }
                }
                else
                {
                    sb.Append(ch);
                    prevSpace = false;
                }
            }
            return sb.ToString().Trim();
        }

        private static string CapitalizeFirstLetter(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            char[] chars = s.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (char.IsLetter(chars[i]))
                {
                    chars[i] = char.ToUpperInvariant(chars[i]);
                    break;
                }
            }
            return new string(chars);
        }
    }
}
