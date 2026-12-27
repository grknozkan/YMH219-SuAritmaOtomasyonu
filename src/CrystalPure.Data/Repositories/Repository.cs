using System.Linq.Expressions;
using CrystalPure.Core.Entities;
using CrystalPure.Core.Interfaces;
using CrystalPure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Data.Repositories;

/// <summary>
/// Tüm varlık türleri için ortak CRUD ve LINQ sorgulama işlemlerini sağlayan Generic Repository.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly CrystalPureDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(CrystalPureDbContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        DbSet = context.Set<T>();
    }

    public T? IdIleGetir(int id) => DbSet.Find(id);

    public List<T> TumunuGetir(bool sadeceAktifler = true)
    {
        IQueryable<T> sorgu = DbSet;
        if (sadeceAktifler)
            sorgu = sorgu.Where(x => x.AktifMi);

        return sorgu.OrderByDescending(x => x.Id).ToList();
    }

    public List<T> Filtrele(Expression<Func<T, bool>> kosul)
    {
        return DbSet.Where(kosul).ToList();
    }

    public T? IlkVeyaVarsayilan(Expression<Func<T, bool>> kosul)
    {
        return DbSet.FirstOrDefault(kosul);
    }

    public bool VarMi(Expression<Func<T, bool>> kosul)
    {
        return DbSet.Any(kosul);
    }

    public int Say(Expression<Func<T, bool>>? kosul = null)
    {
        return kosul is null ? DbSet.Count() : DbSet.Count(kosul);
    }

    public void Ekle(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        entity.OlusturmaTarihi = DateTime.Now;
        DbSet.Add(entity);
    }

    public void Guncelle(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        entity.GuncellemeDamgasiVur();
        DbSet.Update(entity);
    }

    public void Sil(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        DbSet.Remove(entity);
    }

    public IQueryable<T> Sorgulanabilir() => DbSet.AsQueryable();
}
