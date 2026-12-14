namespace Logika;

public enum ModeTampilanMisi
{
    Kualitatif,
    Kuantitatif
}

public class Misi
{
    private readonly Func<Ekosistem, bool> _kondisiTarget;

    public int IdMisi { get; }
    public string JudulMisi { get; }
    public string Narasi { get; }
    public string DeskripsiTarget { get; }
    public int SiklusBerjalan { get; private set; }
    public int MaksSiklus { get; }
    public Ekosistem EkosistemAwal { get; }
    public Ekosistem Ekosistem { get; private set; }
    public Ekosistem EkosistemSaatIni => Ekosistem;
    public string NamaFileDiagram { get; }
    public ModeTampilanMisi ModeTampilan { get; }

    public Misi(
        int idMisi,
        string judulMisi,
        string narasi,
        string deskripsiTarget,
        Ekosistem ekosistemAwal,
        Func<Ekosistem, bool> kondisiTarget)
        : this(
            idMisi,
            judulMisi,
            narasi,
            deskripsiTarget,
            3,
            ekosistemAwal,
            kondisiTarget,
            $"diagram_{idMisi}.png",
            ModeTampilanMisi.Kualitatif)
    {
    }

    public Misi(
        int idMisi,
        string judulMisi,
        string narasi,
        string deskripsiTarget,
        int maksSiklus,
        Ekosistem ekosistemAwal,
        Func<Ekosistem, bool> kondisiTarget,
        string namaFileDiagram = "",
        ModeTampilanMisi modeTampilan = ModeTampilanMisi.Kualitatif)
    {
        IdMisi = idMisi;
        JudulMisi = judulMisi;
        Narasi = narasi;
        DeskripsiTarget = deskripsiTarget;
        MaksSiklus = Math.Max(1, maksSiklus);
        EkosistemAwal = ekosistemAwal ?? throw new ArgumentNullException(nameof(ekosistemAwal));
        _kondisiTarget = kondisiTarget ?? throw new ArgumentNullException(nameof(kondisiTarget));
        NamaFileDiagram = string.IsNullOrWhiteSpace(namaFileDiagram) ? $"diagram_{idMisi}.png" : namaFileDiagram;
        ModeTampilan = modeTampilan;

        EkosistemAwal.ModeKuantitatif = (modeTampilan == ModeTampilanMisi.Kuantitatif);
        Ekosistem = EkosistemAwal.Clone();
        Ekosistem.ModeKuantitatif = EkosistemAwal.ModeKuantitatif;
    }

    public void ResetMisi()
    {
        SiklusBerjalan = 0;
        Ekosistem = EkosistemAwal.Clone();
        Ekosistem.ModeKuantitatif = (ModeTampilan == ModeTampilanMisi.Kuantitatif);
    }

    public void Reset() => ResetMisi();

    public void TambahSiklus()
    {
        SiklusBerjalan++;
    }

    public bool CekTargetTercapai()
    {
        return _kondisiTarget(Ekosistem);
    }

    public int HitungBintang()
    {
        if (!CekTargetTercapai()) return 0;
        if (SiklusBerjalan <= 1) return 3;
        if (SiklusBerjalan < MaksSiklus) return 2;
        return 1;
    }
}