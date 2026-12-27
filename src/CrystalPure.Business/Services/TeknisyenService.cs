using CrystalPure.Core.Entities;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.Services;

/// <summary>
/// Saha teknisyenlerinin yönetimi ve görev performans takibi servisi.
/// </summary>
public class TeknisyenService : ITeknisyenService
{
    private readonly IUnitOfWork _unitOfWork;

    public TeknisyenService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public List<Teknisyen> TumTeknisyenleriGetir(bool sadeceAktifler = true)
    {
        var sorgu = _unitOfWork.Teknisyenler.Sorgulanabilir()
            .Include(t => t.ServisKayitlari)
            .AsQueryable();

        if (sadeceAktifler)
            sorgu = sorgu.Where(t => t.AktifMi);

        return sorgu.OrderBy(t => t.Ad).ThenBy(t => t.Soyad).ToList();
    }

    public Teknisyen? IdIleGetir(int id) => _unitOfWork.Teknisyenler.IdIleGetir(id);

    public Teknisyen TeknisyenEkle(Teknisyen teknisyen)
    {
        ArgumentNullException.ThrowIfNull(teknisyen);

        if (string.IsNullOrWhiteSpace(teknisyen.SicilNo))
            teknisyen.SicilNo = YeniSicilNoUret();

        teknisyen.Dogrula();

        if (_unitOfWork.Teknisyenler.VarMi(t => t.SicilNo == teknisyen.SicilNo))
            throw new DogrulamaException($"'{teknisyen.SicilNo}' sicil numarası zaten mevcut.");

        _unitOfWork.Teknisyenler.Ekle(teknisyen);
        _unitOfWork.DegisiklikleriKaydet();
        return teknisyen;
    }

    public void TeknisyenGuncelle(Teknisyen teknisyen)
    {
        ArgumentNullException.ThrowIfNull(teknisyen);
        teknisyen.Dogrula();

        var mevcut = _unitOfWork.Teknisyenler.IdIleGetir(teknisyen.Id)
            ?? throw new KayitBulunamadiException("Teknisyen", teknisyen.Id);

        if (_unitOfWork.Teknisyenler.VarMi(t => t.SicilNo == teknisyen.SicilNo && t.Id != teknisyen.Id))
            throw new DogrulamaException($"'{teknisyen.SicilNo}' sicil numarası başka bir teknisyene ait.");

        mevcut.SicilNo = teknisyen.SicilNo;
        mevcut.Ad = teknisyen.Ad;
        mevcut.Soyad = teknisyen.Soyad;
        mevcut.Telefon = teknisyen.Telefon;
        mevcut.Eposta = teknisyen.Eposta;
        mevcut.Adres = teknisyen.Adres;
        mevcut.Il = teknisyen.Il;
        mevcut.Ilce = teknisyen.Ilce;
        mevcut.UzmanlikAlani = teknisyen.UzmanlikAlani;
        mevcut.Bolge = teknisyen.Bolge;
        mevcut.SaatlikUcret = teknisyen.SaatlikUcret;
        mevcut.AktifMi = teknisyen.AktifMi;

        _unitOfWork.Teknisyenler.Guncelle(mevcut);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void TeknisyenSil(int id)
    {
        var teknisyen = _unitOfWork.Teknisyenler.IdIleGetir(id)
            ?? throw new KayitBulunamadiException("Teknisyen", id);

        if (_unitOfWork.ServisKayitlari.VarMi(s => s.TeknisyenId == id))
        {
            teknisyen.PasifeAl();
            _unitOfWork.Teknisyenler.Guncelle(teknisyen);
        }
        else
        {
            _unitOfWork.Teknisyenler.Sil(teknisyen);
        }

        _unitOfWork.DegisiklikleriKaydet();
    }

    private string YeniSicilNoUret()
    {
        var sayi = _unitOfWork.Teknisyenler.Say() + 101;
        var kod = $"TEK-{sayi}";
        while (_unitOfWork.Teknisyenler.VarMi(t => t.SicilNo == kod))
        {
            sayi++;
            kod = $"TEK-{sayi}";
        }
        return kod;
    }
}
