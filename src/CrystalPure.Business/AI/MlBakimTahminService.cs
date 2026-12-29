using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace CrystalPure.Business.AI;

/// <summary>
/// ML.NET eğitim ve çıkarım girdi vektörü.
/// </summary>
public class BakimVeriSatiri
{
    public float SonBakimdanGecenGun { get; set; }
    public float GirisTdsPpm { get; set; }
    public float CikisTdsPpm { get; set; }
    public float HaneKisiSayisi { get; set; }
    public float PeriyotAy { get; set; }
    public float GecmisArizaSayisi { get; set; }
    public float EndustriyelMi { get; set; }

    // Sınıflandırma etiketi: "Dusuk", "Orta", "Yuksek", "Kritik"
    public string RiskEtiketi { get; set; } = "Dusuk";

    // Regresyon hedefi: Tahmini kalan güvenli filtre günü
    public float KalanGuvenliGun { get; set; }
}

public class RiskSiniflandirmaTahmini
{
    [ColumnName("PredictedLabel")]
    public string TahminEdilenRisk { get; set; } = "Dusuk";

    public float[] Score { get; set; } = Array.Empty<float>();
}

public class KalanGunRegresyonTahmini
{
    [ColumnName("Score")]
    public float TahminiKalanGun { get; set; }
}

