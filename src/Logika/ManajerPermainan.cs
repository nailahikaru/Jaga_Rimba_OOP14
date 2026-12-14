namespace Logika;

public class ManajerPermainan
{
    private readonly List<Level> _daftarLevel;
    private readonly IPenjelas _penjelas;
    private readonly IPenyimpanan _penyimpanan;
    private DataProgres _progres;

    public event EventHandler<string>? EkosistemDiperbarui;
    public event EventHandler<int>? MisiSelesai;

    public ManajerPermainan(IEnumerable<Level> daftarLevel, IPenjelas penjelas, IPenyimpanan penyimpanan)
    {
        _daftarLevel = daftarLevel.ToList();
        _penjelas = penjelas ?? throw new ArgumentNullException(nameof(penjelas));
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));

        try
        {
            _progres = _penyimpanan.Muat();
        }
        catch (DataProgresRusakException)
        {
            _progres = new DataProgres();
        }

        SinkronkanBintangLevel();
    }

    public IReadOnlyList<Level> DaftarLevel => _daftarLevel.AsReadOnly();
    public DataProgres Progres => _progres;
    public Level? LevelAktif { get; private set; }
    public Misi? MisiAktif { get; private set; }
    public string PenjelasanTerakhir { get; private set; } = "Klik salah satu organisme untuk melihat informasi dan memilih tindakan.";

    private void SinkronkanBintangLevel()
    {
        foreach (Level lvl in _daftarLevel)
        {
            int bintangLevel = lvl.DaftarMisi
                .Sum(m => _progres.MisiSelesai.TryGetValue(m.IdMisi, out int b) ? b : 0);
            lvl.AturBintangTerkumpul(bintangLevel);
        }
    }

    public void PilihLevel(int nomorLevel)
    {
        LevelAktif = _daftarLevel.FirstOrDefault(l => l.NomorLevel == nomorLevel)
                     ?? throw new ArgumentException("Level tidak ditemukan.");
    }

    public void MulaiMisi(Misi misi)
    {
        MisiAktif = misi ?? throw new ArgumentNullException(nameof(misi));
        MisiAktif.ResetMisi();
        PenjelasanTerakhir = "Klik gambar hewan yang tidak terkunci, lalu pilih aksi di bagian bawah.";
        EkosistemDiperbarui?.Invoke(this, PenjelasanTerakhir);
    }

    public void ProsesAksi(AksiEkosistem aksi, Organisme target)
    {
        if (MisiAktif == null) throw new InvalidOperationException("Belum ada misi yang aktif.");
        ArgumentNullException.ThrowIfNull(aksi);
        ArgumentNullException.ThrowIfNull(target);

        aksi.Jalankan(MisiAktif.Ekosistem, target);
        PenjelasanTerakhir = _penjelas.BuatPenjelasan(MisiAktif.Ekosistem, aksi, target);
        EkosistemDiperbarui?.Invoke(this, PenjelasanTerakhir);
    }

    public void JalankanSiklus()
    {
        if (MisiAktif == null) throw new InvalidOperationException("Belum ada misi yang aktif.");
        if (MisiAktif.SiklusBerjalan >= MisiAktif.MaksSiklus) return;

        MisiAktif.Ekosistem.TerapkanEfekDomino();
        MisiAktif.TambahSiklus();

        bool menang = MisiAktif.CekTargetTercapai();
        if (menang)
        {
            int bintang = MisiAktif.HitungBintang();
            int bintangLama = _progres.MisiSelesai.TryGetValue(MisiAktif.IdMisi, out int b) ? b : 0;
            if (bintang > bintangLama)
            {
                _progres.MisiSelesai[MisiAktif.IdMisi] = bintang;
            }

            _progres.TotalBintang = _progres.MisiSelesai.Values.Sum();
            if (LevelAktif != null && LevelAktif.NomorLevel < 3)
            {
                _progres.LevelTerbuka = Math.Max(_progres.LevelTerbuka, LevelAktif.NomorLevel + 1);
            }

            SinkronkanBintangLevel();
            _penyimpanan.Simpan(_progres);

            PenjelasanTerakhir = $"Berhasil! {MisiAktif.DeskripsiTarget} tercapai pada siklus ke-{MisiAktif.SiklusBerjalan}.";
            EkosistemDiperbarui?.Invoke(this, PenjelasanTerakhir);
            MisiSelesai?.Invoke(this, bintang);
        }
        else if (MisiAktif.SiklusBerjalan >= MisiAktif.MaksSiklus)
        {
            PenjelasanTerakhir = $"Batas {MisiAktif.MaksSiklus} siklus habis sebelum target tercapai.";
            EkosistemDiperbarui?.Invoke(this, PenjelasanTerakhir);
            MisiSelesai?.Invoke(this, 0);
        }
        else
        {
            PenjelasanTerakhir = $"Siklus ke-{MisiAktif.SiklusBerjalan} selesai. Periksa perubahan populasi tiap organisme!";
            EkosistemDiperbarui?.Invoke(this, PenjelasanTerakhir);
        }
    }

    public Misi? AmbilMisiUlangAcak()
    {
        if (LevelAktif == null || LevelAktif.NomorLevel <= 1) return null;
        Level? levelSebelumnya = _daftarLevel.FirstOrDefault(l => l.NomorLevel == LevelAktif.NomorLevel - 1);
        if (levelSebelumnya == null || levelSebelumnya.DaftarMisi.Count == 0) return null;

        int indeks = Random.Shared.Next(levelSebelumnya.DaftarMisi.Count);
        return levelSebelumnya.DaftarMisi[indeks];
    }
}