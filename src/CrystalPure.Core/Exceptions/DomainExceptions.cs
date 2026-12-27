namespace CrystalPure.Core.Exceptions;

/// <summary>
/// CrystalPure domain katmanı temel özel istisna sınıfı (Kalıtım).
/// </summary>
public class CrystalPureException : Exception
{
    public string HataKodu { get; }

    public CrystalPureException(string mesaj, string hataKodu = "CPURE_ERR")
        : base(mesaj)
    {
        HataKodu = hataKodu;
    }

    public CrystalPureException(string mesaj, Exception icHata, string hataKodu = "CPURE_ERR")
        : base(mesaj, icHata)
    {
        HataKodu = hataKodu;
    }
}

/// <summary>
/// Girdi ve iş kuralı doğrulama hatalarında fırlatılır.
/// </summary>
public sealed class DogrulamaException : CrystalPureException
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(string mesaj)
        : base(mesaj, "VALIDATION_ERR")
    {
        Hatalar = new List<string> { mesaj };
    }

    public DogrulamaException(IEnumerable<string> hatalar)
        : base(string.Join(Environment.NewLine, hatalar), "VALIDATION_ERR")
    {
        Hatalar = hatalar.ToList();
    }
}

/// <summary>
/// İstenen kayıt veritabanında bulunamadığında fırlatılır.
/// </summary>
public sealed class KayitBulunamadiException : CrystalPureException
{
    public string VarlikAdi { get; }
    public object? Anahtar { get; }

    public KayitBulunamadiException(string varlikAdi, object? anahtar = null)
        : base(anahtar is null
            ? $"{varlikAdi} kaydı bulunamadı."
            : $"{varlikAdi} (#{anahtar}) kaydı bulunamadı.", "NOT_FOUND")
    {
        VarlikAdi = varlikAdi;
        Anahtar = anahtar;
    }
}

/// <summary>
/// Parça veya filtre stok adedi yetersiz olduğunda fırlatılır.
/// </summary>
public sealed class YetersizStokException : CrystalPureException
{
    public string ParcaAdi { get; }
    public int MevcutStok { get; }
    public int IstenenAdet { get; }

    public YetersizStokException(string parcaAdi, int mevcutStok, int istenenAdet)
        : base($"'{parcaAdi}' için yetersiz stok! Mevcut: {mevcutStok}, İstenen: {istenenAdet}.", "INSUFFICIENT_STOCK")
    {
        ParcaAdi = parcaAdi;
        MevcutStok = mevcutStok;
        IstenenAdet = istenenAdet;
    }
}

/// <summary>
/// Yapay zeka servis çağrılarında veya ML model eğitiminde oluşan hataları temsil eder.
/// </summary>
public sealed class AiServisException : CrystalPureException
{
    public AiServisException(string mesaj)
        : base(mesaj, "AI_ERR")
    {
    }

    public AiServisException(string mesaj, Exception icHata)
        : base(mesaj, icHata, "AI_ERR")
    {
    }
}
