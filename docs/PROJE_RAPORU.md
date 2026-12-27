# DÖNEM PROJESİ RAPORU

---

## 1. Kapak

| Alan | Bilgi |
| :--- | :--- |
| **Ders** | YMH 219 — Nesne Tabanlı Programlama (2. Sınıf) |
| **Proje Adı** | **CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu** |
| **Öğrenci Adı Soyadı** | Gürkan Özkan *(gerekirse ad-soyad ve öğrenci numaranızı güncelleyin)* |
| **Öğrenci Numarası** | `[Öğrenci Numaranızı Yazınız]` |
| **Geliştirme Ortamı** | Visual Studio 2026 & C# (.NET 10 Windows Forms) |
| **GitHub Deposu** | https://github.com/grknozkan/YMH219-SuAritmaOtomasyonu |
| **Teslim Tarihi** | Aralık 2026 |

---

## 2. Özet ve Projenin Amacı

Su arıtma sistemleri sektöründe faaliyet gösteren işletmeler; bireysel ve kurumsal müşterilerin kurulu cihazlarını, garanti sürelerini, 6–12 aylık periyodik filtre değişim takvimlerini, şebeke giriş/çıkış su kalitesi (**TDS — ppm**) ölçümlerini, yedek parça envanterini ve saha teknisyenlerinin iş emirlerini eş zamanlı yönetmek zorundadır. Bu süreçlerin dağınık tablolar veya manuel defterlerle yürütülmesi; geciken filtre bakımları, hatalı stok takibi ve gelir kaybına yol açmaktadır.

Bu projenin amacı; **Nesne Tabanlı Programlama (OOP)** dersinde öğrenilen soyutlama, kapsülleme, kalıtım, çok biçimlilik, arayüzler, generic yapılar, özel istisna yönetimi ve katmanlı mimari ilkelerini gerçek bir iş problemi üzerinde uygulayarak **çalışan, veritabanı destekli, DevExpress arayüzlü ve yapay zeka destekli** bir masaüstü otomasyon uygulaması ortaya koymaktır.

---

## 3. Kullanılan Teknolojiler

| Katman / Alan | Seçilen Teknoloji | Seçim Gerekçesi |
| :--- | :--- | :--- |
| **Dil & Platform** | C# 13 / .NET 10 (`net10.0-windows`) | Modern dil özellikleri, güçlü tip güvenliği ve Visual Studio 2026 uyumu. |
| **Masaüstü Arayüz** | **DevExpress WinForms 26.2.3** (`RibbonForm`, `AccordionControl`, `GridControl`, `ChartControl`, `XtraEditors`, `XtraReport`) | Kurumsal görünüm, yerleşik filtreleme/gruplama, tema desteği (WXI, Office 2019, The Bezier), grafik ve PDF/Excel raporlama. |
| **Veritabanı & ORM** | **SQLite** + **Entity Framework Core 10** | Kurulum gerektirmeyen taşınabilir dosya veritabanı; Code-First Fluent API ile ilişkisel bütünlük ve TPH kalıtım desteği. |
| **Yerel Makine Öğrenmesi** | **ML.NET 4.0** (`SdcaMaximumEntropy` + `SdcaRegression`) | İnternet veya API anahtarı gerektirmeden cihazların bakım risk seviyesini sınıflandırır ve tahmini kalan güvenli filtre gününü hesaplar. |
| **Yapay Zeka Sohbet / Teşhis** | **HttpClient** (Google Gemini, OpenAI, Yerel Ollama) + **Çevrimdışı Akıllı Motor** | Bulut/yerel LLM entegrasyonu yanında anahtarsız ortamda otomatik fallback ile kesintisiz doğal dil sorgulama, TDS arıza teşhisi ve WhatsApp hatırlatma metni üretimi. |
| **Sürüm Kontrolü & Test** | **Git / GitHub** + **MSTest** + EF Core InMemory | 25+ aşamalı anlamlı commit geçmişi ve otomatik doğrulanmış birim/entegrasyon testleri. |

---

## 4. Veritabanı Tasarımı (Tablolar, İlişkiler ve ER Şeması)

Veritabanı, Microsoft Access kullanılmadan **SQLite** üzerinde **8 ilişkili tablo** ile 3. Normal Form (3NF) ilkelerine uygun tasarlanmıştır. `Musteriler` tablosu, Entity Framework Core **TPH (Table-Per-Hierarchy)** kalıtımı ile hem `BireyselMusteri` hem `KurumsalMusteri` alt sınıflarını `MusteriTuru` ayrıştırıcısı üzerinden saklar.

