using Logika;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        IPenyimpanan penyimpanan = new PenyimpananJson("MisiJagaRimba");
        IPenjelas penjelas = new PenjelasDetail();
        List<Level> daftarLevel = Level.BuatDaftarLevelAwal();
        var manajer = new ManajerPermainan(daftarLevel, penjelas, penyimpanan);

        Application.Run(new FormUtama(manajer));
    }
}