# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: wallaweh)

- **Prompt (ringkas):**
  1. Perancangan arsitektur kelas OOP C# (.NET 8) untuk simulasi ekosistem dengan pewarisan `Organisme`, interface `IPenyimpanan`, dan *Dependency Injection* di `ManajerPermainan`.
  2. Debugging alur `JalankanSiklus()` di `ManajerPermainan.cs` ketika perubahan populasi tidak ter-update ke `MisiAktif.Ekosistem` dan batas siklus terus berjalan melewati `MaksSiklus`.
  3. Penyesuaian perhitungan `HitungDampakSiklus()` pada `Tumbuhan`, `Herbivora`, dan `Karnivora` untuk mode kualitatif (Level 1–2) serta `JalankanSiklusKuantitatif()` di `Ekosistem.cs` untuk mode rasio (Level 3).
- **Bagian yang dipakai:** Struktur kerangka kelas `Organisme`, `ManajerPermainan`, `PenyimpananJson`, serta pengecekan batas siklus dan transisi `MisiSelesai`.
- **Apa yang diubah dari hasil AI:** Mengubah referensi dari `EkosistemAwal` menjadi `Ekosistem` aktif agar fitur reset misi tetap utuh, menyederhanakan ambang predator pada `Herbivora`/`Karnivora` agar seluruh 20 misi Level 1–2 dapat diselesaikan dalam 1 siklus, serta menambahkan penalti kelaparan saat stok pakan tidak memenuhi rasio pada Level 3.

## Anggota 2 (akun GitHub: nailahikaru)

- **Prompt (ringkas):**
  1. Penjelasan penerapan polimorfisme pada hierarki `AksiEkosistem` (`AksiTambah`, `AksiKurangi`, `AksiPindah`) dan `IPenjelas` (`PenjelasRingkas`, `PenjelasDetail`).
  2. Debugging tata letak Windows Forms (`UcLayarMisi` dan `UcLayarHasil`), pemuatan aset diagram/karakter, dan penambahan tombol navigasi `MISI BERIKUTNYA →`.
- **Bagian yang dipakai:** Pola pemuatan `Image` dengan pembersihan di `Dispose()`, penggambaran diagram rantai makanan dinamis di `PanelDiagram_Paint`, dan tombol `MISI BERIKUTNYA →` di `UcLayarHasil`.
- **Apa yang diubah dari hasil AI:** Menyesuaikan posisi koordinat kontrol, ukuran kartu organisme, warna status `[Terkunci]`/`[Dapat Dipilih]`, serta teks prediksi perubahan populasi pada mode kualitatif agar mudah dibaca siswa SD pada layar 1366 × 768.

## Anggota 3 (akun GitHub: Frutyy566)

- **Prompt (ringkas):**
  1. Konversi rancangan 30 skenario soal rantai dan jaring makanan (Level 1–3) ke inisialisasi objek `Misi` dan `Ekosistem` di `src/Logika/Level.cs`.
  2. Perbaikan urutan parameter konstruktor `rasioKonsumsi` dan `langkahPerubahan` pada `BuatMisiLevel3()`.
- **Bagian yang dipakai:** Kerangka inisialisasi daftar `Misi` dan relasi makan pada `BuatMisiLevel1()`, `BuatMisiLevel2()`, dan `BuatMisiLevel3()`.
- **Apa yang diubah dari hasil AI:** Memindahkan parameter `rasioKonsumsi` dari `Tumbuhan` ke `Herbivora` dan `Karnivora` sesuai narasi masing-masing misi, menyeragamkan `langkahPerubahan` menjadi `1`, serta memvalidasi target kemenangan setiap misi agar tidak dapat diselesaikan tanpa tindakan pemain.