### Tablo Özeti
1. **`Musteriler`**: Bireysel (TCKN, Sadakat) ve Kurumsal (Firma Adı, Vergi No, Sözleşme İndirimi) müşterileri tutar.
2. **`Teknisyenler`**: Saha ekibi sicil, uzmanlık, bölge ve saatlik ücret bilgilerini saklar.
3. **`CihazModelleri`**: Arıtma cihazı katalog bilgileri (aşama sayısı, filtre değişim periyodu, garanti süresi).
4. **`MusteriCihazlari`**: Müşteriye kurulu fiziksel cihazlar, seri numarası, garanti bitiş, sonraki bakım tarihi ve son giriş/çıkış TDS (ppm) değerleri.
5. **`FiltreParcalar`**: Sediment, GAC, CTO, RO Membran, Post Karbon, Alkali filtre ve pompa/tank stokları ile kritik stok eşikleri.
6. **`ServisKayitlari`**: Kurulum, periyodik bakım, filtre değişimi ve arıza onarımı iş emirleri, TDS ölçümleri ve uygulanan fiyat stratejisi.
7. **`ServisParcaKullanimlari`**: `ServisKayitlari` ile `FiltreParcalar` arasındaki çoka-çok ilişki köprüsü (adet, birim fiyat).
8. **`OdemeKayitlari`**: Servis iş emirlerine ait tahsilatlar (Nakit, Kredi Kartı, Havale/EFT, Cari Hesap) ve makbuz numaraları.

### ER Diyagramı

```mermaid
erDiagram
    Musteriler ||--o{ MusteriCihazlari : "1:N"
    CihazModelleri ||--o{ MusteriCihazlari : "1:N"
    MusteriCihazlari ||--o{ ServisKayitlari : "1:N"
    Teknisyenler ||--o{ ServisKayitlari : "1:N"
    ServisKayitlari ||--o{ ServisParcaKullanimlari : "1:N"
    FiltreParcalar ||--o{ ServisParcaKullanimlari : "1:N"
    ServisKayitlari ||--o{ OdemeKayitlari : "1:N"
```

---

## 5. Sınıf Yapısı ve Mimari (UML & OOP Kararları)

Uygulama 4 ana katman + 1 test projesinden oluşur:
- **`CrystalPure.Core`**: Varlıklar, soyut sınıflar, enum'lar, DTO'lar, arayüzler ve özel istisnalar (hiçbir dış pakete bağımlı değildir).
- **`CrystalPure.Data`**: `CrystalPureDbContext`, Generic `Repository<T>`, `UnitOfWork`, `DatabaseInitializer`.
- **`CrystalPure.Business`**: İş kuralları servisleri, Strateji Deseni fiyatlandırma motoru, ML.NET ve çok sağlayıcılı AI orkestratörü.
- **`CrystalPure.UI`**: DevExpress WinForms arayüzü ve `XtraReport`.

### Sınıf Diyagramı (UML)

```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
        +bool AktifMi
        +virtual OzetBilgiGetir() string
    }
    class IDogrulanabilir {
        <<interface>>
        +DogrulamaHatalariniGetir() List~string~
        +Dogrula() void
    }
    class Kisi {
        <<abstract>>
        +string Ad
        +string Soyad
        +string Telefon
        +abstract RolGetir() string
        +virtual GorunenAdGetir() string
    }
    class Musteri {
        <<abstract>>
        +string MusteriKodu
        +int HaneKisiSayisi
        +abstract IndirimOraniGetir() decimal
        +abstract KimlikBilgisiGetir() string
    }
    class BireyselMusteri {
        +string TcKimlikNo
        +bool SadakatUyesiMi
        +override IndirimOraniGetir() decimal
    }
    class KurumsalMusteri {
        +string FirmaAdi
        +string VergiNo
        +decimal SozlesmeIndirimOrani
        +override IndirimOraniGetir() decimal
    }
    class Teknisyen {
        +string SicilNo
        +string UzmanlikAlani
        +decimal SaatlikUcret
    }
    class IServisUcretStratejisi {
        <<interface>>
        +UygunMu(...) bool
        +Hesapla(...) ServisUcretHesapDto
    }
    class IAiSaglayici {
        <<interface>>
        +YanitUretAsync(...) Task~AiYanitDto~
    }

    BaseEntity <|-- Kisi
    IDogrulanabilir <|.. Kisi
    Kisi <|-- Musteri
    Kisi <|-- Teknisyen
    Musteri <|-- BireyselMusteri
    Musteri <|-- KurumsalMusteri
    IServisUcretStratejisi <|.. GarantiKapsamiUcretStratejisi
    IServisUcretStratejisi <|.. KurumsalSozlesmeUcretStratejisi
    IServisUcretStratejisi <|.. StandartUcretStratejisi
    IAiSaglayici <|.. GoogleGeminiSaglayici
    IAiSaglayici <|.. OpenAiUyumluSaglayici
    IAiSaglayici <|.. OllamaYerelSaglayici
    IAiSaglayici <|.. CevrimdisiAkilliSaglayici
```

### Öne Çıkan OOP Kararları
1. **Strateji Deseni (Polymorphism):** `ServisUcretHesaplayici`, if-else yığınları yerine `IServisUcretStratejisi` listesi üzerinden en uygun tarifeyi (Garanti Kapsamı → Kurumsal Sözleşme → Standart/Sadakat) çalışma zamanında seçer.
2. **Domain Kapsülleme:** `FiltreParca.StokDus(adet)` metodu stok yetersizse doğrudan `YetersizStokException` fırlatır; `MusteriCihazi.BakimTamamlandiOlarakGuncelle(...)` bakım sonrası tarih ve TDS geçişini tek atomik davranışta tutar.
3. **Generic Repository & UnitOfWork:** 8 farklı tablonun ortak veri erişim kodları `Repository<T> where T : BaseEntity` içinde tekilleştirilmiştir.

