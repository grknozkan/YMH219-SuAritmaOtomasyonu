using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.Services;

/// <summary>
/// Cihaz modelleri, müşteri kurulumları ve periyodik bakım takibi servisi.
/// </summary>
public class CihazService : ICihazService
{
    private readonly IUnitOfWork _unitOfWork;

    public CihazService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public List<CihazModeli> TumModelleriGetir()
    {
        return _unitOfWork.CihazModelleri.Sorgulanabilir()
            .Where(m => m.AktifMi)
            .OrderBy(m => m.Marka)
            .ThenBy(m => m.ModelAdi)
            .ToList();
    }

    public CihazModeli ModelEkle(CihazModeli model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Dogrula();

        _unitOfWork.CihazModelleri.Ekle(model);
        _unitOfWork.DegisiklikleriKaydet();
        return model;
    }

    public List<MusteriCihazi> TumMusteriCihazlariniGetir()
    {
        return _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .Include(c => c.CihazModeli)
            .Include(c => c.ServisKayitlari)
            .Where(c => c.AktifMi)
            .OrderBy(c => c.SonrakiBakimTarihi)
            .ToList();
    }

    public List<MusteriCihazi> MusteriCihazlariniGetir(int musteriId)
    {
        return _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .Include(c => c.CihazModeli)
            .Where(c => c.AktifMi && c.MusteriId == musteriId)
            .OrderByDescending(c => c.KurulumTarihi)
            .ToList();
    }

    public List<MusteriCihazi> BakimiGecikenCihazlariGetir()
    {
        var bugun = DateTime.Today;
        return TumMusteriCihazlariniGetir()
            .Where(c => c.Durum != CihazDurumu.Pasif && c.SonrakiBakimTarihi.Date < bugun)
            .OrderBy(c => c.SonrakiBakimTarihi)
            .ToList();
    }

    public List<MusteriCihazi> YaklasanBakimlariGetir(int gunIcinde = 30)
    {
        var bugun = DateTime.Today;
        var bitis = bugun.AddDays(Math.Max(1, gunIcinde));
        return TumMusteriCihazlariniGetir()
            .Where(c => c.Durum != CihazDurumu.Pasif &&
                        c.SonrakiBakimTarihi.Date >= bugun &&
                        c.SonrakiBakimTarihi.Date <= bitis)
            .OrderBy(c => c.SonrakiBakimTarihi)
            .ToList();
    }

    public MusteriCihazi? CihazGetir(int id)
    {
        return _unitOfWork.MusteriCihazlari.Sorgulanabilir()
            .Include(c => c.Musteri)
            .Include(c => c.CihazModeli)
            .Include(c => c.ServisKayitlari)
            .FirstOrDefault(c => c.Id == id);
    }

    public MusteriCihazi CihazKurulumuEkle(MusteriCihazi cihaz)
    {
        ArgumentNullException.ThrowIfNull(cihaz);

        var musteri = _unitOfWork.Musteriler.IdIleGetir(cihaz.MusteriId)
            ?? throw new KayitBulunamadiException("Müşteri", cihaz.MusteriId);
        var model = _unitOfWork.CihazModelleri.IdIleGetir(cihaz.CihazModeliId)
            ?? throw new KayitBulunamadiException("Cihaz Modeli", cihaz.CihazModeliId);

        if (string.IsNullOrWhiteSpace(cihaz.KurulumAdresi))
            cihaz.KurulumAdresi = musteri.Adres;

        if (cihaz.SonrakiBakimTarihi <= cihaz.KurulumTarihi)
            cihaz.SonrakiBakimTarihi = cihaz.KurulumTarihi.AddMonths(model.FiltreDegisimPeriyoduAy);

        if (cihaz.GarantiBitisTarihi <= cihaz.KurulumTarihi)
            cihaz.GarantiBitisTarihi = cihaz.KurulumTarihi.AddMonths(model.GarantiSuresiAy);

        cihaz.Dogrula();

        if (_unitOfWork.MusteriCihazlari.VarMi(c => c.SeriNo == cihaz.SeriNo))
            throw new DogrulamaException($"'{cihaz.SeriNo}' seri numaralı cihaz zaten kayıtlı.");

        _unitOfWork.MusteriCihazlari.Ekle(cihaz);
        _unitOfWork.DegisiklikleriKaydet();
        return cihaz;
    }

    public void CihazGuncelle(MusteriCihazi cihaz)
    {
        ArgumentNullException.ThrowIfNull(cihaz);
        cihaz.Dogrula();

        var mevcut = _unitOfWork.MusteriCihazlari.IdIleGetir(cihaz.Id)
            ?? throw new KayitBulunamadiException("Müşteri Cihazı", cihaz.Id);

        if (_unitOfWork.MusteriCihazlari.VarMi(c => c.SeriNo == cihaz.SeriNo && c.Id != cihaz.Id))
            throw new DogrulamaException($"'{cihaz.SeriNo}' seri numarası başka bir cihazda kayıtlı.");

        mevcut.MusteriId = cihaz.MusteriId;
        mevcut.CihazModeliId = cihaz.CihazModeliId;
        mevcut.SeriNo = cihaz.SeriNo;
        mevcut.KurulumTarihi = cihaz.KurulumTarihi;
        mevcut.SonBakimTarihi = cihaz.SonBakimTarihi;
        mevcut.SonrakiBakimTarihi = cihaz.SonrakiBakimTarihi;
        mevcut.GarantiBitisTarihi = cihaz.GarantiBitisTarihi;
        mevcut.Durum = cihaz.Durum;
        mevcut.KurulumAdresi = cihaz.KurulumAdresi;
        mevcut.SonGirisTdsPpm = cihaz.SonGirisTdsPpm;
        mevcut.SonCikisTdsPpm = cihaz.SonCikisTdsPpm;

        _unitOfWork.MusteriCihazlari.Guncelle(mevcut);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void CihazSil(int id)
    {
        var cihaz = _unitOfWork.MusteriCihazlari.IdIleGetir(id)
            ?? throw new KayitBulunamadiException("Müşteri Cihazı", id);

        if (_unitOfWork.ServisKayitlari.VarMi(s => s.MusteriCihaziId == id))
        {
            cihaz.Durum = CihazDurumu.Pasif;
            cihaz.PasifeAl();
            _unitOfWork.MusteriCihazlari.Guncelle(cihaz);
        }
        else
        {
            _unitOfWork.MusteriCihazlari.Sil(cihaz);
        }

        _unitOfWork.DegisiklikleriKaydet();
    }
}
