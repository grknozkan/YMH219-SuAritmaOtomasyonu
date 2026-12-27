using CrystalPure.Business.Strategies;
using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.Services;

/// <summary>
/// Servis iş emirleri, stok düşümü, polimorfik ücretlendirme, cihaz bakım güncelleme ve tahsilat servisi.
/// </summary>
public class ServisKaydiService : IServisKaydiService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ServisUcretHesaplayici _ucretHesaplayici;

    public ServisKaydiService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _ucretHesaplayici = new ServisUcretHesaplayici();
    }

    public List<ServisKaydi> TumServisleriGetir(ServisDurumu? durum = null)
    {
        var sorgu = _unitOfWork.ServisKayitlari.Sorgulanabilir()
            .Include(s => s.MusteriCihazi!)
                .ThenInclude(c => c.Musteri)
            .Include(s => s.MusteriCihazi!)
                .ThenInclude(c => c.CihazModeli)
            .Include(s => s.Teknisyen)
            .Include(s => s.KullanilanParcalar)
                .ThenInclude(p => p.FiltreParca)
            .Include(s => s.Odemeler)
            .Where(s => s.AktifMi);

        if (durum.HasValue)
            sorgu = sorgu.Where(s => s.Durum == durum.Value);

        return sorgu.OrderByDescending(s => s.PlanlananTarih).ThenByDescending(s => s.Id).ToList();
    }

    public ServisKaydi? DetayliServisGetir(int id)
    {
        return _unitOfWork.ServisKayitlari.Sorgulanabilir()
            .Include(s => s.MusteriCihazi!)
                .ThenInclude(c => c.Musteri)
            .Include(s => s.MusteriCihazi!)
                .ThenInclude(c => c.CihazModeli)
            .Include(s => s.Teknisyen)
            .Include(s => s.KullanilanParcalar)
                .ThenInclude(p => p.FiltreParca)
            .Include(s => s.Odemeler)
            .FirstOrDefault(s => s.Id == id);
    }

    public ServisUcretHesapDto UcretOnizle(
        int musteriCihaziId,
        ServisIslemTuru islemTuru,
        decimal iscilik,
        IEnumerable<(int ParcaId, int Adet)> parcalar)
    {
        var cihaz = _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .FirstOrDefault(c => c.Id == musteriCihaziId)
            ?? throw new KayitBulunamadiException("Müşteri Cihazı", musteriCihaziId);

        decimal parcaToplam = 0m;
        foreach (var (parcaId, adet) in parcalar)
        {
            var parca = _unitOfWork.FiltreParcalar.IdIleGetir(parcaId)
                ?? throw new KayitBulunamadiException("Filtre / Parça", parcaId);
            parcaToplam += parca.BirimFiyat * Math.Max(1, adet);
        }

        var taslakServis = new ServisKaydi
        {
            IslemTuru = islemTuru,
            PlanlananTarih = DateTime.Today
        };

        return _ucretHesaplayici.Hesapla(cihaz.Musteri!, cihaz, taslakServis, iscilik, parcaToplam);
    }

    public ServisKaydi ServisOlustur(ServisKaydi servis, List<(int ParcaId, int Adet)> kullanilacakParcalar)
    {
        ArgumentNullException.ThrowIfNull(servis);

        var cihaz = _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .Include(c => c.CihazModeli)
            .FirstOrDefault(c => c.Id == servis.MusteriCihaziId)
            ?? throw new KayitBulunamadiException("Müşteri Cihazı", servis.MusteriCihaziId);

        if (string.IsNullOrWhiteSpace(servis.ServisNo))
            servis.ServisNo = YeniServisNoUret();

        servis.Dogrula();

        // Önce tüm stokları doğrula ve düş
        decimal parcaToplam = 0m;
        var kullanimListesi = new List<ServisParcaKullanimi>();

        foreach (var (parcaId, adet) in kullanilacakParcalar)
        {
            if (adet <= 0) continue;

            var parca = _unitOfWork.FiltreParcalar.IdIleGetir(parcaId)
                ?? throw new KayitBulunamadiException("Filtre / Parça", parcaId);

            parca.StokDus(adet); // Yetersizse YetersizStokException fırlatır
            _unitOfWork.FiltreParcalar.Guncelle(parca);

            parcaToplam += parca.BirimFiyat * adet;
            kullanimListesi.Add(new ServisParcaKullanimi
            {
                FiltreParcaId = parca.Id,
                Adet = adet,
                BirimFiyat = parca.BirimFiyat
            });
        }

        // Polimorfik fiyat stratejisi uygula
        var hesap = _ucretHesaplayici.Hesapla(cihaz.Musteri!, cihaz, servis, servis.IscilikUcreti, parcaToplam);
        servis.IscilikUcreti = hesap.UygulananIscilik;
        servis.ParcaToplamTutari = hesap.HamParcaToplami;
        servis.IndirimTutari = hesap.IndirimTutari;
        servis.ToplamTutar = hesap.NetToplam;
        servis.UygulananFiyatStratejisi = hesap.StratejiAdi;

        foreach (var kullanim in kullanimListesi)
            servis.KullanilanParcalar.Add(kullanim);

        if (servis.IslemTuru == ServisIslemTuru.ArizaOnarim && servis.Durum != ServisDurumu.Tamamlandi)
        {
            cihaz.Durum = CihazDurumu.Arizali;
            _unitOfWork.MusteriCihazlari.Guncelle(cihaz);
        }

        _unitOfWork.ServisKayitlari.Ekle(servis);
        _unitOfWork.DegisiklikleriKaydet();
        return servis;
    }

    public void ServisGuncelle(ServisKaydi servis)
    {
        ArgumentNullException.ThrowIfNull(servis);
        servis.Dogrula();

        var mevcut = _unitOfWork.ServisKayitlari.IdIleGetir(servis.Id)
            ?? throw new KayitBulunamadiException("Servis Kaydı", servis.Id);

        mevcut.TeknisyenId = servis.TeknisyenId;
        mevcut.IslemTuru = servis.IslemTuru;
        mevcut.Durum = servis.Durum;
        mevcut.PlanlananTarih = servis.PlanlananTarih;
        mevcut.SikayetAciklama = servis.SikayetAciklama;
        mevcut.YapilanIslemOzeti = servis.YapilanIslemOzeti;
        mevcut.GirisTdsPpm = servis.GirisTdsPpm;
        mevcut.CikisTdsPpm = servis.CikisTdsPpm;

        _unitOfWork.ServisKayitlari.Guncelle(mevcut);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void ServisiTamamla(int servisId, string yapilanIslem, int? girisTds, int? cikisTds, int? memnuniyetPuani)
    {
        var servis = DetayliServisGetir(servisId)
            ?? throw new KayitBulunamadiException("Servis Kaydı", servisId);

        if (string.IsNullOrWhiteSpace(yapilanIslem))
            throw new DogrulamaException("Servisi tamamlamak için yapılan işlem özeti girilmelidir.");

        servis.Tamamla(yapilanIslem, girisTds, cikisTds, memnuniyetPuani);

        if (servis.MusteriCihazi is not null)
        {
            var periyotAy = servis.MusteriCihazi.CihazModeli?.FiltreDegisimPeriyoduAy ?? 6;
            if (servis.IslemTuru is ServisIslemTuru.PeriyodikBakim or ServisIslemTuru.FiltreDegisimi or ServisIslemTuru.YeniKurulum)
            {
                servis.MusteriCihazi.BakimTamamlandiOlarakGuncelle(DateTime.Today, periyotAy, girisTds, cikisTds);
            }
            else
            {
                if (girisTds.HasValue) servis.MusteriCihazi.SonGirisTdsPpm = girisTds.Value;
                if (cikisTds.HasValue) servis.MusteriCihazi.SonCikisTdsPpm = cikisTds.Value;
                servis.MusteriCihazi.Durum = CihazDurumu.Aktif;
            }
            _unitOfWork.MusteriCihazlari.Guncelle(servis.MusteriCihazi);
        }

        _unitOfWork.ServisKayitlari.Guncelle(servis);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void ServisiIptalEt(int servisId, string iptalNedeni)
    {
        var servis = DetayliServisGetir(servisId)
            ?? throw new KayitBulunamadiException("Servis Kaydı", servisId);

        if (servis.Durum == ServisDurumu.Tamamlandi)
            throw new DogrulamaException("Tamamlanmış bir servis kaydı iptal edilemez.");

        // İptal edilen servise ayrılmış parçaları stoka iade et
        foreach (var kullanim in servis.KullanilanParcalar)
        {
            if (kullanim.FiltreParca is not null)
            {
                kullanim.FiltreParca.StokEkle(kullanim.Adet);
                _unitOfWork.FiltreParcalar.Guncelle(kullanim.FiltreParca);
            }
        }

        servis.Durum = ServisDurumu.IptalEdildi;
        servis.YapilanIslemOzeti = $"[İPTAL] {iptalNedeni}";
        _unitOfWork.ServisKayitlari.Guncelle(servis);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public OdemeKaydi OdemeAl(int servisId, decimal tutar, OdemeYontemi yontem, string aciklama)
    {
        var servis = DetayliServisGetir(servisId)
            ?? throw new KayitBulunamadiException("Servis Kaydı", servisId);

        if (tutar <= 0)
            throw new DogrulamaException("Tahsilat tutarı 0'dan büyük olmalıdır.");

        var odeme = new OdemeKaydi
        {
            ServisKaydiId = servis.Id,
            OdemeTarihi = DateTime.Now,
            Tutar = tutar,
            OdemeYontemi = yontem,
            MakbuzNo = $"MKB-{DateTime.Now:yyyyMMdd}-{_unitOfWork.OdemeKayitlari.Say() + 1:D3}",
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? $"{servis.ServisNo} tahsilatı" : aciklama.Trim()
        };

        odeme.Dogrula();
        _unitOfWork.OdemeKayitlari.Ekle(odeme);
        _unitOfWork.DegisiklikleriKaydet();
        return odeme;
    }

    public void ServisSil(int id)
    {
        var servis = DetayliServisGetir(id)
            ?? throw new KayitBulunamadiException("Servis Kaydı", id);

        servis.PasifeAl();
        _unitOfWork.ServisKayitlari.Guncelle(servis);
        _unitOfWork.DegisiklikleriKaydet();
    }

    private string YeniServisNoUret()
    {
        var yil = DateTime.Now.Year;
        var sira = _unitOfWork.ServisKayitlari.Say() + 1;
        var kod = $"SRV-{yil}-{sira:D4}";
        while (_unitOfWork.ServisKayitlari.VarMi(s => s.ServisNo == kod))
        {
            sira++;
            kod = $"SRV-{yil}-{sira:D4}";
        }
        return kod;
    }
}
