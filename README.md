# Misi Jaga Rimba

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): [Tempel tautan zip GitHub Releases Pos M2 di sini]

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Muhammad Hanif Musyafa | 5025251093 | wallaweh |
| Naila Hikaru | 5025251230 | nailahikaru |
| Glenn Lucky Tangke Payung | 5025251241 | Frutyy566 |

## Ide dan pembeda

- Ide dalam satu kalimat: Simulasi interaktif berbasis misi (*quest*) pada ekosistem jaring-jaring makanan untuk siswa kelas 5 SD, di mana pengguna memilih organisme sasaran dan tindakan ekologis untuk mengamati efek domino perubahan populasi beserta penjelasan sebab-akibatnya.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Berbeda dari kuis daring pilihan ganda (seperti Quizizz/Quizland) yang hanya menguji hafalan "siapa makan siapa" tanpa penjelasan alur sebab-akibat, maupun simulator kompleks seperti MOE Singapore, *Misi Jaga Rimba* menyajikan antarmuka sederhana berbasis misi cerita dengan kunci organisme tertentu dan umpan balik sebab-akibat ramah anak pada setiap langkah.

## Untuk guru

- Mata pelajaran dan jenjang: Ilmu Pengetahuan Alam dan Sosial (IPAS), SD Kelas 5 (Fase C).
- Tujuan belajar:
  1. Siswa dapat memprediksi kenaikan atau penurunan populasi suatu organisme ketika organisme lain pada rantai/jaring-jaring makanan diubah jumlahnya.
  2. Siswa dapat menjelaskan urutan sebab-akibat tidak langsung (*efek domino*) antar-spesies dalam ekosistem.
  3. Siswa dapat mengenali peran trofik makhluk hidup (produsen, herbivora, karnivora) melalui interaksi visual.
- Cakupan materi (dan sumber rujukannya): Rantai makanan, jaring-jaring makanan, dan keseimbangan ekosistem. Merujuk pada *Buku Siswa IPAS SD Kelas V Kurikulum Merdeka* (Kemendikbudristek RI, 2021, Bab 2: Harmoni dalam Ekosistem).
- Cara menjalankan dan memakai:
  1. Unduh berkas `.zip` dari tautan **Paket rilis** di atas dan ekstrak ke folder lokal di komputer Windows.
  2. Jalankan berkas `Aplikasi.exe` (tidak memerlukan instalasi Visual Studio).
  3. Klik **Mulai**, pilih level kesulitan, baca narasi misi di bagian atas layar, lalu klik gambar organisme yang tersedia di kanvas untuk memilih tindakan (**Tambah/Lepasliarkan** atau **Kurangi/Relokasi**) dan amati perubahan populasi serta penjelasannya.

## Rancangan

Aplikasi dipisahkan menjadi dua proyek: `Logika` (domain murni tanpa ketergantungan UI) dan `Aplikasi` (antarmuka Windows Forms berbasis satu `FormUtama` dengan perpindahan `UserControl`). Pola *Strategy* diterapkan melalui interface `IPenjelas` (`PenjelasRingkas` dan `PenjelasDetail`) serta `IPenyimpanan` (`PenyimpananJson` dan `PenyimpananMemori`) yang disuntikkan ke `ManajerPermainan` menggunakan *Dependency Injection*.

