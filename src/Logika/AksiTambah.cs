namespace Logika;

public class AksiTambah : AksiEkosistem
{
    public AksiTambah() : base("Tambah / Lepasliarkan") { }

    public override void Jalankan(Ekosistem ekosistem, Organisme target)
    {
        ValidasiTarget(target);
        int jumlah = target is Karnivora ? 2 : 25;
        target.UbahPopulasi(jumlah);
    }
}