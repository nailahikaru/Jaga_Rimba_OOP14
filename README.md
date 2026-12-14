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
    class Organisme {
        <<abstract>>
        +string Nama
        +string PeranTrofik
        +string JenisMakanan
        +int Populasi
        +bool BisaDipilih
        +int RasioKonsumsi
        +int LangkahPerubahan
        +HitungDampakSiklus(Ekosistem)* int
        +Clone()* Organisme
        +ToString() string
    }
    class Tumbuhan {
        +HitungDampakSiklus(Ekosistem) int
        +Clone() Organisme
    }
    class Herbivora {
        +HitungDampakSiklus(Ekosistem) int
        +Clone() Organisme
    }
    class Karnivora {
        +HitungDampakSiklus(Ekosistem) int
        +Clone() Organisme
    }
    Organisme <|-- Tumbuhan
    Organisme <|-- Herbivora
    Organisme <|-- Karnivora

    class AksiEkosistem {
        <<abstract>>
        +string NamaAksi
        +Jalankan(Ekosistem, Organisme)* void
    }
    class AksiTambah {
        +Jalankan(Ekosistem, Organisme) void
    }
    class AksiKurangi {
        +Jalankan(Ekosistem, Organisme) void
    }
    class AksiPindah {
        +Jalankan(Ekosistem, Organisme) void
    }
    AksiEkosistem <|-- AksiTambah
    AksiEkosistem <|-- AksiKurangi
    AksiEkosistem <|-- AksiPindah

    class IPenjelas {
        <<interface>>
        +BuatPenjelasan(Ekosistem, AksiEkosistem, Organisme) string
    }
    class PenjelasRingkas {
        +BuatPenjelasan(Ekosistem, AksiEkosistem, Organisme) string
    }
    class PenjelasDetail {
        +BuatPenjelasan(Ekosistem, AksiEkosistem, Organisme) string
    }
    IPenjelas <|.. PenjelasRingkas
    IPenjelas <|.. PenjelasDetail

    class IPenyimpanan {
        <<interface>>
        +Simpan(DataProgres) void
        +Muat() DataProgres
    }
    class PenyimpananJson {
        +Simpan(DataProgres) void
        +Muat() DataProgres
        +Dispose() void
    }
    class PenyimpananMemori {
        +Simpan(DataProgres) void
        +Muat() DataProgres
    }
    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori

    class Ekosistem {
        +bool ModeKuantitatif
        +IReadOnlyList~Organisme~ DaftarOrganisme
        +TerapkanEfekDomino() void
        +JalankanSiklus() void
        +Clone() Ekosistem
    }
    class Misi {
        +int IdMisi
        +string Narasi
        +int SiklusBerjalan
        +int MaksSiklus
        +Ekosistem EkosistemAwal
        +Ekosistem Ekosistem
        +CekTargetTercapai() bool
        +ResetMisi() void
    }
    class Level {
        +int NomorLevel
        +int BintangTerkumpul
        +IReadOnlyList~Misi~ DaftarMisi
    }
    class ManajerPermainan {
        +event EkosistemDiperbarui
        +event MisiSelesai
        +ProsesAksi(AksiEkosistem, Organisme) void
        +JalankanSiklus() void
        +AmbilMisiUlangAcak() Misi
    }

    Level *-- Misi
    Misi *-- Ekosistem
    Ekosistem *-- Organisme
    ManajerPermainan --> Level
    ManajerPermainan --> AksiEkosistem
    ManajerPermainan --> IPenjelas
    ManajerPermainan --> IPenyimpanan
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
