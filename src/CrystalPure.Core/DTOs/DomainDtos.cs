using CrystalPure.Core.Enums;

namespace CrystalPure.Core.DTOs;

public class DashboardOzetDto
{
    public int ToplamMusteriSayisi { get; set; }
    public int BireyselMusteriSayisi { get; set; }
    public int KurumsalMusteriSayisi { get; set; }
    public int AktifCihazSayisi { get; set; }
    public int BakimiGecikenCihazSayisi { get; set; }
    public int YaklasanBakimSayisi { get; set; }
    public int AcikServisSayisi { get; set; }
    public int BuAyTamamlananServisSayisi { get; set; }
    public int KritikStokParcaSayisi { get; set; }
    public decimal BuAyToplamGelir { get; set; }
    public decimal ToplamTahsilat { get; set; }
    public decimal BekleyenAlacak { get; set; }
    public double OrtalamaCikisTds { get; set; }

    public Dictionary<string, decimal> AylikGelirler { get; set; } = new();
    public Dictionary<string, int> CihazKategoriDagilimi { get; set; } = new();
    public Dictionary<ServisDurumu, int> ServisDurumDagilimi { get; set; } = new();
}

public class ServisUcretHesapDto
{
    public string StratejiAdi { get; set; } = string.Empty;
    public decimal HamIscilik { get; set; }
    public decimal HamParcaToplami { get; set; }
    public decimal UygulananIscilik { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal NetToplam { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public class BakimTahminSonucDto
{
    public int MusteriCihaziId { get; set; }
    public string SeriNo { get; set; } = string.Empty;
    public string MusteriAdi { get; set; } = string.Empty;
    public string MusteriTelefon { get; set; } = string.Empty;
    public string CihazModeli { get; set; } = string.Empty;
    public int SonBakimdanGecenGun { get; set; }
    public int GirisTdsPpm { get; set; }
    public int CikisTdsPpm { get; set; }
    public int HaneKisiSayisi { get; set; }
    public BakimRiskSeviyesi RiskSeviyesi { get; set; }
    public float RiskGuvenSkoru { get; set; }
    public int TahminiKalanGuvenliGun { get; set; }
    public string OneriMetni { get; set; } = string.Empty;
}

public class AiAyarlari
{
    public AiSaglayiciTuru AktifSaglayici { get; set; } = AiSaglayiciTuru.OfflineSmart;
    public string GeminiApiKey { get; set; } = string.Empty;
    public string GeminiModel { get; set; } = "gemini-2.0-flash";
    public string OpenAiApiKey { get; set; } = string.Empty;
    public string OpenAiBaseUrl { get; set; } = "https://api.openai.com/v1";
    public string OpenAiModel { get; set; } = "gpt-4o-mini";
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    public string OllamaModel { get; set; } = "llama3.2";
}

public class AiYanitDto
{
    public bool Basarili { get; set; }
    public string KullanilanSaglayici { get; set; } = string.Empty;
    public string YanitMetni { get; set; } = string.Empty;
    public DateTime ZamanDamgasi { get; set; } = DateTime.Now;
    public string? UyariNotu { get; set; }
}
