using CrystalPure.Core.Enums;
using CrystalPure.Core.Exceptions;
using CrystalPure.Core.Interfaces;

namespace CrystalPure.Core.Entities;

/// <summary>
/// Montaj, bakım, filtre değişimi ve arıza onarımı iş emirlerini temsil eder.
/// </summary>
public class ServisKaydi : BaseEntity, IDogrulanabilir
{
    private decimal _iscilikUcreti;
    private decimal _indirimTutari;
    private int? _girisTdsPpm;
    private int? _cikisTdsPpm;
    private int? _memnuniyetPuani;

    public string ServisNo { get; set; } = string.Empty;

    public int MusteriCihaziId { get; set; }
    public MusteriCihazi? MusteriCihazi { get; set; }

    public int? TeknisyenId { get; set; }
    public Teknisyen? Teknisyen { get; set; }

    public ServisIslemTuru IslemTuru { get; set; } = ServisIslemTuru.PeriyodikBakim;

    public ServisDurumu Durum { get; set; } = ServisDurumu.Planlandi;

    public DateTime PlanlananTarih { get; set; } = DateTime.Today;

    public DateTime? TamamlanmaTarihi { get; set; }

    public string SikayetAciklama { get; set; } = string.Empty;

    public string YapilanIslemOzeti { get; set; } = string.Empty;

    public int? GirisTdsPpm
    {
        get => _girisTdsPpm;
        set => _girisTdsPpm = value.HasValue ? Math.Clamp(value.Value, 0, 5000) : null;
    }

    public int? CikisTdsPpm
    {
        get => _cikisTdsPpm;
        set => _cikisTdsPpm = value.HasValue ? Math.Clamp(value.Value, 0, 5000) : null;
    }

    public decimal IscilikUcreti
    {
        get => _iscilikUcreti;
        set => _iscilikUcreti = value < 0 ? 0 : value;
    }

    public decimal ParcaToplamTutari { get; set; }

    public decimal IndirimTutari
    {
        get => _indirimTutari;
        set => _indirimTutari = value < 0 ? 0 : value;
    }

    public decimal ToplamTutar { get; set; }

    public string UygulananFiyatStratejisi { get; set; } = "Standart";

    public int? MemnuniyetPuani
    {
        get => _memnuniyetPuani;
        set => _memnuniyetPuani = value.HasValue ? Math.Clamp(value.Value, 1, 5) : null;
    }

    public ICollection<ServisParcaKullanimi> KullanilanParcalar { get; set; } = new List<ServisParcaKullanimi>();
    public ICollection<OdemeKaydi> Odemeler { get; set; } = new List<OdemeKaydi>();

    public decimal OdenenToplam => Odemeler.Where(o => o.AktifMi).Sum(o => o.Tutar);
    public decimal KalanBorc => Math.Max(0, ToplamTutar - OdenenToplam);

    public void ParcaToplaminiGuncelle()
    {
        ParcaToplamTutari = KullanilanParcalar.Sum(p => p.AraToplam);
        ToplamTutar = Math.Max(0, IscilikUcreti + ParcaToplamTutari - IndirimTutari);
    }

    public void Tamamla(string yapilanIslem, int? girisTds, int? cikisTds, int? memnuniyetPuani = null)
    {
        if (Durum == ServisDurumu.IptalEdildi)
            throw new DogrulamaException("İptal edilmiş servis kaydı tamamlanamaz.");

        YapilanIslemOzeti = yapilanIslem.Trim();
        GirisTdsPpm = girisTds;
        CikisTdsPpm = cikisTds;
        MemnuniyetPuani = memnuniyetPuani;
        Durum = ServisDurumu.Tamamlandi;
        TamamlanmaTarihi = DateTime.Now;
        GuncellemeDamgasiVur();
    }

    public override string OzetBilgiGetir() =>
        $"{ServisNo} | {IslemTuru} | {Durum} | {ToplamTutar:N2} TL";

    public List<string> DogrulamaHatalariniGetir()
    {
        var hatalar = new List<string>();
        if (MusteriCihaziId <= 0) hatalar.Add("Servis kaydı için bir müşteri cihazı seçilmelidir.");
        if (IscilikUcreti < 0) hatalar.Add("İşçilik ücreti negatif olamaz.");
        if (string.IsNullOrWhiteSpace(SikayetAciklama) && string.IsNullOrWhiteSpace(YapilanIslemOzeti))
            hatalar.Add("Şikayet veya işlem açıklaması girilmelidir.");
        return hatalar;
    }

    public void Dogrula()
    {
        var hatalar = DogrulamaHatalariniGetir();
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }
}
