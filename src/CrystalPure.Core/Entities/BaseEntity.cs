namespace CrystalPure.Core.Entities;

/// <summary>
/// Tüm veritabanı varlıkları için ortak temel sınıf (Soyutlama / Kalıtım).
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime? GuncellemeTarihi { get; set; }

    public bool AktifMi { get; set; } = true;

    /// <summary>
    /// Alt sınıflar tarafından ezilebilen çok biçimli özet metodu.
    /// </summary>
    public virtual string OzetBilgiGetir()
    {
        return $"#{Id} - Oluşturma: {OlusturmaTarihi:dd.MM.yyyy}";
    }

    public void GuncellemeDamgasiVur()
    {
        GuncellemeTarihi = DateTime.Now;
    }

    public void PasifeAl()
    {
        AktifMi = false;
        GuncellemeDamgasiVur();
    }

    public void AktifEt()
    {
        AktifMi = true;
        GuncellemeDamgasiVur();
    }
}
