using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Data.Context;

/// <summary>
/// SQLite dosya yolu veya özel DbContextOptions ile veritabanı bağlamı üreten yardımcı fabrika.
/// </summary>
public static class CrystalPureDbContextFactory
{
    public static string VarsayilanVeritabaniYoluGetir(string dosyaAdi = "crystalpure.db")
    {
        var uygulamaVeriKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CrystalPure");
        Directory.CreateDirectory(uygulamaVeriKlasoru);
        return Path.Combine(uygulamaVeriKlasoru, dosyaAdi);
    }

    public static CrystalPureDbContext SqliteIleOlustur(string? dbDosyaYolu = null)
    {
        var yol = string.IsNullOrWhiteSpace(dbDosyaYolu)
            ? VarsayilanVeritabaniYoluGetir()
            : dbDosyaYolu;

        var klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrWhiteSpace(klasor))
            Directory.CreateDirectory(klasor);

        var options = new DbContextOptionsBuilder<CrystalPureDbContext>()
            .UseSqlite($"Data Source={yol}")
            .Options;

        return new CrystalPureDbContext(options);
    }
}
