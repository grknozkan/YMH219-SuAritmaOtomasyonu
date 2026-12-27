using System.IO;
using System.Text.Json;
using AquaServis.Business.AI;
using AquaServis.Business.Services;
using AquaServis.Core.DTOs;
using AquaServis.Core.Enums;
using AquaServis.Core.Interfaces;
using AquaServis.Data.Context;
using AquaServis.Data.Repositories;
using AquaServis.Data.Seed;

namespace AquaServis.UI.Infrastructure;

/// <summary>
/// Uygulama yaşam döngüsü boyunca veritabanı, servisler ve güvenli yerel AI ayarlarını yöneten merkez.
/// </summary>
public sealed class AppSession : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };
    private readonly AquaServisDbContext _dbContext;

    public string VeritabaniYolu { get; }
    public string AiAyarDosyaYolu { get; }

    public IUnitOfWork UnitOfWork { get; }
    public IMusteriService MusteriService { get; }
    public ITeknisyenService TeknisyenService { get; }
    public ICihazService CihazService { get; }
    public IStokService StokService { get; }
    public IServisKaydiService ServisKaydiService { get; }
    public IDashboardService DashboardService { get; }
    public IBakimTahminService BakimTahminService { get; }
    public AiAsistanService AiAsistanService { get; }

    public AiAyarlari AiAyarlari { get; private set; }
    public string FirmaAdi { get; } = "AquaServis Su Arıtma Sistemleri";
    public string FirmaTelefon { get; } = "0850 300 45 00";
    public string FirmaAdres { get; } = "Teknoloji Mah. Arıtma Cad. No:18, Çankaya / Ankara";

    public AppSession(string? ozelDbYolu = null)
    {
        VeritabaniYolu = string.IsNullOrWhiteSpace(ozelDbYolu)
            ? AquaServisDbContextFactory.VarsayilanVeritabaniYoluGetir()
            : ozelDbYolu;

        var veriKlasoru = Path.GetDirectoryName(VeritabaniYolu)
            ?? AppContext.BaseDirectory;
        Directory.CreateDirectory(veriKlasoru);
        AiAyarDosyaYolu = Path.Combine(veriKlasoru, "ai_settings.local.json");

        _dbContext = AquaServisDbContextFactory.SqliteIleOlustur(VeritabaniYolu);
        DatabaseInitializer.BaslatVeTohumla(_dbContext);

        UnitOfWork = new UnitOfWork(_dbContext);
        MusteriService = new MusteriService(UnitOfWork);
        TeknisyenService = new TeknisyenService(UnitOfWork);
        CihazService = new CihazService(UnitOfWork);
        StokService = new StokService(UnitOfWork);
        ServisKaydiService = new ServisKaydiService(UnitOfWork);
        DashboardService = new DashboardService(UnitOfWork);
        BakimTahminService = new MlBakimTahminService(UnitOfWork);
        AiAsistanService = new AiAsistanService(UnitOfWork, DashboardService, BakimTahminService);

        AiAyarlari = AiAyarlariniYukle();
    }

    public AiAyarlari AiAyarlariniYukle()
    {
        var ayar = new AiAyarlari();

        try
        {
            if (File.Exists(AiAyarDosyaYolu))
            {
                var json = File.ReadAllText(AiAyarDosyaYolu);
                var yuklenen = JsonSerializer.Deserialize<AiAyarlari>(json);
                if (yuklenen is not null)
                    ayar = yuklenen;
            }
        }
        catch
        {
            // Bozuk ayar dosyası varsa varsayılanlarla devam et
        }

        // Ortam değişkenleri mevcutsa öncelikli olarak uygula (API anahtarları repoda tutulmaz)
        var envGemini = Environment.GetEnvironmentVariable("AQUASERVIS_GEMINI_API_KEY");
        if (!string.IsNullOrWhiteSpace(envGemini))
        {
            ayar.GeminiApiKey = envGemini;
            if (ayar.AktifSaglayici == AiSaglayiciTuru.OfflineSmart)
                ayar.AktifSaglayici = AiSaglayiciTuru.GoogleGemini;
        }

        var envOpenAi = Environment.GetEnvironmentVariable("AQUASERVIS_OPENAI_API_KEY");
        if (!string.IsNullOrWhiteSpace(envOpenAi))
        {
            ayar.OpenAiApiKey = envOpenAi;
        }

        AiAyarlari = ayar;
        return ayar;
    }

    public void AiAyarlariniKaydet(AiAyarlari yeniAyar)
    {
        AiAyarlari = yeniAyar;
        var json = JsonSerializer.Serialize(yeniAyar, JsonOpts);
        File.WriteAllText(AiAyarDosyaYolu, json);
    }

    public void HataLogla(string kaynak, Exception ex)
    {
        try
        {
            var logKlasoru = Path.Combine(Path.GetDirectoryName(VeritabaniYolu) ?? AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logKlasoru);
            var logDosyasi = Path.Combine(logKlasoru, $"aquaservis_{DateTime.Today:yyyyMMdd}.log");
            var satir = $"[{DateTime.Now:HH:mm:ss}] [{kaynak}] {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}";
            File.AppendAllText(logDosyasi, satir);
        }
        catch
        {
            // Loglama hatası uygulamayı durdurmamalı
        }
    }

    public void Dispose()
    {
        UnitOfWork.Dispose();
    }
}
