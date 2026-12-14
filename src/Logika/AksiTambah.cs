namespace Logika;

public class AksiTambah : AksiEkosistem
{
    public AksiTambah() : base("Tambah / Lepasliarkan") { }

    public override void Jalankan(Ekosistem ekosistem, Organisme target)
    {
        ValidasiTarget(target);
        target.UbahPopulasi(target.LangkahPerubahan);
    }
}