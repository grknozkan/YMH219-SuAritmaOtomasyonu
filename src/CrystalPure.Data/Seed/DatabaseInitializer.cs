using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Data.Context;

namespace CrystalPure.Data.Seed;

/// <summary>
/// Veritabanını ilk açılışta oluşturur ve gerçekçi örnek su arıtma servis verileriyle doldurur.
/// </summary>
public static class DatabaseInitializer
{
    public static void BaslatVeTohumla(CrystalPureDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Musteriler.Any())
            return;

        var bugun = DateTime.Today;

        // 1. Teknisyenler
        var teknisyenler = new List<Teknisyen>
        {
            new()
            {
                SicilNo = "TEK-101",
                Ad = "Mehmet",
                Soyad = "Kaya",
                Telefon = "0532 410 11 22",
                Eposta = "mehmet.kaya@crystalpure.com",
                Adres = "Çankaya Servis Merkezi",
                Il = "Ankara",
                Ilce = "Çankaya",
                UzmanlikAlani = "Evsel RO & Alkali Sistemler",
                Bolge = "Çankaya / Yenimahalle",
                SaatlikUcret = 500m,
                IseGirisTarihi = bugun.AddYears(-4)
            },
            new()
            {
                SicilNo = "TEK-102",
                Ad = "Emre",
                Soyad = "Demir",
                Telefon = "0533 520 33 44",
                Eposta = "emre.demir@crystalpure.com",
                Adres = "Ostim Teknik Ofis",
                Il = "Ankara",
                Ilce = "Yenimahalle",
                UzmanlikAlani = "Endüstriyel Arıtma & Su Yumuşatma",
                Bolge = "Ostim / Etimesgut / Sincan",
                SaatlikUcret = 650m,
                IseGirisTarihi = bugun.AddYears(-3)
            },
            new()
            {
                SicilNo = "TEK-103",
                Ad = "Selin",
                Soyad = "Aydın",
                Telefon = "0542 630 55 66",
                Eposta = "selin.aydin@crystalpure.com",
                Adres = "Keçiören Saha Birimi",
                Il = "Ankara",
                Ilce = "Keçiören",
                UzmanlikAlani = "Periyodik Bakım & Su Kalite Analizi",
                Bolge = "Keçiören / Mamak / Altındağ",
                SaatlikUcret = 480m,
                IseGirisTarihi = bugun.AddYears(-2)
            }
        };
        context.Teknisyenler.AddRange(teknisyenler);

        // 2. Cihaz Modelleri
        var modeller = new List<CihazModeli>
        {
            new()
            {
                Marka = "CrystalPure",
                ModelAdi = "Pro 5000 RO",
                Kategori = CihazKategorisi.TezgahAltiRO,
                AsamaSayisi = 5,
                FiltreDegisimPeriyoduAy = 6,
                GarantiSuresiAy = 24,
                SatisFiyati = 8900m,
                Aciklama = "Kompakt kapalı kasa 5 aşamalı ters ozmoz tezgah altı su arıtma sistemi."
            },
            new()
            {
                Marka = "CrystalPure",
                ModelAdi = "Alkali Mineral 7S",
                Kategori = CihazKategorisi.AlkaliMineral,
                AsamaSayisi = 7,
                FiltreDegisimPeriyoduAy = 6,
                GarantiSuresiAy = 36,
                SatisFiyati = 12450m,
                Aciklama = "pH 8.5+ alkali ve mineral destekli 7 aşamalı pompa destekli evsel arıtma."
            },
            new()
            {
                Marka = "HydroTech",
                ModelAdi = "SmartFlow Countertop",
                Kategori = CihazKategorisi.TezgahUstuRO,
                AsamaSayisi = 4,
                FiltreDegisimPeriyoduAy = 6,
                GarantiSuresiAy = 24,
                SatisFiyati = 10900m,
                Aciklama = "Dijital TDS ekranlı tezgah üstü hızlı filtre değişimli akıllı arıtma."
            },
            new()
            {
                Marka = "WaterMax",
                ModelAdi = "IndusRO-500 GPD",
                Kategori = CihazKategorisi.EndustriyelSistem,
                AsamaSayisi = 6,
                FiltreDegisimPeriyoduAy = 4,
                GarantiSuresiAy = 24,
                SatisFiyati = 34500m,
                Aciklama = "Kafe, restoran ve ofisler için yüksek debili 500 GPD endüstriyel RO sistemi."
            },
            new()
            {
                Marka = "SoftLine",
                ModelAdi = "Tandem Soft 30L",
                Kategori = CihazKategorisi.SuYumusatma,
                AsamaSayisi = 3,
                FiltreDegisimPeriyoduAy = 12,
                GarantiSuresiAy = 36,
                SatisFiyati = 28900m,
                Aciklama = "Bina girişi reçineli tam otomatik kireç önleyici su yumuşatma sistemi."
            },
            new()
            {
                Marka = "BreezeAqua",
                ModelAdi = "OfficeCool RO Sebil",
                Kategori = CihazKategorisi.SebilEntegre,
                AsamaSayisi = 5,
                FiltreDegisimPeriyoduAy = 6,
                GarantiSuresiAy = 24,
                SatisFiyati = 18750m,
                Aciklama = "Sıcak/soğuk arıtmalı ofis tipi paslanmaz tanklı su sebili."
            }
        };
        context.CihazModelleri.AddRange(modeller);

