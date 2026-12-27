namespace CrystalPure.UI.Controls;

/// <summary>
/// Ana kabuk içinde yüklenen tüm DevExpress modül görünümleri için ortak arayüz.
/// </summary>
public interface IModulGorunumu
{
    string ModulBasligi { get; }
    void VerileriYenile();
}
