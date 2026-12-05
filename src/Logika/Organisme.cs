namespace Logika;

public abstract class Organisme
{
    private readonly string _nama;
    private readonly string _jenisMakanan;
    private int _populasi;
    private bool _bisaDipilih;

    // Constructor chaining (: this) -> memenuhi syarat K5
    protected Organisme(string nama, string jenisMakanan, int populasiAwal)
        : this(nama, jenisMakanan, populasiAwal, true)
    {
    }

    protected Organisme(string nama, string jenisMakanan, int populasiAwal, bool bisaDipilih)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama organisme tidak boleh kosong.", nameof(nama));

        if (string.IsNullOrWhiteSpace(jenisMakanan))
            throw new ArgumentException("Jenis makanan tidak boleh kosong.", nameof(jenisMakanan));

        if (populasiAwal < 0)
            throw new ArgumentOutOfRangeException(nameof(populasiAwal), "Populasi awal tidak boleh negatif.");

        _nama = nama;
        _jenisMakanan = jenisMakanan;
        _populasi = populasiAwal;
        _bisaDipilih = bisaDipilih;
    }

    public string Nama => _nama;
    public string JenisMakanan => _jenisMakanan;

    // Enkapsulasi dengan private set -> memenuhi syarat K1
    public int Populasi
    {
        get => _populasi;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Populasi tidak boleh bernilai negatif.");
            _populasi = value;
        }
    }

    public bool BisaDipilih
    {
        get => _bisaDipilih;
        private set => _bisaDipilih = value;
    }

    public abstract string PeranTrofik { get; }

    // Dipakai oleh AksiEkosistem (bagian Naila) dan Ekosistem untuk mengubah populasi secara aman
    public void UbahPopulasi(int selisih)
    {
        int hasil = _populasi + selisih;
        Populasi = hasil < 0 ? 0 : hasil;
    }

    public void AturPopulasi(int populasiBaru)
    {
        Populasi = populasiBaru;
    }

    public void AturBisaDipilih(bool status)
    {
        BisaDipilih = status;
    }

    // Method polimorfik yang wajib di-override kelas turunan (K3 & K4)
    public abstract int HitungDampakSiklus(Ekosistem ekosistem);

    public override string ToString()
    {
        return $"{Nama} ({PeranTrofik} - {JenisMakanan}) | Populasi: {Populasi}";
    }
}