using Logika;

namespace Aplikasi;

public class UcLayarAwal : UserControl
{
    public UcLayarAwal(FormUtama formUtama, ManajerPermainan manajer)
    {
        BackColor = Color.FromArgb(240, 246, 242);

        var lblJudul = new Label
        {
            Text = "MISI JAGA RIMBA",
            Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 75, 45),
            AutoSize = true,
            Location = new Point(460, 140)
        };

        var lblSub = new Label
        {
            Text = "Simulasi Ekosistem & Jaring-Jaring Makanan — IPA SD Kelas V",
            Font = new Font("Segoe UI", 15, FontStyle.Regular),
            ForeColor = Color.FromArgb(70, 95, 80),
            AutoSize = true,
            Location = new Point(380, 210)
        };

        var btnMulai = new Button
        {
            Text = "MULAI / LANJUTKAN",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Size = new Size(340, 60),
            Location = new Point(510, 300),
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
            Location = new Point(510, 380),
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
            Location = new Point(510, 455),
            BackColor = Color.White
        };
        btnKeluar.Click += (_, _) => Application.Exit();

        var lblProgres = new Label
        {
            Text = $"Total Bintang Terkumpul: {manajer.Progres.TotalBintang} ★  |  Level Terbuka: {manajer.Progres.LevelTerbuka}/3",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 70, 60),
            AutoSize = true,
            Location = new Point(440, 560)
        };

        Controls.AddRange(new Control[] { lblJudul, lblSub, btnMulai, btnPetunjuk, btnKeluar, lblProgres });
    }
}