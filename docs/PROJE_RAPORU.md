<div align="center">

<img src="assets/firat_logo.png" alt="Fırat Üniversitesi Amblemi" width="160"/>

<br>

**FIRAT ÜNİVERSİTESİ**  
**TEKNOLOJİ FAKÜLTESİ**  
Yazılım Mühendisliği Bölümü

<br>

**YMH219 – NESNE TABANLI PROGRAMLAMA**  
Dersi Proje Uygulaması ve Dokümantasyonu

<br>

# CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu

<br>

**Geliştiren**  
250542023 Gürkan ÖZKAN

<br>

**Proje Yürütücüleri**  
Dr. Öğr. Üyesi V. Cem BAYDOĞAN  
Arş. Gör. Beyzanur DURMUŞ

<br>

**ARALIK – 2026**

</div>

---

## ÖNSÖZ VE TEŞEKKÜR

Hayatım boyunca ve bu çalışma süresince desteklerini esirgemeyen ailem ve arkadaşlarıma, ayrıca YMH219 Nesne Tabanlı Programlama dersi boyunca mimari bakış açısı ve yazılım geliştirme disiplini kazandıran değerli proje yürütücülerimiz Dr. Öğr. Üyesi V. Cem BAYDOĞAN ve Arş. Gör. Beyzanur DURMUŞ'a teşekkürü bir borç bilirim. Bu projeyi gerçekleştirme aşamasında yararlandığım her kaynağı kaynaklar kısmında bildirdiğimi taahhüt ederim.

<div align="right"><strong>Gürkan ÖZKAN</strong></div>

---

## 1. GİRİŞ

### 1.1. Projenin Tanıtılması
**CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu**, evsel ve endüstriyel su arıtma cihazlarının satış sonrası kurulum, garanti, periyodik filtre değişimi, su kalitesi (**TDS — ppm**) ölçümü, yedek parça envanteri, saha teknisyeni görevlendirmesi ve tahsilat süreçlerini tek bir masaüstü platformunda birleştiren katmanlı bir kurumsal yazılımdır. Uygulama, standart CRUD işlemlerinin ötesine geçerek **ML.NET yerel makine öğrenmesi** ile cihaz bazlı bakım aciliyet riski ve tahmini kalan filtre ömrü üretmekte; **CrystalAI** modülü ile hem bulut/yerel LLM servislerine hem de çevrimdışı veritabanı-farkındalıklı akıllı teşhis motoruna erişim sağlamaktadır.

### 1.2. Projenin Amacı
Su arıtma servis işletmelerinde müşteri takibinin kâğıt formlar veya dağınık tablolarla yürütülmesi; geciken filtre bakımları, eksik stok nedeniyle tamamlanamayan saha ziyaretleri, garanti/sözleşme indirimlerinde manuel hesap hataları ve gelir takipsizliğine yol açmaktadır. Bu projenin temel amaçları şunlardır:
1. Nesne Tabanlı Programlama dersinde edinilen **Soyutlama, Kapsülleme, Kalıtım, Çok Biçimlilik, Arayüzler, Generic Yapılar, Özel İstisna Yönetimi ve Katmanlı Mimari** kavramlarını gerçekçi bir sektör probleminde görünür ve sürdürülebilir biçimde uygulamak.
2. **DevExpress WinForms 26.2** bileşenleri ile modern, yüksek üretkenlikli, raporlama ve dışa aktarma (PDF/Excel) destekli bir masaüstü arayüzü sunmak.
3. **Entity Framework Core + SQLite** tabanlı, kurulum gerektirmeyen ancak 8 ilişkili tablodan oluşan normalize bir veritabanı tasarlamak.
4. **Yapay Zeka (ML.NET + CrystalAI)** entegrasyonu ile proaktif bakım planlaması ve doğal dilde karar desteği sağlamak.

