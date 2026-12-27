using CrystalPure.Business.AI;
using CrystalPure.Business.Services;
using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Data.Context;
using CrystalPure.Data.Repositories;
using CrystalPure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CrystalPure.Tests;

[TestClass]
public class BusinessAndAiTests
{
    private static UnitOfWork SeedliUnitOfWorkOlustur(string dbAdi)
    {
        var options = new DbContextOptionsBuilder<CrystalPureDbContext>()
            .UseInMemoryDatabase(dbAdi)
            .Options;

        var ctx = new CrystalPureDbContext(options);
        DatabaseInitializer.BaslatVeTohumla(ctx);
        return new UnitOfWork(ctx);
    }

    [TestMethod]
    public void SeedData_TumIliskiliTablolariDogruYuklemeli()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(SeedData_TumIliskiliTablolariDogruYuklemeli));
        var dashboard = new DashboardService(uow);
        var ozet = dashboard.OzetBilgileriGetir();

        Assert.AreEqual(8, ozet.ToplamMusteriSayisi);
        Assert.AreEqual(5, ozet.BireyselMusteriSayisi);
        Assert.AreEqual(3, ozet.KurumsalMusteriSayisi);
        Assert.IsTrue(ozet.BakimiGecikenCihazSayisi >= 3);
        Assert.IsTrue(ozet.KritikStokParcaSayisi >= 3);
        Assert.AreEqual(6, ozet.AylikGelirler.Count);
    }

    [TestMethod]
    public void ServisOlusturVeIptalEt_StokDusmeliVeIptaldeStogaIadeEtmeli()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(ServisOlusturVeIptalEt_StokDusmeliVeIptaldeStogaIadeEtmeli));
        var servisService = new ServisKaydiService(uow);
        var stokService = new StokService(uow);
        var cihazService = new CihazService(uow);

        var cihaz = cihazService.TumMusteriCihazlariniGetir().First();
        var parca = stokService.TumParcalariGetir().First(p => p.StokAdedi >= 5);
        var baslangicStok = parca.StokAdedi;

        var servis = new ServisKaydi
        {
            MusteriCihaziId = cihaz.Id,
            IslemTuru = ServisIslemTuru.FiltreDegisimi,
            PlanlananTarih = DateTime.Today,
            IscilikUcreti = 500m,
            SikayetAciklama = "Test periyodik filtre değişimi"
        };

        var olusan = servisService.ServisOlustur(servis, new List<(int, int)> { (parca.Id, 2) });
        Assert.AreEqual(baslangicStok - 2, stokService.IdIleGetir(parca.Id)!.StokAdedi);
        Assert.IsTrue(olusan.ToplamTutar > 0);

        servisService.ServisiIptalEt(olusan.Id, "Test iptal");
        Assert.AreEqual(baslangicStok, stokService.IdIleGetir(parca.Id)!.StokAdedi);
        Assert.AreEqual(ServisDurumu.IptalEdildi, servisService.DetayliServisGetir(olusan.Id)!.Durum);
    }

    [TestMethod]
    public void GarantiKapsamiStratejisi_GarantiliArizadaIsciligiSifirlamali()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(GarantiKapsamiStratejisi_GarantiliArizadaIsciligiSifirlamali));
        var servisService = new ServisKaydiService(uow);
        var cihazService = new CihazService(uow);

        var garantiliCihaz = cihazService.TumMusteriCihazlariniGetir().First(c => c.GarantiDevamEdiyorMu());
        var onizleme = servisService.UcretOnizle(
            garantiliCihaz.Id,
            ServisIslemTuru.ArizaOnarim,
            750m,
            Array.Empty<(int, int)>());

        Assert.AreEqual(0m, onizleme.UygulananIscilik);
        StringAssert.Contains(onizleme.StratejiAdi, "Garanti");
    }

    [TestMethod]
    public void MlBakimTahminService_YuksekTdsVeGecikmisCihazIcinYuksekVeyaKritikRiskTahminEtmeli()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(MlBakimTahminService_YuksekTdsVeGecikmisCihazIcinYuksekVeyaKritikRiskTahminEtmeli));
        var mlService = new MlBakimTahminService(uow);
        var sonuclar = mlService.TumCihazlariAnalizEt();

        Assert.IsTrue(sonuclar.Count >= 8);
        Assert.IsTrue(sonuclar.Any(s => s.RiskSeviyesi is BakimRiskSeviyesi.Kritik or BakimRiskSeviyesi.Yuksek));
        Assert.IsTrue(sonuclar.Any(s => s.RiskSeviyesi is BakimRiskSeviyesi.Dusuk or BakimRiskSeviyesi.Orta));
    }

    [TestMethod]
    public async Task AiAsistanService_CevrimdisiModdaVeritabaniFarkindalikliYanitUretmeli()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(AiAsistanService_CevrimdisiModdaVeritabaniFarkindalikliYanitUretmeli));
        var dashboard = new DashboardService(uow);
        var ml = new MlBakimTahminService(uow);
        var ai = new AiAsistanService(uow, dashboard, ml);

        var yanit = await ai.SoruSorAsync("Kritik stoktaki parçalar neler?", new AiAyarlari
        {
            AktifSaglayici = AiSaglayiciTuru.OfflineSmart
        });

        Assert.IsTrue(yanit.Basarili);
        StringAssert.Contains(yanit.YanitMetni, "Kritik Stok");
    }

    [TestMethod]
    public async Task AiAsistanService_ApiAnahtariEksikBulutSecimindeOtomatikFallbackYapmali()
    {
        using var uow = SeedliUnitOfWorkOlustur(nameof(AiAsistanService_ApiAnahtariEksikBulutSecimindeOtomatikFallbackYapmali));
        var dashboard = new DashboardService(uow);
        var ml = new MlBakimTahminService(uow);
        var ai = new AiAsistanService(uow, dashboard, ml);

        var yanit = await ai.SoruSorAsync("Bu ayki gelir özeti nedir?", new AiAyarlari
        {
            AktifSaglayici = AiSaglayiciTuru.GoogleGemini,
            GeminiApiKey = ""
        });

        Assert.IsTrue(yanit.Basarili);
        Assert.IsFalse(string.IsNullOrWhiteSpace(yanit.UyariNotu));
        StringAssert.Contains(yanit.YanitMetni, "TL");
    }
}
