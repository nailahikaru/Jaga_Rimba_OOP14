namespace Logika;

public class Tumbuhan : Organisme
{
    public override string PeranTrofik => "Produsen";
    public override string JenisMakanan => "Energi Matahari (Fotosintesis)";

    public Tumbuhan(
        string nama,
        int populasiAwal,
        bool bisaDipilih,
        int rasioKonsumsi = 1,
        int langkahPerubahan = 1)
        : base(nama, populasiAwal, bisaDipilih, rasioKonsumsi, langkahPerubahan)
    {
    }

    public override int HitungDampakSiklus(Ekosistem ekosistem)
    {
        if (ekosistem == null) throw new ArgumentNullException(nameof(ekosistem));

        var pemangsa = ekosistem.AmbilDaftarPemangsa(Nama);
        int totalPemangsa = pemangsa.Sum(p => p.Populasi);

        if (totalPemangsa == 0) return 2;

        // Jika herbivora pemakan tumbuhan ini sedang dikendalikan predator, tumbuhan ikut pulih
        int predatorDariHerbivora = pemangsa.Sum(h => ekosistem.AmbilDaftarPemangsa(h.Nama).Sum(p => p.Populasi));
        if (predatorDariHerbivora > 0 && predatorDariHerbivora * 2 >= totalPemangsa)
            return 2;

        if (Populasi >= totalPemangsa) return 1;
        return -1;
    }

    public override Organisme Clone()
    {
        return new Tumbuhan(Nama, Populasi, BisaDipilih, RasioKonsumsi, LangkahPerubahan);
    }
}