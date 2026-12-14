namespace Logika;

public class AksiKurangi : AksiEkosistem
{
    public AksiKurangi() : base("Kurangi / Relokasi") { }

    public override void Jalankan(Ekosistem ekosistem, Organisme target)
    {
        ValidasiTarget(target);
        target.UbahPopulasi(-target.LangkahPerubahan);
    }
}