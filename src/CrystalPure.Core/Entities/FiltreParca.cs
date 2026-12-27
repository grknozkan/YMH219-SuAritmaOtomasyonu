using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Filtre ve yedek parça envanterini kapsülleyen domain sınıfı.
/// </summary>
public class FiltreParca : BaseEntity, IDogrulanabilir
{
    private string _parcaKodu = string.Empty;
    private string _parcaAdi = string.Empty;
    private string _kategori = "Filtre";
    private int _stokAdedi;
    private int _kritikStokEsigi = 5;
    private decimal _birimFiyat;
    private int _omurAy = 6;

    public string ParcaKodu
    {
        get => _parcaKodu;
        set => _parcaKodu = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    public string ParcaAdi
    {
        get => _parcaAdi;
        set => _parcaAdi = (value ?? string.Empty).Trim();
    }

    public string Kategori
    {
        get => _kategori;
        set => _kategori = string.IsNullOrWhiteSpace(value) ? "Filtre" : value.Trim();
    }

    public int StokAdedi
    {
        get => _stokAdedi;
        set => _stokAdedi = value < 0 ? 0 : value;
    }

    public int KritikStokEsigi
    {
        get => _kritikStokEsigi;
        set => _kritikStokEsigi = value < 0 ? 0 : value;
    }

    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set => _birimFiyat = value < 0 ? 0 : value;
    }

    public int OmurAy
    {
        get => _omurAy;
        set => _omurAy = Math.Clamp(value, 1, 60);
    }

    public string Tedarikci { get; set; } = string.Empty;

    public ICollection<ServisParcaKullanimi> ServisKullanimlari { get; set; } = new List<ServisParcaKullanimi>();

    public bool KritikStokSeviyesindeMi => StokAdedi <= KritikStokEsigi;

    public void StokEkle(int adet)
    {
        if (adet <= 0)
            throw new DogrulamaException("Stok giriş adedi 0'dan büyük olmalıdır.");

        StokAdedi += adet;
        GuncellemeDamgasiVur();
    }

    public void StokDus(int adet)
    {
        if (adet <= 0)
            throw new DogrulamaException("Stok çıkış adedi 0'dan büyük olmalıdır.");

        if (StokAdedi < adet)
            throw new YetersizStokException(ParcaAdi, StokAdedi, adet);

        StokAdedi -= adet;
        GuncellemeDamgasiVur();
    }

    public override string OzetBilgiGetir() =>
        $"[{ParcaKodu}] {ParcaAdi} | Stok: {StokAdedi} | Fiyat: {BirimFiyat:N2} TL";

    public List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(ParcaKodu)) hatalar.Add("Parça kodu boş olamaz.");
        if (string.IsNullOrWhiteSpace(ParcaAdi)) hatalar.Add("Parça adı boş olamaz.");
        if (BirimFiyat < 0) hatalar.Add("Birim fiyat negatif olamaz.");
        if (StokAdedi < 0) hatalar.Add("Stok adedi negatif olamaz.");
        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }
}
