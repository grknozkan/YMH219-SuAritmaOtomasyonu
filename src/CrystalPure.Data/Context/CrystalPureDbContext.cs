using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalPure.Data.Context;

/// <summary>
/// Entity Framework Core SQLite veritabanı bağlamı.
/// 8 ilişkili tablo, TPH (Table-Per-Hierarchy) müşteri kalıtımı ve Fluent API kısıtlarını yapılandırır.
/// </summary>
public class CrystalPureDbContext : DbContext
{
    public CrystalPureDbContext(DbContextOptions<CrystalPureDbContext> options)
        : base(options)
    {
    }

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<BireyselMusteri> BireyselMusteriler => Set<BireyselMusteri>();
    public DbSet<KurumsalMusteri> KurumsalMusteriler => Set<KurumsalMusteri>();
    public DbSet<Teknisyen> Teknisyenler => Set<Teknisyen>();
    public DbSet<CihazModeli> CihazModelleri => Set<CihazModeli>();
    public DbSet<MusteriCihazi> MusteriCihazlari => Set<MusteriCihazi>();
    public DbSet<FiltreParca> FiltreParcalar => Set<FiltreParca>();
    public DbSet<ServisKaydi> ServisKayitlari => Set<ServisKaydi>();
    public DbSet<ServisParcaKullanimi> ServisParcaKullanimlari => Set<ServisParcaKullanimi>();
    public DbSet<OdemeKaydi> OdemeKayitlari => Set<OdemeKaydi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TPH Kalıtım: Musteri -> BireyselMusteri / KurumsalMusteri
        modelBuilder.Entity<Musteri>(entity =>
        {
            entity.ToTable("Musteriler");
            entity.HasKey(m => m.Id);

            entity.HasDiscriminator<MusteriTuru>(m => m.MusteriTuru)
                .HasValue<BireyselMusteri>(MusteriTuru.Bireysel)
                .HasValue<KurumsalMusteri>(MusteriTuru.Kurumsal);

            entity.Property(m => m.MusteriKodu).IsRequired().HasMaxLength(32);
            entity.HasIndex(m => m.MusteriKodu).IsUnique();
            entity.Property(m => m.Ad).IsRequired().HasMaxLength(60);
            entity.Property(m => m.Soyad).IsRequired().HasMaxLength(60);
            entity.Property(m => m.Telefon).IsRequired().HasMaxLength(24);
            entity.Property(m => m.Eposta).HasMaxLength(120);
            entity.Property(m => m.Adres).IsRequired().HasMaxLength(300);
            entity.Property(m => m.Il).HasMaxLength(50);
            entity.Property(m => m.Ilce).HasMaxLength(60);
            entity.Property(m => m.Notlar).HasMaxLength(500);
        });

        modelBuilder.Entity<BireyselMusteri>(entity =>
        {
            entity.Property(b => b.TcKimlikNo).HasMaxLength(11);
        });

        modelBuilder.Entity<KurumsalMusteri>(entity =>
        {
            entity.Property(k => k.FirmaAdi).HasMaxLength(150);
            entity.Property(k => k.VergiNo).HasMaxLength(15);
            entity.Property(k => k.VergiDairesi).HasMaxLength(100);
            entity.Property(k => k.SozlesmeIndirimOrani).HasPrecision(5, 2);
        });