```mermaid
classDiagram
    direction TB

    %% ==================== HIERARKI ORGANISME ====================
    class Organisme {
        <<abstract>>
        +string Nama
        +int Populasi
        +bool BisaDipilih
        +string PeranTrofik*
        +string JenisMakanan*
        #Organisme(string nama, int populasiAwal, bool bisaDipilih)
        +UbahPopulasi(int perubahan) void
        +HitungDampakSiklus(Ekosistem ekosistem)* int
    }

    class Tumbuhan {
        +string PeranTrofik
        +string JenisMakanan
        +Tumbuhan(string nama, int populasiAwal, bool bisaDipilih)
        +HitungDampakSiklus(Ekosistem ekosistem) int
    }

    class Herbivora {
        +string PeranTrofik
        +string JenisMakanan
        +Herbivora(string nama, int populasiAwal, string jenisMakanan, bool bisaDipilih)
        +HitungDampakSiklus(Ekosistem ekosistem) int
    }

    class Karnivora {
        +string PeranTrofik
        +string JenisMakanan
        +Karnivora(string nama, int populasiAwal, string jenisMakanan, bool bisaDipilih)
        +HitungDampakSiklus(Ekosistem ekosistem) int
    }

    class Ekosistem {
        -List~Organisme~ _daftarOrganisme
        -Dictionary~string, List~string~~ _jaringMakanan
        +IReadOnlyList~Organisme~ DaftarOrganisme
        +TambahOrganisme(Organisme organisme) void
        +TambahRelasiMakan(string predator, string mangsa) void
        +AmbilDaftarMangsa(string namaPredator) List~Organisme~
        +AmbilDaftarPredator(string namaMangsa) List~Organisme~
        +JalankanSiklus() void
    }

    %% ==================== HIERARKI AKSI EKOSISTEM ====================
    class AksiEkosistem {
        <<abstract>>
        +string NamaAksi
        #AksiEkosistem(string namaAksi)
        #ValidasiTarget(Organisme target)$ void
        +Jalankan(Ekosistem ekosistem, Organisme target)* void
    }

    class AksiTambah {
        +AksiTambah()
        +Jalankan(Ekosistem ekosistem, Organisme target) void
    }

    class AksiKurangi {
        +AksiKurangi()
        +Jalankan(Ekosistem ekosistem, Organisme target) void
    }

    class AksiPindah {
        +AksiPindah()
        +Jalankan(Ekosistem ekosistem, Organisme target) void
    }

    %% ==================== STRATEGI PENJELASAN ====================
    class IPenjelas {
        <<interface>>
        +BuatPenjelasan(Ekosistem ekosistem, AksiEkosistem aksi, Organisme target) string
    }

    class PenjelasRingkas {
        +BuatPenjelasan(Ekosistem ekosistem, AksiEkosistem aksi, Organisme target) string
    }

    class PenjelasDetail {
        +BuatPenjelasan(Ekosistem ekosistem, AksiEkosistem aksi, Organisme target) string
    }

    %% ==================== PENYIMPANAN & PROGRES ====================
    class IPenyimpanan {
        <<interface>>
        +Muat() DataProgres
        +Simpan(DataProgres data) void
    }

    class PenyimpananJson {
        -string _jalurBerkas
        +PenyimpananJson(string namaFolder)
        +Muat() DataProgres
        +Simpan(DataProgres data) void
        +Dispose() void
    }

    class PenyimpananMemori {
        -DataProgres _data
        +Muat() DataProgres
        +Simpan(DataProgres data) void
    }

    class DataProgres {
        +int LevelTerbuka
        +int TotalBintang
        +Dictionary~int, int~ MisiSelesai
        +Dictionary~int, int~ RiwayatSkor
        +DateTime WaktuTerakhir
    }

    %% ==================== LEVEL, MISI & ORKESTRATOR ====================
    class Level {
        +int NomorLevel
        +string JudulLevel
        +string DeskripsiLevel
        +int BintangSyaratBuka
        +List~Misi~ DaftarMisi
        +BuatDaftarLevelAwal()$ List~Level~
    }

    class Misi {
        +int IdMisi
        +string JudulMisi
        +string Narasi
        +string DeskripsiTarget
        +int SiklusBerjalan
        +int MaksSiklus
        +Ekosistem EkosistemAwal
        +CekTargetTercapai() bool
        +Reset() void
    }

    class ManajerPermainan {
        -IPenyimpanan _penyimpanan
        -IPenjelas _penjelas
        +List~Level~ DaftarLevel
        +Level? LevelAktif
        +Misi? MisiAktif
        +DataProgres Progres
        +string PenjelasanTerakhir
        +EventHandler~string~ EkosistemDiperbarui
        +EventHandler~int~ MisiSelesai
        +ManajerPermainan(List~Level~ daftarLevel, IPenjelas penjelas, IPenyimpanan penyimpanan)
        +PilihLevel(int nomorLevel) void
        +MulaiMisi(Misi misi) void
        +ProsesAksi(AksiEkosistem aksi, Organisme target) void
        +JalankanSiklus() void
    }

    %% ==================== CUSTOM EXCEPTIONS ====================
    class AksiTidakValidException {
        <<exception>>
        +AksiTidakValidException(string pesan)
        +AksiTidakValidException(string pesan, Exception inner)
    }

    class DataProgresRusakException {
        <<exception>>
        +DataProgresRusakException(string pesan)
        +DataProgresRusakException(string pesan, Exception inner)
    }

    %% ==================== RELASI ANTAR KELAS ====================
    Organisme <|-- Tumbuhan
    Organisme <|-- Herbivora
    Organisme <|-- Karnivora
    Ekosistem *-- Organisme

    AksiEkosistem <|-- AksiTambah
    AksiEkosistem <|-- AksiKurangi
    AksiEkosistem <|-- AksiPindah
    AksiEkosistem ..> Ekosistem
    AksiEkosistem ..> Organisme
    AksiEkosistem ..> AksiTidakValidException : throws

    IPenjelas <|.. PenjelasRingkas
    IPenjelas <|.. PenjelasDetail
    IPenjelas ..> Ekosistem
    IPenjelas ..> AksiEkosistem
    IPenjelas ..> Organisme

    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan ..> DataProgres
    PenyimpananJson ..> DataProgresRusakException : throws

    Level *-- Misi
    Misi *-- Ekosistem

    ManajerPermainan o-- Level
    ManajerPermainan --> Misi
    ManajerPermainan *-- DataProgres
    ManajerPermainan --> IPenyimpanan
    ManajerPermainan --> IPenjelas
    ManajerPermainan ..> AksiEkosistem
```

Proyek dibagi menjadi `src/Logika` (model domain `Organisme`, `Ekosistem`, `Level`, `Misi`, `ManajerPermainan`, hierarki `AksiEkosistem`, serta kontrak `IPenjelas` dan `IPenyimpanan`) dan `src/Aplikasi` (`FormUtama` beserta empat `UserControl`: `UcLayarAwal`, `UcPilihLevel`, `UcLayarMisi`, dan `UcLayarHasil`). Perubahan populasi antar-organisme dijalankan melalui `TerapkanEfekDomino()` dalam dua mode: perbandingan trofik kualitatif (Level 1–2) dan perhitungan konsumsi berbasis rasio (Level 3).

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | selesai | 30 misi pada 3 level, penyimpanan progres otomatis di `%AppData%`, paket rilis Windows x64 mandiri, dan uji coba pengguna telah selesai. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Diterapkan pada hierarki `Organisme`, `AksiEkosistem`, `IPenjelas`, `IPenyimpanan`, `IDisposable` pada `PenyimpananJson`, serta dua exception kustom. |
| K6 | Event | selesai | `EkosistemDiperbarui` dan `MisiSelesai` dideklarasikan di `ManajerPermainan` dan dilanggan (`+=`) serta dilepas (`-=`) oleh `UcLayarMisi`. |
| K7 | Logika murni | selesai | Proyek `Logika` tidak memiliki referensi ke `System.Windows.Forms` maupun tipe grafis UI. |

## Yang belum selesai

Tidak ada.
