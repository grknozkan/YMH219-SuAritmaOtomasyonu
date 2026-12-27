using System.Text.RegularExpressions;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Sistemdeki tüm gerçek/tüzel iletişim kişileri (Müşteri ve Teknisyen) için soyut temel sınıf.
/// Kapsülleme, kalıtım ve çok biçimlilik ilkelerini uygular.
/// </summary>
public abstract class Kisi : BaseEntity, IDogrulanabilir
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string _eposta = string.Empty;
    private string _adres = string.Empty;
    private string _il = "Ankara";
    private string _ilce = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = (value ?? string.Empty).Trim();
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = (value ?? string.Empty).Trim();
    }

    public string Telefon
    {
        get => _telefon;
        set => _telefon = (value ?? string.Empty).Trim();
    }

    public string Eposta
    {
        get => _eposta;
        set => _eposta = (value ?? string.Empty).Trim().ToLowerInvariant();
    }

    public string Adres
    {
        get => _adres;
        set => _adres = (value ?? string.Empty).Trim();
    }

    public string Il
    {
        get => _il;
        set => _il = string.IsNullOrWhiteSpace(value) ? "Ankara" : value.Trim();
    }

    public string Ilce
    {
        get => _ilce;
        set => _ilce = (value ?? string.Empty).Trim();
    }

    /// <summary>
    /// Alt sınıfların kendi rol adını döndürmesini zorunlu kılar (Soyut metot).
    /// </summary>
    public abstract string RolGetir();

    /// <summary>
    /// Çok biçimli tam ad gösterimi (kurumsal müşteriler firma adını öne çıkarabilir).
    /// </summary>
    public virtual string GorunenAdGetir() => $"{Ad} {Soyad}".Trim();

    public override string OzetBilgiGetir() => $"[{RolGetir()}] {GorunenAdGetir()} ({Telefon})";

    public virtual List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();

        if (string.IsNullOrWhiteSpace(Ad) || Ad.Length < 2)
            hatalar.Add("Ad en az 2 karakter olmalıdır.");

        if (string.IsNullOrWhiteSpace(Soyad) || Soyad.Length < 2)
            hatalar.Add("Soyad en az 2 karakter olmalıdır.");

        var temizTelefon = Regex.Replace(Telefon, @"[\s\-\(\)\+]", string.Empty);
        if (string.IsNullOrWhiteSpace(temizTelefon) || temizTelefon.Length < 10 || temizTelefon.Length > 13 || !temizTelefon.All(char.IsDigit))
            hatalar.Add("Geçerli bir telefon numarası giriniz (en az 10 rakam).");

        if (!string.IsNullOrWhiteSpace(Eposta) && !Regex.IsMatch(Eposta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            hatalar.Add("E-posta adresi geçerli formatta değil.");

        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0)
            throw new DogrulamaException(hatalar);
    }
}
