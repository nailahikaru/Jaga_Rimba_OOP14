namespace Logika;

public class Tumbuhan : Organisme
{
    public Tumbuhan(string nama, int populasiAwal)
        : base(nama, "Fotosintesis (Produsen)", populasiAwal, true)
    {
    }

    public Tumbuhan(string nama, int populasiAwal, bool bisaDipilih)
        : base(nama, "Fotosintesis (Produsen)", populasiAwal, bisaDipilih)
    {
    }

    public override string PeranTrofik => "Produsen";

    public override int HitungDampakSiklus(Ekosistem ekosistem)
    {
        IReadOnlyList<Organisme> pemangsa = ekosistem.AmbilDaftarPemangsa(Nama);
        int totalPemakan = pemangsa.Sum(p => p.Populasi);

        // Tumbuhan bertambah alami +15 per siklus, dikurangi konsumsi herbivora
        int pertumbuhanAlami = 15;
        int dimakanHerbivora = (int)Math.Round(totalPemakan * 0.05);

        return pertumbuhanAlami - dimakanHerbivora;
    }
}