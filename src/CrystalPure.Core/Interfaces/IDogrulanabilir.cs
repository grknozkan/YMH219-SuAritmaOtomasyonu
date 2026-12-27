namespace CrystalPure.Core.Interfaces;

/// <summary>
/// İş kurallarına göre kendi kendini doğrulayabilen varlıklar için arayüz (Interface).
/// </summary>
public interface IDogrulanabilir
{
    /// <summary>
    /// Nesnenin geçerlilik kurallarını kontrol eder; geçersizse hata mesajlarını döndürür.
    /// </summary>
    List<string> DogrulamaHatalariniGetir();

    /// <summary>
    /// Nesne geçersizse <see cref="CrystalPure.Core.Exceptions.DogrulamaException"/> fırlatır.
    /// </summary>
    void Dogrula();
}
