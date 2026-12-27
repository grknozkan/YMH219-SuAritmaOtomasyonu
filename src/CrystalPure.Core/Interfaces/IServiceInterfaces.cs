using CrystalPure.Core.DTOs;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;

namespace CrystalPure.Core.Interfaces;

public interface IMusteriService
{
    List<Musteri> TumMusterileriGetir(bool sadeceAktifler = true);
    List<Musteri> MusteriAra(string aramaMetni, MusteriTuru? turFiltresi = null);
    Musteri? IdIleGetir(int id);
    Musteri MusteriEkle(Musteri musteri);
    void MusteriGuncelle(Musteri musteri);
    void MusteriSil(int id);
}

public interface ITeknisyenService
{
    List<Teknisyen> TumTeknisyenleriGetir(bool sadeceAktifler = true);
    Teknisyen? IdIleGetir(int id);
    Teknisyen TeknisyenEkle(Teknisyen teknisyen);
    void TeknisyenGuncelle(Teknisyen teknisyen);
    void TeknisyenSil(int id);
}

public interface ICihazService
{
    List<CihazModeli> TumModelleriGetir();
    CihazModeli ModelEkle(CihazModeli model);
    List<MusteriCihazi> TumMusteriCihazlariniGetir();
    List<MusteriCihazi> MusteriCihazlariniGetir(int musteriId);
    List<MusteriCihazi> BakimiGecikenCihazlariGetir();
    List<MusteriCihazi> YaklasanBakimlariGetir(int gunIcinde = 30);
    MusteriCihazi? CihazGetir(int id);
    MusteriCihazi CihazKurulumuEkle(MusteriCihazi cihaz);
    void CihazGuncelle(MusteriCihazi cihaz);
    void CihazSil(int id);
}

public interface IStokService
{
    List<FiltreParca> TumParcalariGetir(bool sadeceAktifler = true);
    List<FiltreParca> KritikStoktakiParcalariGetir();
    FiltreParca? IdIleGetir(int id);
    FiltreParca ParcaEkle(FiltreParca parca);
    void ParcaGuncelle(FiltreParca parca);
    void StokGirisYap(int parcaId, int adet);
    void StokCikisYap(int parcaId, int adet);
    void ParcaSil(int id);
}

public interface IServisKaydiService
{
    List<ServisKaydi> TumServisleriGetir(ServisDurumu? durum = null);
    ServisKaydi? DetayliServisGetir(int id);
    ServisUcretHesapDto UcretOnizle(int musteriCihaziId, ServisIslemTuru islemTuru, decimal iscilik, IEnumerable<(int ParcaId, int Adet)> parcalar);
    ServisKaydi ServisOlustur(ServisKaydi servis, List<(int ParcaId, int Adet)> kullanilacakParcalar);
    void ServisGuncelle(ServisKaydi servis);
    void ServisiTamamla(int servisId, string yapilanIslem, int? girisTds, int? cikisTds, int? memnuniyetPuani);
    void ServisiIptalEt(int servisId, string iptalNedeni);
    OdemeKaydi OdemeAl(int servisId, decimal tutar, OdemeYontemi yontem, string aciklama);
    void ServisSil(int id);
}

public interface IDashboardService
{
    DashboardOzetDto OzetBilgileriGetir();
}