/// <summary>
/// ML.NET kullanarak tamamen yerel çalışan (API anahtarsız) bakım riski sınıflandırma
/// ve filtre kalan ömür regresyon tahmin motoru.
/// </summary>
public class MlBakimTahminService : IBakimTahminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly MLContext _mlContext;
    private ITransformer? _siniflandirmaModeli;
    private ITransformer? _regresyonModeli;
    private PredictionEngine<BakimVeriSatiri, RiskSiniflandirmaTahmini>? _sinifEngine;
    private PredictionEngine<BakimVeriSatiri, KalanGunRegresyonTahmini>? _regresyonEngine;
    private readonly object _kilit = new();

    public MlBakimTahminService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mlContext = new MLContext(seed: 42);
    }

    public void ModeliHazirla()
    {
        lock (_kilit)
        {
            if (_siniflandirmaModeli is not null && _regresyonModeli is not null)
                return;

            try
            {
                var egitimVerisi = EgitimVeriSetiUret();
                var dataView = _mlContext.Data.LoadFromEnumerable(egitimVerisi);

                var ozellikKolonlari = new[]
                {
                    nameof(BakimVeriSatiri.SonBakimdanGecenGun),
                    nameof(BakimVeriSatiri.GirisTdsPpm),
                    nameof(BakimVeriSatiri.CikisTdsPpm),
                    nameof(BakimVeriSatiri.HaneKisiSayisi),
                    nameof(BakimVeriSatiri.PeriyotAy),
                    nameof(BakimVeriSatiri.GecmisArizaSayisi),
                    nameof(BakimVeriSatiri.EndustriyelMi)
                };

                // 1) Çok sınıflı risk sınıflandırma pipeline (SDCA Maximum Entropy)
                var sinifPipeline = _mlContext.Transforms.Conversion
                    .MapValueToKey("Label", nameof(BakimVeriSatiri.RiskEtiketi))
                    .Append(_mlContext.Transforms.Concatenate("Features", ozellikKolonlari))
                    .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
                    .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                    .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                _siniflandirmaModeli = sinifPipeline.Fit(dataView);
                _sinifEngine = _mlContext.Model.CreatePredictionEngine<BakimVeriSatiri, RiskSiniflandirmaTahmini>(_siniflandirmaModeli);

                // 2) Kalan güvenli filtre günü regresyon pipeline (SDCA Regression)
                var regresyonPipeline = _mlContext.Transforms.CopyColumns("Label", nameof(BakimVeriSatiri.KalanGuvenliGun))
                    .Append(_mlContext.Transforms.Concatenate("Features", ozellikKolonlari))
                    .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
                    .Append(_mlContext.Regression.Trainers.Sdca("Label", "Features"));

                _regresyonModeli = regresyonPipeline.Fit(dataView);
                _regresyonEngine = _mlContext.Model.CreatePredictionEngine<BakimVeriSatiri, KalanGunRegresyonTahmini>(_regresyonModeli);
            }
            catch (Exception ex)
            {
                throw new AiServisException("ML.NET bakım tahmin modeli eğitilirken hata oluştu.", ex);
            }
        }
    }

    public BakimTahminSonucDto CihazIcinTahminEt(MusteriCihazi cihaz, int gecmisArizaSayisi)
    {
        ArgumentNullException.ThrowIfNull(cihaz);
        ModeliHazirla();

        var referansTarih = cihaz.SonBakimTarihi ?? cihaz.KurulumTarihi;
        var gecenGun = Math.Max(0, (DateTime.Today - referansTarih.Date).Days);
        var periyotAy = cihaz.CihazModeli?.FiltreDegisimPeriyoduAy ?? 6;
        var kisiSayisi = cihaz.Musteri?.HaneKisiSayisi ?? 4;
        var endustriyelMi = cihaz.CihazModeli?.Kategori == CihazKategorisi.EndustriyelSistem ? 1f : 0f;

        var girdi = new BakimVeriSatiri
        {
            SonBakimdanGecenGun = gecenGun,
            GirisTdsPpm = cihaz.SonGirisTdsPpm,
            CikisTdsPpm = cihaz.SonCikisTdsPpm,
            HaneKisiSayisi = Math.Min(kisiSayisi, 100),
            PeriyotAy = periyotAy,
            GecmisArizaSayisi = gecmisArizaSayisi,
            EndustriyelMi = endustriyelMi
        };

        RiskSiniflandirmaTahmini sinifSonuc;
        KalanGunRegresyonTahmini regSonuc;
        lock (_kilit)
        {
            sinifSonuc = _sinifEngine!.Predict(girdi);
            regSonuc = _regresyonEngine!.Predict(girdi);
        }

        var risk = EtiketiRiskeCevir(sinifSonuc.TahminEdilenRisk);
        var guvenSkoru = sinifSonuc.Score.Length > 0 ? sinifSonuc.Score.Max() : 0.75f;
        var tahminiKalanGun = (int)Math.Round(Math.Clamp(regSonuc.TahminiKalanGun, -90f, 365f));

        return new BakimTahminSonucDto
        {
            MusteriCihaziId = cihaz.Id,
            SeriNo = cihaz.SeriNo,
            MusteriAdi = cihaz.Musteri?.GorunenAdGetir() ?? $"Müşteri #{cihaz.MusteriId}",
            MusteriTelefon = cihaz.Musteri?.Telefon ?? "-",
            CihazModeli = cihaz.CihazModeli?.TamModelAdi ?? "Su Arıtma Cihazı",
            SonBakimdanGecenGun = gecenGun,
            GirisTdsPpm = cihaz.SonGirisTdsPpm,
            CikisTdsPpm = cihaz.SonCikisTdsPpm,
            HaneKisiSayisi = kisiSayisi,
            RiskSeviyesi = risk,
            RiskGuvenSkoru = (float)Math.Round(guvenSkoru * 100f, 1),
            TahminiKalanGuvenliGun = tahminiKalanGun,
            OneriMetni = OneriUret(risk, cihaz.SonCikisTdsPpm, gecenGun, tahminiKalanGun)
        };
    }

    public List<BakimTahminSonucDto> TumCihazlariAnalizEt()
    {
        ModeliHazirla();

        var cihazlar = _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .Include(c => c.CihazModeli)
            .Include(c => c.ServisKayitlari)
            .Where(c => c.AktifMi && c.Durum != CihazDurumu.Pasif)
            .ToList();

        var sonuclar = new List<BakimTahminSonucDto>();
        foreach (var cihaz in cihazlar)
        {
            var arizaSayisi = cihaz.ServisKayitlari.Count(s => s.IslemTuru == ServisIslemTuru.ArizaOnarim);
            sonuclar.Add(CihazIcinTahminEt(cihaz, arizaSayisi));
        }

        return sonuclar
            .OrderByDescending(x => x.RiskSeviyesi)
            .ThenBy(x => x.TahminiKalanGuvenliGun)
            .ToList();
    }

    private static List<BakimVeriSatiri> EgitimVeriSetiUret()
    {
        var rnd = new Random(2026);
        var liste = new List<BakimVeriSatiri>(450);

        for (int i = 0; i < 450; i++)
        {
            var endustriyel = i % 5 == 0 ? 1f : 0f;
            var periyotAy = endustriyel > 0.5f ? 4f : (i % 7 == 0 ? 12f : 6f);
            var gecenGun = rnd.Next(5, 320);
            var girisTds = rnd.Next(150, 560);
            var kisi = endustriyel > 0.5f ? rnd.Next(25, 100) : rnd.Next(1, 8);
            var arizalar = rnd.Next(0, 4);

            // Su arıtma domain formülü: sert su + yüksek tüketim + geçen gün -> çıkış TDS artar ve ömür kısalır
            var yipranmaKatsayisi = 1.0f
                + Math.Max(0f, (girisTds - 250f) / 450f)
                + (endustriyel > 0.5f ? 0.35f : Math.Max(0f, (kisi - 4f) * 0.08f))
                + arizalar * 0.12f;

            var hedefOmurGun = (periyotAy * 30f) / yipranmaKatsayisi;
            var kalanGun = hedefOmurGun - gecenGun;
            var cikisTds = Math.Clamp(
                14f + (gecenGun / Math.Max(60f, hedefOmurGun)) * 55f + (girisTds * 0.04f) + rnd.Next(-6, 12),
                8f, 180f);

            string etiket;
            if (kalanGun <= -15 || cikisTds >= 85)
                etiket = nameof(BakimRiskSeviyesi.Kritik);
            else if (kalanGun <= 15 || cikisTds >= 55)
                etiket = nameof(BakimRiskSeviyesi.Yuksek);
            else if (kalanGun <= 60 || cikisTds >= 38)
                etiket = nameof(BakimRiskSeviyesi.Orta);
            else
                etiket = nameof(BakimRiskSeviyesi.Dusuk);

            liste.Add(new BakimVeriSatiri
            {
                SonBakimdanGecenGun = gecenGun,
                GirisTdsPpm = girisTds,
                CikisTdsPpm = cikisTds,
                HaneKisiSayisi = kisi,
                PeriyotAy = periyotAy,
                GecmisArizaSayisi = arizalar,
                EndustriyelMi = endustriyel,
                RiskEtiketi = etiket,
                KalanGuvenliGun = kalanGun
            });
        }

        return liste;
    }

    private static BakimRiskSeviyesi EtiketiRiskeCevir(string etiket) => etiket switch
    {
        nameof(BakimRiskSeviyesi.Kritik) => BakimRiskSeviyesi.Kritik,
        nameof(BakimRiskSeviyesi.Yuksek) => BakimRiskSeviyesi.Yuksek,
        nameof(BakimRiskSeviyesi.Orta) => BakimRiskSeviyesi.Orta,
        _ => BakimRiskSeviyesi.Dusuk
    };

    private static string OneriUret(BakimRiskSeviyesi risk, int cikisTds, int gecenGun, int kalanGun)
    {
        return risk switch
        {
            BakimRiskSeviyesi.Kritik =>
                $"ACİL: Çıkış TDS {cikisTds} ppm ve son bakımdan {gecenGun} gün geçti. Ön 3'lü set + RO Membran kontrolü için hemen randevu açın.",
            BakimRiskSeviyesi.Yuksek =>
                $"YÜKSEK ÖNCELİK: Tahmini kalan güvenli süre {Math.Max(0, kalanGun)} gün. Müşteriyi bu hafta içinde bakım için arayın.",
            BakimRiskSeviyesi.Orta =>
                $"PLANLA: Filtre performansı orta seviyede (tahmini {Math.Max(1, kalanGun)} gün kaldı). 1 ay içinde hatırlatma SMS'i gönderin.",
            _ =>
                $"SAĞLIKLI: Su kalitesi ({cikisTds} ppm) ve filtre ömrü ideal seviyede (yaklaşık {Math.Max(1, kalanGun)} gün güvenli)."
        };
    }
}