        // 3. Filtre ve Yedek Parça Envanteri
        var parcalar = new List<FiltreParca>
        {
            new() { ParcaKodu = "FLT-SED-05", ParcaAdi = "5 Mikron Sediment Ön Filtre", Kategori = "Ön Filtre", StokAdedi = 42, KritikStokEsigi = 10, BirimFiyat = 180m, OmurAy = 6, Tedarikci = "CrystalSupply" },
            new() { ParcaKodu = "FLT-GAC-01", ParcaAdi = "GAC Granül Aktif Karbon Filtre", Kategori = "Ön Filtre", StokAdedi = 36, KritikStokEsigi = 10, BirimFiyat = 220m, OmurAy = 6, Tedarikci = "CrystalSupply" },
            new() { ParcaKodu = "FLT-CTO-01", ParcaAdi = "CTO Blok Karbon Filtre", Kategori = "Ön Filtre", StokAdedi = 30, KritikStokEsigi = 10, BirimFiyat = 240m, OmurAy = 6, Tedarikci = "CrystalSupply" },
            new() { ParcaKodu = "FLT-MEM-75", ParcaAdi = "75 GPD Vontron RO Membran", Kategori = "Membran", StokAdedi = 4, KritikStokEsigi = 6, BirimFiyat = 780m, OmurAy = 24, Tedarikci = "MembranPro" },
            new() { ParcaKodu = "FLT-MEM-500", ParcaAdi = "500 GPD Endüstriyel RO Membran", Kategori = "Membran", StokAdedi = 2, KritikStokEsigi = 4, BirimFiyat = 2650m, OmurAy = 18, Tedarikci = "MembranPro" },
            new() { ParcaKodu = "FLT-PST-01", ParcaAdi = "Hindistan Cevizi Bazlı Post Karbon", Kategori = "Son Filtre", StokAdedi = 25, KritikStokEsigi = 8, BirimFiyat = 260m, OmurAy = 12, Tedarikci = "CrystalSupply" },
            new() { ParcaKodu = "FLT-ALK-01", ParcaAdi = "Alkali + 5 Mineral Zenginleştirici", Kategori = "Mineral Filtre", StokAdedi = 18, KritikStokEsigi = 6, BirimFiyat = 390m, OmurAy = 12, Tedarikci = "BioMineral" },
            new() { ParcaKodu = "YDK-PMP-24", ParcaAdi = "24V Sessiz Basınç Pompası", Kategori = "Yedek Parça", StokAdedi = 3, KritikStokEsigi = 5, BirimFiyat = 1450m, OmurAy = 48, Tedarikci = "HydroParts" },
            new() { ParcaKodu = "YDK-TNK-12", ParcaAdi = "12 Litre NSF Metal Basınç Tankı", Kategori = "Yedek Parça", StokAdedi = 9, KritikStokEsigi = 4, BirimFiyat = 1650m, OmurAy = 60, Tedarikci = "HydroParts" },
            new() { ParcaKodu = "YDK-VAL-04", ParcaAdi = "4 Yollu Shut-Off Valf & Alçak Basınç Switch", Kategori = "Yedek Parça", StokAdedi = 15, KritikStokEsigi = 5, BirimFiyat = 320m, OmurAy = 36, Tedarikci = "HydroParts" }
        };
        context.FiltreParcalar.AddRange(parcalar);

