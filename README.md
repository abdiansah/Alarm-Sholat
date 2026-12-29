<div align="center">

# Alarm Sholat

**Pengingat & Alarm Waktu Sholat yang Kecil, Ringan, dan Berjalan di System Tray Windows 11**

![Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0284C7?style=flat-square)
![C# .NET Framework 4.8](https://img.shields.io/badge/Tech-C%23%20.NET%20Framework%204.8-059669?style=flat-square)
![Ukuran Ringan](https://img.shields.io/badge/Ukuran-~425%20KB-0D9488?style=flat-square)
![100% Offline](https://img.shields.io/badge/Mode-100%25%20Offline-10B981?style=flat-square)
![Tanpa Iklan](https://img.shields.io/badge/Iklan-Gratis%20%26%20Tanpa%20Iklan-0B3B66?style=flat-square)

[Unduh Gratis](https://github.com/abdiansah/Alarm-Sholat) · [Fitur Utama](#fitur-utama) · [Cara Instalasi](#cara-instalasi) · [Cara Build Ulang](#cara-build-ulang)

<br />

<img src="promo/poster-sosmed-alarm-sholat.png" alt="Alarm Sholat Preview" width="460" />

</div>

---

**Alarm Sholat** adalah aplikasi desktop native Windows 10/11 berbasis **C# (.NET Framework 4.8 WinForms)** tanpa ketergantungan SDK, runtime tambahan, atau browser bawaan seperti Electron. Menghasilkan satu file aplikasi mandiri (`~397 KB`) sekaligus installer 1 klik (`~425 KB`).

## Fitur Utama

### 1. Jadwal Sholat Akurat & 100% Offline
- Perhitungan waktu sholat dilakukan secara lokal (astronomi sudut matahari) **tanpa memerlukan koneksi internet**.
- Database **226 Kabupaten & Kota di 38 provinsi Indonesia** (WIB, WITA, WIT), termasuk **seluruh 17 Kabupaten & Kota Sumatera Selatan** (termasuk **Kab. Ogan Ilir**).
- Dilengkapi **filter provinsi** dan **pencarian instan**.
- Fitur **Cari Lokasi Online** *(opsional, via OpenStreetMap Nominatim)* untuk mencari koordinat **kecamatan atau desa** mana saja di Indonesia—butuh internet sekali saja lalu disimpan lokal agar tetap offline.
- Mendukung **7 metode perhitungan**: Kemenag RI *(default, 20° / 18°, ihtiyat +2 menit)*, MUIS, JAKIM, MWL, Umm al-Qura, ISNA, dan Egyptian Authority; serta mazhab Ashar **Syafi'i / Hanafi**.
- Menampilkan **waktu Imsak** (`Subuh − 10 menit`), **Terbit / Syuruq**, **Dhuha** (`Terbit + 15 menit`), serta **kalender Masehi & Hijriah**.

### 2. 300 Item Pengingat Islami Offline + Transliterasi Latin
- Berisi **300 item unik** (0 duplikat) yang terbagi merata ke dalam 3 kategori × 4 tema:
  - **100 Ayat Al-Qur'an** (`src/Models/Data/AyatData.cs`)
  - **100 Hadits Pendek** (`src/Models/Data/HaditsData.cs`)
  - **100 Dzikir & Doa** (`src/Models/Data/DzikirData.cs`)
- **4 Tema Pilihan:** *Penenang Hati*, *Syukur*, *Istighfar*, dan *Semangat Beramal* (masing-masing 25 item per kategori).
- Setiap popup menampilkan urutan lengkap:
  1. **Teks Arab RTL** (di dalam kotak hijau lembut)
  2. **Transliterasi Latin Indonesia** (*italic*, tepat di atas terjemahan)
  3. **Terjemahan Bahasa Indonesia** & rujukan sumber (`QS.` / `HR.`)
- Tidak mengambil fokus keyboard saat mengetik, **otomatis dijeda** saat kursor diarahkan ke kartu (*hover-to-pause*), dan dilengkapi tombol **Salin** (menyalin Arab + Transliterasi + Terjemahan + Rujukan), **Berikutnya**, serta **Tutup**.
- **Acak Tanpa Pengulangan (*Shuffle-Bag*):** Item muncul secara **acak** dan **tidak akan berulang** sampai seluruh item pada filter aktif selesai ditampilkan, baru kemudian diacak ulang untuk siklus berikutnya. Progres disimpan di `%APPDATA%\AlarmSholat\reminder_deck.json` sehingga tetap berlanjut walau aplikasi atau Windows di-restart.
- Filter **Kategori**, **Tema**, dan **Interval** (`15 menit / 30 menit / 1 jam / 2 jam`) dapat diatur di **Pengaturan → Alarm & Suara**, atau dipanggil kapan saja lewat klik kanan ikon System Tray → **Tampilkan Ayat / Hadits / Dzikir**.

### 3. Suara Takbir Default, MP3 Adzan Kustom & Snooze 5 Menit
- File **`assets/takbir.mp3`** tertanam langsung di dalam `.exe` sebagai suara alarm utama (tidak perlu menaruh file audio terpisah).
- Tetap mendukung file **`.mp3` / `.wav` / `.wma`** adzan kustom pilihan sendiri, termasuk opsi file khusus untuk **Adzan Subuh**.
- Pengingat sebelum adzan (`5 / 10 / 15 menit`) memakai nada chime lembut singkat agar mudah dibedakan dari waktu sholat.
- Kontrol **volume** langsung di pengaturan serta tombol **Tes Suara**.
- Popup adzan dilengkapi tombol **Matikan Suara**, **5 Mnt Lagi (Snooze)**, dan **Tutup**.

### 4. Mode Hening Cepat (1 Jam) & Pengingat Hari Jumat
- **Mode Hening (1 Jam):** Aktifkan 1 klik dari klik kanan ikon System Tray untuk membisukan suara saat meeting/Zoom sementara notifikasi visual & balon tray tetap tampil. Badge atas berubah menjadi **Hening** dan otomatis kembali normal setelah 1 jam.
- **Pengingat Khusus Hari Jumat:** Setiap hari Jumat, **30 menit sebelum Dzuhur**, muncul pengingat persiapan Sholat Jumat & membaca Surat Al-Kahfi *(bisa diaktifkan/dimatikan di Pengaturan)*.

### 5. Desain Taj Mahal Bebas Flicker & Native Windows 11
- **Berjalan di System Tray:** Menutup jendela (`X` atau tombol **Ke Tray**) menyembunyikan aplikasi ke ikon bulan sabit di dekat jam Windows. Klik kiri untuk buka/tutup jendela, klik kanan untuk melihat jadwal cepat & kontrol.
- **Kanvas Double-Buffered Bebas Flicker:** Pembaruan detik mulus (`04:36:31`) dengan *surgical repaint* hanya pada kartu jam.
- **Tema Hijau Emerald, Putih & Biru Langit:** Latar **Masjid Taj Mahal** (`assets/tajmahal_bg.jpg`) dengan kartu *frosted-glass*, *pill toggle switch* kustom per waktu sholat, dan *title bar* biru langit Windows 11.
- **Animasi Tutup Mulus:** Transisi *fade-in/fade-out* halus tanpa meninggalkan bayangan DWM saat disembunyikan ke tray.
- **Responsif DPI 100%–200%:** Otomatis menyesuaikan skala layar `PerMonitorV2` serta tinggi layar laptop agar seluruh kartu tetap tampil penuh tanpa teks terpotong.
- **Single Instance:** Mencegah aplikasi terbuka ganda di System Tray.

### 6. Installer 1 Klik & Startup Otomatis
- Tersedia **`dist/AlarmSholat-Setup.exe`** (~425 KB) yang memasang aplikasi ke `%LOCALAPPDATA%\Programs\AlarmSholat` **tanpa memerlukan izin Administrator**.
- Otomatis membuat shortcut **Desktop** & **Start Menu**, mendaftarkan **Startup otomatis Windows 11** (`--minimized`), serta menambahkan uninstaller resmi di **Windows Settings → Apps → Installed Apps**.
- Pada mode portabel (`dist/AlarmSholat.exe`), Startup otomatis diaktifkan saat aplikasi dijalankan pertama kali (dan tetap bisa dimatikan kapan saja lewat **Pengaturan → Sistem**).

---

## Cara Instalasi

Unduh dari halaman GitHub: **[https://github.com/abdiansah/Alarm-Sholat](https://github.com/abdiansah/Alarm-Sholat)**

### Opsi 1: Installer (Disarankan)
1. Jalankan **`dist/AlarmSholat-Setup.exe`**.
2. Biarkan opsi default tercentang (*Startup otomatis, shortcut Desktop & Start Menu, jalankan setelah instalasi*).
3. Klik **Install Sekarang**.

Untuk menghapus aplikasi: buka **Windows Settings → Apps → Installed Apps → Alarm Sholat → Uninstall**.

### Opsi 2: Mode Portabel
Cukup jalankan langsung **`dist/AlarmSholat.exe`**. Pengaturan tersimpan di `%APPDATA%\AlarmSholat\settings.json`.

---

## Cara Penggunaan Singkat
- **Mengubah Kota / Kabupaten:** Buka aplikasi → **Pengaturan → Lokasi & Jadwal** → pilih **Provinsi** atau ketik nama kota/kabupaten (misalnya `Ogan Ilir`) → klik **Simpan**.
- **Mencari Kecamatan / Desa:** Pada tab **Lokasi & Jadwal**, isi kotak **Cari Lokasi Lain Online** → klik **Cari Online** → pilih hasil → klik **Simpan**.
- **Mengganti Suara Adzan MP3:** Masuk ke **Pengaturan → Alarm & Suara** → pilih **File audio adzan kustom** → pilih file `.mp3` / `.wav` / `.wma` → atur volume & klik **Tes Suara** → **Simpan**.
- **Mengatur Pengingat Ayat / Hadits / Dzikir:** Pada **Pengaturan → Alarm & Suara → Pengingat Islami Tambahan**, atur interval, **Kategori**, dan **Tema**, lalu klik **Tes** untuk pratinjau.
- **Mode Hening Saat Meeting:** Klik kanan ikon bulan sabit di System Tray → **Mode Hening (1 Jam)**.

---

## Cara Build Ulang

Tidak memerlukan .NET SDK atau Visual Studio—cukup gunakan compiler .NET Framework 4.8 (`csc.exe`) bawaan Windows 10/11:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

File yang dihasilkan:
- `dist/AlarmSholat.exe` (~397 KB — aplikasi utama + latar Taj Mahal + `takbir.mp3` tertanam)
- `dist/AlarmSholat-Setup.exe` (~425 KB — installer & uninstaller mandiri)

### Menjalankan Pengujian Otomatis
Unit test di `tests/PrayerTimeTests.cs` memverifikasi akurasi jadwal sholat (Jakarta, Kab. Ogan Ilir, dll.), Imsak/Dhuha, 300 item unik Ayat/Hadits/Dzikir (Arab + transliterasi Latin bebas karakter Arab tertinggal), ekstraksi `takbir.mp3`, round-trip JSON, serta audit tata letak DPI 100% & 150% (**1.362 assertion lulus**).

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /codepage:65001 /define:TEST_BUILD /out:"tests\PrayerTimeTests.exe" "/resource:assets\tajmahal_bg.jpg,AlarmSholat.tajmahal_bg.jpg" "/resource:assets\takbir.mp3,AlarmSholat.takbir.mp3" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Runtime.Serialization.dll /r:System.Xml.dll src\Models\City.cs src\Models\Data\AyatData.cs src\Models\Data\HaditsData.cs src\Models\Data\DzikirData.cs src\Models\QuranVerses.cs src\Models\AppSettings.cs src\Services\ArabicTransliterator.cs src\Services\ReminderDeck.cs src\Services\PrayerTimeCalculator.cs src\Services\LocationSearchService.cs src\Services\AudioService.cs src\Services\IconHelper.cs src\Services\DwmHelper.cs src\UI\UiScale.cs src\UI\AlarmPopupForm.cs src\UI\VersePopupForm.cs src\UI\SettingsForm.cs src\UI\MainForm.cs installer\SetupProgram.cs tests\PrayerTimeTests.cs
.\tests\PrayerTimeTests.exe
```

---

## Struktur Proyek

```text
AlarmSholat/
├── assets/
│   ├── app.ico                       # Ikon aplikasi bulan sabit & bintang
│   ├── tajmahal_bg.jpg               # Latar ilustrasi Masjid Taj Mahal (tertanam)
│   └── takbir.mp3                    # Audio takbir default (tertanam)
├── dist/
│   ├── AlarmSholat.exe               # Aplikasi portabel mandiri (~397 KB)
│   └── AlarmSholat-Setup.exe         # Installer & uninstaller Windows 11 (~425 KB)
├── installer/
│   └── SetupProgram.cs               # Installer native (shortcut, Startup, Add/Remove Programs)
├── promo/
│   ├── GeneratePoster.cs             # Generator poster detail (1600×2200)
│   ├── GenerateSocialPoster.cs       # Generator poster sosmed 4:5 (1080×1350)
│   ├── poster-alarm-sholat.png       # Poster promosi lengkap
│   └── poster-sosmed-alarm-sholat.png# Poster promosi sederhana
├── src/
│   ├── Program.cs                    # Entry point (single instance, auto-startup, --minimized)
│   ├── app.manifest                  # Deklarasi DPI PerMonitorV2 & Windows 10/11
│   ├── Models/
│   │   ├── AppSettings.cs            # Penyimpanan JSON & auto-start registry
│   │   ├── City.cs                   # 226 Kab/Kota di 38 provinsi Indonesia
│   │   ├── QuranVerses.cs            # Model & filter 300 item Ayat/Hadits/Dzikir
│   │   └── Data/
│   │       ├── AyatData.cs           # 100 Ayat Al-Qur'an (4 tema)
│   │       ├── HaditsData.cs         # 100 Hadits Pendek (4 tema)
│   │       └── DzikirData.cs         # 100 Dzikir & Doa (4 tema)
│   ├── Services/
│   │   ├── ArabicTransliterator.cs   # Transliterasi Arab → Latin standar Indonesia
│   │   ├── AudioService.cs           # Ekstraksi & pemutaran takbir.mp3 / MP3 kustom / chime
│   │   ├── DwmHelper.cs              # Gaya title bar, rounded corner & transisi Windows 11
│   │   ├── IconHelper.cs             # Generator ikon system tray & rounded rectangle
│   │   ├── LocationSearchService.cs  # Pencarian koordinat online (OpenStreetMap Nominatim)
│   │   ├── PrayerTimeCalculator.cs   # Astronomi jadwal sholat, Imsak, Dhuha & Hijriah
│   │   └── ReminderDeck.cs           # Shuffle-bag acak tanpa pengulangan (tersimpan di JSON)
│   └── UI/
│       ├── MainForm.cs               # Kanvas double-buffered Taj Mahal & System Tray
│       ├── SettingsForm.cs           # Pengaturan Lokasi, Alarm/Suara, Filter & Sistem
│       ├── AlarmPopupForm.cs         # Popup notifikasi Adzan + Snooze 5 Menit
│       ├── VersePopupForm.cs         # Popup Ayat/Hadits/Dzikir + Arab + Latin + Terjemahan
│       └── UiScale.cs                # Penskalaan DPI otomatis
├── tests/
│   └── PrayerTimeTests.cs            # Suite unit test & audit layout DPI
├── build.ps1                         # Skrip build otomatis aplikasi & installer
└── README.md
```

---

## Unduh & Kontribusi

Repositori resmi: **[https://github.com/abdiansah/Alarm-Sholat](https://github.com/abdiansah/Alarm-Sholat)**

Semoga bermanfaat dan membantu menjaga sholat tepat waktu.
