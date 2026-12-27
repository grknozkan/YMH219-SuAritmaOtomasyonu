using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;

namespace CrystalPure.Core.Interfaces;

/// <summary>
/// Servis ücretlendirme hesaplaması için Strateji Deseni (Polymorphism) arayüzü.
/// </summary>
public interface IServisUcretStratejisi
{
    string StratejiAdi { get; }
    bool UygunMu(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis);
    ServisUcretHesapDto Hesapla(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis, decimal hamIscilik, decimal hamParcaToplami);
}

/// <summary>
/// Çoklu yapay zeka sağlayıcıları (Gemini, OpenAI, Ollama, Çevrimdışı Akıllı Motor) için polimorfik arayüz.
/// </summary>
public interface IAiSaglayici
{
    string SaglayiciAdi { get; }
    bool YapilandirilmisMi(AiAyarlari ayarlar);
    Task<AiYanitDto> YanitUretAsync(string kullaniciSorusu, string sistemBaglami, AiAyarlari ayarlar, CancellationToken cancellationToken = default);
}

/// <summary>
/// ML.NET yerel makine öğrenmesi tabanlı bakım riski ve filtre ömrü tahmin servisi sözleşmesi.
/// </summary>
public interface IBakimTahminService
{
    void ModeliHazirla();
    BakimTahminSonucDto CihazIcinTahminEt(MusteriCihazi cihaz, int gecmisArizaSayisi);
    List<BakimTahminSonucDto> TumCihazlariAnalizEt();
}
