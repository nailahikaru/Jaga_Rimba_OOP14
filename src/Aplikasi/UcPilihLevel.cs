using Logika;

namespace Aplikasi;

public class UcPilihLevel : UserControl
{
    public UcPilihLevel(FormUtama formUtama, ManajerPermainan manajer)
    {
        BackColor = Color.FromArgb(244, 247, 245);

        var btnKembali = new Button
        {
            Text = "< Menu Utama",
            Font = new Font("Segoe UI", 14),
            Size = new Size(180, 45),
            Location = new Point(30, 25)
        };
        btnKembali.Click += (_, _) => formUtama.TampilkanLayar(new UcLayarAwal(formUtama, manajer));

        var lblHeader = new Label
        {
            Text = "PILIH LEVEL & MISI",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(520, 30)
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
                BackColor = terbuka ? Color.White : Color.FromArgb(230, 230, 230)
            };

            var lblNamaLevel = new Label
            {
                Text = $"{lvl.JudulLevel}\n{lvl.DeskripsiLevel}\nSyarat Bintang: {lvl.BintangSyaratBuka} ★",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(360, 110),
                Location = new Point(15, 15)
            };
            panelLevel.Controls.Add(lblNamaLevel);

            int yMisi = 140;
            foreach (Misi misi in lvl.DaftarMisi)
            {
                int bintangDiraih = manajer.Progres.MisiSelesai.TryGetValue(misi.IdMisi, out int b) ? b : 0;
                var btnMisi = new Button
                {
                    Text = terbuka
                        ? $"{misi.JudulMisi} ({bintangDiraih}/3 ★)"
                        : $"🔒 Terkunci (Butuh {lvl.BintangSyaratBuka} ★)",
                    Font = new Font("Segoe UI", 14),
                    Size = new Size(355, 65),
                    Location = new Point(15, yMisi),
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
                yMisi += 80;
            }

            Controls.Add(panelLevel);
            xPos += 425;
        }
    }
}