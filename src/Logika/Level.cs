namespace Logika;

public class Level
{
    public int NomorLevel { get; }
    public string JudulLevel { get; }
    public string DeskripsiLevel { get; }
    public int BintangSyaratBuka { get; }
    public int BintangTerkumpul { get; private set; }
    public List<Misi> DaftarMisi { get; }

    public Level(
        int nomorLevel,
        string judulLevel,
        string deskripsiLevel,
        int bintangSyaratBuka,
        List<Misi> daftarMisi)
    {
        NomorLevel = nomorLevel;
        JudulLevel = judulLevel;
        DeskripsiLevel = deskripsiLevel;
        BintangSyaratBuka = Math.Max(0, bintangSyaratBuka);
        DaftarMisi = daftarMisi ?? new List<Misi>();
    }

    public void AturBintangTerkumpul(int bintang)
    {
        BintangTerkumpul = Math.Max(0, bintang);
    }

    public static List<Level> BuatDaftarLevelAwal() => BuatDaftarLevel();

    public static List<Level> BuatDaftarLevel()
    {
        return new List<Level>
        {
            new Level(
                1,
                "Level 1: Rantai Makanan Dasar",
                "Memahami hubungan makan dan dimakan secara kualitatif pada satu jalur rantai makanan.",
                0,
                BuatMisiLevel1()),
            new Level(
                2,
                "Level 2: Jaring-Jaring Makanan",
                "Menganalisis efek domino ketika satu populasi berubah pada jaring makanan bercabang.",
                10,
                BuatMisiLevel2()),
            new Level(
                3,
                "Level 3: Keseimbangan & Rasio Populasi",
                "Menghitung kebutuhan makanan berdasarkan rasio konsumsi agar seluruh populasi bertahan.",
                25,
                BuatMisiLevel3())
        };
    }

    private static Ekosistem BuatEkosistem(
        IEnumerable<Organisme> daftarOrganisme,
        IEnumerable<(string Predator, string Mangsa)> relasi,
        bool kuantitatif = false)
    {
        var eko = new Ekosistem { ModeKuantitatif = kuantitatif };
        foreach (var org in daftarOrganisme)
            eko.TambahOrganisme(org);
        foreach (var (predator, mangsa) in relasi)
            eko.TambahRelasiMakan(predator, mangsa);
        return eko;
    }

    private static List<Misi> BuatMisiLevel1()
    {
        return new List<Misi>
        {
            new Misi(1, "Misi 1: Sawah yang Seimbang",
                "Populasi tikus di sawah meningkat pesat dan mulai merusak tanaman padi. Pulihkan keseimbangan rantai makanan sawah!",
                "Populasi Padi stabil (minimal 5) dan Tikus terkendali (maksimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Padi", 3, true),
                        new Herbivora("Tikus", 6, new[] { "Padi" }, false),
                        new Karnivora("Ular", 2, new[] { "Tikus" }, true)
                    },
                    new[] { ("Tikus", "Padi"), ("Ular", "Tikus") }),
                e => (e.CariOrganisme("Padi")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Tikus")?.Populasi ?? 99) <= 4,
                "diagram_1.png", ModeTampilanMisi.Kualitatif),

