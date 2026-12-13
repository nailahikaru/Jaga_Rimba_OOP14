using Logika;

namespace Aplikasi;

public class UcLayarMisi : UserControl
{
    private readonly FormUtama _formUtama;
    private readonly ManajerPermainan _manajer;
    private Organisme? _organismeTerpilih;

    private readonly Image? _gambarBackground;
    private readonly Image? _gambarKarakter;
    private readonly Dictionary<string, Image> _cacheGambar = new(StringComparer.OrdinalIgnoreCase);

    private readonly Label _lblJudulMisi;
    private readonly Label _lblSiklus;
    private readonly Panel _panelNarasi;
    private readonly FlowLayoutPanel _panelKanvas;
    private readonly Label _lblInfoOrganisme;
    private readonly Label _lblPenjelasan;
    private readonly Button _btnTambah;
    private readonly Button _btnKurangi;
    private readonly Button _btnPindah;
    private readonly Button _btnSiklus;

    public UcLayarMisi(FormUtama formUtama, ManajerPermainan manajer)
    {
        _formUtama = formUtama;
        _manajer = manajer;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(244, 247, 245);

        string folderAssets = Path.Combine(AppContext.BaseDirectory, "Assets");
        string jalurBg = Path.Combine(folderAssets, "background.jpg");
        if (File.Exists(jalurBg))
        {
            _gambarBackground = Image.FromFile(jalurBg);
            BackgroundImage = _gambarBackground;
            BackgroundImageLayout = ImageLayout.Stretch;
        }

        Misi misi = _manajer.MisiAktif ?? throw new InvalidOperationException("Misi belum dimulai.");

        var btnKembali = new Button
        {
            Text = "< Pilih Level",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            Size = new Size(190, 45),
            Location = new Point(25, 20),
            BackColor = Color.White
        };
        btnKembali.Click += (_, _) => _formUtama.TampilkanLayar(new UcPilihLevel(_formUtama, _manajer));

        _lblJudulMisi = new Label
        {
            Text = misi.JudulMisi.ToUpperInvariant(),
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            BackColor = Color.FromArgb(220, 255, 255, 255),
            Padding = new Padding(10, 4, 10, 4),
            AutoSize = true,
            Location = new Point(235, 24)
        };

        _lblSiklus = new Label
        {
            Text = $"Siklus: {misi.SiklusBerjalan} / {misi.MaksSiklus}",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            BackColor = Color.FromArgb(220, 255, 255, 255),
            Padding = new Padding(10, 4, 10, 4),
            AutoSize = true,
            Location = new Point(1135, 25)
        };

        _panelNarasi = new Panel
        {
            Size = new Size(1310, 102),
            Location = new Point(25, 76),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        int nomorLevel = _manajer.DaftarLevel
            .FirstOrDefault(l => l.DaftarMisi.Any(m => m.IdMisi == misi.IdMisi))?.NomorLevel ?? 1;
        string jalurKarakter = Path.Combine(folderAssets, $"karakter_misi{nomorLevel}.png");

        if (File.Exists(jalurKarakter))
        {
            _gambarKarakter = Image.FromFile(jalurKarakter);
            var pbKarakter = new PictureBox
            {
                Image = _gambarKarakter,
                Size = new Size(84, 84),
                Location = new Point(16, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            _panelNarasi.Controls.Add(pbKarakter);
        }

        int xTeksNarasi = _gambarKarakter != null ? 114 : 18;
        int lebarTeksNarasi = _gambarKarakter != null ? 1180 : 1274;

        var lblNarasiSoal = new Label
        {
            Text = $"NARASI MISI: {misi.Narasi}\nTARGET: {misi.DeskripsiTarget}",
            Font = new Font("Segoe UI", 12.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(30, 45, 35),
            BackColor = Color.Transparent,
            Size = new Size(lebarTeksNarasi, 86),
            Location = new Point(xTeksNarasi, 8),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _panelNarasi.Controls.Add(lblNarasiSoal);

        _panelKanvas = new FlowLayoutPanel
        {
            Size = new Size(860, 425),
            Location = new Point(25, 192),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(235, 255, 255, 255),
            Padding = new Padding(10),
            AutoScroll = true
        };

        var panelInfo = new Panel
        {
            Size = new Size(430, 425),
            Location = new Point(905, 192),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(245, 255, 255, 255),
            Padding = new Padding(15)
        };

        _lblInfoOrganisme = new Label
        {
            Text = "INFORMASI ORGANISME\nKlik salah satu kartu organisme di sebelah kiri.",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            Size = new Size(395, 135),
            Location = new Point(15, 15)
        };

        _lblPenjelasan = new Label
        {
            Text = _manajer.PenjelasanTerakhir,
            Font = new Font("Segoe UI", 13.5f),
            Size = new Size(395, 245),
            Location = new Point(15, 160)
        };

        panelInfo.Controls.Add(_lblInfoOrganisme);
        panelInfo.Controls.Add(_lblPenjelasan);

        _btnTambah = new Button
        {
            Text = "+ TAMBAH",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            Size = new Size(260, 55),
            Location = new Point(25, 640),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            Enabled = false
        };
        _btnTambah.Click += (_, _) => JalankanAksiPemain(new AksiTambah());

        _btnKurangi = new Button
        {
            Text = "- KURANGI",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            Size = new Size(260, 55),
            Location = new Point(300, 640),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            Enabled = false
        };
        _btnKurangi.Click += (_, _) => JalankanAksiPemain(new AksiKurangi());

        _btnPindah = new Button
        {
            Text = "⇄ PINDAHKAN",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            Size = new Size(260, 55),
            Location = new Point(575, 640),
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            Enabled = false
        };
        _btnPindah.Click += (_, _) => JalankanAksiPemain(new AksiPindah());

        _btnSiklus = new Button
        {
            Text = "JALANKAN SIKLUS →",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            Size = new Size(275, 55),
            Location = new Point(1060, 640),
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White
        };
        _btnSiklus.Click += (_, _) => _manajer.JalankanSiklus();

        Controls.AddRange(new Control[]
        {
            btnKembali, _lblJudulMisi, _lblSiklus, _panelNarasi,
            _panelKanvas, panelInfo, _btnTambah, _btnKurangi, _btnPindah, _btnSiklus
        });

        _manajer.EkosistemDiperbarui += OnEkosistemDiperbarui;
        _manajer.MisiSelesai += OnMisiSelesai;

        GambarUlangKanvas();
    }

    private Image? AmbilGambarOrganisme(string namaOrganisme)
    {
        if (_cacheGambar.TryGetValue(namaOrganisme, out Image? gambarTersimpan))
        {
            return gambarTersimpan;
        }

        string namaFile = namaOrganisme.ToLowerInvariant().Replace(' ', '_') + ".png";
        string jalur = Path.Combine(AppContext.BaseDirectory, "Assets", namaFile);

        if (!File.Exists(jalur))
        {
            return null;
        }

        using var gambarAsli = Image.FromFile(jalur);
        var gambarKecil = new Bitmap(gambarAsli, new Size(68, 68));
        _cacheGambar[namaOrganisme] = gambarKecil;
        return gambarKecil;
    }

    private void GambarUlangKanvas()
    {
        _panelKanvas.SuspendLayout();
        _panelKanvas.Controls.Clear();

        Misi? misi = _manajer.MisiAktif;
        if (misi == null)
        {
            _panelKanvas.ResumeLayout();
            return;
        }

        _lblSiklus.Text = $"Siklus: {misi.SiklusBerjalan} / {misi.MaksSiklus}";

        foreach (Organisme org in misi.EkosistemAwal.DaftarOrganisme)
        {
            bool terpilih = _organismeTerpilih == org;
            Image? ikon = AmbilGambarOrganisme(org.Nama);

            var kartu = new Button
            {
                Size = new Size(195, 195),
                Margin = new Padding(7),
                Padding = new Padding(4, 6, 4, 6),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = org.BisaDipilih ? Color.FromArgb(25, 55, 35) : Color.FromArgb(95, 95, 95),
                BackColor = !org.BisaDipilih
                    ? Color.FromArgb(232, 232, 232)
                    : terpilih ? Color.FromArgb(255, 246, 205) : Color.FromArgb(245, 252, 247),
                Image = ikon,
                TextImageRelation = TextImageRelation.ImageAboveText,
                ImageAlign = ContentAlignment.BottomCenter,
                TextAlign = ContentAlignment.TopCenter,
                Text = $"{org.Nama}\n({org.PeranTrofik})\nPopulasi: {org.Populasi}" +
                       (org.BisaDipilih ? "" : "\n[Terkunci]")
            };

            kartu.Click += (_, _) =>
            {
                _organismeTerpilih = org;
                _lblInfoOrganisme.Text = $"{org.Nama}\nPeran: {org.PeranTrofik}\nMakanan: {org.JenisMakanan}\nPopulasi: {org.Populasi}";
                _btnTambah.Enabled = org.BisaDipilih;
                _btnKurangi.Enabled = org.BisaDipilih;
                _btnPindah.Enabled = org.BisaDipilih;
                GambarUlangKanvas();
            };

            _panelKanvas.Controls.Add(kartu);
        }

        _panelKanvas.ResumeLayout();
    }

    private void JalankanAksiPemain(AksiEkosistem aksi)
    {
        if (_organismeTerpilih == null) return;
        try
        {
            _manajer.ProsesAksi(aksi, _organismeTerpilih);
        }
        catch (AksiTidakValidException ex)
        {
            MessageBox.Show(ex.Message, "Aksi Tidak Diizinkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnEkosistemDiperbarui(object? sender, string penjelasan)
    {
        _lblPenjelasan.Text = penjelasan;
        if (_organismeTerpilih != null)
        {
            _lblInfoOrganisme.Text = $"{_organismeTerpilih.Nama}\nPeran: {_organismeTerpilih.PeranTrofik}\nMakanan: {_organismeTerpilih.JenisMakanan}\nPopulasi: {_organismeTerpilih.Populasi}";
        }
        GambarUlangKanvas();
    }

    private void OnMisiSelesai(object? sender, int bintang)
    {
        _formUtama.TampilkanLayar(new UcLayarHasil(_formUtama, _manajer, bintang));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _manajer.EkosistemDiperbarui -= OnEkosistemDiperbarui;
            _manajer.MisiSelesai -= OnMisiSelesai;
            _gambarBackground?.Dispose();
            _gambarKarakter?.Dispose();
            foreach (Image img in _cacheGambar.Values)
            {
                img.Dispose();
            }
            _cacheGambar.Clear();
        }
        base.Dispose(disposing);
    }
}