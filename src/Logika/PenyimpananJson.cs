using System.Text.Json;

namespace Logika;

public class PenyimpananJson : IPenyimpanan, IDisposable
{
    private readonly string _jalurBerkas;
    private bool _sudahDibuang;

    public PenyimpananJson(string namaAplikasi = "MisiJagaRimba")
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            namaAplikasi);
        Directory.CreateDirectory(folder);
        _jalurBerkas = Path.Combine(folder, "progres_jagarimba.json");
    }

    public void Simpan(DataProgres data)
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        ArgumentNullException.ThrowIfNull(data);

        data.WaktuTerakhir = DateTime.Now;
        FileStream? stream = null;

        try
        {
            stream = new FileStream(_jalurBerkas, FileMode.Create, FileAccess.Write);
            JsonSerializer.Serialize(stream, data, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (IOException ex)
        {
            throw new DataProgresRusakException("Gagal menyimpan progres ke berkas lokal.", ex);
        }
        finally
        {
            stream?.Dispose();
        }
    }

    public DataProgres Muat()
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);

        if (!File.Exists(_jalurBerkas))
            return new DataProgres();

        try
        {
            using FileStream stream = new FileStream(_jalurBerkas, FileMode.Open, FileAccess.Read);
            return JsonSerializer.Deserialize<DataProgres>(stream)
                   ?? throw new DataProgresRusakException("Isi berkas progres kosong.");
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            throw new DataProgresRusakException("Berkas simpanan progres rusak atau tidak terbaca.", ex);
        }
    }

    public void Dispose()
    {
        _sudahDibuang = true;
        GC.SuppressFinalize(this);
    }
}