using System.Drawing.Drawing2D;
using Logika;

namespace Aplikasi;

public class UcLayarMisi : UserControl
{
    private readonly FormUtama _formUtama;
    private readonly ManajerPermainan _manajer;
    private readonly Image? _gambarBackground;
    private readonly Image? _gambarKarakter;
    private Image? _gambarDiagram;
    private readonly Dictionary<string, Image> _cacheGambar = new(StringComparer.OrdinalIgnoreCase);

    private readonly Label _lblJudulMisi;
    private readonly Label _lblSiklus;
    private readonly Label _lblInfoOrganisme;
    private readonly Label _lblPenjelasan;
    private readonly Panel _panelDiagram;
    private readonly PictureBox _pbDiagram;
    private readonly Panel _panelKanvas;
    private readonly Button _btnTambah;
    private readonly Button _btnKurangi;
    private readonly Button _btnPindah;
    private readonly Button _btnSiklus;

    private Organisme? _organismeTerpilih;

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

        Misi? misi = _manajer.MisiAktif;
        int nomorLevel = _manajer.LevelAktif?.NomorLevel ?? 1;

        var btnKembali = new Button
        {
            Text = "< Pilih Level",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Size = new Size(155, 42),
            Location = new Point(25, 16),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 45, 35)
        };
        btnKembali.Click += (_, _) => _formUtama.TampilkanLayar(new UcPilihLevel(_formUtama, _manajer));

        _lblJudulMisi = new Label
        {
            Text = misi?.JudulMisi.ToUpperInvariant() ?? "MISI SIMULASI",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 40, 30),
            BackColor = Color.FromArgb(235, 255, 255, 255),
            Size = new Size(760, 42),
            Location = new Point(195, 16),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblSiklus = new Label
        {
            Text = $"Siklus: {misi?.SiklusBerjalan ?? 0} / {misi?.MaksSiklus ?? 3}",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 40, 30),
            BackColor = Color.FromArgb(235, 255, 255, 255),
            Size = new Size(215, 42),
            Location = new Point(1110, 16),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Panel Narasi Misi
        var panelNarasi = new Panel
        {
            Location = new Point(25, 68),
            Size = new Size(1300, 78),
            BackColor = Color.FromArgb(238, 255, 255, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        string jalurKarakter = Path.Combine(folderAssets, $"karakter_level{nomorLevel}.png");
        if (!File.Exists(jalurKarakter))
        {
            jalurKarakter = Path.Combine(folderAssets, "karakter.png");
        }
        if (File.Exists(jalurKarakter))
        {
            _gambarKarakter = Image.FromFile(jalurKarakter);
            var pbKarakter = new PictureBox
            {
                Image = _gambarKarakter,
                Location = new Point(12, 6),
                Size = new Size(64, 64),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            panelNarasi.Controls.Add(pbKarakter);
        }

        var lblNarasi = new Label
        {
            Text = $"NARASI MISI: {misi?.Narasi ?? "-"}",
            Font = new Font("Segoe UI", 11.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(30, 45, 35),
            Location = new Point(_gambarKarakter != null ? 86 : 16, 8),
            Size = new Size(_gambarKarakter != null ? 1195 : 1265, 62),
            TextAlign = ContentAlignment.MiddleLeft
        };
        panelNarasi.Controls.Add(lblNarasi);

        // Panel Diagram Rantai / Jaring Makanan (Atas Kiri)
        _panelDiagram = new Panel
        {
            Location = new Point(25, 158),
            Size = new Size(855, 225),
            BackColor = Color.FromArgb(242, 255, 255, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblHeaderDiagram = new Label
        {
            Text = "DIAGRAM RANTAI / JARING MAKANAN",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 110, 62),
            Location = new Point(12, 6),
            Size = new Size(340, 22)
        };
        _panelDiagram.Controls.Add(lblHeaderDiagram);

        _pbDiagram = new PictureBox
        {
            Location = new Point(12, 30),
            Size = new Size(830, 186),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Visible = false
        };
        _panelDiagram.Controls.Add(_pbDiagram);
        _panelDiagram.Paint += PanelDiagram_Paint;

        MuatGambarDiagram(folderAssets, misi, nomorLevel);

        // Panel Kartu Pilihan Organisme (Bawah Kiri)
        _panelKanvas = new Panel
        {
            Location = new Point(25, 392),
            Size = new Size(855, 245),
            BackColor = Color.FromArgb(235, 255, 255, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        // Panel Informasi & Umpan Balik (Kanan)
        var panelInfo = new Panel
        {
            Location = new Point(895, 158),
            Size = new Size(430, 479),
            BackColor = Color.FromArgb(242, 255, 255, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        _lblInfoOrganisme = new Label
        {
            Text = BuatTeksInfoAwal(misi),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(30, 45, 35),
            Location = new Point(16, 14),
            Size = new Size(396, 200)
        };

        var garisPemisah = new Panel
        {
            Location = new Point(16, 220),
            Size = new Size(396, 2),
            BackColor = Color.FromArgb(205, 220, 210)
        };

        var lblJudulUmpanBalik = new Label
        {
            Text = "UMPAN BALIK SIMULASI",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(34, 115, 58),
            Location = new Point(16, 230),
            Size = new Size(396, 24)
        };

        _lblPenjelasan = new Label
        {
            Text = string.IsNullOrWhiteSpace(_manajer.PenjelasanTerakhir)
                ? "Pilih organisme yang tidak terkunci, lakukan aksi (+ Tambah / - Kurangi / Pindahkan), lalu tekan JALANKAN SIKLUS."
                : _manajer.PenjelasanTerakhir,
            Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            ForeColor = Color.FromArgb(40, 55, 45),
            Location = new Point(16, 258),
            Size = new Size(396, 205)
        };

        panelInfo.Controls.AddRange(new Control[]
        {
            _lblInfoOrganisme, garisPemisah, lblJudulUmpanBalik, _lblPenjelasan
        });

        // Tombol Aksi Bawah
        _btnTambah = new Button
        {
            Text = "+ TAMBAH",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(255, 50),
            Location = new Point(25, 650),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled = false
        };
        _btnTambah.Click += (_, _) => JalankanAksi(new AksiTambah());

        _btnKurangi = new Button
        {
            Text = "- KURANGI",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(255, 50),
            Location = new Point(295, 650),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled = false
        };
        _btnKurangi.Click += (_, _) => JalankanAksi(new AksiKurangi());

        _btnPindah = new Button
        {
            Text = "⇄ PINDAHKAN",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(255, 50),
            Location = new Point(565, 650),
            BackColor = Color.FromArgb(239, 108, 0),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled = false
        };
        _btnPindah.Click += (_, _) => JalankanAksi(new AksiPindah());

        _btnSiklus = new Button
        {
            Text = "JALANKAN SIKLUS →",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(290, 50),
            Location = new Point(1035, 650),
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnSiklus.Click += (_, _) =>
        {
            _manajer.JalankanSiklus();
            _lblPenjelasan.Text = _manajer.PenjelasanTerakhir;
            GambarUlangKanvas();
            _panelDiagram.Invalidate();
        };

        Controls.AddRange(new Control[]
        {
            btnKembali, _lblJudulMisi, _lblSiklus,
            panelNarasi, _panelDiagram, _panelKanvas, panelInfo,
            _btnTambah, _btnKurangi, _btnPindah, _btnSiklus
        });

        _manajer.EkosistemDiperbarui += OnEkosistemDiperbarui;
        _manajer.MisiSelesai += OnMisiSelesai;

        GambarUlangKanvas();
    }

    private void MuatGambarDiagram(string folderAssets, Misi? misi, int nomorLevel)
    {
        if (misi == null) return;

        string[] kandidat =
        {
            Path.Combine(folderAssets, misi.NamaFileDiagram),
            Path.Combine(folderAssets, $"diagram_{misi.IdMisi}.png"),
            Path.Combine(folderAssets, $"diagram_level{nomorLevel}.png")
        };

        foreach (string jalur in kandidat)
        {
            if (File.Exists(jalur))
            {
                _gambarDiagram = Image.FromFile(jalur);
                _pbDiagram.Image = _gambarDiagram;
                _pbDiagram.Visible = true;
                return;
            }
        }

        _pbDiagram.Visible = false;
    }

    private void PanelDiagram_Paint(object? sender, PaintEventArgs e)
    {
        if (_pbDiagram.Visible) return;

        Misi? misi = _manajer.MisiAktif;
        if (misi == null) return;

        Ekosistem eko = misi.Ekosistem;
        var semua = eko.DaftarOrganisme;
        if (semua.Count == 0) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Kelompokkan tingkat trofik (Produsen -> Herbivora -> Karnivora)
        var kolom = new List<List<Organisme>>();
        var produsen = semua.OfType<Tumbuhan>().Cast<Organisme>().ToList();
        var herbivora = semua.OfType<Herbivora>().Cast<Organisme>().ToList();
        var karnivora = semua.OfType<Karnivora>().Cast<Organisme>().ToList();

        if (produsen.Count > 0) kolom.Add(produsen);
        if (herbivora.Count > 0) kolom.Add(herbivora);
        if (karnivora.Count > 0) kolom.Add(karnivora);

        if (kolom.Count == 0) return;

        int areaX = 35;
        int areaY = 34;
        int areaW = _panelDiagram.Width - 70;
        int areaH = _panelDiagram.Height - 44;

        var posisiNode = new Dictionary<string, Rectangle>(StringComparer.OrdinalIgnoreCase);
        int lebarKolom = areaW / kolom.Count;

        for (int c = 0; c < kolom.Count; c++)
        {
            var daftar = kolom[c];
            int tinggiSlot = areaH / daftar.Count;
            int boxW = Math.Min(165, lebarKolom - 38);
            int boxH = Math.Min(68, tinggiSlot - 8);

            for (int r = 0; r < daftar.Count; r++)
            {
                int cx = areaX + c * lebarKolom + (lebarKolom - boxW) / 2;
                int cy = areaY + r * tinggiSlot + (tinggiSlot - boxH) / 2;
                posisiNode[daftar[r].Nama] = new Rectangle(cx, cy, boxW, boxH);
            }
        }

        // Gambar panah hubungan makan (Mangsa -> Predator)
        using var penaPanah = new Pen(Color.FromArgb(46, 125, 50), 2.5f);
        using var capPanah = new AdjustableArrowCap(5, 6);
        penaPanah.CustomEndCap = capPanah;

        foreach (var predator in semua)
        {
            if (!posisiNode.TryGetValue(predator.Nama, out Rectangle rectPredator)) continue;

            foreach (var mangsa in eko.AmbilDaftarMangsa(predator.Nama))
            {
                if (!posisiNode.TryGetValue(mangsa.Nama, out Rectangle rectMangsa)) continue;

                Point pAwal = new(rectMangsa.Right + 2, rectMangsa.Top + rectMangsa.Height / 2);
                Point pAkhir = new(rectPredator.Left - 4, rectPredator.Top + rectPredator.Height / 2);
                g.DrawLine(penaPanah, pAwal, pAkhir);
            }
        }

        // Gambar kotak simpul organisme beserta ikon
        using var fontNama = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var fontPeran = new Font("Segoe UI", 8f, FontStyle.Regular);
        using var brushFill = new SolidBrush(Color.FromArgb(248, 252, 249));
        using var penBorder = new Pen(Color.FromArgb(120, 175, 135), 1.6f);

        foreach (var org in semua)
        {
            if (!posisiNode.TryGetValue(org.Nama, out Rectangle rect)) continue;

            g.FillRectangle(brushFill, rect);
            g.DrawRectangle(penBorder, rect);

            Image? ikon = AmbilGambarOrganisme(org.Nama);
            int offsetTeksX = rect.X + 8;
            if (ikon != null)
            {
                int ukIkon = Math.Min(42, rect.Height - 12);
                g.DrawImage(ikon, new Rectangle(rect.X + 6, rect.Y + (rect.Height - ukIkon) / 2, ukIkon, ukIkon));
                offsetTeksX = rect.X + ukIkon + 10;
            }

            string labelPeran = org is Tumbuhan ? "Produsen" : org is Herbivora ? "Konsumen I" : "Konsumen II";
            g.DrawString(org.Nama, fontNama, Brushes.DarkSlateGray, new RectangleF(offsetTeksX, rect.Y + 8, rect.Right - offsetTeksX - 4, 22));
            g.DrawString(labelPeran, fontPeran, Brushes.DimGray, new RectangleF(offsetTeksX, rect.Y + 30, rect.Right - offsetTeksX - 4, 20));
        }
    }

    private Image? AmbilGambarOrganisme(string namaOrganisme)
    {
        if (_cacheGambar.TryGetValue(namaOrganisme, out Image? imgCached))
            return imgCached;

        string folderAssets = Path.Combine(AppContext.BaseDirectory, "Assets");
        string bersihSpasiUnderscore = namaOrganisme.Trim().ToLowerInvariant().Replace(' ', '_');
        string bersihTanpaSpasi = namaOrganisme.Trim().ToLowerInvariant().Replace(" ", "");

        string[] kandidat =
        {
            Path.Combine(folderAssets, $"{bersihSpasiUnderscore}.png"),
            Path.Combine(folderAssets, $"{bersihTanpaSpasi}.png")
        };

        foreach (string jalur in kandidat)
        {
            if (File.Exists(jalur))
            {
                var img = Image.FromFile(jalur);
                _cacheGambar[namaOrganisme] = img;
                return img;
            }
        }

        return null;
    }

    private void GambarUlangKanvas()
    {
        _panelKanvas.Controls.Clear();

        Misi? misi = _manajer.MisiAktif;
        if (misi == null) return;

        _lblSiklus.Text = $"Siklus: {misi.SiklusBerjalan} / {misi.MaksSiklus}";

        var daftar = misi.Ekosistem.DaftarOrganisme;
        if (daftar.Count == 0) return;

        int jumlah = daftar.Count;
        int jarak = 12;
        int lebarTersedia = _panelKanvas.Width - 28;
        int lebarKartu = Math.Min(195, (lebarTersedia - (jumlah - 1) * jarak) / jumlah);
        int tinggiKartu = 212;
        int totalLebar = jumlah * lebarKartu + (jumlah - 1) * jarak;
        int startX = (_panelKanvas.Width - totalLebar) / 2;
        int startY = 16;

        for (int i = 0; i < jumlah; i++)
        {
            Organisme org = daftar[i];
            bool terpilih = _organismeTerpilih != null &&
                            _organismeTerpilih.Nama.Equals(org.Nama, StringComparison.OrdinalIgnoreCase);

            var kartu = new Panel
            {
                Location = new Point(startX + i * (lebarKartu + jarak), startY),
                Size = new Size(lebarKartu, tinggiKartu),
                BackColor = !org.BisaDipilih
                    ? Color.FromArgb(232, 235, 233)
                    : terpilih
                        ? Color.FromArgb(220, 245, 226)
                        : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = org.BisaDipilih ? Cursors.Hand : Cursors.No
            };

            Image? ikon = AmbilGambarOrganisme(org.Nama);
            if (ikon != null)
            {
                var pb = new PictureBox
                {
                    Image = ikon,
                    Size = new Size(64, 64),
                    Location = new Point((lebarKartu - 64) / 2, 10),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent
                };
                pb.Click += (_, _) => PilihOrganisme(org);
                kartu.Controls.Add(pb);
            }

            // --- BAGIAN YANG DITAMBAHKAN ---
            string infoPrediksi = string.Empty;
            if (misi.ModeTampilan == ModeTampilanMisi.Kualitatif)
            {
                int dampak = org.HitungDampakSiklus(misi.Ekosistem);
                infoPrediksi = dampak > 0
                    ? $"\nPrediksi: Naik (+{dampak}) ↑"
                    : dampak < 0
                        ? $"\nPrediksi: Turun ({dampak}) ↓"
                        : "\nPrediksi: Stabil =";
            }

            string teksPopulasi = misi.ModeTampilan == ModeTampilanMisi.Kuantitatif
                ? org is Tumbuhan
                    ? $"Jumlah: {org.Populasi}"
                    : $"Jumlah: {org.Populasi} (Makan {org.RasioKonsumsi} {org.JenisMakanan})"
                : $"Populasi: {org.Populasi}{infoPrediksi}";
            // -------------------------------

            string statusKunci = org.BisaDipilih ? "[Dapat Dipilih]" : "[Terkunci]";

            var lblDetail = new Label
            {
                Text = $"{org.Nama}\n({org.PeranTrofik})\n{teksPopulasi}\n{statusKunci}",
                Font = new Font("Segoe UI", 9f, terpilih ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = org.BisaDipilih ? Color.FromArgb(30, 45, 35) : Color.DimGray,
                Location = new Point(6, 78),
                Size = new Size(lebarKartu - 12, 126),
                TextAlign = ContentAlignment.TopCenter
            };
            lblDetail.Click += (_, _) => PilihOrganisme(org);

            kartu.Click += (_, _) => PilihOrganisme(org);
            kartu.Controls.Add(lblDetail);
            _panelKanvas.Controls.Add(kartu);
        }
    }

    private void PilihOrganisme(Organisme org)
    {
        Misi? misi = _manajer.MisiAktif;
        string infoAturan = BuatInfoKebutuhanOrganisme(misi, org);

        if (!org.BisaDipilih)
        {
            _organismeTerpilih = null;
            _btnTambah.Enabled = false;
            _btnKurangi.Enabled = false;
            _btnPindah.Enabled = false;
            _lblInfoOrganisme.Text =
                $"TARGET MISI:\n{misi?.DeskripsiTarget}\n\n" +
                $"{org.Nama} berstatus [Terkunci] (Populasi: {org.Populasi}).\n{infoAturan}";
            GambarUlangKanvas();
            return;
        }

        _organismeTerpilih = org;
        _btnTambah.Enabled = true;
        _btnKurangi.Enabled = true;
        _btnPindah.Enabled = true;

        _lblInfoOrganisme.Text =
            $"TARGET MISI:\n{misi?.DeskripsiTarget}\n\n" +
            $"ORGANISME TERPILIH: {org.Nama} ({org.PeranTrofik})\n" +
            $"Populasi: {org.Populasi} | Makanan: {org.JenisMakanan}\n{infoAturan}";

        GambarUlangKanvas();
    }

    private static string BuatInfoKebutuhanOrganisme(Misi? misi, Organisme org)
    {
        if (misi == null) return string.Empty;

        if (misi.ModeTampilan == ModeTampilanMisi.Kuantitatif)
        {
            return org is Tumbuhan
                ? "Peran: Menyediakan pakan bagi herbivora sesuai rasio."
                : $"Kebutuhan Pakan: {org.Populasi} × {org.RasioKonsumsi} = {org.Populasi * org.RasioKonsumsi} {org.JenisMakanan}/siklus.";
        }

        return org switch
        {
            Tumbuhan => "Peran: Sumber energi utama bagi konsumen tingkat I.",
            Herbivora => $"Makanan: {org.JenisMakanan} (bertambah jika pakan cukup & predator terkendali).",
            Karnivora => $"Mangsa: {org.JenisMakanan} (mengendalikan populasi mangsa di bawahnya).",
            _ => string.Empty
        };
    }

    private void JalankanAksi(AksiEkosistem aksi)
    {
        if (_organismeTerpilih == null) return;

        try
        {
            _manajer.ProsesAksi(aksi, _organismeTerpilih);
            _lblPenjelasan.Text = _manajer.PenjelasanTerakhir;
            PilihOrganisme(_organismeTerpilih);
            _panelDiagram.Invalidate();
        }
        catch (AksiTidakValidException ex)
        {
            MessageBox.Show(ex.Message, "Aksi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string BuatTeksInfoAwal(Misi? misi)
    {
        return $"TARGET MISI:\n{misi?.DeskripsiTarget ?? "-"}\n\n" +
               "PETUNJUK:\nKlik kartu organisme yang berstatus [Dapat Dipilih], lalu tekan tombol aksi di bawah sebelum menjalankan siklus.";
    }

    private void OnEkosistemDiperbarui(object? sender, string pesan)
    {
        _lblPenjelasan.Text = pesan;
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
            _gambarDiagram?.Dispose();
            foreach (var img in _cacheGambar.Values)
            {
                img.Dispose();
            }
            _cacheGambar.Clear();
        }
        base.Dispose(disposing);
    }
}