using Logika;

namespace Aplikasi;

public class UcLayarAwal : UserControl
{
    private readonly Image? _gambarBackground;
    private readonly Image? _gambarJudul;

    public UcLayarAwal(FormUtama formUtama, ManajerPermainan manajer)
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(240, 246, 242);

        string folderAssets = Path.Combine(AppContext.BaseDirectory, "Assets");
        string jalurBg = Path.Combine(folderAssets, "background.jpg");
        string jalurJudul = Path.Combine(folderAssets, "judul_home.png");

        if (File.Exists(jalurBg))
        {
            _gambarBackground = Image.FromFile(jalurBg);
            BackgroundImage = _gambarBackground;
            BackgroundImageLayout = ImageLayout.Stretch;
        }

        if (File.Exists(jalurJudul))
        {
            _gambarJudul = Image.FromFile(jalurJudul);
            var pbJudul = new PictureBox
            {
                Image = _gambarJudul,
                Size = new Size(631, 238),
                Location = new Point(368, 45),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            Controls.Add(pbJudul);
        }
        else
        {
            var lblJudul = new Label
            {
                Text = "MISI JAGA RIMBA",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 75, 45),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(460, 140)
            };
            Controls.Add(lblJudul);
        }

        var lblSub = new Label
        {
            Text = "Simulasi Ekosistem dan Jaring-Jaring Makanan - IPA SD Kelas V",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            BackColor = Color.FromArgb(220, 255, 255, 255),
            Padding = new Padding(12, 4, 12, 4),
            AutoSize = true,
            Location = new Point(368, 295)
        };

        var btnMulai = new Button
        {
            Text = "MULAI / LANJUTKAN",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Size = new Size(340, 60),
            Location = new Point(513, 350),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnMulai.Click += (_, _) => formUtama.TampilkanLayar(new UcPilihLevel(formUtama, manajer));

        var btnPetunjuk = new Button
        {
            Text = "PETUNJUK CARA BERMAIN",
            Font = new Font("Segoe UI", 14, FontStyle.Regular),
            Size = new Size(340, 55),
            Location = new Point(513, 425),
            BackColor = Color.White
        };
        btnPetunjuk.Click += (_, _) => MessageBox.Show(
            "1. Baca narasi masalah ekosistem di bagian atas layar.\n" +
            "2. Klik gambar hewan/tumbuhan yang tidak terkunci.\n" +
            "3. Pilih Tambah/Lepasliarkan atau Kurangi/Relokasi.\n" +
            "4. Klik Jalankan Siklus untuk melihat efek domino dan penjelasannya!",
            "Cara Bermain Misi Jaga Rimba", MessageBoxButtons.OK, MessageBoxIcon.Information);

        var btnKeluar = new Button
        {
            Text = "KELUAR",
            Font = new Font("Segoe UI", 14, FontStyle.Regular),
            Size = new Size(340, 55),
            Location = new Point(513, 495),
            BackColor = Color.White
        };
        btnKeluar.Click += (_, _) => Application.Exit();

        var lblProgres = new Label
        {
            Text = $"Total Bintang Terkumpul: {manajer.Progres.TotalBintang} ★  |  Level Terbuka: {manajer.Progres.LevelTerbuka}/3",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            BackColor = Color.FromArgb(220, 255, 255, 255),
            Padding = new Padding(12, 4, 12, 4),
            AutoSize = true,
            Location = new Point(428, 575)
        };

        Controls.AddRange(new Control[] { lblSub, btnMulai, btnPetunjuk, btnKeluar, lblProgres });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gambarBackground?.Dispose();
            _gambarJudul?.Dispose();
        }
        base.Dispose(disposing);
    }
}