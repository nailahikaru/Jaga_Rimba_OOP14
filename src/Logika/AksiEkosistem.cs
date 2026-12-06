namespace Logika;

public abstract class AksiEkosistem
{
    protected AksiEkosistem(string namaAksi)
    {
        NamaAksi = namaAksi;
    }

    public string NamaAksi { get; }

    protected static void ValidasiTarget(Organisme target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (!target.BisaDipilih)
        {
            throw new AksiTidakValidException(
                $"Organisme '{target.Nama}' terkunci pada misi ini dan tidak bisa diubah langsung.");
        }
    }

    public abstract void Jalankan(Ekosistem ekosistem, Organisme target);
}