            new Misi(2, "Misi 2: Penjaga Puncak Sawah",
                "Perburuan liar membuat populasi elang menurun drastis sehingga ular terlalu banyak. Kembalikan keseimbangan ekosistem sawah!",
                "Populasi Elang meningkat (minimal 4) dan Ular seimbang (maksimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Padi", 6, false),
                        new Herbivora("Tikus", 4, new[] { "Padi" }, false),
                        new Karnivora("Ular", 6, new[] { "Tikus" }, false),
                        new Karnivora("Elang", 1, new[] { "Ular" }, true)
                    },
                    new[] { ("Tikus", "Padi"), ("Ular", "Tikus"), ("Elang", "Ular") }),
                e => (e.CariOrganisme("Elang")?.Populasi ?? 0) >= 4 && (e.CariOrganisme("Ular")?.Populasi ?? 99) <= 4,
                "diagram_2.png", ModeTampilanMisi.Kualitatif),

            new Misi(3, "Misi 3: Padang Rumput Kelinci",
                "Kekeringan mengurangi rumput di padang savana sehingga kelinci kekurangan makanan. Bantu padang rumput pulih!",
                "Rumput kembali melimpah (minimal 6) dan Kelinci bertahan (minimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 2, true),
                        new Herbivora("Kelinci", 3, new[] { "Rumput" }, false),
                        new Karnivora("Rubah", 2, new[] { "Kelinci" }, false)
                    },
                    new[] { ("Kelinci", "Rumput"), ("Rubah", "Kelinci") }),
                e => (e.CariOrganisme("Rumput")?.Populasi ?? 0) >= 6 && (e.CariOrganisme("Kelinci")?.Populasi ?? 0) >= 4,
                "diagram_3.png", ModeTampilanMisi.Kualitatif),

            new Misi(4, "Misi 4: Kebun Sayur dan Ulat",
                "Ulat memakan daun sawi terlalu cepat karena jumlah burung pipit berkurang. Kendalikan hama ulat secara alami!",
                "Populasi Sawi pulih (minimal 5) dan Ulat berkurang (maksimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Sawi", 3, true),
                        new Herbivora("Ulat", 6, new[] { "Sawi" }, false),
                        new Karnivora("Burung Pipit", 2, new[] { "Ulat" }, true)
                    },
                    new[] { ("Ulat", "Sawi"), ("Burung Pipit", "Ulat") }),
                e => (e.CariOrganisme("Sawi")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Ulat")?.Populasi ?? 99) <= 4,
                "diagram_4.png", ModeTampilanMisi.Kualitatif),

            new Misi(5, "Misi 5: Ekosistem Kolam Ikan",
                "Lumut di kolam berkurang sehingga ikan kecil kelaparan dan bangau pergi. Pulihkan produsen utama kolam!",
                "Lumut cukup (minimal 6) dan Ikan Kecil bertahan (minimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Lumut", 2, true),
                        new Herbivora("Ikan Kecil", 3, new[] { "Lumut" }, false),
                        new Karnivora("Bangau", 2, new[] { "Ikan Kecil" }, false)
                    },
                    new[] { ("Ikan Kecil", "Lumut"), ("Bangau", "Ikan Kecil") }),
                e => (e.CariOrganisme("Lumut")?.Populasi ?? 0) >= 6 && (e.CariOrganisme("Ikan Kecil")?.Populasi ?? 0) >= 4,
                "diagram_5.png", ModeTampilanMisi.Kualitatif),

            new Misi(6, "Misi 6: Hutan Pinus dan Tupai",
                "Pohon pinus menghasilkan biji yang dimakan tupai, lalu tupai dimangsa burung hantu. Jaga agar tupai tidak punah!",
                "Populasi Tupai seimbang (4 hingga 7) dan Burung Hantu bertahan (minimal 2)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Pohon Pinus", 4, true),
                        new Herbivora("Tupai", 2, new[] { "Pohon Pinus" }, true),
                        new Karnivora("Burung Hantu", 3, new[] { "Tupai" }, false)
                    },
                    new[] { ("Tupai", "Pohon Pinus"), ("Burung Hantu", "Tupai") }),
                e =>
                {
                    int tupai = e.CariOrganisme("Tupai")?.Populasi ?? 0;
                    int hantu = e.CariOrganisme("Burung Hantu")?.Populasi ?? 0;
                    return tupai >= 4 && tupai <= 7 && hantu >= 2;
                },
                "diagram_6.png", ModeTampilanMisi.Kualitatif),

            new Misi(7, "Misi 7: Rawa Katak dan Belalang",
                "Belalang melonjak tajam di rawa-rawa. Tambahkan pemangsa alami belalang agar tumbuhan air tetap lestari!",
                "Belalang turun (maksimal 4) dan Tumbuhan Air aman (minimal 5)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Tumbuhan Air", 4, false),
                        new Herbivora("Belalang", 6, new[] { "Tumbuhan Air" }, false),
                        new Karnivora("Katak", 2, new[] { "Belalang" }, true),
                        new Karnivora("Ular Air", 1, new[] { "Katak" }, false)
                    },
                    new[] { ("Belalang", "Tumbuhan Air"), ("Katak", "Belalang"), ("Ular Air", "Katak") }),
                e => (e.CariOrganisme("Belalang")?.Populasi ?? 99) <= 4 && (e.CariOrganisme("Tumbuhan Air")?.Populasi ?? 0) >= 5,
                "diagram_7.png", ModeTampilanMisi.Kualitatif),

            new Misi(8, "Misi 8: Terumbu Karang Laut",
                "Fitoplankton menurun akibat suhu air hangat, mengancam udang dan ikan tuna. Pulihkan rantai makanan laut!",
                "Fitoplankton melimpah (minimal 6) dan Udang stabil (minimal 4)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Fitoplankton", 2, true),
                        new Herbivora("Udang", 3, new[] { "Fitoplankton" }, false),
                        new Karnivora("Ikan Tuna", 2, new[] { "Udang" }, false)
                    },
                    new[] { ("Udang", "Fitoplankton"), ("Ikan Tuna", "Udang") }),
                e => (e.CariOrganisme("Fitoplankton")?.Populasi ?? 0) >= 6 && (e.CariOrganisme("Udang")?.Populasi ?? 0) >= 4,
                "diagram_8.png", ModeTampilanMisi.Kualitatif),

            new Misi(9, "Misi 9: Savana Zebra dan Singa",
                "Terlalu banyak singa di savana membuat zebra hampir habis. Relokasi sebagian singa agar savana seimbang!",
                "Singa terkendali (maksimal 3) dan Zebra pulih (minimal 5)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput Savana", 7, false),
                        new Herbivora("Zebra", 3, new[] { "Rumput Savana" }, true),
                        new Karnivora("Singa", 6, new[] { "Zebra" }, true)
                    },
                    new[] { ("Zebra", "Rumput Savana"), ("Singa", "Zebra") }),
                e => (e.CariOrganisme("Singa")?.Populasi ?? 99) <= 3 && (e.CariOrganisme("Zebra")?.Populasi ?? 0) >= 5,
                "diagram_9.png", ModeTampilanMisi.Kualitatif),

            new Misi(10, "Misi 10: Kebun Jagung Terpadu",
                "Hama tikus menyerang kebun jagung. Seimbangkan populasi jagung, tikus, dan burung hantu!",
                "Jagung aman (minimal 5), Tikus terkendali (maksimal 4), Burung Hantu aktif (minimal 3)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Jagung", 3, true),
                        new Herbivora("Tikus", 6, new[] { "Jagung" }, false),
                        new Karnivora("Burung Hantu", 2, new[] { "Tikus" }, true)
                    },
                    new[] { ("Tikus", "Jagung"), ("Burung Hantu", "Tikus") }),
                e => (e.CariOrganisme("Jagung")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Tikus")?.Populasi ?? 99) <= 4 && (e.CariOrganisme("Burung Hantu")?.Populasi ?? 0) >= 3,
                "diagram_10.png", ModeTampilanMisi.Kualitatif)
        };
    }

    private static List<Misi> BuatMisiLevel2()
    {
        return new List<Misi>
        {
            new Misi(11, "Misi 11: Jaring Sawah Bercabang",
                "Padi dimakan oleh tikus dan belalang. Ketika tikus meningkat, ular ikut bertambah dan memakan katak juga!",
                "Padi bertahan (minimal 5) dan Katak tidak punah (minimal 3)", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Padi", 4, true),
                        new Herbivora("Tikus", 6, new[] { "Padi" }, false),
                        new Herbivora("Belalang", 4, new[] { "Padi" }, false),
                        new Karnivora("Katak", 2, new[] { "Belalang" }, true),
                        new Karnivora("Ular", 3, new[] { "Tikus", "Katak" }, false)
                    },
                    new[] { ("Tikus", "Padi"), ("Belalang", "Padi"), ("Katak", "Belalang"), ("Ular", "Tikus"), ("Ular", "Katak") }),
                e => (e.CariOrganisme("Padi")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Katak")?.Populasi ?? 0) >= 3,
                "diagram_11.png", ModeTampilanMisi.Kualitatif),

            new Misi(12, "Misi 12: Persaingan Herbivora Padang",
                "Kelinci dan rusa sama-sama memakan rumput. Kelinci berkembang biak terlalu cepat sehingga rusa kekurangan pakan.",
                "Rumput cukup (minimal 5), Kelinci terkendali (maksimal 5), Rusa bertahan (minimal 4)", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 4, true),
                        new Herbivora("Kelinci", 7, new[] { "Rumput" }, true),
                        new Herbivora("Rusa", 3, new[] { "Rumput" }, false),
                        new Karnivora("Serigala", 3, new[] { "Kelinci", "Rusa" }, false)
                    },
                    new[] { ("Kelinci", "Rumput"), ("Rusa", "Rumput"), ("Serigala", "Kelinci"), ("Serigala", "Rusa") }),
                e => (e.CariOrganisme("Rumput")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Kelinci")?.Populasi ?? 99) <= 5 && (e.CariOrganisme("Rusa")?.Populasi ?? 0) >= 4,
                "diagram_12.png", ModeTampilanMisi.Kualitatif),

            new Misi(13, "Misi 13: Jaring Makanan Hutan Hujan",
                "Buah hutan dimakan burung pemakan buah dan monyet. Elang hutan memangsa keduanya. Jaga keseimbangan seluruh spesies!",
                "Semua organisme bertahan hidup (populasi masing-masing minimal 3)", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Pohon Buah", 5, true),
                        new Herbivora("Burung", 2, new[] { "Pohon Buah" }, true),
                        new Herbivora("Monyet", 4, new[] { "Pohon Buah" }, false),
                        new Karnivora("Elang Hutan", 3, new[] { "Burung", "Monyet" }, false)
                    },
                    new[] { ("Burung", "Pohon Buah"), ("Monyet", "Pohon Buah"), ("Elang Hutan", "Burung"), ("Elang Hutan", "Monyet") }),
                e => e.DaftarOrganisme.All(o => o.Populasi >= 3),
                "diagram_13.png", ModeTampilanMisi.Kualitatif),

            new Misi(14, "Misi 14: Ekosistem Danau Air Tawar",
                "Alga dimakan keong dan ikan kecil. Bebek memakan keong dan ikan kecil. Seimbangkan jaring makanan danau!",
                "Alga melimpah (minimal 5) dan Ikan Kecil serta Keong minimal 3", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Alga", 3, true),
                        new Herbivora("Keong", 5, new[] { "Alga" }, false),
                        new Herbivora("Ikan Kecil", 2, new[] { "Alga" }, true),
                        new Karnivora("Bebek", 3, new[] { "Keong", "Ikan Kecil" }, false)
                    },
                    new[] { ("Keong", "Alga"), ("Ikan Kecil", "Alga"), ("Bebek", "Keong"), ("Bebek", "Ikan Kecil") }),
                e => (e.CariOrganisme("Alga")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Ikan Kecil")?.Populasi ?? 0) >= 3 && (e.CariOrganisme("Keong")?.Populasi ?? 0) >= 3,
                "diagram_14.png", ModeTampilanMisi.Kualitatif),

            new Misi(15, "Misi 15: Jaring Kebun Teh",
                "Daun teh diserang ulat dan kutu daun. Kepik memakan kutu daun, sementara burung memakan ulat dan kepik.",
                "Daun Teh sehat (minimal 5), Ulat dan Kutu Daun terkendali (maksimal 4)", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Daun Teh", 4, false),
                        new Herbivora("Ulat", 6, new[] { "Daun Teh" }, false),
                        new Herbivora("Kutu Daun", 5, new[] { "Daun Teh" }, false),
                        new Karnivora("Kepik", 2, new[] { "Kutu Daun" }, true),
                        new Karnivora("Burung", 2, new[] { "Ulat", "Kepik" }, true)
                    },
                    new[] { ("Ulat", "Daun Teh"), ("Kutu Daun", "Daun Teh"), ("Kepik", "Kutu Daun"), ("Burung", "Ulat"), ("Burung", "Kepik") }),
                e => (e.CariOrganisme("Daun Teh")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Ulat")?.Populasi ?? 99) <= 4 && (e.CariOrganisme("Kutu Daun")?.Populasi ?? 99) <= 4,
                "diagram_15.png", ModeTampilanMisi.Kualitatif),

            new Misi(16, "Misi 16: Savana Multi Predator",
                "Singa dan citah berbagi mangsa kijang dan zebra. Populasi citah terlalu banyak sehingga kijang terancam habis.",
                "Kijang pulih (minimal 4) dan Citah terkendali (maksimal 3)", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 7, false),
                        new Herbivora("Kijang", 2, new[] { "Rumput" }, true),
                        new Herbivora("Zebra", 5, new[] { "Rumput" }, false),
                        new Karnivora("Citah", 6, new[] { "Kijang" }, true),
                        new Karnivora("Singa", 2, new[] { "Zebra", "Kijang" }, false)
                    },
                    new[] { ("Kijang", "Rumput"), ("Zebra", "Rumput"), ("Citah", "Kijang"), ("Singa", "Zebra"), ("Singa", "Kijang") }),
                e => (e.CariOrganisme("Kijang")?.Populasi ?? 0) >= 4 && (e.CariOrganisme("Citah")?.Populasi ?? 99) <= 3,
                "diagram_16.png", ModeTampilanMisi.Kualitatif),

            new Misi(17, "Misi 17: Jaring Rawa Bakau",
                "Daun bakau dimakan kepiting dan ulat bakau. Burung bangau memangsa kepiting dan ulat bakau.",
                "Pohon Bakau lestari (minimal 5) dan semua hewan minimal 3", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Pohon Bakau", 3, true),
                        new Herbivora("Kepiting", 4, new[] { "Pohon Bakau" }, false),
                        new Herbivora("Ulat Bakau", 5, new[] { "Pohon Bakau" }, false),
                        new Karnivora("Burung Bangau", 2, new[] { "Kepiting", "Ulat Bakau" }, true)
                    },
                    new[] { ("Kepiting", "Pohon Bakau"), ("Ulat Bakau", "Pohon Bakau"), ("Burung Bangau", "Kepiting"), ("Burung Bangau", "Ulat Bakau") }),
                e => (e.CariOrganisme("Pohon Bakau")?.Populasi ?? 0) >= 5 && e.DaftarOrganisme.All(o => o.Populasi >= 3),
                "diagram_17.png", ModeTampilanMisi.Kualitatif),

            new Misi(18, "Misi 18: Ekosistem Ladang Palawija",
                "Kacang tanah dimakan tikus dan belalang. Ayam hutan memakan belalang, sedangkan musang memakan tikus dan ayam hutan.",
                "Kacang Tanah minimal 5 dan Ayam Hutan bertahan minimal 3", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Kacang Tanah", 3, true),
                        new Herbivora("Belalang", 5, new[] { "Kacang Tanah" }, false),
                        new Herbivora("Tikus", 5, new[] { "Kacang Tanah" }, false),
                        new Karnivora("Ayam Hutan", 2, new[] { "Belalang" }, true),
                        new Karnivora("Musang", 2, new[] { "Tikus", "Ayam Hutan" }, false)
                    },
                    new[] { ("Belalang", "Kacang Tanah"), ("Tikus", "Kacang Tanah"), ("Ayam Hutan", "Belalang"), ("Musang", "Tikus"), ("Musang", "Ayam Hutan") }),
                e => (e.CariOrganisme("Kacang Tanah")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Ayam Hutan")?.Populasi ?? 0) >= 3,
                "diagram_18.png", ModeTampilanMisi.Kualitatif),

            new Misi(19, "Misi 19: Jaring Laut Dangkal",
                "Rumput laut dimakan penyu hijau dan ikan baronang. Hiu karang memangsa ikan baronang. Jaga kelestarian penyu hijau!",
                "Rumput Laut minimal 5, Penyu Hijau minimal 4, Ikan Baronang minimal 3", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput Laut", 3, true),
                        new Herbivora("Penyu Hijau", 2, new[] { "Rumput Laut" }, true),
                        new Herbivora("Ikan Baronang", 5, new[] { "Rumput Laut" }, false),
                        new Karnivora("Hiu Karang", 2, new[] { "Ikan Baronang" }, false)
                    },
                    new[] { ("Penyu Hijau", "Rumput Laut"), ("Ikan Baronang", "Rumput Laut"), ("Hiu Karang", "Ikan Baronang") }),
                e => (e.CariOrganisme("Rumput Laut")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Penyu Hijau")?.Populasi ?? 0) >= 4 && (e.CariOrganisme("Ikan Baronang")?.Populasi ?? 0) >= 3,
                "diagram_19.png", ModeTampilanMisi.Kualitatif),

            new Misi(20, "Misi 20: Harmoni Lembah Rimba",
                "Jaring makanan lengkap lembah rimba mengalami gangguan akibat berkurangnya tumbuhan semak dan meningkatnya serigala.",
                "Semak minimal 5, Kelinci & Rusa minimal 3, Serigala terkendali maksimal 3", 4,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Semak", 3, true),
                        new Herbivora("Kelinci", 3, new[] { "Semak" }, false),
                        new Herbivora("Rusa", 3, new[] { "Semak" }, false),
                        new Karnivora("Serigala", 6, new[] { "Kelinci", "Rusa" }, true)
                    },
                    new[] { ("Kelinci", "Semak"), ("Rusa", "Semak"), ("Serigala", "Kelinci"), ("Serigala", "Rusa") }),
                e => (e.CariOrganisme("Semak")?.Populasi ?? 0) >= 5 && (e.CariOrganisme("Kelinci")?.Populasi ?? 0) >= 3 && (e.CariOrganisme("Rusa")?.Populasi ?? 0) >= 3 && (e.CariOrganisme("Serigala")?.Populasi ?? 99) <= 3,
                "diagram_20.png", ModeTampilanMisi.Kualitatif)
        };
    }

    private static List<Misi> BuatMisiLevel3()
    {
        return new List<Misi>
        {
            new Misi(21, "Misi 21: Kebun Wortel Kelinci",
                "Aturan rasio: 1 Kelinci memakan 5 Wortel dalam 1 siklus. Saat ini ada 4 Kelinci dan 10 Wortel. Tambahkan Wortel secukupnya agar semua 4 Kelinci bertahan hidup setelah 1 siklus!",
                "Setelah siklus berjalan, seluruh 4 Kelinci bertahan hidup (kebutuhan 4 x 5 = 20 Wortel)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Wortel", 10, true),
                        new Herbivora("Kelinci", 4, new[] { "Wortel" }, false, 5, 1)
                    },
                    new[] { ("Kelinci", "Wortel") }, true),
                e => (e.CariOrganisme("Kelinci")?.Populasi ?? 0) == 4,
                "diagram_21.png", ModeTampilanMisi.Kuantitatif),

            new Misi(22, "Misi 22: Lumbung Padi dan Tikus",
                "Aturan rasio: 1 Tikus memakan 4 Padi per siklus. Terdapat 5 Tikus dan 12 Padi. Tambah Padi agar seluruh 5 Tikus tidak kelaparan!",
                "Seluruh 5 Tikus bertahan setelah siklus (kebutuhan 5 x 4 = 20 Padi)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Padi", 12, true),
                        new Herbivora("Tikus", 5, new[] { "Padi" }, false, 4, 1)
                    },
                    new[] { ("Tikus", "Padi") }, true),
                e => (e.CariOrganisme("Tikus")?.Populasi ?? 0) == 5,
                "diagram_22.png", ModeTampilanMisi.Kuantitatif),

            new Misi(23, "Misi 23: Rubah dan Kelinci",
                "Aturan rasio: 1 Rubah memakan 2 Kelinci per siklus. Terdapat 3 Rubah, namun Kelinci baru ada 4 ekor. Tambahkan Kelinci agar 3 Rubah tetap bertahan!",
                "Seluruh 3 Rubah bertahan setelah siklus (kebutuhan 3 x 2 = 6 Kelinci)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Herbivora("Kelinci", 4, new[] { "Rumput" }, true, 1, 1),
                        new Karnivora("Rubah", 3, new[] { "Kelinci" }, false, 2, 1)
                    },
                    new[] { ("Rubah", "Kelinci") }, true),
                e => (e.CariOrganisme("Rubah")?.Populasi ?? 0) == 3,
                "diagram_23.png", ModeTampilanMisi.Kuantitatif),

            new Misi(24, "Misi 24: Rantai Tiga Tingkat",
                "Aturan rasio: 1 Kelinci makan 3 Rumput, dan 1 Elang makan 2 Kelinci. Ada 2 Elang (butuh 4 Kelinci). Atur Rumput dan Kelinci agar 2 Elang bertahan!",
                "Seluruh 2 Elang bertahan hidup setelah 1 siklus", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 6, true),
                        new Herbivora("Kelinci", 2, new[] { "Rumput" }, true, 3, 1),
                        new Karnivora("Elang", 2, new[] { "Kelinci" }, false, 2, 1)
                    },
                    new[] { ("Kelinci", "Rumput"), ("Elang", "Kelinci") }, true),
                e => (e.CariOrganisme("Elang")?.Populasi ?? 0) == 2,
                "diagram_24.png", ModeTampilanMisi.Kuantitatif),

            new Misi(25, "Misi 25: Sawah Tiga Tingkat",
                "Aturan rasio: 1 Tikus makan 3 Padi, dan 1 Ular makan 2 Tikus. Terdapat 3 Ular dan 24 Padi. Sesuaikan jumlah Tikus agar seluruh 3 Ular kenyang!",
                "Seluruh 3 Ular bertahan hidup setelah siklus (6 Tikus x 3 Padi = 18 Padi)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Padi", 24, false),
                        new Herbivora("Tikus", 3, new[] { "Padi" }, true, 3, 1),
                        new Karnivora("Ular", 3, new[] { "Tikus" }, false, 2, 1)
                    },
                    new[] { ("Tikus", "Padi"), ("Ular", "Tikus") }, true),
                e => (e.CariOrganisme("Ular")?.Populasi ?? 0) == 3,
                "diagram_25.png", ModeTampilanMisi.Kuantitatif),

            new Misi(26, "Misi 26: Savana Zebra dan Singa",
                "Aturan rasio: 1 Zebra makan 4 Rumput, 1 Singa makan 2 Zebra. Ada 2 Singa, 2 Zebra, dan 16 Rumput. Tambah Zebra agar Singa bertahan!",
                "Seluruh 2 Singa bertahan hidup setelah siklus", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 16, false),
                        new Herbivora("Zebra", 2, new[] { "Rumput" }, true, 4, 1),
                        new Karnivora("Singa", 2, new[] { "Zebra" }, false, 2, 1)
                    },
                    new[] { ("Zebra", "Rumput"), ("Singa", "Zebra") }, true),
                e => (e.CariOrganisme("Singa")?.Populasi ?? 0) == 2,
                "diagram_26.png", ModeTampilanMisi.Kuantitatif),

            new Misi(27, "Misi 27: Kolam Bangau dan Ikan",
                "Aturan rasio: 1 Ikan Kecil makan 2 Lumut, 1 Bangau makan 3 Ikan Kecil. Ada 2 Bangau dan 12 Lumut. Atur populasi Ikan Kecil!",
                "Seluruh 2 Bangau bertahan hidup setelah siklus", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Lumut", 12, false),
                        new Herbivora("Ikan Kecil", 3, new[] { "Lumut" }, true, 2, 1),
                        new Karnivora("Bangau", 2, new[] { "Ikan Kecil" }, false, 3, 1)
                    },
                    new[] { ("Ikan Kecil", "Lumut"), ("Bangau", "Ikan Kecil") }, true),
                e => (e.CariOrganisme("Bangau")?.Populasi ?? 0) == 2,
                "diagram_27.png", ModeTampilanMisi.Kuantitatif),

            new Misi(28, "Misi 28: Kendali Predator Berlebih",
                "Aturan rasio: 1 Serigala makan 2 Rusa. Saat ini ada 4 Serigala dan hanya 4 Rusa. Kurangi Serigala agar sesuai daya dukung 4 Rusa!",
                "Tersisa tepat 2 Serigala yang bertahan hidup setelah siklus", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Herbivora("Rusa", 4, new[] { "Rumput" }, false, 1, 1),
                        new Karnivora("Serigala", 4, new[] { "Rusa" }, true, 2, 1)
                    },
                    new[] { ("Serigala", "Rusa") }, true),
                e => (e.CariOrganisme("Serigala")?.Populasi ?? 0) == 2,
                "diagram_28.png", ModeTampilanMisi.Kuantitatif),

            new Misi(29, "Misi 29: Kebun Jagung Efisien",
                "Aturan rasio: 1 Belalang makan 2 Jagung, 1 Katak makan 3 Belalang. Ada 2 Katak dan 12 Jagung. Sesuaikan populasi Belalang!",
                "Seluruh 2 Katak bertahan hidup setelah siklus", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Jagung", 12, false),
                        new Herbivora("Belalang", 3, new[] { "Jagung" }, true, 2, 1),
                        new Karnivora("Katak", 2, new[] { "Belalang" }, false, 3, 1)
                    },
                    new[] { ("Belalang", "Jagung"), ("Katak", "Belalang") }, true),
                e => (e.CariOrganisme("Katak")?.Populasi ?? 0) == 2,
                "diagram_29.png", ModeTampilanMisi.Kuantitatif),

            new Misi(30, "Misi 30: Penjaga Rimba Utama",
                "Tantangan akhir: 1 Kelinci makan 3 Rumput, 1 Rubah makan 2 Kelinci. Ada 3 Rubah, 4 Kelinci, dan 12 Rumput. Sesuaikan Rumput dan Kelinci agar 3 Rubah bertahan!",
                "Seluruh 3 Rubah bertahan hidup setelah siklus (6 Kelinci x 3 Rumput = 18 Rumput)", 3,
                BuatEkosistem(
                    new Organisme[]
                    {
                        new Tumbuhan("Rumput", 12, true),
                        new Herbivora("Kelinci", 4, new[] { "Rumput" }, true, 3, 1),
                        new Karnivora("Rubah", 3, new[] { "Kelinci" }, false, 2, 1)
                    },
                    new[] { ("Kelinci", "Rumput"), ("Rubah", "Kelinci") }, true),
                e => (e.CariOrganisme("Rubah")?.Populasi ?? 0) == 3,
                "diagram_30.png", ModeTampilanMisi.Kuantitatif)
        };
    }
}