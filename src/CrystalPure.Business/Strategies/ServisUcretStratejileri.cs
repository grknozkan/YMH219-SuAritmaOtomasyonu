using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Business.Strategies;

/// <summary>
/// Garanti süresi devam eden cihazların arıza onarımlarında işçiliği ücretsiz yapan strateji.
/// </summary>
public class GarantiKapsamiUcretStratejisi : IServisUcretStratejisi
{
    public string StratejiAdi => "Garanti Kapsamı (İşçilik Ücretsiz)";

    public bool UygunMu(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis)
    {
        return servis.IslemTuru == ServisIslemTuru.ArizaOnarim && cihaz.GarantiDevamEdiyorMu(servis.PlanlananTarih);
    }

    public ServisUcretHesapDto Hesapla(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis, decimal hamIscilik, decimal hamParcaToplami)
    {
        var indirimOrani = musteri.IndirimOraniGetir();
        var parcaIndirimi = Math.Round(hamParcaToplami * indirimOrani, 2);
        var netToplam = Math.Max(0, hamParcaToplami - parcaIndirimi);

        return new ServisUcretHesapDto
        {
            StratejiAdi = StratejiAdi,
            HamIscilik = hamIscilik,
            HamParcaToplami = hamParcaToplami,
            UygulananIscilik = 0m,
            IndirimTutari = parcaIndirimi,
            NetToplam = netToplam,
            Aciklama = $"Garanti ({cihaz.GarantiBitisTarihi:dd.MM.yyyy}'e kadar) aktif olduğu için {hamIscilik:N2} TL işçilik ücretsizdir."
        };
    }
}

/// <summary>
/// Kurumsal müşteriler için sözleşme indirim oranını işçilik + parça toplamına uygulayan strateji.
/// </summary>
public class KurumsalSozlesmeUcretStratejisi : IServisUcretStratejisi
{
    public string StratejiAdi => "Kurumsal Sözleşme Tarifesi";

    public bool UygunMu(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis)
    {
        return musteri is KurumsalMusteri;
    }

    public ServisUcretHesapDto Hesapla(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis, decimal hamIscilik, decimal hamParcaToplami)
    {
        var oran = musteri.IndirimOraniGetir(); // Polymorphic çağrı
        var araToplam = hamIscilik + hamParcaToplami;
        var indirim = Math.Round(araToplam * oran, 2);

        return new ServisUcretHesapDto
        {
            StratejiAdi = StratejiAdi,
            HamIscilik = hamIscilik,
            HamParcaToplami = hamParcaToplami,
            UygulananIscilik = hamIscilik,
            IndirimTutari = indirim,
            NetToplam = Math.Max(0, araToplam - indirim),
            Aciklama = $"Kurumsal sözleşme kapsamında %{oran * 100:N0} ({indirim:N2} TL) indirim uygulandı."
        };
    }
}

/// <summary>
/// Standart bireysel servis tarifesi (sadakat üyeliği varsa polimorfik indirim uygular).
/// </summary>
public class StandartUcretStratejisi : IServisUcretStratejisi
{
    public string StratejiAdi => "Standart Tarife";

    public bool UygunMu(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis) => true;

    public ServisUcretHesapDto Hesapla(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis, decimal hamIscilik, decimal hamParcaToplami)
    {
        var oran = musteri.IndirimOraniGetir(); // BireyselMusteri.SadakatUyesiMi -> %5 veya %0
        var araToplam = hamIscilik + hamParcaToplami;
        var indirim = Math.Round(araToplam * oran, 2);
        var ad = oran > 0 ? $"{StratejiAdi} (Sadakat %{oran * 100:N0})" : StratejiAdi;

        return new ServisUcretHesapDto
        {
            StratejiAdi = ad,
            HamIscilik = hamIscilik,
            HamParcaToplami = hamParcaToplami,
            UygulananIscilik = hamIscilik,
            IndirimTutari = indirim,
            NetToplam = Math.Max(0, araToplam - indirim),
            Aciklama = oran > 0
                ? $"Sadakat programı kapsamında %{oran * 100:N0} ({indirim:N2} TL) indirim uygulandı."
                : "Standart servis tarifesi uygulandı."
        };
    }
}

/// <summary>
/// Uygun ücretlendirme stratejisini çalışma zamanında seçen koordinatör sınıf.
/// </summary>
public class ServisUcretHesaplayici
{
    private readonly List<IServisUcretStratejisi> _stratejiler;

    public ServisUcretHesaplayici()
    {
        _stratejiler = new List<IServisUcretStratejisi>
        {
            new GarantiKapsamiUcretStratejisi(),
            new KurumsalSozlesmeUcretStratejisi(),
            new StandartUcretStratejisi()
        };
    }

    public ServisUcretHesapDto Hesapla(Musteri musteri, MusteriCihazi cihaz, ServisKaydi servis, decimal hamIscilik, decimal hamParcaToplami)
    {
        var secilen = _stratejiler.First(s => s.UygunMu(musteri, cihaz, servis));
        return secilen.Hesapla(musteri, cihaz, servis, hamIscilik, hamParcaToplami);
    }
}
