namespace Logika;

public class AksiPindah : AksiEkosistem
{
    public AksiPindah() : base("Pindahkan ke Habitat Lain") { }

    public override void Jalankan(Ekosistem ekosistem, Organisme target)
    {
        ValidasiTarget(target);
        int dipindah = Math.Max(1, target.Populasi / 3);
        target.UbahPopulasi(-dipindah);
    }
}