### 1.3. Projenin Kapsamı
Proje aşağıdaki 8 fonksiyonel modülü ve bunları destekleyen 4 mimari katmanı (`CrystalPure.Core`, `CrystalPure.Data`, `CrystalPure.Business`, `CrystalPure.UI`) + birim test katmanını (`CrystalPure.Tests`) + Windows kurulum sihirbazını (`CrystalPure.Setup`) kapsar:
- Yönetici Özeti (Dashboard KPI Kartları, Gelir & Cihaz Dağılım Grafikleri, Acil Bakım Uyarıları)
- Bireysel ve Kurumsal Müşteri Yönetimi (TPH Kalıtım & Polimorfik İndirim)
- Cihaz Kurulum, Garanti, TDS ve Periyodik Bakım Takibi
- Servis & Bakım İş Emirleri (Parça Sepeti, Polimorfik Ücretlendirme Stratejisi, TDS Tamamlama, Tahsilat)
- Filtre & Yedek Parça Stok Envanteri ve Kritik Stok Uyarıları
- Saha Teknisyeni Yönetimi ve Görev Performansı
- DevExpress `XtraReport` A4 Teknik Servis Formu PDF Raporlama & Excel Dışa Aktarımı
- ML.NET Yerel Bakım Riski Tahmini ve Çok Sağlayıcılı CrystalAI Sohbet & Teşhis Asistanı

### 1.4. Kullanılacak Teknolojiler

| Katman / Alan | Teknoloji / Kütüphane | Kullanım Amacı |
| :--- | :--- | :--- |
| **Geliştirme Ortamı & Dil** | Visual Studio 2026, C# 13, `.NET 10` (`net10.0-windows`) | Modern, tip güvenli masaüstü uygulama geliştirme. |
| **Arayüz Bileşenleri** | **DevExpress WinForms 26.2.3** (`RibbonForm`, `AccordionControl`, `GridControl`, `ChartControl`, `XtraEditors`, `XtraReport`, `BonusSkins`) | Kurumsal arayüz, gelişmiş filtreleme/gruplama, dinamik tema desteği, grafikler ve PDF/Excel raporlama. |
| **Veritabanı & ORM** | **SQLite** + **Entity Framework Core 10.0.16** | Kurulum gerektirmeyen ilişkisel veritabanı, Fluent API ile 8 tablo, TPH kalıtım ve Seed Data. |
| **Yerel Makine Öğrenmesi** | **ML.NET 4.0** (`SdcaMaximumEntropy` + `SdcaRegression`) | API anahtarsız çevrimdışı bakım riski sınıflandırma ve kalan güvenli filtre ömrü regresyonu. |
| **Yapay Zeka Asistanı** | `HttpClient` (Google Gemini, OpenAI, Yerel Ollama) + Çevrimdışı Akıllı Motor | Doğal dilde sorgulama, TDS arıza teşhisi, kritik stok siparişi ve müşteri hatırlatma SMS taslağı üretimi. |
| **Test & Paketleme** | **MSTest**, EF Core InMemory, **CrystalPure.Setup** & Inno Setup | Otomatik birim/entegrasyon testleri (10/10) ve Windows `CrystalPureSetup.exe` kurulum paketi. |
| **Sürüm Kontrolü** | **Git & GitHub** | Süreç boyunca 35+ anlamlı commit ile izlenebilir geliştirme geçmişi. |

---

## 2. PROJE PLANI

### 2.1. Sistemin Kullanıcıları
1. **Servis Yöneticisi / İşletme Sahibi:** Dashboard KPI ve finansal grafikleri izler; müşteri, cihaz, teknisyen, stok ve tahsilat süreçlerini yönetir; ML.NET bakım riski analizini ve CrystalAI karar destek asistanını kullanarak proaktif randevular oluşturur.
2. **Saha Servis Teknisyeni:** Kendisine atanan montaj, periyodik bakım ve arıza iş emirlerini görüntüler; kullanılan filtre/parçaları işler; giriş/çıkış TDS (ppm) değerlerini kaydedip işi tamamlar ve müşteriye A4 PDF Servis Formu çıktısı sunar.
3. **Yapay Zeka & Analitik Alt Sistemi (Aktör):** Cihazların TDS, kullanım yoğunluğu ve geçen gün verilerini ML.NET modelleriyle değerlendirerek risk puanı ve kalan güvenli gün tahmini üretir.

### 2.2. GANT İş Akış Diyagramı

![GANTT İş Akış Diyagramı](diagrams/01_gantt_diyagrami.png)

