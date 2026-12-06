namespace Logika;

public class Level
{
    private readonly List<Misi> _daftarMisi;
    private int _bintangTerkumpul;

    public Level(int nomorLevel, string judulLevel, string deskripsiLevel, int bintangSyaratBuka, IEnumerable<Misi> daftarMisi)
    {
        NomorLevel = nomorLevel;
        JudulLevel = judulLevel;
        DeskripsiLevel = deskripsiLevel;
        BintangSyaratBuka = bintangSyaratBuka;
        _daftarMisi = daftarMisi.ToList();
    }

    public int NomorLevel { get; }
    public string JudulLevel { get; }
    public string DeskripsiLevel { get; }
    public int BintangSyaratBuka { get; }
    public IReadOnlyList<Misi> DaftarMisi => _daftarMisi.AsReadOnly();

    public int BintangTerkumpul
    {
        get => _bintangTerkumpul;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Bintang tidak boleh negatif.");
            _bintangTerkumpul = value;
        }
    }

    public void AturBintangTerkumpul(int total) => BintangTerkumpul = total;

    public static List<Level> BuatDaftarLevelAwal()
    {
        var misi1 = new Misi(
            1, "Misi 1: Menjaga Padi dari Belalang",
            "Populasi belalang di sawah meningkat pesat memakan padi. Tambahkan predator alami belalang agar padi tetap lestari!",
            new[] { "belalang", "padi", "predator alami" },
            new Ekosistem(
                new Organisme[]
                {
                    new Tumbuhan("Padi", 120, false),
                    new Herbivora("Belalang", "Padi", 220, false),
                    new Karnivora("Katak", "Belalang", 4, true),
                    new Karnivora("Ular", "Katak", 2, true)
                },
                new[]
                {
                    new RelasiMakan("Belalang", "Padi"),
                    new RelasiMakan("Katak", "Belalang"),
                    new RelasiMakan("Ular", "Katak")
                }),
            "Populasi Belalang < 160 dan Padi >= 120",
            eco => eco.CariOrganisme("Belalang")!.Populasi < 160 && eco.CariOrganisme("Padi")!.Populasi >= 120
        );

        var misi2 = new Misi(
            2, "Misi 2: Hama Tikus Pak Anto",
            "Pak Anto seorang petani sawah. Populasi tikus membludak memakan padi. Pak Anto tidak boleh memakai racun dan kucing hutan tidak ada. Apa yang sebaiknya dilakukan?",
            new[] { "tikus", "padi", "tidak boleh memakai racun" },
            new Ekosistem(
                new Organisme[]
                {
                    new Tumbuhan("Padi", 120, false),
                    new Herbivora("Tikus", "Padi", 300, false),
                    new Karnivora("Burung Hantu", "Tikus", 4, true),
                    new Karnivora("Ular", "Tikus", 3, true),
                    new Karnivora("Elang", "Ular", 1, true)
                },
                new[]
                {
                    new RelasiMakan("Tikus", "Padi"),
                    new RelasiMakan("Burung Hantu", "Tikus"),
                    new RelasiMakan("Ular", "Tikus"),
                    new RelasiMakan("Elang", "Ular")
                }),
            "Populasi Tikus < 200 dan Padi >= 120",
            eco => eco.CariOrganisme("Tikus")!.Populasi < 200 && eco.CariOrganisme("Padi")!.Populasi >= 120
        );

        var misi3 = new Misi(
            11, "Misi 11: Keseimbangan Ekosistem Kolam",
            "Populasi ikan kecil berkurang drastis karena terlalu banyak bangau di tepi kolam. Relokasi sebagian bangau agar ikan kecil pulih.",
            new[] { "ikan kecil", "bangau" },
            new Ekosistem(
                new Organisme[]
                {
                    new Tumbuhan("Lumut Air", 150, false),
                    new Herbivora("Ikan Kecil", "Lumut Air", 80, false),
                    new Karnivora("Bangau", "Ikan Kecil", 12, true)
                },
                new[]
                {
                    new RelasiMakan("Ikan Kecil", "Lumut Air"),
                    new RelasiMakan("Bangau", "Ikan Kecil")
                }),
            "Populasi Ikan Kecil >= 90 dan Bangau <= 8",
            eco => eco.CariOrganisme("Ikan Kecil")!.Populasi >= 90 && eco.CariOrganisme("Bangau")!.Populasi <= 8
        );

        var misi4 = new Misi(
            21, "Misi 21: Jaring-Jaring Hutan Lindung",
            "Perburuan elang membuat populasi ular melonjak dan katak menurun drastis. Kembalikan keseimbangan hutan tanpa mengganggu tumbuhan!",
            new[] { "elang", "ular", "katak" },
            new Ekosistem(
                new Organisme[]
                {
                    new Tumbuhan("Semak Hutan", 200, false),
                    new Herbivora("Belalang", "Semak Hutan", 180, true),
                    new Karnivora("Katak", "Belalang", 10, true),
                    new Karnivora("Ular", "Katak", 14, true),
                    new Karnivora("Elang", "Ular", 2, true)
                },
                new[]
                {
                    new RelasiMakan("Belalang", "Semak Hutan"),
                    new RelasiMakan("Katak", "Belalang"),
                    new RelasiMakan("Ular", "Katak"),
                    new RelasiMakan("Elang", "Ular")
                }),
            "Populasi Katak >= 12 dan Ular <= 10",
            eco => eco.CariOrganisme("Katak")!.Populasi >= 12 && eco.CariOrganisme("Ular")!.Populasi <= 10
        );

        return new List<Level>
        {
            new Level(1, "LEVEL 1: RANTAI SEDERHANA", "Ekosistem Sawah (Misi 1–10)", 0, new[] { misi1, misi2 }),
            new Level(2, "LEVEL 2: RANTAI BERCABANG", "Ekosistem Kolam (Misi 11–20)", 2, new[] { misi3 }),
            new Level(3, "LEVEL 3: JARING-JARING MAKANAN", "Ekosistem Hutan (Misi 21–30)", 4, new[] { misi4 })
        };
    }
}