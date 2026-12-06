namespace Logika;

public class PenyimpananMemori : IPenyimpanan
{
    private DataProgres _data = new();

    public void Simpan(DataProgres data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _data = data;
    }

    public DataProgres Muat() => _data;
}