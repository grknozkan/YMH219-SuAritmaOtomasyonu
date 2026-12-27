using CrystalPure.Core.Enums;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Ev kullanıcılarını temsil eden bireysel müşteri sınıfı.
/// </summary>
public class BireyselMusteri : Musteri
{
    private string _tcKimlikNo = string.Empty;

    public BireyselMusteri()
    {
        MusteriTuru = MusteriTuru.Bireysel;
    }

    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set => _tcKimlikNo = (value ?? string.Empty).Trim();
    }

    public bool SadakatUyesiMi { get; set; }

    public override string RolGetir() => "Bireysel Müşteri";

    /// <summary>
    /// Sadakat üyesi bireysel müşterilere %5 indirim uygulanır.
    /// </summary>
    public override decimal IndirimOraniGetir() => SadakatUyesiMi ? 0.05m : 0.00m;

    public override string KimlikBilgisiGetir() =>
        string.IsNullOrWhiteSpace(TcKimlikNo) ? "Belirtilmedi" : $"TCKN: {TcKimlikNo}";

    public override List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = base.DogrulamaHatalariniGetir();

        if (!string.IsNullOrWhiteSpace(TcKimlikNo) &&
            (TcKimlikNo.Length != 11 || !TcKimlikNo.All(char.IsDigit) || TcKimlikNo[0] == '0'))
        {
            hatalar.Add("TC Kimlik Numarası 11 haneli olmalı ve 0 ile başlamamalıdır.");
        }

        return hatalar;
    }
}
