namespace CrystalPure.Core.Enums;

/// <summary>
/// Müşteri sınıflandırması (TPH kalıtım ayrıştırıcısı ile uyumludur).
/// </summary>
public enum MusteriTuru
{
    Bireysel = 1,
    Kurumsal = 2
}

/// <summary>
/// Su arıtma cihazı kategorileri.
/// </summary>
public enum CihazKategorisi
{
    TezgahAltiRO = 1,
    TezgahUstuRO = 2,
    AlkaliMineral = 3,
    EndustriyelSistem = 4,
    SuYumusatma = 5,
    SebilEntegre = 6
}

/// <summary>
/// Müşteriye kurulu cihazın anlık yaşam döngüsü durumu.
/// </summary>
public enum CihazDurumu
{
    Aktif = 1,
    BakimGerekli = 2,
    Arizali = 3,
    Pasif = 4
}

/// <summary>
/// Servis iş emri türleri.
/// </summary>
public enum ServisIslemTuru
{
    YeniKurulum = 1,
    PeriyodikBakim = 2,
    FiltreDegisimi = 3,
    ArizaOnarim = 4,
    SuKaliteAnalizi = 5
}

/// <summary>
/// Servis iş emri yaşam döngüsü durumları.
/// </summary>
public enum ServisDurumu
{
    Planlandi = 1,
    DevamEdiyor = 2,
    Tamamlandi = 3,
    IptalEdildi = 4
}

/// <summary>
/// Ödeme kanalları.
/// </summary>
public enum OdemeYontemi
{
    Nakit = 1,
    KrediKarti = 2,
    HavaleEft = 3,
    CariHesap = 4
}

/// <summary>
/// Yapay zeka / ML.NET bakım aciliyet risk seviyesi.
/// </summary>
public enum BakimRiskSeviyesi
{
    Dusuk = 1,
    Orta = 2,
    Yuksek = 3,
    Kritik = 4
}

/// <summary>
/// Yapay zeka sağlayıcı seçenekleri.
/// </summary>
public enum AiSaglayiciTuru
{
    OfflineSmart = 0,
    GoogleGemini = 1,
    OpenAiCompatible = 2,
    OllamaLocal = 3
}
