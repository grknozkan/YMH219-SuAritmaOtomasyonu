using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CrystalPure.Core.DTOs;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.AI;

/// <summary>
/// Google Gemini REST API (HttpClient) üzerinden yanıt üreten polimorfik AI sağlayıcısı.
/// </summary>
public class GoogleGeminiSaglayici : IAiSaglayici
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };

    public string SaglayiciAdi => "Google Gemini API";

    public bool YapilandirilmisMi(AiAyarlari ayarlar) =>
        !string.IsNullOrWhiteSpace(ayarlar.GeminiApiKey);

    public async Task<AiYanitDto> YanitUretAsync(
        string kullaniciSorusu,
        string sistemBaglami,
        AiAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        var model = string.IsNullOrWhiteSpace(ayarlar.GeminiModel) ? "gemini-2.0-flash" : ayarlar.GeminiModel.Trim();
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(ayarlar.GeminiApiKey.Trim())}";

        var payload = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = sistemBaglami } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = kullaniciSorusu } }
                }
            }
        };

        var json = JsonSerializer.Serialize(payload);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await Http.PostAsync(url, content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Gemini API hatası ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var metin = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "Yanıt üretilemedi.";

        return new AiYanitDto
        {
            Basarili = true,
            KullanilanSaglayici = $"{SaglayiciAdi} ({model})",
            YanitMetni = metin.Trim()
        };
    }
}

/// <summary>
/// OpenAI veya OpenAI-uyumlu bulut LLM servisleri için HttpClient tabanlı sağlayıcı.
/// </summary>
public class OpenAiUyumluSaglayici : IAiSaglayici
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };

    public string SaglayiciAdi => "OpenAI-Uyumlu API";

    public bool YapilandirilmisMi(AiAyarlari ayarlar) =>
        !string.IsNullOrWhiteSpace(ayarlar.OpenAiApiKey);

    public async Task<AiYanitDto> YanitUretAsync(
        string kullaniciSorusu,
        string sistemBaglami,
        AiAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = (string.IsNullOrWhiteSpace(ayarlar.OpenAiBaseUrl) ? "https://api.openai.com/v1" : ayarlar.OpenAiBaseUrl).TrimEnd('/');
        var model = string.IsNullOrWhiteSpace(ayarlar.OpenAiModel) ? "gpt-4o-mini" : ayarlar.OpenAiModel.Trim();

        var payload = new
        {
            model,
            messages = new object[]
            {
                new { role = "system", content = sistemBaglami },
                new { role = "user", content = kullaniciSorusu }
            },
            temperature = 0.4
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.OpenAiApiKey.Trim());
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await Http.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"OpenAI API hatası ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var metin = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Yanıt üretilemedi.";

        return new AiYanitDto
        {
            Basarili = true,
            KullanilanSaglayici = $"{SaglayiciAdi} ({model})",
            YanitMetni = metin.Trim()
        };
    }
}

/// <summary>
/// Bilgisayarda yerel çalışan Ollama LLM servisine (http://localhost:11434) bağlanan sağlayıcı.
/// </summary>
public class OllamaYerelSaglayici : IAiSaglayici
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(45) };

    public string SaglayiciAdi => "Yerel Ollama LLM";

    public bool YapilandirilmisMi(AiAyarlari ayarlar) =>
        !string.IsNullOrWhiteSpace(ayarlar.OllamaBaseUrl) && !string.IsNullOrWhiteSpace(ayarlar.OllamaModel);

    public async Task<AiYanitDto> YanitUretAsync(
        string kullaniciSorusu,
        string sistemBaglami,
        AiAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = ayarlar.OllamaBaseUrl.TrimEnd('/');
        var model = ayarlar.OllamaModel.Trim();

        var payload = new
        {
            model,
            system = sistemBaglami,
            prompt = kullaniciSorusu,
            stream = false
        };

        using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await Http.PostAsync($"{baseUrl}/api/generate", content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Ollama bağlantı hatası ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var metin = doc.RootElement.GetProperty("response").GetString() ?? "Yanıt üretilemedi.";

        return new AiYanitDto
        {
            Basarili = true,
            KullanilanSaglayici = $"{SaglayiciAdi} ({model})",
            YanitMetni = metin.Trim()
        };
    }
}