        // 4. Müşteriler (Bireysel & Kurumsal TPH Polimorfizm)
        var musteriler = new List<Musteri>
        {
            new BireyselMusteri
            {
                MusteriKodu = "MUS-1001", Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "0532 111 22 33",
                Eposta = "ahmet.yilmaz@example.com", Adres = "Tunalı Hilmi Cad. No:45 D:8", Il = "Ankara", Ilce = "Çankaya",
                TcKimlikNo = "12345678901", SadakatUyesiMi = true, HaneKisiSayisi = 4, KayitTarihi = bugun.AddMonths(-18),
                Notlar = "Hafta içi 18:00 sonrası randevu tercih ediyor."
            },
            new BireyselMusteri
            {
                MusteriKodu = "MUS-1002", Ad = "Zeynep", Soyad = "Karahan", Telefon = "0533 222 33 44",
                Eposta = "zeynep.karahan@example.com", Adres = "Batıkent Meydan Sok. No:12 D:4", Il = "Ankara", Ilce = "Yenimahalle",
                TcKimlikNo = "23456789012", SadakatUyesiMi = false, HaneKisiSayisi = 5, KayitTarihi = bugun.AddMonths(-14),
                Notlar = "Şebeke suyu oldukça sert, kireç şikayeti vardı."
            },
            new BireyselMusteri
            {
                MusteriKodu = "MUS-1003", Ad = "Murat", Soyad = "Öztürk", Telefon = "0542 333 44 55",
                Eposta = "murat.ozturk@example.com", Adres = "Eryaman 3. Etap B Blok D:11", Il = "Ankara", Ilce = "Etimesgut",
                TcKimlikNo = "34567890123", SadakatUyesiMi = true, HaneKisiSayisi = 3, KayitTarihi = bugun.AddMonths(-9),
                Notlar = "SMS ile bakım hatırlatması istiyor."
            },
            new BireyselMusteri
            {
                MusteriKodu = "MUS-1004", Ad = "Elif", Soyad = "Şahin", Telefon = "0505 444 55 66",
                Eposta = "elif.sahin@example.com", Adres = "Etlik Aşağı Eğlence Mah. 142. Sk No:7", Il = "Ankara", Ilce = "Keçiören",
                TcKimlikNo = "45678901234", SadakatUyesiMi = false, HaneKisiSayisi = 6, KayitTarihi = bugun.AddMonths(-22),
                Notlar = "Kalabalık aile, filtre ömrü normalden hızlı doluyor."
            },
            new BireyselMusteri
            {
                MusteriKodu = "MUS-1005", Ad = "Caner", Soyad = "Arslan", Telefon = "0535 555 66 77",
                Eposta = "caner.arslan@example.com", Adres = "Ümitköy Galeria Karşısı No:28 D:2", Il = "Ankara", Ilce = "Çankaya",
                TcKimlikNo = "56789012345", SadakatUyesiMi = true, HaneKisiSayisi = 2, KayitTarihi = bugun.AddMonths(-5),
                Notlar = "Yeni kurulum yapıldı, 6 aylık ilk bakım yaklaşıyor."
            },
            new KurumsalMusteri
            {
                MusteriKodu = "KUR-2001", FirmaAdi = "Anadolu Kahve & Roastery", VergiNo = "1234567890", VergiDairesi = "Çankaya V.D.",
                SozlesmeIndirimOrani = 0.15m, Ad = "Burak", Soyad = "Tekin", Telefon = "0312 420 10 20",
                Eposta = "operasyon@anadolukahve.com", Adres = "Bahçelievler 7. Cad. No:84", Il = "Ankara", Ilce = "Çankaya",
                HaneKisiSayisi = 65, KayitTarihi = bugun.AddMonths(-20),
                Notlar = "Espresso makineleri için düşük TDS (<45 ppm) kritik öneme sahip."
            },
            new KurumsalMusteri
            {
                MusteriKodu = "KUR-2002", FirmaAdi = "Bilkent Teknoloji Ofisleri A.Ş.", VergiNo = "2345678901", VergiDairesi = "Maltepe V.D.",
                SozlesmeIndirimOrani = 0.12m, Ad = "Derya", Soyad = "Yalçın", Telefon = "0312 266 40 50",
                Eposta = "idari@bilkenttek.com", Adres = "Cyberpark B Blok Kat:3", Il = "Ankara", Ilce = "Çankaya",
                HaneKisiSayisi = 45, KayitTarihi = bugun.AddMonths(-11),
                Notlar = "Aylık faturalı kurumsal bakım sözleşmesi mevcut."
            },
            new KurumsalMusteri
            {
                MusteriKodu = "KUR-2003", FirmaAdi = "Lezzet Sofrası Restoran Ltd.", VergiNo = "3456789012", VergiDairesi = "Ostim V.D.",
                SozlesmeIndirimOrani = 0.10m, Ad = "Hakan", Soyad = "Polat", Telefon = "0312 385 70 80",
                Eposta = "mutfak@lezzetsofrasi.com", Adres = "Ostim 100. Yıl Bulvarı No:52", Il = "Ankara", Ilce = "Yenimahalle",
                HaneKisiSayisi = 90, KayitTarihi = bugun.AddMonths(-16),
                Notlar = "Bulaşık ve mutfak hattında yüksek su tüketimi var."
            }
        };
        context.Musteriler.AddRange(musteriler);
        context.SaveChanges();

