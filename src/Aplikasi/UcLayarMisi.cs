using Logika;

namespace Aplikasi;

public class UcLayarMisi : UserControl
{
    private readonly FormUtama _formUtama;
    private readonly ManajerPermainan _manajer;
    private Organisme? _organismeTerpilih;

    private readonly Label _lblJudulMisi;
    private readonly Label _lblSiklus;
    private readonly RichTextBox _rtbNarasi;
    private readonly FlowLayoutPanel _panelKanvas;
    private readonly Label _lblInfoOrganisme;
    private readonly Label _lblPenjelasan;
    private readonly Button _btnTambah;
    private readonly Button _btnKurangi;
    private readonly Button _btnSiklus;

    public UcLayarMisi(FormUtama formUtama, ManajerPermainan manajer)
    {
        _formUtama = formUtama;
        _manajer = manajer;
        BackColor = Color.FromArgb(244, 247, 245);

        Misi misi = _manajer.MisiAktif ?? throw new InvalidOperationException("Misi belum dimulai.");

        var btnKembali = new Button
        {
            Text = "< Kembali ke Pilih Level",
            Font = new Font("Segoe UI", 14),
            Size = new Size(250, 45),
            Location = new Point(25, 20)
        };
        btnKembali.Click += (_, _) => _formUtama.TampilkanLayar(new UcPilihLevel(_formUtama, _manajer));

        _lblJudulMisi = new Label
        {
            Text = misi.JudulMisi.ToUpperInvariant(),
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(320, 26)
        };

        _lblSiklus = new Label
        {
            Text = $"Siklus: {misi.SiklusBerjalan} / {misi.MaksSiklus}",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(1120, 28)
        };

        _rtbNarasi = new RichTextBox
        {
            Text = $"NARASI MISI: {misi.Narasi}\nTARGET: {misi.DeskripsiTarget}",
            Font = new Font("Segoe UI", 14),
            Size = new Size(1310, 95),
            Location = new Point(25, 80),
            ReadOnly = true,
            BackColor = Color.White
        };

        _panelKanvas = new FlowLayoutPanel
        {
            Size = new Size(860, 420),
            Location = new Point(25, 195),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Padding = new Padding(15)
        };

        var panelInfo = new Panel
        {
            Size = new Size(430, 420),
            Location = new Point(905, 195),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Padding = new Padding(15)
        };

        _lblInfoOrganisme = new Label
        {
            Text = "INFORMASI ORGANISME\nKlik salah satu kartu organisme di sebelah kiri.",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(395, 130),
            Location = new Point(15, 15)
        };

        _lblPenjelasan = new Label
        {
            Text = _manajer.PenjelasanTerakhir,
            Font = new Font("Segoe UI", 14),
            Size = new Size(395, 240),
            Location = new Point(15, 155)
        };

        panelInfo.Controls.Add(_lblInfoOrganisme);
        panelInfo.Controls.Add(_lblPenjelasan);

        _btnTambah = new Button
        {
            Text = "+ TAMBAH / LEPASLIARKAN",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(310, 55),
            Location = new Point(25, 640),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            Enabled = false
        };
        _btnTambah.Click += (_, _) => JalankanAksiPemain(new AksiTambah());

        _btnKurangi = new Button
        {
            Text = "- KURANGI / RELOKASI",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(290, 55),
            Location = new Point(355, 640),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            Enabled = false
        };
        _btnKurangi.Click += (_, _) => JalankanAksiPemain(new AksiKurangi());

        _btnSiklus = new Button
        {
            Text = "JALANKAN SIKLUS →",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(270, 55),
            Location = new Point(1065, 640),
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White
        };
        _btnSiklus.Click += (_, _) => _manajer.JalankanSiklus();

        Controls.AddRange(new Control[]
        {
            btnKembali, _lblJudulMisi, _lblSiklus, _rtbNarasi,
            _panelKanvas, panelInfo, _btnTambah, _btnKurangi, _btnSiklus
        });

        // Langganan event dari Logika (Syarat K6)
        _manajer.EkosistemDiperbarui += OnEkosistemDiperbarui;
        _manajer.MisiSelesai += OnMisiSelesai;

        GambarUlangKanvas();
    }

    private void GambarUlangKanvas()
    {
        _panelKanvas.Controls.Clear();
        Misi? misi = _manajer.MisiAktif;
        if (misi == null) return;

        _lblSiklus.Text = $"Siklus: {misi.SiklusBerjalan} / {misi.MaksSiklus}";

        foreach (Organisme org in misi.EkosistemAwal.DaftarOrganisme)
        {
            bool terpilih = _organismeTerpilih == org;
            var kartu = new Button
            {
                Size = new Size(190, 175),
                Margin = new Padding(10),
                Font = new Font("Segoe UI", 14),
                BackColor = !org.BisaDipilih
                    ? Color.FromArgb(235, 235, 235)
                    : terpilih ? Color.FromArgb(255, 248, 220) : Color.FromArgb(245, 252, 247),
                Text = $"{org.Nama}\n({org.PeranTrofik})\nPopulasi: {org.Populasi}" +
                       (org.BisaDipilih ? "" : "\n[Terkunci]")
            };

            kartu.Click += (_, _) =>
            {
                _organismeTerpilih = org;
                _lblInfoOrganisme.Text = $"{org.Nama}\nPeran: {org.PeranTrofik}\nMakanan: {org.JenisMakanan}\nPopulasi: {org.Populasi}";
                _btnTambah.Enabled = org.BisaDipilih;
                _btnKurangi.Enabled = org.BisaDipilih;
                GambarUlangKanvas();
            };

            _panelKanvas.Controls.Add(kartu);
        }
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
        }
        base.Dispose(disposing);
    }
}