| İş Paketi | Hafta Aralığı | Çıktı |
| :--- | :--- | :--- |
| 1. Gereksinim Analizi & Föy İncelemesi | Hafta 1 | Fonksiyonel kapsam & mimari kararlar |
| 2. Veritabanı Şeması & ER Tasarımı | Hafta 1–2 | 8 tablolu 3NF SQLite şeması |
| 3. Core Katmanı (OOP Varlıklar, Arayüzler, İstisnalar) | Hafta 2–3 | `CrystalPure.Core` |
| 4. Data Katmanı (EF Core, Generic Repo, SeedData) | Hafta 3–4 | `CrystalPure.Data` |
| 5. Business Katmanı & Polimorfik Ücret Stratejileri | Hafta 4–5 | `CrystalPure.Business` |
| 6. Yapay Zeka (ML.NET + CrystalAI) | Hafta 5–6 | Risk tahmin & doğal dil asistanı |
| 7. DevExpress 26.2 UI, Grafikler & XtraReport | Hafta 5–7 | `CrystalPure.UI` |
| 8. Birim & Entegrasyon Testleri | Hafta 7–8 | `CrystalPure.Tests` (10/10) |
| 9. Setup (`.exe`), Rapor & Canlı Demo | Hafta 8 | `CrystalPureSetup.exe`, Rapor, GitHub |

### 2.3. İşlevsel İhtiyaçlar (Olmazsa Olmazlar)
- Bireysel (TCKN, sadakat %5) ve Kurumsal (Firma adı, VKN, sözleşme indirimi) müşteriler için tam CRUD, arama ve tür bazlı filtreleme.
- Müşterilere cihaz kurulumu, garanti bitiş ve periyodik bakım tarihi takibi, geciken/yaklaşan bakımların vurgulanması.
- Filtre ve yedek parça envanteri yönetimi, kritik stok eşiği tespiti, yetersiz stokta `YetersizStokException` fırlatma.
- Servis iş emri oluşturma, parça sepeti ile otomatik stok düşümü, iptalde stoka otomatik iade.
- Polimorfik fiyat stratejisi (`GarantiKapsamiUcretStratejisi`, `KurumsalSozlesmeUcretStratejisi`, `StandartUcretStratejisi`).
- Servis tamamlamada giriş/çıkış TDS (ppm) ve memnuniyet kaydı + cihazın sonraki bakım tarihinin otomatik güncellenmesi.
- Tahsilat/ödeme takibi ve DevExpress `XtraReport` üzerinden A4 PDF Teknik Servis Formu üretimi.
- ML.NET ile bakım riski & kalan filtre ömrü tahmini ve CrystalAI doğal dil asistanı.

### 2.4. İşlevsel Olmayan İhtiyaçlar (İlave Özellikler)
- **Güvenlik:** API anahtarları, parolalar ve yerel ayarlar kesinlikle kaynak kodda veya GitHub'da saklanmaz (`ai_settings.local.json` `.gitignore` altındadır).
- **Kullanılabilirlik & Estetik:** DPI duyarlı, modern `WXI` varsayılan temalı ve tek tıkla tema değiştirilebilen DevExpress arayüzü; `F5` hızlı yenileme.
- **Güvenilirlik & Hata Yönetimi:** Merkezi `try/catch`, özel domain istisnaları, kullanıcı dostu `XtraMessageBox` uyarıları ve günlük dosya loglaması; bulut AI erişilemezse otomatik çevrimdışı akıllı fallback.
- **Taşınabilirlik:** Sıfır veritabanı sunucu kurulumu (SQLite) ve tek paketten kurulabilen `CrystalPureSetup.exe`.

### 2.5. UML Diyagramları (Class, Use-Case, Activity, Sequence, Interaction)

#### 2.5.1. Sınıf Diyagramı (Class Diagram)
![UML Sınıf Diyagramı](diagrams/02_uml_class.png)

#### 2.5.2. Kullanım Senaryosu Diyagramı (Use-Case Diagram)
![UML Kullanım Senaryosu Diyagramı](diagrams/03_uml_usecase.png)

#### 2.5.3. Aktivite Diyagramı (Activity Diagram)
![UML Aktivite Diyagramı](diagrams/04_uml_activity.png)

#### 2.5.4. Sıralama Diyagramı (Sequence Diagram)
![UML Sıralama Diyagramı](diagrams/05_uml_sequence.png)

#### 2.5.5. Etkileşim Diyagramı (Interaction / Communication Diagram)
![UML Etkileşim Diyagramı](diagrams/06_uml_interaction.png)

---

## 3. PROJE GERÇEKLEŞTİRİLMESİ

### 3.1. Modüllerin ve Tüm Formların Tasarımı

