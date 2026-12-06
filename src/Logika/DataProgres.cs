namespace Logika;

public class DataProgres
{
    public int LevelTerbuka { get; set; } = 1;
    public int TotalBintang { get; set; } = 0;
    public Dictionary<int, int> MisiSelesai { get; set; } = new();
    public Dictionary<int, int> RiwayatSkor { get; set; } = new();
    public DateTime WaktuTerakhir { get; set; } = DateTime.Now;
}