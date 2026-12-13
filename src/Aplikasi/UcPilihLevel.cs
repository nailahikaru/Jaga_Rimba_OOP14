using Logika;

namespace Aplikasi;

public class UcPilihLevel : UserControl
{
    private readonly Image? _gambarBackground;

    public UcPilihLevel(FormUtama formUtama, ManajerPermainan manajer)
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

        var btnKembali = new Button
        {
            Text = "< Menu Utama",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            Size = new Size(210, 48),
            Location = new Point(30, 25),
            BackColor = Color.White
        };
        btnKembali.Click += (_, _) => formUtama.TampilkanLayar(new UcLayarAwal(formUtama, manajer));

        var lblHeader = new Label
        {
            Text = "PILIH LEVEL & MISI",
            UseMnemonic = false,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 65, 40),
            BackColor = Color.FromArgb(210, 255, 255, 255),
            Padding = new Padding(14, 4, 14, 4),
            AutoSize = true,
            Location = new Point(510, 28)
        };

        Controls.Add(btnKembali);
        Controls.Add(lblHeader);

        int xPos = 60;
        foreach (Level lvl in manajer.DaftarLevel)
        {
            bool terbuka = manajer.Progres.TotalBintang >= lvl.BintangSyaratBuka;

            var panelLevel = new Panel
            {
                Size = new Size(390, 560),
                Location = new Point(xPos, 110),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                BackColor = terbuka ? Color.FromArgb(220, 255, 255, 255) : Color.FromArgb(230, 230, 230)
            };

            var lblNamaLevel = new Label
            {
                Text = $"{lvl.JudulLevel}\n\n{lvl.DeskripsiLevel}\nSyarat Bintang: {lvl.BintangSyaratBuka} ★",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 65, 40),
                BackColor = Color.Transparent,
                Size = new Size(360, 175),
                Location = new Point(15, 15)
            };
            panelLevel.Controls.Add(lblNamaLevel);

            int yMisi = 200;
            foreach (Misi misi in lvl.DaftarMisi)
            {
                int bintangDiraih = manajer.Progres.MisiSelesai.TryGetValue(misi.IdMisi, out int b) ? b : 0;
                var btnMisi = new Button
                {
                    Text = terbuka
                        ? $"{misi.JudulMisi} ({bintangDiraih}/3 ★)"
                        : $"🔒 Terkunci (Butuh {lvl.BintangSyaratBuka} ★)",
                    Font = new Font("Segoe UI", 11.5f, FontStyle.Regular),
                    Size = new Size(350, 75),
                    Location = new Point(15, yMisi),
                    BackColor = Color.White,
                    Enabled = terbuka,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                btnMisi.Click += (_, _) =>
                {
                    manajer.PilihLevel(lvl.NomorLevel);
                    manajer.MulaiMisi(misi);
                    formUtama.TampilkanLayar(new UcLayarMisi(formUtama, manajer));
                };

                panelLevel.Controls.Add(btnMisi);
                yMisi += 85;
            }

            Controls.Add(panelLevel);
            xPos += 425;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gambarBackground?.Dispose();
        }
        base.Dispose(disposing);
    }
}