# 💧 CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu

**YMH 219 Nesne Tabanlı Programlama (2. Sınıf) Dönem Projesi**

Su arıtma cihazı satışı, montajı, periyodik filtre bakımı, su kalitesi (TDS) ölçümü, yedek parça envanteri ve saha servis operasyonlarını tek bir kurumsal masaüstü uygulamasında yöneten; **C# / .NET 10**, **DevExpress WinForms 26.2**, **Entity Framework Core (SQLite)** ve **ML.NET + Çok Sağlayıcılı Yapay Zeka (Gemini / OpenAI / Ollama / Çevrimdışı Akıllı Motor)** ile geliştirilmiş katmanlı bir otomasyon sistemidir.

---

## ✨ Öne Çıkan Özellikler

- **Yönetici Özeti (Dashboard):** 6 canlı KPI kartı, DevExpress `ChartControl` ile son 6 aylık servis gelir grafiği, cihaz kategorisi dağılımı (Doughnut) ve bakımı geciken/yaklaşan cihaz uyarı listesi.
- **Müşteri Yönetimi (Bireysel & Kurumsal — TPH Kalıtım):** Bireysel müşteriler için TC Kimlik ve sadakat indirimi (%5), kurumsal müşteriler için firma ünvanı, vergi numarası ve sözleşme indirimi (%0–%40) ile polimorfik yönetim.
- **Cihaz Kurulum & Periyodik Bakım Takibi:** Seri numarası, kurulum/garanti/sonraki bakım tarihi takibi, giriş ve çıkış suyu TDS (ppm) değerleri, bakımı geciken cihazlar için koşullu satır renklendirmesi.
- **Servis & Bakım İş Emirleri:**
  - Canlı parça sepeti ve otomatik stok düşümü (`YetersizStokException` koruması) + iptalde stoka otomatik iade.
  - **Polimorfik Ücretlendirme Stratejisi:** Garanti kapsamındaki arızalarda işçilik otomatik ücretsiz; kurumsal sözleşme veya sadakat indirimi otomatik uygulanır.
  - Servis tamamlamada giriş/çıkış TDS ölçümü, memnuniyet puanı ve cihazın sonraki bakım tarihinin otomatik güncellenmesi.
  - Kısmi/tam tahsilat ve makbuz kaydı (`OdemeKaydi`).
- **Filtre & Yedek Parça Envanteri:** Kritik stok eşiği uyarıları, hızlı `+5 Stok Girişi` / `-1 Stok Çıkışı` aksiyonları.
- **Raporlama & Dışa Aktarma:** DevExpress `XtraReport` ile A4 Teknik Servis Formu önizleme/yazdırma; tüm tablolardan tek tıkla **Excel (`.xlsx`)** ve **PDF** dışa aktarma.
- **Yapay Zeka Entegrasyonu (İki Katmanlı):**
  1. **Yerel Makine Öğrenmesi (ML.NET 4.0):** `SdcaMaximumEntropy` (çok sınıflı bakım riski sınıflandırması: *Düşük / Orta / Yüksek / Kritik*) + `SdcaRegression` (kalan güvenli filtre günü tahmini). Tamamen çevrimdışı ve API anahtarsız çalışır.
  2. **CrystalAI Sohbet ve Teşhis Asistanı (`HttpClient`):** Google Gemini, OpenAI-uyumlu API ve yerel Ollama desteği + API anahtarı/internet olmadığında canlı SQLite verileriyle çalışan **Yerel Akıllı Motor** (otomatik fallback).

---

## 🏗️ Katmanlı Mimari & Çözüm Yapısı

```text
YMH219-SuAritmaOtomasyonu/
├── CrystalPure.slnx
├── src/
│   ├── CrystalPure.Core/          # Varlıklar (Entities), Soyut Sınıflar, Enums, DTOs, Özel İstisnalar, Arayüzler
│   ├── CrystalPure.Data/          # EF Core SQLite DbContext, Fluent API, Generic Repository<T>, UnitOfWork, SeedData
│   ├── CrystalPure.Business/      # İş Servisleri, Polimorfik Fiyat Stratejileri, ML.NET & Çok Sağlayıcılı AI Motoru
│   └── CrystalPure.UI/            # DevExpress WinForms 26.2 (RibbonForm, Accordion, Grid, Chart, XtraReport)
├── tests/
│   └── CrystalPure.Tests/         # MSTest Birim & Entegrasyon Testleri (OOP, İş Kuralları, ML.NET, AI Fallback)
└── docs/
    ├── PROJE_RAPORU.md           # Föyde istenen 8 başlıklı yazılı proje raporu
    └── DEMO_SENARYOSU.md         # Canlı sunum & demo akış rehberi
```

