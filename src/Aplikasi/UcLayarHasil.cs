using Logika;

namespace Aplikasi;

public class UcLayarHasil : UserControl
{
    public UcLayarHasil(FormUtama formUtama, ManajerPermainan manajer, int bintangDiraih)
    {
        BackColor = Color.FromArgb(240, 248, 242);

        var lblJudul = new Label
        {
            Text = "MISI SELESAI!",
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 100, 45),
            AutoSize = true,
            Location = new Point(520, 120)
        };

        string teksBintang = new string('★', bintangDiraih) + new string('☆', 3 - bintangDiraih);
        var lblBintang = new Label
        {
            Text = $"{teksBintang}  ({bintangDiraih} dari 3 Bintang)",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(215, 150, 10),
            AutoSize = true,
            Location = new Point(480, 200)
        };

        var lblEval = new Label
        {
            Text = manajer.PenjelasanTerakhir,
            Font = new Font("Segoe UI", 15),
            Size = new Size(800, 120),
            Location = new Point(280, 280),
            TextAlign = ContentAlignment.TopCenter
        };

        var btnUlangi = new Button
        {
            Text = "ULANGI MISI",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(240, 55),
            Location = new Point(360, 440)
        };
        btnUlangi.Click += (_, _) =>
        {
            if (manajer.MisiAktif != null)
            {
                manajer.MulaiMisi(manajer.MisiAktif);
                formUtama.TampilkanLayar(new UcLayarMisi(formUtama, manajer));
            }
        };

        var btnPilihLevel = new Button
        {
            Text = "KEMBALI KE PILIH LEVEL",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(300, 55),
            Location = new Point(640, 440),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White
        };
        btnPilihLevel.Click += (_, _) => formUtama.TampilkanLayar(new UcPilihLevel(formUtama, manajer));

        Controls.AddRange(new Control[] { lblJudul, lblBintang, lblEval, btnUlangi, btnPilihLevel });
    }
}