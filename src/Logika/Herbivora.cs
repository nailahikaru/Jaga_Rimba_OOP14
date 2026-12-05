namespace Logika;

public class Herbivora : Organisme
{
    public Herbivora(string nama, string jenisMakanan, int populasiAwal)
        : base(nama, jenisMakanan, populasiAwal, true)
    {
    }

    public Herbivora(string nama, string jenisMakanan, int populasiAwal, bool bisaDipilih)
        : base(nama, jenisMakanan, populasiAwal, bisaDipilih)
    {
    }

    public override string PeranTrofik => "Herbivora (Konsumen I)";

    public override int HitungDampakSiklus(Ekosistem ekosistem)
    {
        IReadOnlyList<Organisme> makanan = ekosistem.AmbilDaftarMangsa(Nama);
        IReadOnlyList<Organisme> pemangsa = ekosistem.AmbilDaftarPemangsa(Nama);

        int totalTumbuhan = makanan.Sum(m => m.Populasi);
        int totalPredator = pemangsa.Sum(p => p.Populasi);

        // Jika tumbuhan mencukupi kebutuhan populasi saat ini, herbivora berkembang biak
        int dampakMakanan = totalTumbuhan >= Populasi * 0.2 ? 20 : -35;

        // Setiap predator memangsa sejumlah herbivora per siklus
        int dimakanPredator = totalPredator * 15;

        return dampakMakanan - dimakanPredator;
    }
}