---

## 🧠 Nesne Tabanlı Programlama (OOP) Kavramları Haritası

| OOP Kavramı | Uygulandığı Yerler | Açıklama |
| :--- | :--- | :--- |
| **Soyutlama (Abstraction)** | `BaseEntity`, `Kisi`, `Musteri` | Ortak kimlik, zaman damgası, kişi bilgileri ve müşteri davranışları soyut temel sınıflarda toplanmıştır. |
| **Kalıtım (Inheritance)** | `BaseEntity → Kisi → Musteri → BireyselMusteri / KurumsalMusteri` ve `Kisi → Teknisyen` | Çok seviyeli kalıtım hiyerarşisi ve EF Core TPH (Table-Per-Hierarchy) veritabanı eşlemesi. |
| **Çok Biçimlilik (Polymorphism)** | `Musteri.IndirimOraniGetir()`, `GorunenAdGetir()`, `IServisUcretStratejisi`, `IAiSaglayici` | Bireysel/Kurumsal indirimleri, Garanti/Kurumsal/Standart ücret stratejileri ve 4 farklı AI sağlayıcısı çalışma zamanında polimorfik çalışır. |
| **Kapsülleme (Encapsulation)** | Tüm varlıklarda `private` alanlar, `Clamp` korumaları, `StokDus()`, `StokEkle()`, `Tamamla()` | Geçersiz TDS, negatif fiyat/stok ve kontrolsüz durum geçişleri sınıf içinde engellenir. |
| **Arayüzler (Interfaces)** | `IDogrulanabilir`, `IRepository<T>`, `IUnitOfWork`, `IServisUcretStratejisi`, `IAiSaglayici`, servis arayüzleri | Katmanlar arası gevşek bağlılık (Dependency Inversion) ve test edilebilirlik sağlar. |
| **Generic & Koleksiyonlar** | `Repository<T> where T : BaseEntity`, `List<T>`, `Dictionary<string, decimal>`, `ICollection<T>` | Tekrarlı veri erişim kodunu ortadan kaldıran generic repository ve analitik sözlükler. |
| **İstisna Yönetimi (Exceptions)** | `CrystalPureException` → `DogrulamaException`, `YetersizStokException`, `KayitBulunamadiException`, `AiServisException` | Özel domain istisna hiyerarşisi + UI katmanında merkezi `try/catch`, kullanıcı dostu `XtraMessageBox` ve dosya günlüğü. |

---

## 🗄️ Veritabanı Tasarımı (ER Diyagramı — SQLite / EF Core)

```mermaid
erDiagram
    Musteriler ||--o{ MusteriCihazlari : "sahiptir"
    CihazModelleri ||--o{ MusteriCihazlari : "modelidir"
    MusteriCihazlari ||--o{ ServisKayitlari : "servis_gorur"
    Teknisyenler ||--o{ ServisKayitlari : "uygular"
    ServisKayitlari ||--o{ ServisParcaKullanimlari : "kullanir"
    FiltreParcalar ||--o{ ServisParcaKullanimlari : "stoktan_duser"
    ServisKayitlari ||--o{ OdemeKayitlari : "tahsil_edilir"

    Musteriler {
        int Id PK
        string MusteriKodu UK
        int MusteriTuru "TPH Discriminator (1:Bireysel, 2:Kurumsal)"
        string Ad
        string Soyad
        string Telefon
        string Adres
        int HaneKisiSayisi
        string TcKimlikNo
        bool SadakatUyesiMi
        string FirmaAdi
        string VergiNo
        decimal SozlesmeIndirimOrani
    }
    CihazModelleri {
        int Id PK
        string Marka
        string ModelAdi
        int Kategori
        int AsamaSayisi
        int FiltreDegisimPeriyoduAy
        int GarantiSuresiAy
        decimal SatisFiyati
    }
    MusteriCihazlari {
        int Id PK
        int MusteriId FK
        int CihazModeliId FK
        string SeriNo UK
        date KurulumTarihi
        date SonBakimTarihi
        date SonrakiBakimTarihi
        date GarantiBitisTarihi
        int SonGirisTdsPpm
        int SonCikisTdsPpm
    }
    ServisKayitlari {
        int Id PK
        string ServisNo UK
        int MusteriCihaziId FK
        int TeknisyenId FK
        int IslemTuru
        int Durum
        decimal IscilikUcreti
        decimal ParcaToplamTutari
        decimal IndirimTutari
        decimal ToplamTutar
    }
    FiltreParcalar {
        int Id PK
        string ParcaKodu UK
        string ParcaAdi
        int StokAdedi
        int KritikStokEsigi
        decimal BirimFiyat
    }
    ServisParcaKullanimlari {
        int Id PK
        int ServisKaydiId FK
        int FiltreParcaId FK
        int Adet
        decimal BirimFiyat
    }
    OdemeKayitlari {
        int Id PK
        int ServisKaydiId FK
        datetime OdemeTarihi
        decimal Tutar
        int OdemeYontemi
        string MakbuzNo
    }
    Teknisyenler {
        int Id PK
        string SicilNo UK
        string Ad
        string Soyad
        string UzmanlikAlani
        string Bolge
        decimal SaatlikUcret
    }
```

