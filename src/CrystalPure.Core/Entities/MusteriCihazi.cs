using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Bir müşteriye kurulu fiziksel su arıtma cihazını temsil eder.
/// Garanti süresi, periyodik filtre bakımı ve su sertliği (TDS) bilgisini izler.
/// </summary>
public class MusteriCihazi : BaseEntity, IDogrulanabilir
{
    private string _seriNo = string.Empty;
    private int _girisTdsPpm = 280;
    private int _cikisTdsPpm = 22;

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public int CihazModeliId { get; set; }
    public CihazModeli? CihazModeli { get; set; }

    public string SeriNo
    {
        get => _seriNo;
        set => _seriNo = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    public DateTime KurulumTarihi { get; set; } = DateTime.Today;

    public DateTime? SonBakimTarihi { get; set; }

    public DateTime SonrakiBakimTarihi { get; set; } = DateTime.Today.AddMonths(6);

    public DateTime GarantiBitisTarihi { get; set; } = DateTime.Today.AddYears(2);

    public CihazDurumu Durum { get; set; } = CihazDurumu.Aktif;

    public string KurulumAdresi { get; set; } = string.Empty;

    /// <summary>
    /// Şebeke giriş suyu TDS (Toplam Çözünmüş Katı Madde - ppm).
    /// </summary>
    public int SonGirisTdsPpm
    {
        get => _girisTdsPpm;
        set => _girisTdsPpm = Math.Clamp(value, 0, 5000);
    }

    /// <summary>
    /// Arıtılmış çıkış suyu TDS (ppm). Sağlıklı RO çıkış aralığı genellikle 10-60 ppm'dir.
    /// </summary>
    public int SonCikisTdsPpm
    {
        get => _cikisTdsPpm;
        set => _cikisTdsPpm = Math.Clamp(value, 0, 5000);
    }

    public ICollection<ServisKaydi> ServisKayitlari { get; set; } = new List<ServisKaydi>();

    public bool GarantiDevamEdiyorMu(DateTime? referansTarih = null)
    {
        var tarih = referansTarih ?? DateTime.Today;
        return tarih.Date <= GarantiBitisTarihi.Date;
    }

    public int BakimaKalanGun(DateTime? referansTarih = null)
    {
        var tarih = referansTarih ?? DateTime.Today;
        return (SonrakiBakimTarihi.Date - tarih.Date).Days;
    }

    public bool BakimiGeciktiMi(DateTime? referansTarih = null) => BakimaKalanGun(referansTarih) < 0;

    public void BakimTamamlandiOlarakGuncelle(DateTime bakimTarihi, int periyotAy, int? girisTds, int? cikisTds)
    {
        SonBakimTarihi = bakimTarihi;
        SonrakiBakimTarihi = bakimTarihi.AddMonths(Math.Max(1, periyotAy));
        if (girisTds.HasValue) SonGirisTdsPpm = girisTds.Value;
        if (cikisTds.HasValue) SonCikisTdsPpm = cikisTds.Value;
        Durum = CihazDurumu.Aktif;
        GuncellemeDamgasiVur();
    }

    public override string OzetBilgiGetir() =>
        $"Seri: {SeriNo} | Sonraki Bakım: {SonrakiBakimTarihi:dd.MM.yyyy} | Çıkış TDS: {SonCikisTdsPpm} ppm";

    public List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();
        if (MusteriId <= 0) hatalar.Add("Cihaz için geçerli bir müşteri seçilmelidir.");
        if (CihazModeliId <= 0) hatalar.Add("Cihaz modeli seçilmelidir.");
        if (string.IsNullOrWhiteSpace(SeriNo) || SeriNo.Length < 4) hatalar.Add("Seri numarası en az 4 karakter olmalıdır.");
        if (SonrakiBakimTarihi < KurulumTarihi) hatalar.Add("Sonraki bakım tarihi kurulum tarihinden önce olamaz.");
        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }
}
