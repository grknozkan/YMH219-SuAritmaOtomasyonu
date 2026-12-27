# 💎 CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu

**Fırat Üniversitesi — Teknoloji Fakültesi — Yazılım Mühendisliği Bölümü**  
**YMH219 – Nesne Tabanlı Programlama (2. Sınıf) Dönem Projesi**

Su arıtma cihazı kurulumu, garanti, periyodik filtre bakımı, su kalitesi (**TDS — ppm**) ölçümü, filtre/yedek parça envanteri, saha teknisyeni görevlendirmesi ve tahsilat süreçlerini yöneten; **C# / .NET 10**, **DevExpress WinForms 26.2**, **Entity Framework Core (SQLite)** ve **ML.NET + CrystalAI (Gemini / OpenAI / Ollama / Çevrimdışı Akıllı Motor)** ile geliştirilmiş 4 katmanlı masaüstü otomasyon sistemidir.

![CrystalPure Yönetici Özeti](docs/screenshots/01_dashboard.png)

---

## ✨ Öne Çıkan Özellikler

- **Yönetici Özeti (Dashboard):** 6 canlı KPI kartı, DevExpress `ChartControl` ile son 6 aylık servis gelir grafiği, cihaz kategorisi Doughnut grafiği ve bakımı geciken/yaklaşan cihaz uyarı tablosu.
- **Müşteri Yönetimi (TPH Kalıtım):** Bireysel müşteriler için TCKN & sadakat indirimi (%5), kurumsal müşteriler için firma ünvanı, VKN & sözleşme indirimi (%0–%40).
- **Cihaz & Periyodik Bakım Takibi:** Seri numarası, kurulum/garanti/sonraki bakım tarihi, şebeke giriş & arıtılmış çıkış TDS (ppm) değerleri ve geciken bakımlar için renkli satır vurgusu.
- **Servis & Bakım İş Emirleri:** Parça sepeti ile otomatik stok düşümü (`YetersizStokException` koruması), iptalde stoka otomatik iade, **polimorfik ücretlendirme stratejisi** (Garanti Ücretsiz İşçilik / Kurumsal Sözleşme / Standart-Sadakat), TDS tamamlama ve tahsilat takibi.
- **Raporlama & Dışa Aktarma:** DevExpress `XtraReport` ile A4 PDF Teknik Servis Formu ([örnek PDF](docs/outputs/CrystalPure_Ornek_Servis_Formu.pdf)); tüm tablolardan tek tıkla Excel (`.xlsx`) ve PDF dışa aktarımı.
- **İki Katmanlı Yapay Zeka:**
  1. **ML.NET 4.0 Yerel Bakım Riski Tahmini:** `SdcaMaximumEntropy` (risk sınıflandırma) + `SdcaRegression` (tahmini kalan güvenli filtre günü) — tamamen çevrimdışı ve API anahtarsız çalışır.
  2. **CrystalAI Asistanı (`HttpClient`):** Google Gemini, OpenAI, yerel Ollama desteği + anahtarsız ortamda canlı SQLite verileriyle çalışan **Yerel Akıllı Motor** (otomatik fallback).
- **Windows Kurulum Sihirbazı:** `setup/build-setup.ps1` ile üretilen 3 adımlı **`CrystalPureSetup.exe`** kurulum paketi (`CrystalPure.Setup` + `Inno Setup`).

---

## 🏗️ Çözüm ve Klasör Yapısı

```text
YMH219-SuAritmaOtomasyonu/
├── CrystalPure.slnx
├── src/
│   ├── CrystalPure.Core/         # Soyut sınıflar, Varlıklar, Enums, DTOs, Özel İstisnalar, Arayüzler
│   ├── CrystalPure.Data/         # EF Core SQLite DbContext, Fluent API, Generic Repository<T>, UnitOfWork, SeedData
│   ├── CrystalPure.Business/     # İş Servisleri, Polimorfik Ücret Stratejileri, ML.NET & CrystalAI
│   └── CrystalPure.UI/           # DevExpress 26.2 WinForms (Ribbon, Accordion, Grid, Chart, XtraReport)
├── tests/
│   └── CrystalPure.Tests/        # MSTest Birim & Entegrasyon Testleri (10/10)
├── setup/
│   ├── CrystalPure.Setup/        # 3 Adımlı Windows Kurulum Sihirbazı (CrystalPureSetup.exe)
│   ├── CrystalPureSetup.iss      # Inno Setup 6 betiği
│   └── build-setup.ps1           # Otomatik Release publish & Setup derleyici
└── docs/
    ├── PROJE_RAPORU.md           # Fırat Üniv. YMH219 şablonuna uygun yazılı proje raporu
    ├── CrystalPure_Proje_Raporu.docx  # Teslime hazır Word raporu (tüm görseller gömülü)
    ├── DEMO_SENARYOSU.md         # Canlı sunum rehberi
    ├── diagrams/                 # Gantt, ER ve 5 zorunlu UML diyagramı (PNG)
    ├── screenshots/              # 16 adet gerçek uygulama ve kurulum ekran görüntüsü
    └── outputs/                  # Örnek XtraReport A4 PDF servis formu
```

---

## 🚀 Kurulum ve Çalıştırma

### Kaynak Koddan Çalıştırma
```bash
git clone https://github.com/grknozkan/YMH219-SuAritmaOtomasyonu.git
cd YMH219-SuAritmaOtomasyonu
dotnet restore CrystalPure.slnx
dotnet build CrystalPure.slnx
dotnet test CrystalPure.slnx
dotnet run --project src/CrystalPure.UI/CrystalPure.UI.csproj
```

### Windows Setup (`.exe`) Üretimi
```powershell
powershell.exe -ExecutionPolicy Bypass -File .\setup\build-setup.ps1
# Çıktı: dist\CrystalPureSetup.exe
```

### 🔐 API Anahtarı Güvenliği
Kaynak kodda veya GitHub deposunda hiçbir API anahtarı, parola veya gizli bağlantı dizesi bulunmaz. Uygulama varsayılan olarak API anahtarsız (`ML.NET` + `CrystalAI Yerel Akıllı Motor`) çalışır. Gemini/OpenAI/Ollama bağlamak için uygulama içi **Yapay Zeka → AI Sağlayıcı Ayarları** ekranını veya `CRYSTALPURE_GEMINI_API_KEY` / `CRYSTALPURE_OPENAI_API_KEY` ortam değişkenlerini kullanabilirsiniz.

---

## 📄 Dokümantasyon
- 📘 [Yazılı Proje Raporu (Markdown)](docs/PROJE_RAPORU.md)
- 📝 [Yazılı Proje Raporu (Word `.docx`)](docs/CrystalPure_Proje_Raporu.docx)
- 📑 [Örnek PDF Servis Formu](docs/outputs/CrystalPure_Ornek_Servis_Formu.pdf)
- 🎤 [Canlı Sunum / Demo Senaryosu](docs/DEMO_SENARYOSU.md)