/// <summary>
/// API anahtarı veya internet gerekmeden canlı veritabanı + ML.NET sonuçlarıyla
/// doğal dil sorularını yanıtlayan, arıza teşhisi ve hatırlatma metni üreten yerel akıllı motor.
/// </summary>
public class CevrimdisiAkilliSaglayici : IAiSaglayici
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDashboardService _dashboardService;
    private readonly IBakimTahminService _bakimTahminService;

    public CevrimdisiAkilliSaglayici(
        IUnitOfWork unitOfWork,
        IDashboardService dashboardService,
        IBakimTahminService bakimTahminService)
    {
        _unitOfWork = unitOfWork;
        _dashboardService = dashboardService;
        _bakimTahminService = bakimTahminService;
    }

    public string SaglayiciAdi => "CrystalAI Yerel Akıllı Motor (Çevrimdışı + ML.NET)";

    public bool YapilandirilmisMi(AiAyarlari ayarlar) => true;

    public Task<AiYanitDto> YanitUretAsync(
        string kullaniciSorusu,
        string sistemBaglami,
        AiAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        var soru = (kullaniciSorusu ?? string.Empty).Trim().ToLowerInvariant();
        var sb = new StringBuilder();

        if (soru.Contains("sms") || soru.Contains("whatsapp") || soru.Contains("hatırlatma") || soru.Contains("mesaj"))
        {
            var gecikenler = _unitOfWork.MusteriCihazlari.Sorgulanabilir()
                .Include(c => c.Musteri)
                .Include(c => c.CihazModeli)
                .Where(c => c.AktifMi && c.SonrakiBakimTarihi < DateTime.Today.AddDays(30))
                .OrderBy(c => c.SonrakiBakimTarihi)
                .Take(3)
                .ToList();

            sb.AppendLine("📱 **Otomatik Müşteri Bakım Hatırlatma Mesaj Taslakları:**");
            sb.AppendLine();
            foreach (var c in gecikenler)
            {
                var durumMetni = c.BakimiGeciktiMi()
                    ? $"{Math.Abs(c.BakimaKalanGun())} gün gecikmiş"
                    : $"{c.BakimaKalanGun()} gün içinde yaklaşan";
                sb.AppendLine($"• **{c.Musteri?.GorunenAdGetir()}** ({c.Musteri?.Telefon}):");
                sb.AppendLine($"  \"Sayın {c.Musteri?.Ad} {c.Musteri?.Soyad}, {c.CihazModeli?.TamModelAdi} (Seri: {c.SeriNo}) cihazınızın {durumMetni} periyodik filtre bakımı için randevu oluşturmak ister misiniz? Sağlıklı su tüketimi için CrystalPure her zaman yanınızda.\"");
                sb.AppendLine();
            }
        }
        else if (soru.Contains("stok") || soru.Contains("kritik") || soru.Contains("filtre") && soru.Contains("az"))
        {
            var kritikler = _unitOfWork.FiltreParcalar.Filtrele(p => p.AktifMi && p.StokAdedi <= p.KritikStokEsigi)
                .OrderBy(p => p.StokAdedi)
                .ToList();

            sb.AppendLine("📦 **Kritik Stok ve Tedarik Analizi:**");
            if (kritikler.Count == 0)
            {
                sb.AppendLine("Tüm filtre ve yedek parçalar güvenli stok seviyesindedir.");
            }
            else
            {
                foreach (var p in kritikler)
                {
                    var onerilenSiparis = Math.Max(10, (p.KritikStokEsigi * 3) - p.StokAdedi);
                    sb.AppendLine($"• [{p.ParcaKodu}] **{p.ParcaAdi}** → Mevcut: {p.StokAdedi} (Eşik: {p.KritikStokEsigi}) | Önerilen Sipariş: **{onerilenSiparis} adet** (Tedarikçi: {p.Tedarikci})");
                }
            }
        }
        else if (soru.Contains("tds") || soru.Contains("kireç") || soru.Contains("tat") || soru.Contains("koku") || soru.Contains("arıza") || soru.Contains("ses") || soru.Contains("pompa") || soru.Contains("membran"))
        {
            var tdsMatch = Regex.Match(soru, @"\b(\d{2,4})\b");
            sb.AppendLine("🔬 **Su Kalitesi (TDS) ve Teknik Arıza Teşhis Önerisi:**");
            if (tdsMatch.Success && int.TryParse(tdsMatch.Groups[1].Value, out var tds))
            {
                if (tds > 100)
                    sb.AppendLine($"• Ölçülen **{tds} ppm** çıkış TDS değeri RO standartlarının (10–60 ppm) oldukça üzerindedir. **RO Membran (75/500 GPD)** tıkanmış veya delinmiş olabilir; ön 3'lü set + membran değişimi ve atık su kısıcı (flow restrictor) kontrolü önerilir.");
                else if (tds > 60)
                    sb.AppendLine($"• Ölçülen **{tds} ppm** çıkış TDS değeri sınırda. **Sediment + GAC + CTO Blok Karbon** ön filtre setinin değişimi ve membran yıkama (flush) işlemi önerilir.");
                else
                    sb.AppendLine($"• Ölçülen **{tds} ppm** değeri ters ozmoz arıtma için sağlıklı aralıktadır. Tat/koku şikayeti varsa **Hindistan Cevizi Post Karbon** ve **Alkali Mineral** filtre yenilenebilir.");
            }
            else
            {
                sb.AppendLine("• **Yüksek TDS (>70 ppm):** RO Membran ve 3'lü ön filtre setini kontrol edin.");
                sb.AppendLine("• **Pompa sesi / düşük debi:** 24V basınç pompası rulmanı, alçak basınç anahtarı (LPS) veya tıkalı 5 mikron sediment filtre kontrol edilmelidir.");
                sb.AppendLine("• **Tat / koku değişimi:** Post karbon ve tank içi hijyen dezenfeksiyonu uygulanmalıdır.");
            }
        }
        else if (soru.Contains("gelir") || soru.Contains("ciro") || soru.Contains("tahsilat") || soru.Contains("borç") || soru.Contains("finans") || soru.Contains("özet") || soru.Contains("rapor"))
        {
            var ozet = _dashboardService.OzetBilgileriGetir();
            sb.AppendLine("📊 **Yönetici Operasyon ve Finans Özeti:**");
            sb.AppendLine($"• Toplam Aktif Müşteri: **{ozet.ToplamMusteriSayisi}** ({ozet.BireyselMusteriSayisi} Bireysel, {ozet.KurumsalMusteriSayisi} Kurumsal)");
            sb.AppendLine($"• Aktif Cihaz: **{ozet.AktifCihazSayisi}** | Bakımı Geciken: **{ozet.BakimiGecikenCihazSayisi}** | 30 Gün İçinde Yaklaşan: **{ozet.YaklasanBakimSayisi}**");
            sb.AppendLine($"• Açık Servis İş Emri: **{ozet.AcikServisSayisi}** | Bu Ay Tamamlanan: **{ozet.BuAyTamamlananServisSayisi}**");
            sb.AppendLine($"• Bu Ay Servis Geliri: **{ozet.BuAyToplamGelir:N2} TL** | Toplam Tahsilat: **{ozet.ToplamTahsilat:N2} TL** | Bekleyen Alacak: **{ozet.BekleyenAlacak:N2} TL**");
            sb.AppendLine($"• Ortalama Çıkış Suyu TDS: **{ozet.OrtalamaCikisTds} ppm** | Kritik Stoktaki Parça: **{ozet.KritikStokParcaSayisi}**");
        }
        else if (soru.Contains("gecik") || soru.Contains("bakım") || soru.Contains("risk") || soru.Contains("acil") || soru.Contains("tahmin"))
        {
            var tahminler = _bakimTahminService.TumCihazlariAnalizEt();
            var aciller = tahminler.Where(t => t.RiskSeviyesi >= BakimRiskSeviyesi.Yuksek).ToList();

            sb.AppendLine("🤖 **ML.NET Destekli Acil Bakım ve Risk Analizi:**");
            if (aciller.Count == 0)
            {
                sb.AppendLine("Yüksek veya kritik riskli cihaz bulunmamaktadır.");
            }
            else
            {
                foreach (var t in aciller)
                {
                    sb.AppendLine($"• **[{t.RiskSeviyesi.ToString().ToUpperInvariant()} — %{t.RiskGuvenSkoru:N0}]** {t.MusteriAdi} ({t.MusteriTelefon}) | {t.SeriNo} ({t.CihazModeli})");
                    sb.AppendLine($"  Çıkış TDS: {t.CikisTdsPpm} ppm | Geçen Gün: {t.SonBakimdanGecenGun} | {t.OneriMetni}");
                }
            }
        }
        else
        {
            var ozet = _dashboardService.OzetBilgileriGetir();
            sb.AppendLine("💧 **CrystalAI Servis Asistanı Hazır!**");
            sb.AppendLine($"Sistemde şu an **{ozet.ToplamMusteriSayisi} müşteri**, **{ozet.AktifCihazSayisi} aktif cihaz**, **{ozet.BakimiGecikenCihazSayisi} bakımı gecikmiş cihaz** ve **{ozet.KritikStokParcaSayisi} kritik stoklu parça** izlenmektedir.");
            sb.AppendLine();
            sb.AppendLine("Bana şu tür sorular sorabilirsiniz:");
            sb.AppendLine("1. \"Bakımı geciken ve kritik riskli cihazlar hangileri?\"");
            sb.AppendLine("2. \"Kritik stoktaki filtre ve yedek parçalar neler?\"");
            sb.AppendLine("3. \"Bu ayki finansal özet ve bekleyen alacak durumu nedir?\"");
            sb.AppendLine("4. \"Çıkış TDS değeri 115 ppm çıkan cihazda hangi arıza olabilir?\"");
            sb.AppendLine("5. \"Bakımı yaklaşan müşteriler için WhatsApp hatırlatma mesajı hazırla\"");
        }

        return Task.FromResult(new AiYanitDto
        {
            Basarili = true,
            KullanilanSaglayici = SaglayiciAdi,
            YanitMetni = sb.ToString().Trim()
        });
    }
}

