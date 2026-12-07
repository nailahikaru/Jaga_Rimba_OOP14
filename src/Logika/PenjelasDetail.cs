namespace Logika;

public class PenjelasDetail : IPenjelas
{
    public string BuatPenjelasan(Ekosistem ekosistem, AksiEkosistem aksi, Organisme target)
    {
        IReadOnlyList<Organisme> mangsa = ekosistem.AmbilDaftarMangsa(target.Nama);
        IReadOnlyList<Organisme> pemangsa = ekosistem.AmbilDaftarPemangsa(target.Nama);

        string infoMakanan = mangsa.Count > 0
            ? $"memakan {string.Join(", ", mangsa.Select(m => m.Nama))}"
            : "membuat makanan sendiri (produsen)";

        string infoPredator = pemangsa.Count > 0
            ? $"dimangsa oleh {string.Join(", ", pemangsa.Select(p => p.Nama))}"
            : "merupakan predator puncak di ekosistem ini";

        return $"Tindakan: {aksi.NamaAksi} pada {target.Nama} ({target.PeranTrofik}, populasi kini {target.Populasi}).\n" +
               $"Peran ekologis: {target.Nama} {infoMakanan} dan {infoPredator}.\n" +
               "Tekan tombol 'Jalankan Siklus' untuk melihat bagaimana perubahan ini memengaruhi organisme lain secara berantai!";
    }
}