---

## 🛠️ Kullanılan Teknolojiler

- **Dil & Çatı:** C# 13 / .NET 10 (`net10.0` & `net10.0-windows`)
- **IDE:** Visual Studio 2026
- **Arayüz Bileşenleri:** DevExpress WinForms `26.2.3` (`DevExpress.Win`, `DevExpress.Win.BonusSkins`, `DevExpress.Win.Charts`, `DevExpress.Win.Reporting`)
- **Veritabanı & ORM:** SQLite + Entity Framework Core `10.0.16`
- **Yapay Zeka & ML:** `Microsoft.ML 4.0.0` (ML.NET) + `HttpClient` (Google Gemini, OpenAI, Ollama) + Yerel DB-Farkındalıklı Akıllı Motor
- **Test:** MSTest + `Microsoft.EntityFrameworkCore.InMemory`

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
1. **Visual Studio 2026** (veya **.NET 10 SDK**)
2. **DevExpress WinForms 26.2** (30 günlük ücretsiz deneme sürümü veya lisanslı kurulum — Unified Installer yerel NuGet akışını otomatik ekler).

### Adımlar
```bash
# 1. Depoyu klonlayın
git clone https://github.com/grknozkan/YMH219-SuAritmaOtomasyonu.git
cd YMH219-SuAritmaOtomasyonu

# 2. Bağımlılıkları geri yükleyin ve derleyin
dotnet restore CrystalPure.slnx
dotnet build CrystalPure.slnx

# 3. Birim testlerini çalıştırın
dotnet test CrystalPure.slnx

# 4. Masaüstü uygulamasını başlatın
dotnet run --project src/CrystalPure.UI/CrystalPure.UI.csproj
```

> **Not:** İlk çalıştırmada SQLite veritabanı `%LOCALAPPDATA%\CrystalPure\crystalpure.db` konumunda otomatik oluşturulur ve 8 müşteri, 8 kurulu cihaz, 10 filtre/parça, 3 teknisyen ve 8 servis kaydıyla tohumlanır.

### 🔐 Yapay Zeka API Anahtarı Güvenliği
- Hiçbir API anahtarı, parola veya bağlantı dizesi kaynak koda gömülmemiştir (`.gitignore` ile hariç tutulmuştur).
- Uygulama varsayılan olarak **API anahtarı gerektirmeden** `ML.NET` + `CrystalAI Yerel Akıllı Motor` ile tam işlevsel çalışır.
- İsteğe bağlı olarak **Google Gemini**, **OpenAI** veya yerel **Ollama** kullanmak için:
  - Uygulama içindeki **Yapay Zeka → AI Sağlayıcı Ayarları** penceresinden anahtarınızı girebilirsiniz (yalnızca yerel `%LOCALAPPDATA%\CrystalPure\ai_settings.local.json` dosyasında saklanır), **veya**
  - Ortam değişkeni tanımlayabilirsiniz: `CRYSTALPURE_GEMINI_API_KEY` / `CRYSTALPURE_OPENAI_API_KEY`.

---

## 📄 Ek Dokümantasyon
- 📘 [Yazılı Proje Raporu (8 Başlıklı)](docs/PROJE_RAPORU.md)
- 🎤 [Canlı Sunum / Demo Senaryosu](docs/DEMO_SENARYOSU.md)