/// <summary>
/// Çoklu AI sağlayıcılarını yöneten, canlı DB bağlamı oluşturan ve hata durumunda
/// çevrimdışı akıllı motora güvenli geri dönüş (fallback) sağlayan orkestratör servis.
/// </summary>
public class AiAsistanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDashboardService _dashboardService;
    private readonly IBakimTahminService _bakimTahminService;
    private readonly Dictionary<AiSaglayiciTuru, IAiSaglayici> _saglayicilar;

    public AiAsistanService(
        IUnitOfWork unitOfWork,
        IDashboardService dashboardService,
        IBakimTahminService bakimTahminService)
    {
        _unitOfWork = unitOfWork;
        _dashboardService = dashboardService;
        _bakimTahminService = bakimTahminService;

        _saglayicilar = new Dictionary<AiSaglayiciTuru, IAiSaglayici>
        {
            [AiSaglayiciTuru.OfflineSmart] = new CevrimdisiAkilliSaglayici(unitOfWork, dashboardService, bakimTahminService),
            [AiSaglayiciTuru.GoogleGemini] = new GoogleGeminiSaglayici(),
            [AiSaglayiciTuru.OpenAiCompatible] = new OpenAiUyumluSaglayici(),
            [AiSaglayiciTuru.OllamaLocal] = new OllamaYerelSaglayici()
        };
    }

    public async Task<AiYanitDto> SoruSorAsync(string soru, AiAyarlari ayarlar, CancellationToken cancellationToken = default)
    {
        var baglam = CanliSistemBaglamiOlustur();
        var secilenSaglayici = _saglayicilar[ayarlar.AktifSaglayici];

        if (ayarlar.AktifSaglayici == AiSaglayiciTuru.OfflineSmart || !secilenSaglayici.YapilandirilmisMi(ayarlar))
        {
            var yerelYanit = await _saglayicilar[AiSaglayiciTuru.OfflineSmart]
                .YanitUretAsync(soru, baglam, ayarlar, cancellationToken);

            if (ayarlar.AktifSaglayici != AiSaglayiciTuru.OfflineSmart)
            {
                yerelYanit.UyariNotu = $"{secilenSaglayici.SaglayiciAdi} için API anahtarı/bağlantı bilgisi girilmediğinden Yerel Akıllı Motor kullanıldı.";
            }
            return yerelYanit;
        }

        try
        {
            return await secilenSaglayici.YanitUretAsync(soru, baglam, ayarlar, cancellationToken);
        }
        catch (Exception ex)
        {
            var fallbackYanit = await _saglayicilar[AiSaglayiciTuru.OfflineSmart]
                .YanitUretAsync(soru, baglam, ayarlar, cancellationToken);
            fallbackYanit.UyariNotu = $"{secilenSaglayici.SaglayiciAdi} erişilemedi ({ex.Message}). Yerel Akıllı Motor ile yanıtlandı.";
            return fallbackYanit;
        }
    }

    public string CanliSistemBaglamiOlustur()
    {
        var ozet = _dashboardService.OzetBilgileriGetir();
        var kritikler = _unitOfWork.FiltreParcalar.Filtrele(p => p.AktifMi && p.StokAdedi <= p.KritikStokEsigi);
        var riskler = _bakimTahminService.TumCihazlariAnalizEt().Take(5).ToList();

        var sb = new StringBuilder();
        sb.AppendLine("Sen CrystalPure Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu'nun uzman Türkçe yapay zeka asistanısın.");
        sb.AppendLine("Kullanıcıya kısa, net, eyleme geçirilebilir ve veritabanı verilerine dayalı yanıtlar ver.");
        sb.AppendLine($"Güncel KPI: Toplam Müşteri={ozet.ToplamMusteriSayisi}, Aktif Cihaz={ozet.AktifCihazSayisi}, Bakımı Geciken={ozet.BakimiGecikenCihazSayisi}, Açık Servis={ozet.AcikServisSayisi}, Bu Ay Gelir={ozet.BuAyToplamGelir:N2} TL, Bekleyen Alacak={ozet.BekleyenAlacak:N2} TL, Ortalama Çıkış TDS={ozet.OrtalamaCikisTds} ppm.");
        sb.AppendLine("Kritik Stoklar: " + (kritikler.Count == 0 ? "Yok" : string.Join(", ", kritikler.Select(k => $"{k.ParcaAdi} ({k.StokAdedi} adet)"))));
        sb.AppendLine("En Yüksek ML.NET Bakım Riskli Cihazlar: " + string.Join("; ", riskler.Select(r => $"{r.MusteriAdi} ({r.SeriNo}, Risk={r.RiskSeviyesi}, TDS={r.CikisTdsPpm}ppm)")));
        return sb.ToString();
    }
}
