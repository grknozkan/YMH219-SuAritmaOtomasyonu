using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Business.Services;

/// <summary>
/// Bireysel ve kurumsal müşterilerin CRUD, arama ve iş kuralı yönetimini üstlenir.
/// </summary>
public class MusteriService : IMusteriService
{
    private readonly IUnitOfWork _unitOfWork;

    public MusteriService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public List<Musteri> TumMusterileriGetir(bool sadeceAktifler = true)
    {
        var sorgu = _unitOfWork.Musteriler.Sorgulanabilir()
            .Include(m => m.Cihazlar)
            .AsQueryable();

        if (sadeceAktifler)
            sorgu = sorgu.Where(m => m.AktifMi);

        return sorgu.OrderByDescending(m => m.Id).ToList();
    }

    public List<Musteri> MusteriAra(string aramaMetni, MusteriTuru? turFiltresi = null)
    {
        var liste = TumMusterileriGetir(true);

        if (turFiltresi.HasValue)
            liste = liste.Where(m => m.MusteriTuru == turFiltresi.Value).ToList();

        if (string.IsNullOrWhiteSpace(aramaMetni))
            return liste;

        var terim = aramaMetni.Trim().ToLowerInvariant();
        return liste.Where(m =>
            m.MusteriKodu.ToLowerInvariant().Contains(terim) ||
            m.GorunenAdGetir().ToLowerInvariant().Contains(terim) ||
            m.Telefon.ToLowerInvariant().Contains(terim) ||
            m.Adres.ToLowerInvariant().Contains(terim) ||
            m.Ilce.ToLowerInvariant().Contains(terim) ||
            m.KimlikBilgisiGetir().ToLowerInvariant().Contains(terim)).ToList();
    }

    public Musteri? IdIleGetir(int id)
    {
        return _unitOfWork.Musteriler.Sorgulanabilir()
            .Include(m => m.Cihazlar)
                .ThenInclude(c => c.CihazModeli)
            .FirstOrDefault(m => m.Id == id);
    }

    public Musteri MusteriEkle(Musteri musteri)
    {
        ArgumentNullException.ThrowIfNull(musteri);

        if (string.IsNullOrWhiteSpace(musteri.MusteriKodu))
            musteri.MusteriKodu = YeniMusteriKoduUret(musteri.MusteriTuru);

        musteri.Dogrula();

        if (_unitOfWork.Musteriler.VarMi(m => m.MusteriKodu == musteri.MusteriKodu))
            throw new DogrulamaException($"'{musteri.MusteriKodu}' müşteri kodu sistemde zaten kayıtlı.");

        _unitOfWork.Musteriler.Ekle(musteri);
        _unitOfWork.DegisiklikleriKaydet();
        return musteri;
    }

    public void MusteriGuncelle(Musteri musteri)
    {
        ArgumentNullException.ThrowIfNull(musteri);
        musteri.Dogrula();

        var mevcut = _unitOfWork.Musteriler.IdIleGetir(musteri.Id)
            ?? throw new KayitBulunamadiException("Müşteri", musteri.Id);

        if (_unitOfWork.Musteriler.VarMi(m => m.MusteriKodu == musteri.MusteriKodu && m.Id != musteri.Id))
            throw new DogrulamaException($"'{musteri.MusteriKodu}' müşteri kodu başka bir kayıtta kullanılıyor.");

        mevcut.MusteriKodu = musteri.MusteriKodu;
        mevcut.Ad = musteri.Ad;
        mevcut.Soyad = musteri.Soyad;
        mevcut.Telefon = musteri.Telefon;
        mevcut.Eposta = musteri.Eposta;
        mevcut.Adres = musteri.Adres;
        mevcut.Il = musteri.Il;
        mevcut.Ilce = musteri.Ilce;
        mevcut.HaneKisiSayisi = musteri.HaneKisiSayisi;
        mevcut.Notlar = musteri.Notlar;
        mevcut.AktifMi = musteri.AktifMi;

        if (mevcut is BireyselMusteri mevcutBireysel && musteri is BireyselMusteri yeniBireysel)
        {
            mevcutBireysel.TcKimlikNo = yeniBireysel.TcKimlikNo;
            mevcutBireysel.SadakatUyesiMi = yeniBireysel.SadakatUyesiMi;
        }
        else if (mevcut is KurumsalMusteri mevcutKurumsal && musteri is KurumsalMusteri yeniKurumsal)
        {
            mevcutKurumsal.FirmaAdi = yeniKurumsal.FirmaAdi;
            mevcutKurumsal.VergiNo = yeniKurumsal.VergiNo;
            mevcutKurumsal.VergiDairesi = yeniKurumsal.VergiDairesi;
            mevcutKurumsal.SozlesmeIndirimOrani = yeniKurumsal.SozlesmeIndirimOrani;
        }

        _unitOfWork.Musteriler.Guncelle(mevcut);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void MusteriSil(int id)
    {
        var musteri = _unitOfWork.Musteriler.IdIleGetir(id)
            ?? throw new KayitBulunamadiException("Müşteri", id);

        var cihazVarMi = _unitOfWork.MusteriCihazlari.VarMi(c => c.MusteriId == id && c.AktifMi);
        if (cihazVarMi)
        {
            // İlişkili aktif cihazı olan müşteri fiziksel silinmez, pasife alınır (veri bütünlüğü).
            musteri.PasifeAl();
            _unitOfWork.Musteriler.Guncelle(musteri);
        }
        else
        {
            _unitOfWork.Musteriler.Sil(musteri);
        }

        _unitOfWork.DegisiklikleriKaydet();
    }

    private string YeniMusteriKoduUret(MusteriTuru tur)
    {
        var onek = tur == MusteriTuru.Kurumsal ? "KUR" : "MUS";
        var sayi = _unitOfWork.Musteriler.Say() + 1001;
        var kod = $"{onek}-{sayi}";
        while (_unitOfWork.Musteriler.VarMi(m => m.MusteriKodu == kod))
        {
            sayi++;
            kod = $"{onek}-{sayi}";
        }
        return kod;
    }
}
