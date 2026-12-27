using CrystalPure.Core.Enums;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Ofis, kafe, restoran, okul ve fabrika gibi kurumsal işletmeleri temsil eder.
/// </summary>
public class KurumsalMusteri : Musteri
{
    private string _firmaAdi = string.Empty;
    private string _vergiNo = string.Empty;
    private string _vergiDairesi = string.Empty;
    private decimal _sozlesmeIndirimOrani = 0.12m;

    public KurumsalMusteri()
    {
        MusteriTuru = MusteriTuru.Kurumsal;
        HaneKisiSayisi = 20;
    }

    public string FirmaAdi
    {
        get => _firmaAdi;
        set => _firmaAdi = (value ?? string.Empty).Trim();
    }

    public string VergiNo
    {
        get => _vergiNo;
        set => _vergiNo = (value ?? string.Empty).Trim();
    }

    public string VergiDairesi
    {
        get => _vergiDairesi;
        set => _vergiDairesi = (value ?? string.Empty).Trim();
    }

    public decimal SozlesmeIndirimOrani
    {
        get => _sozlesmeIndirimOrani;
        set => _sozlesmeIndirimOrani = Math.Clamp(value, 0.00m, 0.40m);
    }

    public override string RolGetir() => "Kurumsal Müşteri";

    public override string GorunenAdGetir() =>
        string.IsNullOrWhiteSpace(FirmaAdi) ? base.GorunenAdGetir() : $"{FirmaAdi} ({Ad} {Soyad})";

    public override decimal IndirimOraniGetir() => SozlesmeIndirimOrani;

    public override string KimlikBilgisiGetir() =>
        string.IsNullOrWhiteSpace(VergiNo) ? "VKN Belirtilmedi" : $"VKN: {VergiNo} ({VergiDairesi})";

    public override List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = base.DogrulamaHatalariniGetir();

        if (string.IsNullOrWhiteSpace(FirmaAdi) || FirmaAdi.Length < 2)
            hatalar.Add("Kurumsal müşteri için firma adı zorunludur.");

        if (string.IsNullOrWhiteSpace(VergiNo) || VergiNo.Length != 10 || !VergiNo.All(char.IsDigit))
            hatalar.Add("Vergi Numarası 10 haneli rakamlardan oluşmalıdır.");

        return hatalar;
    }
}
