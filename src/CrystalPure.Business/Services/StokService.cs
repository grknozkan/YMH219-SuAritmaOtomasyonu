using CrystalPure.Core.Entities;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Business.Services;

/// <summary>
/// Filtre ve yedek parça envanteri, stok hareketleri ve kritik stok uyarı servisi.
/// </summary>
public class StokService : IStokService
{
    private readonly IUnitOfWork _unitOfWork;

    public StokService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public List<FiltreParca> TumParcalariGetir(bool sadeceAktifler = true)
    {
        return _unitOfWork.FiltreParcalar.TumunuGetir(sadeceAktifler)
            .OrderBy(p => p.Kategori)
            .ThenBy(p => p.ParcaAdi)
            .ToList();
    }

    public List<FiltreParca> KritikStoktakiParcalariGetir()
    {
        return _unitOfWork.FiltreParcalar.Filtrele(p => p.AktifMi && p.StokAdedi <= p.KritikStokEsigi)
            .OrderBy(p => p.StokAdedi)
            .ToList();
    }

    public FiltreParca? IdIleGetir(int id) => _unitOfWork.FiltreParcalar.IdIleGetir(id);

    public FiltreParca ParcaEkle(FiltreParca parca)
    {
        ArgumentNullException.ThrowIfNull(parca);
        parca.Dogrula();

        if (_unitOfWork.FiltreParcalar.VarMi(p => p.ParcaKodu == parca.ParcaKodu))
            throw new DogrulamaException($"'{parca.ParcaKodu}' parça kodu zaten kayıtlı.");

        _unitOfWork.FiltreParcalar.Ekle(parca);
        _unitOfWork.DegisiklikleriKaydet();
        return parca;
    }

    public void ParcaGuncelle(FiltreParca parca)
    {
        ArgumentNullException.ThrowIfNull(parca);
        parca.Dogrula();

        var mevcut = _unitOfWork.FiltreParcalar.IdIleGetir(parca.Id)
            ?? throw new KayitBulunamadiException("Filtre / Parça", parca.Id);

        if (_unitOfWork.FiltreParcalar.VarMi(p => p.ParcaKodu == parca.ParcaKodu && p.Id != parca.Id))
            throw new DogrulamaException($"'{parca.ParcaKodu}' parça kodu başka bir kayıtta kullanılıyor.");

        mevcut.ParcaKodu = parca.ParcaKodu;
        mevcut.ParcaAdi = parca.ParcaAdi;
        mevcut.Kategori = parca.Kategori;
        mevcut.StokAdedi = parca.StokAdedi;
        mevcut.KritikStokEsigi = parca.KritikStokEsigi;
        mevcut.BirimFiyat = parca.BirimFiyat;
        mevcut.OmurAy = parca.OmurAy;
        mevcut.Tedarikci = parca.Tedarikci;

        _unitOfWork.FiltreParcalar.Guncelle(mevcut);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void StokGirisYap(int parcaId, int adet)
    {
        var parca = _unitOfWork.FiltreParcalar.IdIleGetir(parcaId)
            ?? throw new KayitBulunamadiException("Filtre / Parça", parcaId);

        parca.StokEkle(adet);
        _unitOfWork.FiltreParcalar.Guncelle(parca);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void StokCikisYap(int parcaId, int adet)
    {
        var parca = _unitOfWork.FiltreParcalar.IdIleGetir(parcaId)
            ?? throw new KayitBulunamadiException("Filtre / Parça", parcaId);

        parca.StokDus(adet);
        _unitOfWork.FiltreParcalar.Guncelle(parca);
        _unitOfWork.DegisiklikleriKaydet();
    }

    public void ParcaSil(int id)
    {
        var parca = _unitOfWork.FiltreParcalar.IdIleGetir(id)
            ?? throw new KayitBulunamadiException("Filtre / Parça", id);

        if (_unitOfWork.ServisParcaKullanimlari.VarMi(k => k.FiltreParcaId == id))
        {
            parca.PasifeAl();
            _unitOfWork.FiltreParcalar.Guncelle(parca);
        }
        else
        {
            _unitOfWork.FiltreParcalar.Sil(parca);
        }

        _unitOfWork.DegisiklikleriKaydet();
    }
}
