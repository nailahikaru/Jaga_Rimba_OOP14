using Logika;

namespace Aplikasi;

public class UcLayarHasil : UserControl
{
    private readonly Image? _gambarBackground;
    private readonly Image? _gambarKarakter;

    public UcLayarHasil(FormUtama formUtama, ManajerPermainan manajer, int bintang)
    {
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

        Misi? misi = manajer.MisiAktif;
        bool berhasil = bintang > 0;
        Color warnaKotak = Color.FromArgb(228, 255, 255, 255);

        Level? levelSaatIni = misi == null
            ? null
            : manajer.DaftarLevel.FirstOrDefault(l => l.DaftarMisi.Any(m => m.IdMisi == misi.IdMisi));
        int nomorLevel = levelSaatIni?.NomorLevel ?? 1;

        string jalurKarakter = Path.Combine(folderAssets, $"karakter_hasil{nomorLevel}.png");
        if (File.Exists(jalurKarakter))
        {
            _gambarKarakter = Image.FromFile(jalurKarakter);
        }

        int yStatus = _gambarKarakter != null ? 55 : 115;
        var lblStatus = new Label
        {
            Text = berhasil ? "MISI SELESAI!" : "MISI BELUM BERHASIL",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = berhasil ? Color.FromArgb(34, 115, 58) : Color.FromArgb(185, 45, 45),
            BackColor = warnaKotak,
            Size = new Size(560, 62),
            Location = new Point(403, yStatus),
            TextAlign = ContentAlignment.MiddleCenter
        };

        if (_gambarKarakter != null)
        {
            var pbKarakter = new PictureBox
            {
                Image = _gambarKarakter,
                Size = new Size(140, 140),
                Location = new Point(613, 130),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            Controls.Add(pbKarakter);
        }

        int yBintang = _gambarKarakter != null ? 285 : 198;
        string ikonBintang = new string('★', bintang) + new string('☆', Math.Max(0, 3 - bintang));
        var lblBintang = new Label
        {
            Text = $"{ikonBintang} ({bintang} dari 3 Bintang)",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(212, 145, 18),
            BackColor = warnaKotak,
            Size = new Size(560, 54),
            Location = new Point(403, yBintang),
            TextAlign = ContentAlignment.MiddleCenter
        };

        int yEval = _gambarKarakter != null ? 354 : 272;
        string teksEval = misi == null
            ? "Simulasi misi telah selesai."
            : berhasil
                ? $"Berhasil! {misi.DeskripsiTarget} tercapai pada siklus ke-{misi.SiklusBerjalan}."
                : $"Belum berhasil mencapai target ({misi.DeskripsiTarget}) dalam {misi.MaksSiklus} siklus.";

        var lblEval = new Label
        {
            Text = teksEval,
            Font = new Font("Segoe UI", 14.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(30, 45, 35),
            BackColor = warnaKotak,
            Padding = new Padding(18, 12, 18, 12),
            Size = new Size(800, 110),
            Location = new Point(283, yEval),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Cari misi berikutnya jika misi saat ini berhasil
        (Level LevelTarget, Misi MisiTarget)? berikutnya = berhasil
            ? CariMisiBerikutnya(manajer, misi)
            : null;

        int yTombol = _gambarKarakter != null ? 490 : 425;
        bool adaTombolNext = berikutnya != null;

        var btnUlangi = new Button
        {
            Text = "ULANGI MISI",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            Size = new Size(adaTombolNext ? 220 : 240, 55),
            Location = new Point(adaTombolNext ? 283 : 398, yTombol),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 45, 35)
        };
        btnUlangi.Click += (_, _) =>
        {
            if (misi != null)
            {
                manajer.MulaiMisi(misi);
                formUtama.TampilkanLayar(new UcLayarMisi(formUtama, manajer));
            }
        };

        var btnPilihLevel = new Button
        {
            Text = "KEMBALI KE PILIH LEVEL",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            Size = new Size(adaTombolNext ? 290 : 310, 55),
            Location = new Point(adaTombolNext ? 523 : 658, yTombol),
            BackColor = adaTombolNext ? Color.FromArgb(236, 244, 238) : Color.FromArgb(46, 125, 50),
            ForeColor = adaTombolNext ? Color.FromArgb(30, 45, 35) : Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnPilihLevel.Click += (_, _) => formUtama.TampilkanLayar(new UcPilihLevel(formUtama, manajer));

        Controls.AddRange(new Control[] { lblStatus, lblBintang, lblEval, btnUlangi, btnPilihLevel });

        if (berikutnya != null)
        {
            var (levelNext, misiNext) = berikutnya.Value;
            var btnNext = new Button
            {
                Text = "MISI BERIKUTNYA →",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Size = new Size(250, 55),
                Location = new Point(833, yTombol),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnNext.Click += (_, _) =>
            {
                manajer.PilihLevel(levelNext.NomorLevel);
                manajer.MulaiMisi(misiNext);
                formUtama.TampilkanLayar(new UcLayarMisi(formUtama, manajer));
            };
            Controls.Add(btnNext);
        }
    }

    private static (Level LevelTarget, Misi MisiTarget)? CariMisiBerikutnya(ManajerPermainan manajer, Misi? misiSekarang)
    {
        if (misiSekarang == null) return null;

        for (int i = 0; i < manajer.DaftarLevel.Count; i++)
        {
            Level lvl = manajer.DaftarLevel[i];
            int idxMisi = lvl.DaftarMisi.FindIndex(m => m.IdMisi == misiSekarang.IdMisi);
            if (idxMisi < 0) continue;

            if (idxMisi + 1 < lvl.DaftarMisi.Count)
            {
                return (lvl, lvl.DaftarMisi[idxMisi + 1]);
            }

            if (i + 1 < manajer.DaftarLevel.Count)
            {
                Level lvlBerikut = manajer.DaftarLevel[i + 1];
                if (manajer.Progres.TotalBintang >= lvlBerikut.BintangSyaratBuka && lvlBerikut.DaftarMisi.Count > 0)
                {
                    return (lvlBerikut, lvlBerikut.DaftarMisi[0]);
                }
            }
        }

        return null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gambarBackground?.Dispose();
            _gambarKarakter?.Dispose();
        }
        base.Dispose(disposing);
    }
}