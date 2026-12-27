using Microsoft.EntityFrameworkCore;

namespace AquaServis.Data.Context;

/// <summary>
/// SQLite dosya yolu veya özel DbContextOptions ile veritabanı bağlamı üreten yardımcı fabrika.
/// </summary>
public static class AquaServisDbContextFactory
{
    public static string VarsayilanVeritabaniYoluGetir(string dosyaAdi = "aquaservis.db")
    {
        var uygulamaVeriKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AquaServis");
        Directory.CreateDirectory(uygulamaVeriKlasoru);
        return Path.Combine(uygulamaVeriKlasoru, dosyaAdi);
    }

    public static AquaServisDbContext SqliteIleOlustur(string? dbDosyaYolu = null)
    {
        var yol = string.IsNullOrWhiteSpace(dbDosyaYolu)
            ? VarsayilanVeritabaniYoluGetir()
            : dbDosyaYolu;

        var klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrWhiteSpace(klasor))
            Directory.CreateDirectory(klasor);

        var options = new DbContextOptionsBuilder<AquaServisDbContext>()
            .UseSqlite($"Data Source={yol}")
            .Options;

        return new AquaServisDbContext(options);
    }
}
