namespace CrystalPure.Core.Entities;

/// <summary>
/// Servis kaydı ile kullanılan filtre/yedek parça arasındaki çoka-çok ilişki varlığı.
/// </summary>
public class ServisParcaKullanimi : BaseEntity
{
    private int _adet = 1;
    private decimal _birimFiyat;

    public int ServisKaydiId { get; set; }
    public ServisKaydi? ServisKaydi { get; set; }

    public int FiltreParcaId { get; set; }
    public FiltreParca? FiltreParca { get; set; }

    public int Adet
    {
        get => _adet;
        set => _adet = value < 1 ? 1 : value;
    }

    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set => _birimFiyat = value < 0 ? 0 : value;
    }

    public decimal AraToplam => Adet * BirimFiyat;
}
