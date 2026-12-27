using System.Linq.Expressions;
using CrystalPure.Core.Entities;

namespace CrystalPure.Core.Interfaces;

/// <summary>
/// Tüm veritabanı varlıkları için generic veri erişim sözleşmesi (Generic Yapı + Interface).
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    T? IdIleGetir(int id);
    List<T> TumunuGetir(bool sadeceAktifler = true);
    List<T> Filtrele(Expression<Func<T, bool>> kosul);
    T? IlkVeyaVarsayilan(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);
    int Say(Expression<Func<T, bool>>? kosul = null);
    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(T entity);
    IQueryable<T> Sorgulanabilir();
}
