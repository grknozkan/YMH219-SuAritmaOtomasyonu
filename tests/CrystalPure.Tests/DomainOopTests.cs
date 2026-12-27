using CrystalPure.Core.Entities;
using CrystalPure.Core.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CrystalPure.Tests;

[TestClass]
public class DomainOopTests
{
    [TestMethod]
    public void MusteriPolimorfizm_BireyselVeKurumsalFarkliIndirimVeRolDondurmeli()
    {
        Musteri bireyselSadakat = new BireyselMusteri
        {
            Ad = "Ali",
            Soyad = "Veli",
            Telefon = "05321234567",
            Adres = "Ankara Çankaya",
            SadakatUyesiMi = true
        };

        Musteri kurumsal = new KurumsalMusteri
        {
            Ad = "Ayşe",
            Soyad = "Demir",
            FirmaAdi = "Anadolu Kahve A.Ş.",
            VergiNo = "1234567890",
            VergiDairesi = "Çankaya",
            Telefon = "03121234567",
            Adres = "Bahçelievler Ankara",
            SozlesmeIndirimOrani = 0.15m
        };

        Assert.AreEqual("Bireysel Müşteri", bireyselSadakat.RolGetir());
        Assert.AreEqual(0.05m, bireyselSadakat.IndirimOraniGetir());

        Assert.AreEqual("Kurumsal Müşteri", kurumsal.RolGetir());
        Assert.AreEqual(0.15m, kurumsal.IndirimOraniGetir());
        StringAssert.Contains(kurumsal.GorunenAdGetir(), "Anadolu Kahve");
    }

    [TestMethod]
    public void Kapsulleme_GecersizMusteriBilgilerindeDogrulamaExceptionFirlatmali()
    {
        var hataliMusteri = new BireyselMusteri
        {
            Ad = "A",
            Soyad = "",
            Telefon = "123",
            Eposta = "gecersiz-eposta",
            Adres = "kısa",
            TcKimlikNo = "01234"
        };

        var ex = Assert.ThrowsException<DogrulamaException>(() => hataliMusteri.Dogrula());
        Assert.IsTrue(ex.Hatalar.Count >= 4);
    }

    [TestMethod]
    public void FiltreParca_YetersizStokCikisindaYetersizStokExceptionFirlatmali()
    {
        var parca = new FiltreParca
        {
            ParcaKodu = "FLT-TEST",
            ParcaAdi = "75 GPD Membran",
            StokAdedi = 3,
            KritikStokEsigi = 5,
            BirimFiyat = 750m
        };

        Assert.IsTrue(parca.KritikStokSeviyesindeMi);
        Assert.ThrowsException<YetersizStokException>(() => parca.StokDus(4));

        parca.StokEkle(5);
        Assert.AreEqual(8, parca.StokAdedi);
        Assert.IsFalse(parca.KritikStokSeviyesindeMi);
    }

    [TestMethod]
    public void MusteriCihazi_BakimTamamlandigindaSonrakiTarihVeTdsGuncellenmeli()
    {
        var cihaz = new MusteriCihazi
        {
            MusteriId = 1,
            CihazModeliId = 1,
            SeriNo = "TST-001",
            KurulumTarihi = DateTime.Today.AddMonths(-8),
            SonrakiBakimTarihi = DateTime.Today.AddDays(-20),
            SonGirisTdsPpm = 400,
            SonCikisTdsPpm = 95
        };

        Assert.IsTrue(cihaz.BakimiGeciktiMi());

        cihaz.BakimTamamlandiOlarakGuncelle(DateTime.Today, 6, 320, 18);

        Assert.IsFalse(cihaz.BakimiGeciktiMi());
        Assert.AreEqual(DateTime.Today.AddMonths(6), cihaz.SonrakiBakimTarihi);
        Assert.AreEqual(18, cihaz.SonCikisTdsPpm);
    }
}
