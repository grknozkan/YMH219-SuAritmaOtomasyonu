using System.Globalization;
using CrystalPure.Core.DTOs;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.Services;

/// <summary>
/// Yönetici özet ekranı (Dashboard) KPI metriklerini ve grafik serilerini hesaplar.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public DashboardOzetDto OzetBilgileriGetir()
    {
        var bugun = DateTime.Today;
        var ayBaslangic = new DateTime(bugun.Year, bugun.Month, 1);

        var musteriler = _unitOfWork.Musteriler.TumunuGetir(true);
        var cihazlar = _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.CihazModeli)
            .Where(c => c.AktifMi)
            .ToList();
        var servisler = _unitOfWork.ServisKayitlari.Sorgulanabilir()
            .Include(s => s.Odemeler)
            .Where(s => s.AktifMi)
            .ToList();
        var odemeler = _unitOfWork.OdemeKayitlari.TumunuGetir(true);
        var parcalar = _unitOfWork.FiltreParcalar.TumunuGetir(true);

        var dto = new DashboardOzetDto
        {
            ToplamMusteriSayisi = musteriler.Count,
            BireyselMusteriSayisi = musteriler.Count(m => m.MusteriTuru == MusteriTuru.Bireysel),
            KurumsalMusteriSayisi = musteriler.Count(m => m.MusteriTuru == MusteriTuru.Kurumsal),
            AktifCihazSayisi = cihazlar.Count(c => c.Durum != CihazDurumu.Pasif),
            BakimiGecikenCihazSayisi = cihazlar.Count(c => c.Durum != CihazDurumu.Pasif && c.SonrakiBakimTarihi.Date < bugun),
            YaklasanBakimSayisi = cihazlar.Count(c => c.Durum != CihazDurumu.Pasif &&
                                                      c.SonrakiBakimTarihi.Date >= bugun &&
                                                      c.SonrakiBakimTarihi.Date <= bugun.AddDays(30)),
            AcikServisSayisi = servisler.Count(s => s.Durum is ServisDurumu.Planlandi or ServisDurumu.DevamEdiyor),
            BuAyTamamlananServisSayisi = servisler.Count(s => s.Durum == ServisDurumu.Tamamlandi &&
                                                              s.TamamlanmaTarihi.HasValue &&
                                                              s.TamamlanmaTarihi.Value >= ayBaslangic),
            KritikStokParcaSayisi = parcalar.Count(p => p.KritikStokSeviyesindeMi),
            BuAyToplamGelir = servisler
                .Where(s => s.Durum == ServisDurumu.Tamamlandi && s.TamamlanmaTarihi >= ayBaslangic)
                .Sum(s => s.ToplamTutar),
            ToplamTahsilat = odemeler.Sum(o => o.Tutar),
            BekleyenAlacak = servisler
                .Where(s => s.Durum != ServisDurumu.IptalEdildi)
                .Sum(s => s.KalanBorc),
            OrtalamaCikisTds = cihazlar.Count > 0 ? Math.Round(cihazlar.Average(c => c.SonCikisTdsPpm), 1) : 0
        };

        // Son 6 aylık gelir dağılımı (ChartControl bar/spline serisi için)
        var kultur = new CultureInfo("tr-TR");
        for (int i = 5; i >= 0; i--)
        {
            var ay = ayBaslangic.AddMonths(-i);
            var sonrakiAy = ay.AddMonths(1);
            var etiket = ay.ToString("MMM yyyy", kultur);
            var aylikTutar = servisler
                .Where(s => s.Durum != ServisDurumu.IptalEdildi &&
                            (s.TamamlanmaTarihi ?? s.PlanlananTarih) >= ay &&
                            (s.TamamlanmaTarihi ?? s.PlanlananTarih) < sonrakiAy)
                .Sum(s => s.ToplamTutar);
            dto.AylikGelirler[etiket] = aylikTutar;
        }

        // Cihaz kategorisi dağılımı (Pie chart için)
        foreach (var grup in cihazlar.GroupBy(c => c.CihazModeli?.Kategori.ToString() ?? "Diğer"))
        {
            dto.CihazKategoriDagilimi[KategoriEtiketGetir(grup.Key)] = grup.Count();
        }

        // Servis durum dağılımı
        foreach (ServisDurumu durum in Enum.GetValues<ServisDurumu>())
        {
            dto.ServisDurumDagilimi[durum] = servisler.Count(s => s.Durum == durum);
        }

        return dto;
    }

    private static string KategoriEtiketGetir(string kategori) => kategori switch
    {
        nameof(CihazKategorisi.TezgahAltiRO) => "Tezgah Altı RO",
        nameof(CihazKategorisi.TezgahUstuRO) => "Tezgah Üstü RO",
        nameof(CihazKategorisi.AlkaliMineral) => "Alkali & Mineral",
        nameof(CihazKategorisi.EndustriyelSistem) => "Endüstriyel RO",
        nameof(CihazKategorisi.SuYumusatma) => "Su Yumuşatma",
        nameof(CihazKategorisi.SebilEntegre) => "RO Sebil",
        _ => kategori
    };
}