        // 5. Müşteri Cihazları (Farklı bakım gecikme ve TDS senaryoları)
        var cihazlar = new List<MusteriCihazi>
        {
            new() { MusteriId = musteriler[0].Id, CihazModeliId = modeller[1].Id, SeriNo = "AQP-2025-001", KurulumTarihi = bugun.AddMonths(-18), SonBakimTarihi = bugun.AddDays(-195), SonrakiBakimTarihi = bugun.AddDays(-15), GarantiBitisTarihi = bugun.AddMonths(18), Durum = CihazDurumu.BakimGerekli, KurulumAdresi = musteriler[0].Adres, SonGirisTdsPpm = 310, SonCikisTdsPpm = 58 },
            new() { MusteriId = musteriler[1].Id, CihazModeliId = modeller[0].Id, SeriNo = "AQP-2025-002", KurulumTarihi = bugun.AddMonths(-14), SonBakimTarihi = bugun.AddDays(-235), SonrakiBakimTarihi = bugun.AddDays(-55), GarantiBitisTarihi = bugun.AddMonths(10), Durum = CihazDurumu.BakimGerekli, KurulumAdresi = musteriler[1].Adres, SonGirisTdsPpm = 440, SonCikisTdsPpm = 94 },
            new() { MusteriId = musteriler[2].Id, CihazModeliId = modeller[2].Id, SeriNo = "HYD-2026-003", KurulumTarihi = bugun.AddMonths(-9), SonBakimTarihi = bugun.AddDays(-110), SonrakiBakimTarihi = bugun.AddDays(70), GarantiBitisTarihi = bugun.AddMonths(15), Durum = CihazDurumu.Aktif, KurulumAdresi = musteriler[2].Adres, SonGirisTdsPpm = 245, SonCikisTdsPpm = 21 },
            new() { MusteriId = musteriler[3].Id, CihazModeliId = modeller[0].Id, SeriNo = "AQP-2024-004", KurulumTarihi = bugun.AddMonths(-22), SonBakimTarihi = bugun.AddDays(-250), SonrakiBakimTarihi = bugun.AddDays(-70), GarantiBitisTarihi = bugun.AddMonths(2), Durum = CihazDurumu.Arizali, KurulumAdresi = musteriler[3].Adres, SonGirisTdsPpm = 390, SonCikisTdsPpm = 112 },
            new() { MusteriId = musteriler[4].Id, CihazModeliId = modeller[1].Id, SeriNo = "AQP-2026-005", KurulumTarihi = bugun.AddMonths(-5), SonBakimTarihi = bugun.AddMonths(-5), SonrakiBakimTarihi = bugun.AddDays(18), GarantiBitisTarihi = bugun.AddMonths(31), Durum = CihazDurumu.Aktif, KurulumAdresi = musteriler[4].Adres, SonGirisTdsPpm = 265, SonCikisTdsPpm = 26 },
            new() { MusteriId = musteriler[5].Id, CihazModeliId = modeller[3].Id, SeriNo = "WMX-2025-101", KurulumTarihi = bugun.AddMonths(-20), SonBakimTarihi = bugun.AddDays(-135), SonrakiBakimTarihi = bugun.AddDays(-15), GarantiBitisTarihi = bugun.AddMonths(4), Durum = CihazDurumu.BakimGerekli, KurulumAdresi = musteriler[5].Adres, SonGirisTdsPpm = 355, SonCikisTdsPpm = 64 },
            new() { MusteriId = musteriler[6].Id, CihazModeliId = modeller[5].Id, SeriNo = "BRZ-2026-201", KurulumTarihi = bugun.AddMonths(-11), SonBakimTarihi = bugun.AddDays(-45), SonrakiBakimTarihi = bugun.AddDays(135), GarantiBitisTarihi = bugun.AddMonths(13), Durum = CihazDurumu.Aktif, KurulumAdresi = musteriler[6].Adres, SonGirisTdsPpm = 220, SonCikisTdsPpm = 19 },
            new() { MusteriId = musteriler[7].Id, CihazModeliId = modeller[4].Id, SeriNo = "SFT-2025-301", KurulumTarihi = bugun.AddMonths(-16), SonBakimTarihi = bugun.AddDays(-170), SonrakiBakimTarihi = bugun.AddDays(10), GarantiBitisTarihi = bugun.AddMonths(20), Durum = CihazDurumu.Aktif, KurulumAdresi = musteriler[7].Adres, SonGirisTdsPpm = 480, SonCikisTdsPpm = 72 }
        };
        context.MusteriCihazlari.AddRange(cihazlar);
        context.SaveChanges();

