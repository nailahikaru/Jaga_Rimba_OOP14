using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel _panelKonten;
    private readonly ManajerPermainan _manajer;

    public FormUtama(ManajerPermainan manajer)
    {
        _manajer = manajer ?? throw new ArgumentNullException(nameof(manajer));

        Text = "Misi Jaga Rimba — Simulasi Jaring-Jaring Makanan (IPA SD Kelas V)";
        ClientSize = new Size(1366, 768);
        MinimumSize = new Size(1024, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(244, 247, 245);

        _panelKonten = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        Controls.Add(_panelKonten);
        TampilkanLayar(new UcLayarAwal(this, _manajer));
    }

    public void TampilkanLayar(UserControl layarBaru)
    {
        ArgumentNullException.ThrowIfNull(layarBaru);

        foreach (Control lama in _panelKonten.Controls)
        {
            lama.Dispose();
        }

        _panelKonten.Controls.Clear();
        layarBaru.Dock = DockStyle.Fill;
        _panelKonten.Controls.Add(layarBaru);
    }
}