---

## 6. Ekran Görüntüleri ile Uygulamanın Tanıtımı

*(Teslim öncesinde uygulamayı Visual Studio 2026 ile çalıştırıp aşağıdaki 6 ekranın canlı görüntülerini `docs/screenshots/` klasörüne ekleyerek rapora dahil edebilirsiniz.)*

1. **Yönetici Özeti (Dashboard):** 6 KPI kartı, 6 aylık gelir `ChartControl` bar grafiği, cihaz kategorisi Doughnut grafiği ve bakımı geciken cihaz listesi.
2. **Müşteri Yönetimi & Polimorfik Ekleme Formu:** Bireysel/Kurumsal ayrımı, otomatik indirim ve DevExpress `GridControl` filtreleme.
3. **Cihaz & Periyodik Bakım Takibi:** Kırmızı/sarı koşullu satır vurgusu ve TDS değerleri.
4. **Servis İş Emri & Canlı Ücret Önizleme + XtraReport:** Parça sepeti, polimorfik tarife hesaplaması, TDS tamamlama, tahsilat ve A4 Teknik Servis Formu önizlemesi.
5. **Filtre & Parça Stok Yönetimi:** Kritik stok uyarıları ve hızlı stok giriş/çıkış butonları.
6. **ML.NET Bakım Riski Tahmini & CrystalAI Asistanı:** Risk sınıflandırması (% güven skoru, tahmini kalan güvenli gün) ve doğal dil soru-cevap ekranı.

---

## 7. Karşılaşılan Zorluklar ve Çözümler

| Karşılaşılan Zorluk | Uygulanan Çözüm |
| :--- | :--- |
| **Bireysel ve Kurumsal müşteri farklı alanlarının tek tabloda yönetilmesi** | EF Core TPH (`HasDiscriminator<MusteriTuru>`) yapısı ve UI tarafında dinamik açılıp kapanan DevExpress `GroupControl` panelleri kullanıldı. |
| **API anahtarı olmadan canlı demoda yapay zeka özelliğinin çalışabilmesi** | Çift katmanlı AI mimarisi kuruldu: yerel `ML.NET 4.0` modelleri tamamen çevrimdışı eğitilir; sohbet asistanında bulut API anahtarı yoksa veya ağ kesilirse canlı SQLite verileriyle çalışan `CevrimdisiAkilliSaglayici` otomatik devreye girer. |
| **Servis iptali veya silme sırasında veri ve stok tutarlılığı** | Servis iptal edildiğinde kullanılan tüm parçalar otomatik stoka iade edilir; geçmiş işlem kaydı bulunan müşteri/cihaz/teknisyen kayıtları fiziksel silinmek yerine `AktifMi = false` ile pasife alınır. |
| **DevExpress 26.2 ve .NET 10 uyumluluğu** | Çözüm `.NET 10` LTS (`net10.0-windows`) hedefiyle oluşturuldu ve DevExpress 26.2.3 paketleriyle 0 hata ile derlendi. |

---

## 8. Sonuç, GitHub Bağlantısı, Kaynaklar ve Akademik Dürüstlük

**Sonuç:** CrystalPure projesi, su arıtma servis işletmelerinin uçtan uca tüm müşteri, cihaz, bakım, stok, finans ve akıllı öngörü süreçlerini kapsayan, 10/10 birim/entegrasyon testi geçen ve föydeki tüm teknik ve OOP gereksinimlerini karşılayan tam işlevsel bir masaüstü uygulamasıdır.

- **GitHub Deposu:** https://github.com/grknozkan/YMH219-SuAritmaOtomasyonu

### Kaynaklar
- Microsoft .NET & C# Belgeleri: https://learn.microsoft.com/dotnet/
- Entity Framework Core Belgeleri: https://learn.microsoft.com/ef/core/
- DevExpress WinForms 26.2 Belgeleri: https://docs.devexpress.com/WindowsForms/
- ML.NET Makine Öğrenmesi Belgeleri: https://learn.microsoft.com/dotnet/machine-learning/

### Akademik Dürüstlük ve Yapay Zeka Kullanım Beyanı
Föy Madde 8 doğrultusunda; bu projede yapay zeka hem **uygulama içi özellik** olarak (`ML.NET` bakım riski tahmin motoru + Gemini/OpenAI/Ollama/Çevrimdışı Asistan) hem de mimari planlama, kod gözden geçirme ve test senaryoları yazımında geliştirme yardımcısı olarak kullanılmıştır. Hiçbir API anahtarı, parola veya hassas bağlantı dizesi kaynak koduna veya GitHub reposuna yüklenmemiştir.