        // 6. Geçmiş ve Aktif Servis Kayıtları (Son 5 ay grafik + açık iş emirleri için)
        var servisler = new List<ServisKaydi>
        {
            OlusturSeedServis("SRV-2026-0001", cihazlar[0].Id, teknisyenler[0].Id, ServisIslemTuru.FiltreDegisimi, ServisDurumu.Tamamlandi,
                bugun.AddMonths(-4), bugun.AddMonths(-4), "6 aylık periyodik filtre değişimi", "Ön 3'lü filtre seti ve alkali mineral yenilendi.",
                305, 19, 500m, 1030m, 76.5m, "Standart Tarife (Sadakat %5)", 5),
            OlusturSeedServis("SRV-2026-0002", cihazlar[5].Id, teknisyenler[1].Id, ServisIslemTuru.PeriyodikBakim, ServisDurumu.Tamamlandi,
                bugun.AddMonths(-3), bugun.AddMonths(-3), "Kafe endüstriyel sistem bakım ve TDS kalibrasyonu", "500 GPD membran ve ön filtreler değişti, pompa basıncı ayarlandı.",
                350, 24, 950m, 3290m, 636m, "Kurumsal Sözleşme Tarifesi", 5),
            OlusturSeedServis("SRV-2026-0003", cihazlar[2].Id, teknisyenler[2].Id, ServisIslemTuru.PeriyodikBakim, ServisDurumu.Tamamlandi,
                bugun.AddMonths(-2), bugun.AddMonths(-2), "Periyodik bakım ve su tadı kontrolü", "Sediment, GAC ve post karbon değiştirildi.",
                245, 21, 480m, 660m, 57m, "Standart Tarife (Sadakat %5)", 4),
            OlusturSeedServis("SRV-2026-0004", cihazlar[6].Id, teknisyenler[0].Id, ServisIslemTuru.FiltreDegisimi, ServisDurumu.Tamamlandi,
                bugun.AddMonths(-1), bugun.AddMonths(-1), "Ofis sebili hijyen ve filtre bakımı", "Tank dezenfeksiyonu yapıldı, 3'lü ön set değiştirildi.",
                220, 19, 600m, 640m, 148.8m, "Kurumsal Sözleşme Tarifesi", 5),
            OlusturSeedServis("SRV-2026-0005", cihazlar[4].Id, teknisyenler[2].Id, ServisIslemTuru.SuKaliteAnalizi, ServisDurumu.Tamamlandi,
                bugun.AddDays(-12), bugun.AddDays(-12), "Müşteri talebi ile su sertliği ve pH testi", "pH 8.4, çıkış TDS 26 ppm ölçüldü; filtreler sağlıklı.",
                265, 26, 350m, 0m, 17.5m, "Standart Tarife (Sadakat %5)", 5),
            OlusturSeedServis("SRV-2026-0006", cihazlar[3].Id, teknisyenler[1].Id, ServisIslemTuru.ArizaOnarim, ServisDurumu.DevamEdiyor,
                bugun, null, "Cihaz su üretmiyor, pompa çok sesli çalışıyor ve çıkış TDS 112 ppm.", "Saha teknisyeni pompa ve membran kontrolünde.",
                390, 112, 0m, 2230m, 0m, "Garanti Kapsamı (İşçilik Ücretsiz)", null),
            OlusturSeedServis("SRV-2026-0007", cihazlar[1].Id, teknisyenler[0].Id, ServisIslemTuru.FiltreDegisimi, ServisDurumu.Planlandi,
                bugun.AddDays(2), null, "Bakım süresi 55 gün gecikti, tam filtre seti değişimi planlandı.", "",
                440, 94, 500m, 1680m, 0m, "Standart Tarife", null),
            OlusturSeedServis("SRV-2026-0008", cihazlar[5].Id, teknisyenler[1].Id, ServisIslemTuru.PeriyodikBakim, ServisDurumu.Planlandi,
                bugun.AddDays(4), null, "Anadolu Kahve 4 aylık endüstriyel bakım randevusu.", "",
                355, 64, 900m, 2650m, 532.5m, "Kurumsal Sözleşme Tarifesi", null)
        };
        context.ServisKayitlari.AddRange(servisler);
        context.SaveChanges();