        modelBuilder.Entity<Teknisyen>(entity =>
        {
            entity.ToTable("Teknisyenler");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.SicilNo).IsRequired().HasMaxLength(30);
            entity.HasIndex(t => t.SicilNo).IsUnique();
            entity.Property(t => t.Ad).IsRequired().HasMaxLength(60);
            entity.Property(t => t.Soyad).IsRequired().HasMaxLength(60);
            entity.Property(t => t.Telefon).IsRequired().HasMaxLength(24);
            entity.Property(t => t.UzmanlikAlani).HasMaxLength(120);
            entity.Property(t => t.Bolge).HasMaxLength(80);
            entity.Property(t => t.SaatlikUcret).HasPrecision(10, 2);
        });

        modelBuilder.Entity<CihazModeli>(entity =>
        {
            entity.ToTable("CihazModelleri");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Marka).IsRequired().HasMaxLength(80);
            entity.Property(c => c.ModelAdi).IsRequired().HasMaxLength(100);
            entity.Property(c => c.SatisFiyati).HasPrecision(12, 2);
            entity.Property(c => c.Aciklama).HasMaxLength(400);
        });

        modelBuilder.Entity<MusteriCihazi>(entity =>
        {
            entity.ToTable("MusteriCihazlari");
            entity.HasKey(mc => mc.Id);
            entity.Property(mc => mc.SeriNo).IsRequired().HasMaxLength(50);
            entity.HasIndex(mc => mc.SeriNo).IsUnique();
            entity.Property(mc => mc.KurulumAdresi).HasMaxLength(300);

            entity.HasOne(mc => mc.Musteri)
                .WithMany(m => m.Cihazlar)
                .HasForeignKey(mc => mc.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(mc => mc.CihazModeli)
                .WithMany(cm => cm.MusteriCihazlari)
                .HasForeignKey(mc => mc.CihazModeliId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FiltreParca>(entity =>
        {
            entity.ToTable("FiltreParcalar");
            entity.HasKey(fp => fp.Id);
            entity.Property(fp => fp.ParcaKodu).IsRequired().HasMaxLength(32);
            entity.HasIndex(fp => fp.ParcaKodu).IsUnique();
            entity.Property(fp => fp.ParcaAdi).IsRequired().HasMaxLength(120);
            entity.Property(fp => fp.Kategori).HasMaxLength(60);
            entity.Property(fp => fp.BirimFiyat).HasPrecision(10, 2);
            entity.Property(fp => fp.Tedarikci).HasMaxLength(100);
        });

        modelBuilder.Entity<ServisKaydi>(entity =>
        {
            entity.ToTable("ServisKayitlari");
            entity.HasKey(sk => sk.Id);
            entity.Property(sk => sk.ServisNo).IsRequired().HasMaxLength(32);
            entity.HasIndex(sk => sk.ServisNo).IsUnique();
            entity.Property(sk => sk.SikayetAciklama).HasMaxLength(600);
            entity.Property(sk => sk.YapilanIslemOzeti).HasMaxLength(1000);
            entity.Property(sk => sk.UygulananFiyatStratejisi).HasMaxLength(80);
            entity.Property(sk => sk.IscilikUcreti).HasPrecision(10, 2);
            entity.Property(sk => sk.ParcaToplamTutari).HasPrecision(10, 2);
            entity.Property(sk => sk.IndirimTutari).HasPrecision(10, 2);
            entity.Property(sk => sk.ToplamTutar).HasPrecision(12, 2);

            entity.HasOne(sk => sk.MusteriCihazi)
                .WithMany(mc => mc.ServisKayitlari)
                .HasForeignKey(sk => sk.MusteriCihaziId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sk => sk.Teknisyen)
                .WithMany(t => t.ServisKayitlari)
                .HasForeignKey(sk => sk.TeknisyenId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ServisParcaKullanimi>(entity =>
        {
            entity.ToTable("ServisParcaKullanimlari");
            entity.HasKey(sp => sp.Id);
            entity.Property(sp => sp.BirimFiyat).HasPrecision(10, 2);

            entity.HasOne(sp => sp.ServisKaydi)
                .WithMany(sk => sk.KullanilanParcalar)
                .HasForeignKey(sp => sp.ServisKaydiId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sp => sp.FiltreParca)
                .WithMany(fp => fp.ServisKullanimlari)
                .HasForeignKey(sp => sp.FiltreParcaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OdemeKaydi>(entity =>
        {
            entity.ToTable("OdemeKayitlari");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Tutar).HasPrecision(12, 2);
            entity.Property(o => o.MakbuzNo).HasMaxLength(40);
            entity.Property(o => o.Aciklama).HasMaxLength(300);

            entity.HasOne(o => o.ServisKaydi)
                .WithMany(sk => sk.Odemeler)
                .HasForeignKey(o => o.ServisKaydiId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
