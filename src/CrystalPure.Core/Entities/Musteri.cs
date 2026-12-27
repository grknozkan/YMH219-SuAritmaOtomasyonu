using CrystalPure.Core.Enums;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Su arıtma müşterilerinin ortak soyut sınıfı.
/// BireyselMusteri ve KurumsalMusteri bu sınıftan kalıtım alır (TPH + Polimorfizm).
/// </summary>
public abstract class Musteri : Kisi
{
    private string _musteriKodu = string.Empty;
    private int _haneKisiSayisi = 4;

    public string MusteriKodu
    {
        get => _musteriKodu;
        set => _musteriKodu = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    public MusteriTuru MusteriTuru { get; protected set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// ML.NET filtre ömrü tahmini için ev/işletme kişi sayısı.
    /// </summary>
    public int HaneKisiSayisi
    {
        get => _haneKisiSayisi;
        set => _haneKisiSayisi = value < 1 ? 1 : value;
    }

    public string Notlar { get; set; } = string.Empty;

    public ICollection<MusteriCihazi> Cihazlar { get; set; } = new List<MusteriCihazi>();

    /// <summary>
    /// Çok biçimli indirim oranı hesaplaması (0.00 - 0.50 arası).
    /// </summary>
    public abstract decimal IndirimOraniGetir();

    /// <summary>
    /// Bireysel için TC Kimlik No, kurumsal için Vergi No bilgisini döndürür.
    /// </summary>
    public abstract string KimlikBilgisiGetir();

    public override List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = base.DogrulamaHatalariniGetir();

        if (string.IsNullOrWhiteSpace(Adres) || Adres.Length < 5)
            hatalar.Add("Müşteri adresi en az 5 karakter olmalıdır.");

        if (HaneKisiSayisi < 1 || HaneKisiSayisi > 1000)
            hatalar.Add("Kullanıcı/kişi sayısı 1 ile 1000 arasında olmalıdır.");

        return hatalar;
    }
}