#### 3.1.1. Ana Pencere ve Yönetici Özeti (Dashboard)
`MainRibbonForm`, üstte kategorize edilmiş DevExpress `RibbonControl`, solda hızlı geçiş sağlayan `AccordionControl`, altta canlı durum çubuğu (`RibbonStatusBar`) barındırır. `DashboardControl` ise 6 KPI kartı, son 6 aylık servis gelir `ChartControl` bar grafiği, cihaz kategori Doughnut grafiği ve acil bakım gereken cihazlar tablosunu sunar.

![Dashboard Ekranı](screenshots/01_dashboard.png)

#### 3.1.2. Müşteri Yönetimi ve Polimorfik Müşteri Formu
Bireysel ve kurumsal müşteriler tek `GridControl` içinde tür filtreli olarak listelenir; Excel ve PDF'e aktarılabilir. `MusteriEditForm`, seçilen müşteri türüne göre dinamik olarak Bireysel (TCKN + Sadakat %5) veya Kurumsal (Firma Ünvanı + VKN + Sözleşme İndirimi) alanlarını açar.

![Müşteri Yönetimi](screenshots/02_musteri_yonetimi.png)

![Yeni Müşteri Formu](screenshots/09_yeni_musteri_formu.png)

#### 3.1.3. Cihaz & Periyodik Bakım Takibi ve Kurulum Formu
Müşteriye kurulu tüm cihazlar, garanti durumu, giriş/çıkış TDS (ppm) değerleri ve bakıma kalan gün bilgisiyle izlenir. Bakımı geciken cihazlar kırmızı, 20 gün içinde yaklaşanlar sarı satır vurgusuyla öne çıkarılır.

![Cihaz & Bakım Takibi](screenshots/03_cihaz_bakim_takibi.png)

![Cihaz Kurulum Formu](screenshots/10_cihaz_kurulum_formu.png)

#### 3.1.4. Servis & Bakım İş Emirleri ve Yeni İş Emri Formu
Tüm iş emirleri durum renk kodlamasıyla yönetilir. `ServisOlusturForm`, parça sepeti eklendikçe `ServisUcretHesaplayici` stratejilerini canlı çalıştırarak garanti ücretsiz işçilik veya kurumsal/sadakat indirimi sonrası net tutarı anlık gösterir.

![Servis İş Emirleri](screenshots/04_servis_is_emirleri.png)

![Yeni Servis İş Emri Formu](screenshots/11_yeni_servis_formu.png)

#### 3.1.5. Filtre & Yedek Parça Stok Yönetimi
Kritik stok eşiğinin altındaki filtre ve parçalar kırmızı vurgulanır; tek tıkla `+5 Stok Girişi` ve `-1 Stok Çıkışı` yapılabilir.

![Filtre & Parça Stoku](screenshots/05_filtre_stok_yonetimi.png)

#### 3.1.6. Teknisyen Yönetimi
Saha teknisyenlerinin sicil, uzmanlık, bölge, saatlik ücret ile tamamlanan/açık görev sayıları izlenir.

![Teknisyen Yönetimi](screenshots/06_teknisyen_yonetimi.png)

#### 3.1.7. ML.NET Akıllı Bakım Riski & Filtre Ömrü Tahmini
Yerel ML.NET `SdcaMaximumEntropy` ve `SdcaRegression` modelleri her aktif cihazın son bakımdan geçen gün, giriş/çıkış TDS, hane kişi sayısı ve geçmiş arıza verilerini işleyerek **KRİTİK / YÜKSEK / ORTA / DÜŞÜK** risk sınıfı, güven yüzdesi ve tahmini kalan güvenli gün üretir; tek tıkla bakım iş emri açılabilir.

![ML.NET Bakım Riski Analizi](screenshots/07_mlnet_bakim_riski.png)

#### 3.1.8. CrystalAI Sohbet Asistanı ve AI Sağlayıcı Ayarları
Doğal dille veritabanı sorgulama, TDS arıza teşhisi, kritik stok tedarik önerisi ve WhatsApp hatırlatma taslağı üretir. `AiAyarlariForm` üzerinden Google Gemini, OpenAI veya yerel Ollama güvenli yerel yapılandırma ile bağlanabilir.

![CrystalAI Sohbet Asistanı](screenshots/08_crystalai_asistan.png)