        // 7. Servis Parça Kullanımları
        var parcaKullanimlari = new List<ServisParcaKullanimi>
        {
            new() { ServisKaydiId = servisler[0].Id, FiltreParcaId = parcalar[0].Id, Adet = 1, BirimFiyat = parcalar[0].BirimFiyat },
            new() { ServisKaydiId = servisler[0].Id, FiltreParcaId = parcalar[1].Id, Adet = 1, BirimFiyat = parcalar[1].BirimFiyat },
            new() { ServisKaydiId = servisler[0].Id, FiltreParcaId = parcalar[2].Id, Adet = 1, BirimFiyat = parcalar[2].BirimFiyat },
            new() { ServisKaydiId = servisler[0].Id, FiltreParcaId = parcalar[6].Id, Adet = 1, BirimFiyat = parcalar[6].BirimFiyat },

            new() { ServisKaydiId = servisler[1].Id, FiltreParcaId = parcalar[4].Id, Adet = 1, BirimFiyat = parcalar[4].BirimFiyat },
            new() { ServisKaydiId = servisler[1].Id, FiltreParcaId = parcalar[0].Id, Adet = 1, BirimFiyat = parcalar[0].BirimFiyat },
            new() { ServisKaydiId = servisler[1].Id, FiltreParcaId = parcalar[1].Id, Adet = 1, BirimFiyat = parcalar[1].BirimFiyat },
            new() { ServisKaydiId = servisler[1].Id, FiltreParcaId = parcalar[2].Id, Adet = 1, BirimFiyat = parcalar[2].BirimFiyat },

            new() { ServisKaydiId = servisler[2].Id, FiltreParcaId = parcalar[0].Id, Adet = 1, BirimFiyat = parcalar[0].BirimFiyat },
            new() { ServisKaydiId = servisler[2].Id, FiltreParcaId = parcalar[1].Id, Adet = 1, BirimFiyat = parcalar[1].BirimFiyat },
            new() { ServisKaydiId = servisler[2].Id, FiltreParcaId = parcalar[5].Id, Adet = 1, BirimFiyat = parcalar[5].BirimFiyat },

            new() { ServisKaydiId = servisler[3].Id, FiltreParcaId = parcalar[0].Id, Adet = 1, BirimFiyat = parcalar[0].BirimFiyat },
            new() { ServisKaydiId = servisler[3].Id, FiltreParcaId = parcalar[1].Id, Adet = 1, BirimFiyat = parcalar[1].BirimFiyat },
            new() { ServisKaydiId = servisler[3].Id, FiltreParcaId = parcalar[2].Id, Adet = 1, BirimFiyat = parcalar[2].BirimFiyat },

            new() { ServisKaydiId = servisler[5].Id, FiltreParcaId = parcalar[7].Id, Adet = 1, BirimFiyat = parcalar[7].BirimFiyat },
            new() { ServisKaydiId = servisler[5].Id, FiltreParcaId = parcalar[3].Id, Adet = 1, BirimFiyat = parcalar[3].BirimFiyat }
        };
        context.ServisParcaKullanimlari.AddRange(parcaKullanimlari);

