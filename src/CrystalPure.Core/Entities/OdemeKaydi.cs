using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Tamamlanan veya planlanan servis iş emirlerine ait tahsilat/ödeme kayıtları.
/// </summary>
public class OdemeKaydi : BaseEntity, IDogrulanabilir
{
    private decimal _tutar;

    public int ServisKaydiId { get; set; }
    public ServisKaydi? ServisKaydi { get; set; }

    public DateTime OdemeTarihi { get; set; } = DateTime.Now;

    public decimal Tutar
    {
        get => _tutar;
        set => _tutar = value < 0 ? 0 : value;
    }

    public OdemeYontemi OdemeYontemi { get; set; } = OdemeYontemi.KrediKarti;

    public string MakbuzNo { get; set; } = string.Empty;

    public string Aciklama { get; set; } = string.Empty;

    public List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();
        if (ServisKaydiId <= 0) hatalar.Add("Ödeme bir servis kaydına bağlı olmalıdır.");
        if (Tutar <= 0) hatalar.Add("Ödeme tutarı 0'dan büyük olmalıdır.");
        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }
}
