namespace Logika;

// Merepresentasikan panah relasi: Pemangsa memakan Mangsa
public record RelasiMakan(string Pemangsa, string Mangsa);

public class Ekosistem
{
    private readonly List<Organisme> _daftarOrganisme;
    private readonly List<RelasiMakan> _daftarRelasi;

    public Ekosistem(IEnumerable<Organisme> daftarOrganisme, IEnumerable<RelasiMakan> daftarRelasi)
    {
        ArgumentNullException.ThrowIfNull(daftarOrganisme);
        ArgumentNullException.ThrowIfNull(daftarRelasi);

        _daftarOrganisme = daftarOrganisme.ToList();
        _daftarRelasi = daftarRelasi.ToList();

        if (_daftarOrganisme.Count == 0)
            throw new ArgumentException("Ekosistem harus memiliki minimal satu organisme.", nameof(daftarOrganisme));
    }

    // Koleksi internal dibuka sebagai IReadOnlyList<T> -> memenuhi syarat K1
    public IReadOnlyList<Organisme> DaftarOrganisme => _daftarOrganisme.AsReadOnly();
    public IReadOnlyList<RelasiMakan> DaftarRelasi => _daftarRelasi.AsReadOnly();

    public Organisme? CariOrganisme(string nama)
    {
        return _daftarOrganisme.FirstOrDefault(o =>
            o.Nama.Equals(nama, StringComparison.OrdinalIgnoreCase));
    }

    // Mengambil semua organisme yang dimakan oleh 'namaPemangsa'
    public IReadOnlyList<Organisme> AmbilDaftarMangsa(string namaPemangsa)
    {
        var namaMangsaList = _daftarRelasi
            .Where(r => r.Pemangsa.Equals(namaPemangsa, StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Mangsa);

        return _daftarOrganisme
            .Where(o => namaMangsaList.Contains(o.Nama, StringComparer.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    // Mengambil semua organisme yang memangsa 'namaMangsa'
    public IReadOnlyList<Organisme> AmbilDaftarPemangsa(string namaMangsa)
    {
        var namaPemangsaList = _daftarRelasi
            .Where(r => r.Mangsa.Equals(namaMangsa, StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Pemangsa);

        return _daftarOrganisme
            .Where(o => namaPemangsaList.Contains(o.Nama, StringComparer.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    // Menghitung efek domino 1 siklus secara polimorfik dan mengembalikan selisih tiap spesies
    public Dictionary<string, int> TerapkanEfekDomino()
    {
        var perubahanPopulasi = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Tahap 1: Hitung seluruh perubahan berdasarkan kondisi awal siklus (polimorfisme K3)
        foreach (Organisme organisme in _daftarOrganisme)
        {
            int selisih = organisme.HitungDampakSiklus(this);
            perubahanPopulasi[organisme.Nama] = selisih;
        }

        // Tahap 2: Terapkan perubahan populasi secara serentak
        foreach (Organisme organisme in _daftarOrganisme)
        {
            int populasiSebelum = organisme.Populasi;
            organisme.UbahPopulasi(perubahanPopulasi[organisme.Nama]);
            perubahanPopulasi[organisme.Nama] = organisme.Populasi - populasiSebelum;
        }

        return perubahanPopulasi;
    }
}