        // 8. Ödeme Kayıtları
        var odemeler = new List<OdemeKaydi>
        {
            new() { ServisKaydiId = servisler[0].Id, OdemeTarihi = servisler[0].TamamlanmaTarihi!.Value, Tutar = servisler[0].ToplamTutar, OdemeYontemi = OdemeYontemi.KrediKarti, MakbuzNo = "MKB-2026-001", Aciklama = "Tam tahsilat" },
            new() { ServisKaydiId = servisler[1].Id, OdemeTarihi = servisler[1].TamamlanmaTarihi!.Value, Tutar = servisler[1].ToplamTutar, OdemeYontemi = OdemeYontemi.HavaleEft, MakbuzNo = "MKB-2026-002", Aciklama = "Kurumsal havale" },
            new() { ServisKaydiId = servisler[2].Id, OdemeTarihi = servisler[2].TamamlanmaTarihi!.Value, Tutar = servisler[2].ToplamTutar, OdemeYontemi = OdemeYontemi.Nakit, MakbuzNo = "MKB-2026-003", Aciklama = "Nakit tahsilat" },
            new() { ServisKaydiId = servisler[3].Id, OdemeTarihi = servisler[3].TamamlanmaTarihi!.Value, Tutar = 800m, OdemeYontemi = OdemeYontemi.HavaleEft, MakbuzNo = "MKB-2026-004", Aciklama = "Kısmi ödeme (kalan cari hesap)" },
            new() { ServisKaydiId = servisler[4].Id, OdemeTarihi = servisler[4].TamamlanmaTarihi!.Value, Tutar = servisler[4].ToplamTutar, OdemeYontemi = OdemeYontemi.KrediKarti, MakbuzNo = "MKB-2026-005", Aciklama = "Analiz ücreti tahsil edildi" }
        };
        context.OdemeKayitlari.AddRange(odemeler);
        context.SaveChanges();
    }

    private static ServisKaydi OlusturSeedServis(
        string servisNo,
        int musteriCihaziId,
        int teknisyenId,
        ServisIslemTuru islemTuru,
        ServisDurumu durum,
        DateTime planlananTarih,
        DateTime? tamamlanmaTarihi,
        string sikayet,
        string yapilanIslem,
        int girisTds,
        int cikisTds,
        decimal iscilik,
        decimal parcaToplami,
        decimal indirim,
        string strateji,
        int? memnuniyet)
    {
        return new ServisKaydi
        {
            ServisNo = servisNo,
            MusteriCihaziId = musteriCihaziId,
            TeknisyenId = teknisyenId,
            IslemTuru = islemTuru,
            Durum = durum,
            PlanlananTarih = planlananTarih,
            TamamlanmaTarihi = tamamlanmaTarihi,
            SikayetAciklama = sikayet,
            YapilanIslemOzeti = yapilanIslem,
            GirisTdsPpm = girisTds,
            CikisTdsPpm = cikisTds,
            IscilikUcreti = iscilik,
            ParcaToplamTutari = parcaToplami,
            IndirimTutari = indirim,
            ToplamTutar = Math.Max(0, iscilik + parcaToplami - indirim),
            UygulananFiyatStratejisi = strateji,
            MemnuniyetPuani = memnuniyet
        };
    }
}
