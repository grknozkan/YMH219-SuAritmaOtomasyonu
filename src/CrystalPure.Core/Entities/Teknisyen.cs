namespace CrystalPure.Core.Entities;

/// <summary>
/// Saha montaj, bakım ve arıza işlemlerini yürüten teknik personel sınıfı.
/// </summary>
public class Teknisyen : Kisi
{
    private string _sicilNo = string.Empty;
    private string _uzmanlikAlani = "Genel Su Arıtma";
    private string _bolge = "Merkez";
    private decimal _saatlikUcret = 450m;

    public string SicilNo
    {
        get => _sicilNo;
        set => _sicilNo = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    public string UzmanlikAlani
    {
        get => _uzmanlikAlani;
        set => _uzmanlikAlani = string.IsNullOrWhiteSpace(value) ? "Genel Su Arıtma" : value.Trim();
    }

    public string Bolge
    {
        get => _bolge;
        set => _bolge = string.IsNullOrWhiteSpace(value) ? "Merkez" : value.Trim();
    }

    public decimal SaatlikUcret
    {
        get => _saatlikUcret;
        set => _saatlikUcret = value < 0 ? 0 : value;
    }

    public DateTime IseGirisTarihi { get; set; } = DateTime.Today;

    public ICollection<ServisKaydi> ServisKayitlari { get; set; } = new List<ServisKaydi>();

    public override string RolGetir() => "Servis Teknisyeni";

    public override List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = base.DogrulamaHatalariniGetir();

        if (string.IsNullOrWhiteSpace(SicilNo))
            hatalar.Add("Teknisyen sicil numarası boş olamaz.");

        if (SaatlikUcret < 0)
            hatalar.Add("Saatlik ücret negatif olamaz.");

        return hatalar;
    }
}
