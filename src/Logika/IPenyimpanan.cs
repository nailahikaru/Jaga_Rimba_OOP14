namespace Logika;

public interface IPenyimpanan
{
    void Simpan(DataProgres data);
    DataProgres Muat();
}