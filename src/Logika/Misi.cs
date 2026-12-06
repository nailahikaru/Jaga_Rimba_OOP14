namespace Logika;

public class Misi
{
    private readonly List<string> _kataKunciSorot;
    private readonly Dictionary<string, int> _populasiAwal;
    private readonly Func<Ekosistem, bool> _syaratTercapai;

    public Misi(int idMisi, string judulMisi, string narasi, IEnumerable<string> kataKunciSorot,
        Ekosistem ekosistemAwal, string deskripsiTarget, Func<Ekosistem, bool> syaratTercapai)
        : this(idMisi, judulMisi, narasi, kataKunciSorot, ekosistemAwal, 3, deskripsiTarget, syaratTercapai)
    {
    }

    public Misi(int idMisi, string judulMisi, string narasi, IEnumerable<string> kataKunciSorot,
        Ekosistem ekosistemAwal, int maksSiklus, string deskripsiTarget, Func<Ekosistem, bool> syaratTercapai)
    {
        IdMisi = idMisi;
        JudulMisi = judulMisi;
        Narasi = narasi;
        _kataKunciSorot = kataKunciSorot.ToList();
        EkosistemAwal = ekosistemAwal ?? throw new ArgumentNullException(nameof(ekosistemAwal));
        MaksSiklus = maksSiklus > 0 ? maksSiklus : 3;
        DeskripsiTarget = deskripsiTarget;
        _syaratTercapai = syaratTercapai ?? throw new ArgumentNullException(nameof(syaratTercapai));

        _populasiAwal = EkosistemAwal.DaftarOrganisme.ToDictionary(o => o.Nama, o => o.Populasi);
        SiklusBerjalan = 0;
    }

    public int IdMisi { get; }
    public string JudulMisi { get; }
    public string Narasi { get; }
    public IReadOnlyList<string> KataKunciSorot => _kataKunciSorot.AsReadOnly();
    public Ekosistem EkosistemAwal { get; }
    public int MaksSiklus { get; }
    public string DeskripsiTarget { get; }
    public int SiklusBerjalan { get; private set; }

    public void TambahSiklus() => SiklusBerjalan++;

    public bool CekTargetTercapai() => _syaratTercapai(EkosistemAwal);

    public int HitungBintang()
    {
        if (!CekTargetTercapai()) return 0;
        if (SiklusBerjalan <= 1) return 3;
        if (SiklusBerjalan == 2) return 2;
        return 1;
    }

    public void ResetMisi()
    {
        SiklusBerjalan = 0;
        foreach (Organisme org in EkosistemAwal.DaftarOrganisme)
        {
            if (_populasiAwal.TryGetValue(org.Nama, out int awal))
            {
                org.AturPopulasi(awal);
            }
        }
    }
}