![AI Sağlayıcı Ayarları](screenshots/12_ai_ayarlari_formu.png)

---

### 3.2. Veritabanı Tasarımı (ER Diyagramı)

Veritabanı, Microsoft Access kullanılmadan **SQLite** üzerinde **8 ilişkili tablo** ve Entity Framework Core Fluent API kısıtlarıyla tasarlanmıştır. `Musteriler` tablosu TPH kalıtım deseni ile `BireyselMusteri` ve `KurumsalMusteri` nesnelerini tek tabloda ayrıştırır.

![Veritabanı ER Diyagramı](diagrams/07_er_diyagrami.png)

---

### 3.3. Çıktılar & Raporlar (PDF ve Excel Çıktıları)

Her proje için zorunlu olan `.pdf` çıktısı, **DevExpress `XtraReport`** (`ServisFormuReport`) ile kurumsal A4 Teknik Servis Formu olarak üretilmektedir. Form; müşteri/cihaz bilgilerini, şebeke giriş ve çıkış TDS (ppm) ölçümlerini, kullanılan filtre/parçaları, polimorfik indirim özetini ve teknisyen/müşteri imza alanlarını içerir. Ayrıca tüm `GridControl` ekranlarından tek tıkla `.pdf` ve `.xlsx` çıktısı alınabilmektedir.

- **Üretilen Örnek PDF Çıktısı:** `docs/outputs/CrystalPure_Ornek_Servis_Formu.pdf`

![Örnek XtraReport PDF Servis Formu](screenshots/13_pdf_servis_formu_raporu.png)

---

## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

### 4.1. Proje Planında Yapılması Planlanmış Ancak Eksik Kalan Modüllerin Listesi
1. **Gerçek SMS / WhatsApp Gateway Entegrasyonu:** Uygulama müşterilere gönderilecek bakım hatırlatma metinlerini CrystalAI ile otomatik üretmektedir; ancak ücretli operatör SMS/WhatsApp Business API anahtarı gerektirdiğinden otomatik gönderim yerine kopyalanabilir taslak üretimi tercih edilmiştir.
2. **Çoklu Kullanıcı Rol & Oturum Yetkilendirmesi:** Bireysel dönem projesi kapsamında tek masaüstü operatör profili uygulanmış; yönetici/teknisyen giriş ekranı kapsam dışı bırakılmıştır.

### 4.2. Projeye Eklenmesi İçeriği Zenginleştirecek Modüllerin Listesi
1. **Harita Üzerinde Saha Rota Optimizasyonu:** Günlük servis randevularının ilçe/mahalle koordinatlarına göre en kısa rota ile planlanması.
2. **Barkod / QR Kod Okuyucu Desteği:** Cihaz seri numarası ve filtre parça kodlarının el terminali veya kamera ile hızlı okutulması.
3. **Bulut Senkronizasyon & Mobil Saha Uygulaması:** Teknisyenlerin sahada tablet/telefon üzerinden TDS ölçümü girip anlık SQLite/PostgreSQL senkronizasyonu yapabilmesi.
4. **E-Fatura / E-Arşiv Entegrasyonu:** Tamamlanan servis tahsilatlarının doğrudan GİB e-Arşiv taslağına aktarılması.

---

## 5. PROJE TESLİM

Proje, tüm kaynak kodları (`CrystalPure.slnx`) ile birlikte Windows kurulum sihirbazı (**`CrystalPureSetup.exe`**) paketlenerek teslim edilmektedir. Kurulum paketi `setup/build-setup.ps1` betiği ile (`setup/CrystalPure.Setup` ve `setup/CrystalPureSetup.iss` destekli) yeniden üretilebilir.

### Kurulum Adımları (Resimli Anlatım)

1. **Adım 1 — Kurulum Sihirbazının Başlatılması:** `dist\CrystalPureSetup.exe` dosyasına çift tıklanır. Açılan karşılama ekranında kurulacak bileşenler incelenerek **İleri >** butonuna basılır.

![Kurulum Adım 1 - Hoş Geldiniz](screenshots/14_setup_adim1_hosgeldiniz.png)

2. **Adım 2 — Kurulum Dizini ve Kısayol Seçimi:** Hedef kurulum klasörü (varsayılan `%LOCALAPPDATA%\Programs\CrystalPure`) ve Masaüstü / Başlat Menüsü kısayol seçenekleri belirlenip **Kur** butonuna tıklanır.

