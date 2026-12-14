namespace Logika;

public class Ekosistem
{
    private readonly List<Organisme> _daftarOrganisme = new();
    private readonly Dictionary<string, List<string>> _jaringMakanan = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Organisme> DaftarOrganisme => _daftarOrganisme.AsReadOnly();
    public bool ModeKuantitatif { get; set; }

    public void TambahOrganisme(Organisme organisme)
    {
        if (organisme == null) throw new ArgumentNullException(nameof(organisme));
        if (_daftarOrganisme.Any(o => o.Nama.Equals(organisme.Nama, StringComparison.OrdinalIgnoreCase)))
            return;

        _daftarOrganisme.Add(organisme);
        if (!_jaringMakanan.ContainsKey(organisme.Nama))
        {
            _jaringMakanan[organisme.Nama] = new List<string>();
        }
    }

    public void TambahRelasiMakan(string predator, string mangsa)
    {
        if (string.IsNullOrWhiteSpace(predator) || string.IsNullOrWhiteSpace(mangsa))
            return;

        if (!_jaringMakanan.ContainsKey(predator))
        {
            _jaringMakanan[predator] = new List<string>();
        }

        if (!_jaringMakanan[predator].Any(m => m.Equals(mangsa, StringComparison.OrdinalIgnoreCase)))
        {
            _jaringMakanan[predator].Add(mangsa);
        }
    }

    public Organisme? CariOrganisme(string nama)
    {
        return _daftarOrganisme.FirstOrDefault(o => o.Nama.Equals(nama, StringComparison.OrdinalIgnoreCase));
    }

    public List<Organisme> AmbilDaftarMangsa(string namaPredator)
    {
        if (!_jaringMakanan.TryGetValue(namaPredator, out var daftarNamaMangsa))
            return new List<Organisme>();

        return _daftarOrganisme
            .Where(o => daftarNamaMangsa.Any(m => m.Equals(o.Nama, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public List<Organisme> AmbilDaftarPemangsa(string namaMangsa)
    {
        return _daftarOrganisme
            .Where(predator =>
                _jaringMakanan.TryGetValue(predator.Nama, out var daftarMangsa) &&
                daftarMangsa.Any(m => m.Equals(namaMangsa, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public List<Organisme> AmbilDaftarPredator(string namaMangsa) => AmbilDaftarPemangsa(namaMangsa);

    public void TerapkanEfekDomino()
    {
        JalankanSiklus();
    }

    public void JalankanSiklus()
    {
        if (ModeKuantitatif)
        {
            JalankanSiklusKuantitatif();
            return;
        }

        var perubahan = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var org in _daftarOrganisme)
        {
            int delta = org.HitungDampakSiklus(this);
            var mangsa = AmbilDaftarMangsa(org.Nama);
            if (mangsa.Count > 0 && mangsa.All(m => m.Populasi <= 0))
            {
                delta = Math.Min(delta, -2);
            }
            perubahan[org.Nama] = delta;
        }

        foreach (var org in _daftarOrganisme)
        {
            if (perubahan.TryGetValue(org.Nama, out int delta) && delta != 0)
            {
                org.UbahPopulasi(delta);
            }
        }
    }

    private void JalankanSiklusKuantitatif()
    {
        // Tahap 1: Herbivora mengonsumsi Tumbuhan sesuai RasioKonsumsi
        foreach (var herbivora in _daftarOrganisme.OfType<Herbivora>())
        {
            var daftarTumbuhan = AmbilDaftarMangsa(herbivora.Nama);
            if (daftarTumbuhan.Count == 0) continue;

            int rasio = Math.Max(1, herbivora.RasioKonsumsi);
            int totalMakananTersedia = daftarTumbuhan.Sum(t => t.Populasi);
            int totalKebutuhan = herbivora.Populasi * rasio;

            if (totalMakananTersedia < totalKebutuhan)
            {
                int populasiBertahan = Math.Max(0, (totalMakananTersedia / rasio) - 1);
                herbivora.UbahPopulasi(populasiBertahan - herbivora.Populasi);
                foreach (var t in daftarTumbuhan)
                {
                    t.UbahPopulasi(-t.Populasi);
                }
            }
            else
            {
                int sisaDikonsumsi = totalKebutuhan;
                foreach (var t in daftarTumbuhan)
                {
                    int terpakai = Math.Min(t.Populasi, sisaDikonsumsi);
                    t.UbahPopulasi(-terpakai);
                    sisaDikonsumsi -= terpakai;
                }
            }
        }

        // Tahap 2: Karnivora mengonsumsi mangsa sesuai RasioKonsumsi
        foreach (var karnivora in _daftarOrganisme.OfType<Karnivora>())
        {
            var daftarMangsa = AmbilDaftarMangsa(karnivora.Nama);
            if (daftarMangsa.Count == 0) continue;

            int rasio = Math.Max(1, karnivora.RasioKonsumsi);
            int totalMangsaTersedia = daftarMangsa.Sum(m => m.Populasi);
            int totalKebutuhan = karnivora.Populasi * rasio;

            if (totalMangsaTersedia < totalKebutuhan)
            {
                int populasiBertahan = Math.Max(0, (totalMangsaTersedia / rasio) - 1);
                karnivora.UbahPopulasi(populasiBertahan - karnivora.Populasi);
                foreach (var m in daftarMangsa)
                {
                    m.UbahPopulasi(-m.Populasi);
                }
            }
            else
            {
                int sisaDikonsumsi = totalKebutuhan;
                foreach (var m in daftarMangsa)
                {
                    int terpakai = Math.Min(m.Populasi, sisaDikonsumsi);
                    m.UbahPopulasi(-terpakai);
                    sisaDikonsumsi -= terpakai;
                }
            }
        }
    }

    public Ekosistem Clone()
    {
        var salinan = new Ekosistem { ModeKuantitatif = ModeKuantitatif };
        foreach (var org in _daftarOrganisme)
        {
            salinan.TambahOrganisme(org.Clone());
        }

        foreach (var kvp in _jaringMakanan)
        {
            foreach (var mangsa in kvp.Value)
            {
                salinan.TambahRelasiMakan(kvp.Key, mangsa);
            }
        }

        return salinan;
    }
}