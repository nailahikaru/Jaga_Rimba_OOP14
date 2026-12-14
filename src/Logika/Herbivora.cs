namespace Logika;

public class Herbivora : Organisme
{
    private readonly List<string> _daftarJenisMakanan;

    public override string PeranTrofik => "Konsumen I (Herbivora)";
    public override string JenisMakanan => _daftarJenisMakanan.Count == 0
        ? "Tumbuhan"
        : string.Join(", ", _daftarJenisMakanan);

    public IReadOnlyList<string> DaftarJenisMakanan => _daftarJenisMakanan.AsReadOnly();

    public Herbivora(
        string nama,
        int populasiAwal,
        IEnumerable<string> daftarJenisMakanan,
        bool bisaDipilih,
        int rasioKonsumsi = 1,
        int langkahPerubahan = 1)
        : base(nama, populasiAwal, bisaDipilih, rasioKonsumsi, langkahPerubahan)
    {
        _daftarJenisMakanan = daftarJenisMakanan?
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Select(m => m.Trim())
            .ToList() ?? new List<string>();
    }

    public override int HitungDampakSiklus(Ekosistem ekosistem)
    {
        if (ekosistem == null) throw new ArgumentNullException(nameof(ekosistem));

        var mangsa = ekosistem.AmbilDaftarMangsa(Nama);
        var pemangsa = ekosistem.AmbilDaftarPemangsa(Nama);

        int totalMangsa = mangsa.Sum(m => m.Populasi);
        int totalPemangsa = pemangsa.Sum(p => p.Populasi);

        if (mangsa.Count > 0 && totalMangsa == 0) return -2;

        // 1. Jika makanan melimpah (>= 2x populasi) dan pemangsa tidak melebihi populasi, herbivora tumbuh (+1)
        if (totalMangsa >= Populasi * 2 && totalPemangsa <= Populasi) return 1;

        // 2. Hanya turun drastis (-2) jika pemangsa LEBIH BANYAK dari herbivora (>)
        if (totalPemangsa > Populasi) return -2;

        // 3. Jika pemangsa cukup banyak (>= 3) dan makanan pas-pasan, populasi tertekan (-2)
        if (totalPemangsa >= 3 && totalMangsa <= Populasi) return -2;

        if (totalMangsa > Populasi) return 1;
        if (totalMangsa < Populasi) return -1;
        return 0;
    }

    public override Organisme Clone()
    {
        return new Herbivora(Nama, Populasi, _daftarJenisMakanan, BisaDipilih, RasioKonsumsi, LangkahPerubahan);
    }
}