![Kurulum Adım 2 - Dizin ve Kısayollar](screenshots/15_setup_adim2_dizin_kisayol.png)

3. **Adım 3 — Dosyaların Çıkarılması ve Tamamlama:** Gömülü uygulama dosyaları hedef klasöre çıkarılır, kısayollar oluşturulur ve **Bitir** butonuna basıldığında **CrystalPure** otomatik başlatılır (ilk açılışta SQLite veritabanı ve örnek veriler kendiliğinden kurulur).

![Kurulum Adım 3 - Kurulum Tamamlandı](screenshots/16_setup_adim3_tamamlandi.png)

---

## 6. SONUÇ

### Projenin Genel Değerlendirmesi (Artıları, Eksileri ve Tercih Edilme Sebebi)
- **Artıları:** 4 katmanlı temiz mimari, 8 ilişkili tablolu SQLite + EF Core veritabanı, tüm temel OOP ilkelerinin gerçekçi biçimde uygulanması (TPH kalıtım, Strateji Deseni polimorfizm, Generic Repository, özel istisnalar), modern DevExpress 26.2 bileşenleri (`Ribbon`, `Grid`, `Chart`, `XtraReport`), hem çevrimdışı çalışan ML.NET makine öğrenmesi hem de bulut/yerel LLM destekli CrystalAI asistanı, 10/10 geçen birim/entegrasyon testleri ve hazır Windows kurulum sihirbazı (`CrystalPureSetup.exe`).
- **Eksileri:** Tek bilgisayarlı yerel SQLite kullanımı eşzamanlı çok şubeli çalışma için doğrudan uygun değildir; ancak Entity Framework Core ve `IRepository<T>` soyutlaması sayesinde yalnızca bağlantı yapılandırması değiştirilerek PostgreSQL veya SQL Server'a kolayca taşınabilir.
- **Tercih Edilme Sebebi:** Su arıtma servis işletmeleri, periyodik bakım ve TDS su kalitesi takibi nedeniyle hem düzenli müşteri ilişkileri hem de ML.NET tabanlı öngörücü bakım için son derece uygun ve somut bir sektördür.

### Projenin Geliştirme Süresi Boyunca Katkısı
Bu proje süresince nesne tabanlı tasarım prensiplerinin (özellikle soyut sınıflar, arayüzler, polimorfik strateji deseni ve kapsülleme) yalnızca teorik değil, büyük ölçekli bir masaüstü uygulamanın bakımını kolaylaştıran pratik araçlar olduğu doğrudan deneyimlenmiştir. Ayrıca Entity Framework Core ile ilişkisel veri modelleme, DevExpress kurumsal bileşen mimarisi, ML.NET ile yerel model eğitimi ve GitHub üzerinde disiplinli, adım adım commit yönetimi konusunda kalıcı mühendislik pratiği kazanılmıştır.

---

## 7. KAYNAKLAR

1. **GitHub Proje Deposu:** https://github.com/grknozkan/YMH219-SuAritmaOtomasyonu
2. **Microsoft .NET 10 ve C# Resmi Dokümantasyonu:** https://learn.microsoft.com/dotnet/
3. **Entity Framework Core Belgeleri (TPH, Fluent API, SQLite):** https://learn.microsoft.com/ef/core/
4. **DevExpress WinForms 26.2 Dokümantasyonu (Ribbon, GridControl, ChartControl, XtraReport):** https://docs.devexpress.com/WindowsForms/
5. **ML.NET Makine Öğrenmesi Belgeleri (SDCA Multiclass & Regression):** https://learn.microsoft.com/dotnet/machine-learning/
6. **Google Gemini API Dokümantasyonu:** https://ai.google.dev/docs
7. **Ollama Yerel LLM API Dokümantasyonu:** https://github.com/ollama/ollama/blob/main/docs/api.md
8. **Akademik Dürüstlük ve Yapay Zeka Beyanı:** Bu projede yapay zeka hem uygulama içi zorunlu özellik olarak (`ML.NET` bakım riski tahmin motoru + `CrystalAI` sohbet asistanı) hem de mimari planlama, kod gözden geçirme ve test senaryoları yazımında geliştirme yardımcısı olarak kullanılmıştır. Kaynak kodda veya GitHub deposunda hiçbir API anahtarı, parola veya gizli bağlantı dizesi bulunmamaktadır.
