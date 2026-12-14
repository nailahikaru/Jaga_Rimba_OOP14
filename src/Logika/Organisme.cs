namespace Logika;

public abstract class Organisme
{
    private string _nama = string.Empty;
    private int _populasi;

    public string Nama
    {
        get => _nama;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama organisme tidak boleh kosong.", nameof(value));
            _nama = value.Trim();
        }
    }

    public int Populasi
    {
        get => _populasi;
        private set => _populasi = Math.Max(0, value);
    }

    public bool BisaDipilih { get; }
    public int RasioKonsumsi { get; }
    public int LangkahPerubahan { get; }

    public abstract string PeranTrofik { get; }
    public abstract string JenisMakanan { get; }

    protected Organisme(
        string nama,
        int populasiAwal,
        bool bisaDipilih,
        int rasioKonsumsi = 1,
        int langkahPerubahan = 1)
    {
        Nama = nama;
        Populasi = populasiAwal;
        BisaDipilih = bisaDipilih;
        RasioKonsumsi = Math.Max(1, rasioKonsumsi);
        LangkahPerubahan = Math.Max(1, langkahPerubahan);
    }

    public void UbahPopulasi(int perubahan)
    {
        Populasi = Math.Max(0, Populasi + perubahan);
    }

    public abstract int HitungDampakSiklus(Ekosistem ekosistem);
    public abstract Organisme Clone();

    public override string ToString() => $"{Nama} ({PeranTrofik}) - Populasi: {Populasi}";
}