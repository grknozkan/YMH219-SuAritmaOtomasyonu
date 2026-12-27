using CrystalPure.Core.Entities;
using CrystalPure.Core.Interfaces;
using CrystalPure.Data.Context;

namespace CrystalPure.Data.Repositories;

/// <summary>
/// Tüm repository'leri tek bir DbContext işlemi altında toplayan Unit of Work implementasyonu.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly CrystalPureDbContext _context;
    private bool _disposed;

    public UnitOfWork(CrystalPureDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));

        Musteriler = new Repository<Musteri>(_context);
        Teknisyenler = new Repository<Teknisyen>(_context);
        CihazModelleri = new Repository<CihazModeli>(_context);
        MusteriCihazlari = new Repository<MusteriCihazi>(_context);
        FiltreParcalar = new Repository<FiltreParca>(_context);
        ServisKayitlari = new Repository<ServisKaydi>(_context);
        ServisParcaKullanimlari = new Repository<ServisParcaKullanimi>(_context);
        OdemeKayitlari = new Repository<OdemeKaydi>(_context);
    }

    public IRepository<Musteri> Musteriler { get; }
    public IRepository<Teknisyen> Teknisyenler { get; }
    public IRepository<CihazModeli> CihazModelleri { get; }
    public IRepository<MusteriCihazi> MusteriCihazlari { get; }
    public IRepository<FiltreParca> FiltreParcalar { get; }
    public IRepository<ServisKaydi> ServisKayitlari { get; }
    public IRepository<ServisParcaKullanimi> ServisParcaKullanimlari { get; }
    public IRepository<OdemeKaydi> OdemeKayitlari { get; }

    public int DegisiklikleriKaydet() => _context.SaveChanges();

    public Task<int> DegisiklikleriKaydetAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (_disposed) return;
        _context.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
