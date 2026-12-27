using CrystalPure.Core.Entities;

namespace CrystalPure.Core.Interfaces;

/// <summary>
/// Unit of Work deseni ile atomik veritabanı işlemleri sağlar.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Musteri> Musteriler { get; }
    IRepository<Teknisyen> Teknisyenler { get; }
    IRepository<CihazModeli> CihazModelleri { get; }
    IRepository<MusteriCihazi> MusteriCihazlari { get; }
    IRepository<FiltreParca> FiltreParcalar { get; }
    IRepository<ServisKaydi> ServisKayitlari { get; }
    IRepository<ServisParcaKullanimi> ServisParcaKullanimlari { get; }
    IRepository<OdemeKaydi> OdemeKayitlari { get; }

    int DegisiklikleriKaydet();
    Task<int> DegisiklikleriKaydetAsync(CancellationToken cancellationToken = default);
}
