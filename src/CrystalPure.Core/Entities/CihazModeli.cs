using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Katalogdaki su arıtma cihazı modellerini temsil eder.
/// </summary>
public class CihazModeli : BaseEntity, IDogrulanabilir
{
    private string _marka = string.Empty;
    private string _modelAdi = string.Empty;
    private int _asamaSayisi = 5;
    private int _filtreDegisimPeriyoduAy = 6;
    private int _garantiSuresiAy = 24;
    private decimal _satisFiyati;

    public string Marka
    {
        get => _marka;
        set => _marka = (value ?? string.Empty).Trim();
    }

    public string ModelAdi
    {
        get => _modelAdi;
        set => _modelAdi = (value ?? string.Empty).Trim();
    }

    public CihazKategorisi Kategori { get; set; } = CihazKategorisi.TezgahAltiRO;

    public int AsamaSayisi
    {
        get => _asamaSayisi;
        set => _asamaSayisi = Math.Clamp(value, 1, 12);
    }

    public int FiltreDegisimPeriyoduAy
    {
        get => _filtreDegisimPeriyoduAy;
        set => _filtreDegisimPeriyoduAy = Math.Clamp(value, 1, 36);
    }

    public int GarantiSuresiAy
    {
        get => _garantiSuresiAy;
        set => _garantiSuresiAy = Math.Clamp(value, 0, 120);
    }

    public decimal SatisFiyati
    {
        get => _satisFiyati;
        set => _satisFiyati = value < 0 ? 0 : value;
    }

    public string Aciklama { get; set; } = string.Empty;

    public ICollection<MusteriCihazi> MusteriCihazlari { get; set; } = new List<MusteriCihazi>();

    public string TamModelAdi => $"{Marka} {ModelAdi} ({AsamaSayisi} Aşama)";

    public override string OzetBilgiGetir() => $"{TamModelAdi} - {SatisFiyati:N2} TL";

    public List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(Marka)) hatalar.Add("Cihaz markası boş olamaz.");
        if (string.IsNullOrWhiteSpace(ModelAdi)) hatalar.Add("Cihaz model adı boş olamaz.");
        if (SatisFiyati < 0) hatalar.Add("Satış fiyatı negatif olamaz.");
        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }
}
