namespace Logika;

public class AksiKurangi : AksiEkosistem
{
    public AksiKurangi() : base("Kurangi / Relokasi") { }

    public override void Jalankan(Ekosistem ekosistem, Organisme target)
    {
        ValidasiTarget(target);
        int jumlah = target is Karnivora ? 2 : 25;
        target.UbahPopulasi(-jumlah);
    }
}