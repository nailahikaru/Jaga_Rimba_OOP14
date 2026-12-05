namespace Logika;

public class Karnivora : Organisme
{
    public Karnivora(string nama, string jenisMakanan, int populasiAwal)
        : base(nama, jenisMakanan, populasiAwal, true)
    {
    }

    public Karnivora(string nama, string jenisMakanan, int populasiAwal, bool bisaDipilih)
        : base(nama, jenisMakanan, populasiAwal, bisaDipilih)
    {
    }

    public override string PeranTrofik => "Karnivora (Konsumen II/III)";

    public override int HitungDampakSiklus(Ekosistem ekosistem)
    {
        IReadOnlyList<Organisme> mangsa = ekosistem.AmbilDaftarMangsa(Nama);
        IReadOnlyList<Organisme> predatorPuncak = ekosistem.AmbilDaftarPemangsa(Nama);

        int totalMangsa = mangsa.Sum(m => m.Populasi);
        int totalPredatorPuncak = predatorPuncak.Sum(p => p.Populasi);

        int dampakMakanan;
        if (totalMangsa == 0)
        {
            dampakMakanan = -3; // Kelaparan berat jika mangsa habis
        }
        else if (totalMangsa >= Populasi * 12)
        {
            dampakMakanan = 1;  // Mangsa melimpah, populasi naik perlahan
        }
        else
        {
            dampakMakanan = -1; // Mangsa mulai menipis
        }

        int dimakanPredatorPuncak = (int)Math.Ceiling(totalPredatorPuncak * 0.5);

        return dampakMakanan - dimakanPredatorPuncak;
    }
}