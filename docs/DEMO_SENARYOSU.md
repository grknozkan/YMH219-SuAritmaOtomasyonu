# 🎤 Canlı Sunum & Demo Senaryosu (5–7 Dakika)

Föy Madde 6.3 doğrultusunda hocaya canlı demoda projeyi en etkili şekilde göstermek için önerilen akış:

---

## 1. Uygulama Açılışı ve Yönetici Özeti (1 dk)
1. Uygulamayı başlatın (`F5`).
2. **DevExpress `RibbonForm` + sol `AccordionControl` + `WXI` tema** yapısını gösterin.
3. **Dashboard** ekranında 6 KPI kartını, son 6 aylık servis gelir `ChartControl` grafiğini, cihaz kategorisi Doughnut grafiğini ve kırmızı/sarı vurgulu bakımı geciken cihaz listesini işaret edin.
4. **Görünüm & Sistem** sekmesinden temayı anlık olarak **Office 2019 Dark** / **The Bezier** / **WXI** arasında değiştirerek DevExpress tema desteğini gösterin.

## 2. Müşteri & Polimorfik CRUD Akışı (1 dk)
1. **Müşteri Yönetimi** modülüne geçin, **+ Yeni Müşteri** butonuna tıklayın.
2. Türü önce *Bireysel* (TCKN + Sadakat %5), sonra *Kurumsal* (Firma Ünvanı + Vergi No + Sözleşme İndirimi) seçerek dinamik form geçişini ve **TPH kalıtım** kararını anlatın.
3. Geçersiz telefon veya kısa ad girerek özel `DogrulamaException` + `XtraMessageBox` hata korumasını canlı gösterin, ardından geçerli bir kurumsal müşteri kaydedin.

## 3. Servis İş Emri, Polimorfik Fiyat Stratejisi & XtraReport (2 dk)
1. **Servis & İş Emirleri → + Yeni İş Emri** penceresini açın.
2. Garantili bir cihaz seçip İşlem Türünü **ArizaOnarim** yapın → alt kutuda **"Garanti Kapsamı (İşçilik Ücretsiz)"** stratejisinin işçiliği 0 TL yaptığını canlı gösterin.
3. İşlem Türünü **FiltreDegisimi** yapın, parça sepetine 1 adet filtre ekleyin → kurumsal veya sadakat indiriminin otomatik hesaplandığını gösterip iş emrini kaydedin (stok otomatik düşer).
4. Oluşan iş emrinde **Tamamla & TDS** butonuna basıp Giriş/Çıkış TDS (örn. `310 → 18 ppm`) ve memnuniyet puanı girerek tamamlayın (cihazın sonraki bakım tarihi 6 ay ileri atar).
5. **Tahsilat Al** ile ödeme kaydedin, ardından **Servis Formu (Rapor)** butonuna tıklayarak **DevExpress `XtraReport`** A4 teknik servis formunu ve PDF dışa aktarımını gösterin.

## 4. Yapay Zeka (ML.NET + CrystalAI Asistanı) Gösterimi (1.5 dk)
1. **ML.NET Bakım Riski** ekranına geçin:
   - `SdcaMaximumEntropy` (risk sınıflandırma) ve `SdcaRegression` (tahmini kalan güvenli gün) yerel modellerinin her cihaz için ürettiği **KRİTİK / YÜKSEK / ORTA / DÜŞÜK** analizini ve güven skorlarını gösterin.
   - Bir kritik cihaza tıklayıp **"Seçili Cihaza Bakım Aç"** ile doğrudan servis ekranına geçişi gösterin.
2. **CrystalAI Sohbet Asistanı** ekranına geçin:
   - **"Acil Bakım & ML Riskler"**, **"TDS 115 ppm Teşhis"** ve **"WhatsApp Hatırlatma Taslağı"** hızlı butonlarından birini çalıştırın.
   - **AI Sağlayıcı Ayarları** penceresini açıp Google Gemini / OpenAI / Ollama desteğini ve API anahtarlarının güvenlik gereği GitHub'a yüklenmeden yerel tutulduğunu vurgulayın.

## 5. Teknik Mimari, Testler & GitHub Geçmişi (1 dk)
1. Solution Explorer'da 4 katmanı (`Core`, `Data`, `Business`, `UI`) + `CrystalPure.Tests` projesini gösterin.
2. Terminalde `dotnet test` çalıştırıp **10/10 testin** geçtiğini gösterin.
3. GitHub reposundaki sıralı commit geçmişini ve `README.md` dosyasını göstererek sunumu sonlandırın.
