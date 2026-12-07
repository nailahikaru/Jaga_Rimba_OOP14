namespace Logika;

public class PenjelasRingkas : IPenjelas
{
    public string BuatPenjelasan(Ekosistem ekosistem, AksiEkosistem aksi, Organisme target)
    {
        return $"Aksi '{aksi.NamaAksi}' diterapkan pada {target.Nama}. " +
               $"Populasi {target.Nama} sekarang {target.Populasi}. Klik 'Jalankan Siklus' untuk melihat efek dominonya!";
    }
}